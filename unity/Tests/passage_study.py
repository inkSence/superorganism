"""Measure the passing-space experiment without feeding observations back into the colony."""
import argparse
import csv
from collections import defaultdict
from concurrent.futures import ThreadPoolExecutor
from itertools import combinations
from pathlib import Path

import numpy as np
from scipy import ndimage as ndi

from nest_study import draw_depth, evaluate, matched_volume, outline, read, write_csv

VOLUMES = (200, 400, 700, 1000)
FACTORS = ('width', 'fidelity', 'contact', 'persistence', 'freshness', 'half_life', 'widening', 'tolerance')
WEIGHTS = dict(geometry=25, development=20, contrast=15, regulation=15, function=10, orientation=10)


def mean(values):
    return float(np.mean(values)) if len(values) else 0.


def branches(diameter, origin, unit):
    """Connect neighbouring cross sections of 2 mm cylindrical shells in 3D."""
    x, _, z = np.ogrid[tuple(slice(a, a+b) for a, b in zip(origin, diameter.shape))]
    distance = np.hypot(x, z) * unit
    shell = np.floor((distance - 5) / 2).astype(int)
    # Opposite parities cannot join across a whole intervening shell.
    labels = np.zeros_like(diameter, dtype=np.int32)
    for parity in (0, 1):
        mask = (diameter >= .60) & (shell >= 0) & (shell % 2 == parity)
        parts, _ = ndi.label(mask, np.ones((3, 3, 3)))
        labels[mask] = parts[mask] + labels.max()
    points = np.nonzero(labels)
    ids = labels[points]
    counts = np.bincount(ids)
    xyz = np.stack([np.bincount(ids, a) for a in points], axis=1)
    centres = (xyz / np.maximum(1, counts[:, None]) + origin) * unit
    levels = np.zeros(len(counts), dtype=int)
    levels[ids] = shell[points[0], 0, points[2]]
    outward = defaultdict(set)
    inward = defaultdict(set)
    # Accept only actual shared faces and ignore tiny terminal fragments.
    for axis in (0, 2):
        a = np.moveaxis(labels, axis, 0)
        left, right = a[:-1], a[1:]
        hit = (left > 0) & (right > 0) & (left != right)
        for i, j in np.unique(np.stack((left[hit], right[hit]), axis=1), axis=0):
            if min(counts[i], counts[j]) < 8:
                continue
            if levels[i] > levels[j]:
                i, j = j, i
            outward[i].add(j)
            inward[j].add(i)

    lengths, alignment, bends, angles = [], [], [], []
    for i, children in outward.items():
        for j, k in combinations(sorted(children), 2):
            u, v = centres[j] - centres[i], centres[k] - centres[i]
            cosine = np.dot(u, v) / max(1e-8, np.linalg.norm(u) * np.linalg.norm(v))
            angles.append(np.degrees(np.arccos(np.clip(cosine, -1, 1))))
        for j in children:
            delta = centres[j] - centres[i]
            lengths.append(np.linalg.norm(delta))
            alignment.append(np.cos(4 * np.arctan2(delta[2], delta[0])))
            # Measure each unbranched stretch once, between junctions or ends.
            if len(children) == 1 and len(inward.get(i, ())) == 1:
                continue
            end, length = j, lengths[-1]
            while len(inward[end]) == 1 and len(outward.get(end, ())) == 1:
                nxt = next(iter(outward[end]))
                length += np.linalg.norm(centres[nxt] - centres[end])
                end = nxt
            chord = np.linalg.norm(centres[end] - centres[i])
            if levels[end] - levels[i] >= 2 and chord > 0:
                bends.append(length / chord)
    return dict(path_mm=sum(lengths), axis_bias=mean(alignment), tortuosity=mean(bends),
                branch_angle=mean(angles), junctions=len([i for i in outward if len(outward[i]) > 1]),
                merges=sum(len(p) > 1 for p in inward.values()), ends=len(inward.keys() - outward.keys()))


def details(diameter, origin, unit, cores, main, widths):
    # Core points are centres of inscribed spheres, not full chamber volumes.
    selected = [i for i, width in enumerate(widths, 1) if i != main and width >= 3.8]
    centres, aspects, thickness = [], [], []
    for i in selected:
        points = np.argwhere(cores == i)
        centres.append(points.mean(axis=0) * unit)
        size = np.ptp(points, axis=0) * unit + 3
        aspects.append(max(size[0], size[2]) / min(size[0], size[2]))
        thickness.append(size[1] / max(size[0], size[2]))
    distances = [np.linalg.norm(a-b) for a, b in combinations(centres, 2)]
    layers = (diameter > 0).sum(axis=(0, 2))
    return dict(**branches(diameter, origin, unit), chamber_spacing=mean(distances),
                core_aspect=mean(aspects), height_ratio=mean(thickness),
                side_core_mm3=np.isin(cores, selected).sum() * unit**3,
                peak_depth_mm=(origin[1] + layers.argmax()) * unit)


def time_series(path, seed, variant, total):
    series = np.genfromtxt(path / f"{seed}_{variant}.csv", delimiter=",", names=True)
    if not np.array_equal(series["ticks"], np.arange(500, 30001, 500)):
        raise ValueError(f"Incomplete time series for {seed}/{variant}")
    last = series[-1]
    if abs(last["mm3"] - total) > .0001:
        raise ValueError("Air volume mismatch")
    # Per-worker rates, each evaluated over the same 10,000-tick window.
    rates = np.diff(series["mm3"], prepend=0).reshape(3, 20).sum(axis=1)
    rates /= series["workers"].reshape(3, 20).sum(axis=1) * .5
    return dict(**{k: last[k] for k in ('loads', 'widened_mm3', 'yields', 'feeds', 'exchanges', 'returns', 'trail')},
                haul_per_load=last['haul_mm']/max(1, last['loads']),
                energy_per_1000=1000 * last['energy']/max(.0001, total),
                early=rates[0], middle=rates[1], late=rates[2])


def material_map(runs, mm):
    """Count exact air samples in 2 mm bins. Bin centres lie on the shaft axis."""
    step = round(2 / mm)
    x, y, lo, hi = runs.astype(np.int64).T
    # A run crosses at most four bins (one 32-bit soil word).
    start = (lo + step//2) // step
    keys, values = [], []
    for offset in range(int(((hi + step//2)//step - start).max()) + 1):
        block = start + offset
        left = block * step - step//2
        n = np.minimum(hi+1, left+step) - np.maximum(lo, left)
        mask = n > 0
        # The origin and spacing stay fixed across time, including negative z.
        key = ((x + step//2)//step * 1024 + y//step) * 65536 + block
        keys.append(key[mask])
        values.append(n[mask])
    unique, inv = np.unique(np.concatenate(keys), return_inverse=True)
    return dict(zip(unique, np.bincount(inv, np.concatenate(values))))


def front_history(snapshots, mm):
    """Local work over successive intervals, including work just beyond a previous face."""
    previous, hot = snapshots[0], set()
    retained, recruited, abandoned, concentration = [], [], [], []
    refill = 0
    for current in snapshots[1:]:
        delta = {p: n - previous.get(p, 0) for p, n in current.items()}
        refill += sum(max(0, n-current.get(p, 0)) for p, n in previous.items())
        active = {p for p, n in delta.items() if n * mm**3 >= 1.0}
        total = sum(v for v in delta.values() if v > 0)
        if total:
            concentration.append(sum((v/total)**2 for v in delta.values() if v > 0))
        if hot:
            # One face-adjacent bin of tolerance for a migrating work site.
            adjacent = (0, 1, -1, 65536, -65536, 67108864, -67108864)
            overlap = sum(any(p+d in active for d in adjacent) for p in hot)
            retained.append(overlap/len(hot))
            abandoned.append(len(hot) - overlap)
            recruited.append(sum(not any(p+d in hot for d in adjacent) for p in active))
        previous, hot = current, active
    return dict(retention=mean(retained), new_zones=mean(recruited), idle_zones=mean(abandoned),
                concentration=mean(concentration), refilled_mm3=refill * mm**3)


def growth(path, seed, variant):
    snapshots = []
    first_bud = first_arm = 0
    for t in (0, 7500, 15000, 30000):
        _, _, samples, mm, runs = read(path, seed, variant if t else -1, t)
        samples_by_zone = material_map(runs, mm)
        if sum(samples_by_zone.values()) != samples:
            raise ValueError('Spatial bins changed material count')
        snapshots.append(samples_by_zone)
        x, _, lo, hi = runs.T
        extent = (np.hypot(x, np.maximum(abs(lo), abs(hi))) * mm).max()
        if t == 0:
            initial = extent
        if not first_bud and extent >= initial + 2:
            first_bud = t
        if not first_arm and extent >= initial + 6:
            first_arm = t
    return dict(**front_history(snapshots, mm), first_2mm=first_bud, first_6mm=first_arm,
                bottom_mm=(runs[:, 1].max() + 1) * mm)


def measure(job):
    path, seed, variant = job
    row = evaluate(job, details)
    row.update(time_series(path, seed, variant, row['mm3_30000']))
    row.update(growth(path, seed, variant))
    row['ratio'] = row['chamber_mm']/row['tunnel_mm'] if row['tunnel_mm'] else 0.
    for v in VOLUMES:
        reached = row['mm3_30000'] >= v
        row[f'at_{v}'] = 0
        row[f'outline_at_{v}'] = 0.
        if reached:
            tick, _, _, _, runs = read(path, seed, variant, -v)
            row[f'at_{v}'] = tick - row['start']
            row[f'outline_at_{v}'] = outline(runs)
    equal = matched_volume(path, seed, variant, 700) if row['at_700'] else None
    return row, equal


def score(row, control):
    """Project heuristics, never interpreted as a likelihood of a biological nest."""
    def unit(x):
        return min(1., max(0., x))

    # Require growth both at fixed elapsed time and per additional volume.
    stages = [row['initial']] + [row[f'outline_at_{v}'] for v in VOLUMES if row[f'at_{v}']]
    progression = sum(unit((b-a)/.25) for a, b in zip(stages, stages[1:])) / len(VOLUMES)
    row['geometry'] = row['ibarra']
    row['development'] = .5 * row['toffin'] + 50 * progression
    # A pinhole must not increase the contrast score.
    row['contrast'] = 100 * unit((row['ratio']-1)/.9) * unit(row['tunnel_mm']/1.68) * unit(row['chamber_mm']/4.41)
    # A collapse in output alone is insufficient evidence of regulation.
    slowdown = unit(2 * (1 - row['late']/row['early'])) if row['early'] else 0
    row['regulation'] = 100 * slowdown * unit(row['mm3_30000']/700) * unit(row['late']/.2)
    activity = mean([unit(row[k]/control[k]) if control[k] else float(row[k] > 0)
                     for k in ('feeds', 'returns', 'exchanges')])
    efficiency = mean([unit(control[k]/row[k]) if row[k] else 0
                       for k in ('haul_per_load', 'energy_per_1000')])
    row['function'] = 50 * (activity + efficiency)
    row['orientation'] = 100 * (1 - abs(row['axis_bias'])) if row['path_mm'] else 0
    row['individual'] = sum(weight * row[k] for k, weight in WEIGHTS.items()) / sum(WEIGHTS.values())


def rank(rows):
    controls = {r['seed']: r for r in rows if r['id'] == -1}
    seeds = set(r['seed'] for r in rows)
    if set(controls) != seeds:
        raise ValueError('Each seed requires its own normal control (-1)')
    by_id = defaultdict(list)
    for row in rows:
        score(row, controls[row['seed']])
        by_id[row['id']].append(row)
    results = []
    for variant, group in by_id.items():
        if len(group) != len(seeds) or {r['seed'] for r in group} != seeds:
            raise ValueError(f'Incomplete or duplicated group {variant}')
        worst = min(r['individual'] for r in group)
        overall = .95 * mean([r['individual'] for r in group]) + .05 * worst
        summary = {k: mean([r[k] for r in group]) for k in (*WEIGHTS, 'arms', 'splits', 'sides',
                   'mm3_30000', 'widened_mm3', 'end_workers', 'early', 'middle', 'late', 'haul_per_load',
                   'energy_per_1000', 'yields', 'tunnel_mm', 'axis_bias', 'toffin', 'ibarra')}
        for k in ('chamber_mm', 'ratio', 'tortuosity', 'branch_angle'):
            summary[k] = mean([r[k] for r in group if r[k]])
        summary['chamber_runs'] = sum(r['sides'] > 0 for r in group)
        summary['matched_runs'] = sum(r['at_700'] > 0 for r in group)
        summary['wins'] = sum(r['individual'] > controls[r['seed']]['individual'] for r in group)
        results.append(dict(id=variant, total=overall, robustness=worst, **summary))
    return sorted(results, key=lambda r: (-r['total'], r['id']))


def effects(rows, matched=()):
    """Average high minus low within matched pairs, not between unpaired survivors."""
    by_key = {(r['id'], r['seed']): r for r in rows}
    at_volume = {(r['id'], r['seed']): r for r in matched}
    for bit, name in enumerate(FACTORS):
        keys = [((i, seed), (i + (1 << bit), seed)) for i, seed in by_key
                if 108 <= i <= 363 and not (i-108) & (1 << bit)]
        pairs = [(by_key[a], by_key[b]) for a, b in keys]
        columns = ('individual', 'mm3_30000', 'widened_mm3', 'arms', 'splits', 'sides', 'contrast',
                   'orientation', 'haul_per_load', 'energy_per_1000', 'yields')
        deltas = {key: mean([high[key]-low[key] for low, high in pairs]) for key in columns}
        deltas['chamber_rate'] = mean([int(high['sides'] > 0)-int(low['sides'] > 0) for low, high in pairs])
        common = [(at_volume[a], at_volume[b]) for a, b in keys if a in at_volume and b in at_volume]
        deltas['pairs_700'] = len(common)
        for key in ('elapsed', 'arms', 'splits', 'sides'):
            deltas[key + '_700'] = mean([high[key]-low[key] for low, high in common]) if common else ''
        yield dict(factor=name, pairs=len(pairs), **deltas)


def report(path, results):
    rows = sorted([r for r, _ in results], key=lambda r: (r['id'], r['seed']))
    matched = sorted([m for _, m in results if m], key=lambda r: (r['id'], r['seed']))
    ranking = rank(rows)
    write_csv(path / 'runs.csv', rows)
    write_csv(path / 'ranking.csv', ranking)
    if matched:
        write_csv(path / 'volume-700.csv', matched)
    if {r['id'] for r in rows if r['id'] >= 108} == set(range(108, 364)):
        write_csv(path / 'effects.csv', list(effects(rows, matched)))
    print(f"{len(rows)} runs, {len(matched)} reached 700 mm³")
    for r in ranking[:5]:
        print(f"{r['id']:3}  {r['total']:.2f}  {r['chamber_runs']} with chambers")


def atlas(path, volume):
    """Show every validation pair, including missing checkpoints, at one physical scale."""
    import matplotlib.pyplot as plt
    from matplotlib.colors import LinearSegmentedColormap

    with (path / 'runs.csv').open() as src:
        runs = {(int(r['id']), int(r['seed'])): r for r in csv.DictReader(src)}
    variants = sorted({i for i, _ in runs})
    seeds = sorted({s for _, s in runs})
    if len(variants) > 12:
        raise ValueError('Use a smaller validation set for the comparison image')
    palette = LinearSegmentedColormap.from_list('soil', ['#b2d8be', '#459095', '#103954'])
    fig, axes = plt.subplots(len(variants), len(seeds), squeeze=False,
                             figsize=(2*len(seeds)+2, 2*len(variants)+2), facecolor='#faf7ee')
    extent = 0
    for row, i in enumerate(variants):
        for col, seed in enumerate(seeds):
            ax = axes[row, col]
            ax.set_facecolor('#f0ebdd')
            ax.set_xticks([])
            ax.set_yticks([])
            for spine in ax.spines.values():
                spine.set_visible(False)
            if col == 0:
                ax.set_ylabel('Kontrolle' if i == -1 else f'Regel {i}', fontsize=13, labelpad=10)
            if row == 0:
                ax.set_title(str(seed), fontsize=13)
            if volume and not int(runs[i, seed][f'at_{volume}']):
                ax.text(.5, .5, 'nicht erreicht', ha='center', color='#885b40', transform=ax.transAxes)
                continue
            _, _, _, mm, air = read(path, seed, i, -volume if volume else 30000)
            extent = max(extent, draw_depth(ax, air, mm, palette))
    radius = np.ceil(extent)+1
    for ax in axes.flat:
        ax.set(xlim=(-radius, radius), ylim=(-radius, radius))
    axes[0, 0].plot([-radius+3, -radius+13], [-radius+4]*2, color='#17354a', lw=2)
    axes[0, 0].text(-radius+3, -radius+6, '10 mm', fontsize=9)
    fig.subplots_adjust(left=.054, right=.985, bottom=.062, top=.89, wspace=.04, hspace=.06)
    label = f'{volume} mm³ zusätzlichem Aushub' if volume else '30.000 Schritten'
    fig.text(.055, .947, f'Nestbau nach {label}', fontsize=22, weight='bold')
    fig.text(.055, .922, 'Jede Spalte beginnt mit derselben Kolonie. Die Zahl über dem Nest ist der Saatwert.', fontsize=14)
    fig.text(.055, .025, 'Draufsicht im gleichen Maßstab. Dunklere Bereiche reichen tiefer. In der Projektion können sich getrennte Gänge überlagern.', fontsize=13)
    fig.savefig(path / ('equal-volume.png' if volume else 'equal-time.png'), dpi=120)
    plt.close(fig)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('path', type=Path)
    parser.add_argument('--jobs', type=int, default=3)
    parser.add_argument('--atlas', action='store_true')
    args = parser.parse_args()
    if args.atlas:
        atlas(args.path, 0)
        atlas(args.path, 700)
        return
    seeds = sorted(int(p.name.split('_')[0]) for p in args.path.glob('*_-1_0.gz'))
    variants = sorted({int(p.name.split('_')[1]) for p in args.path.glob('*_*_30000.gz')})
    if not seeds or -1 not in variants:
        parser.error('Missing Nestbau starts or controls')
    jobs = [(args.path, seed, i) for i in variants for seed in seeds]
    with ThreadPoolExecutor(args.jobs) as pool:
        report(args.path, list(pool.map(measure, jobs)))


if __name__ == '__main__':
    main()
