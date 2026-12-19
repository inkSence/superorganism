"""Reanalyse archived Nestbau experiments using only perimeter, area and 3D widths."""
import argparse
import csv
from pathlib import Path

import numpy as np

from nest_study import footprint, read, write_csv


def records(path):
    with path.open() as f:
        return list(csv.DictReader(f))


def samples(paths, tables):
    seen = set()
    for table in tables:
        for r in records(table):
            seed, i = int(r['seed']), int(r['id'])
            if (seed, i) in seen:
                continue
            seen.add((seed, i))
            for path in paths:
                if not (path / f'{seed}_{i}_30000.gz').is_file():
                    continue
                tick, workers, total, mm, _ = read(path, seed, i, 30000)
                start, _, initial, _, _ = read(path, seed, -1, 0)
                if (tick == start+30000 and start == int(r['start']) and workers == int(r['end_workers'])
                        and abs((total-initial)*mm**3-float(r['mm3_30000'])) < .0001):
                    yield path, r
                    break
            else:
                raise ValueError(f'No matching volume for {i}/{seed}')


def profile(path, r):
    seed, i = int(r['seed']), int(r['id'])
    areas, outlines = [], []
    for t in (0, 7500, 15000, 30000):
        tick, _, _, mm, air = read(path, seed, i if t else -1, t)
        if tick != int(r['start']) + t:
            raise ValueError('Mismatched checkpoint')
        areas.append(round(float(footprint(air).sum()*mm**2), 4))
        outlines.append(float(r[f'outline_{t}' if t else 'initial']))
    return dict(id=i, seed=seed, **{f'area_{t}': a for t, a in zip((0, 7500, 15000, 30000), areas)},
                **{f'outline_{t}': o for t, o in zip((0, 7500, 15000, 30000), outlines)},
                chamber_mm=float(r['chamber_mm']), tunnel_mm=float(r['tunnel_mm']))


def slopes(areas, outlines, transition=.6):
    """Two secant slopes at a fixed fraction of observed final area, in log space."""
    a = np.asarray(areas)
    x = np.log(a/a[-1])
    y = np.log(outlines) + .5*x  # Constant factors of the Crofton perimeter cancel.
    pivot = np.log(transition)
    if np.any(np.diff(x) < 0) or not x[0] < pivot < 0:
        raise ValueError('Insufficient area range for both phases')
    between = np.interp(pivot, x, y)
    return (between-y[0])/(pivot-x[0]), (y[-1]-between)/-pivot


def error(value, low, high):
    target = min(high, max(low, value))
    return abs(value-target)/max(value, target)


def measure(row):
    early, late = slopes(*[[float(row[f'{key}_{t}']) for t in (0, 7500, 15000, 30000)]
                           for key in ('area', 'outline')])
    chamber, tunnel = float(row['chamber_mm']), float(row['tunnel_mm'])
    widths = .5*(error(chamber, 4.41, 7.61)+error(tunnel, 1.68, 3.67))
    transition = .5*(error(early, .56, .56)+error(late, 1.55, 1.55))
    return dict(row, early=early, late=late, outline_error=transition, width_error=widths,
                distance=.5*(transition+widths))


def rank(rows, seeds):
    groups = {}
    for r in rows:
        if int(r['seed']) in seeds:
            groups.setdefault(int(r['id']), []).append(r)
    results = []
    for trial, group in groups.items():
        if len(group) != len(seeds) or {int(r['seed']) for r in group} != set(seeds):
            continue
        group.sort(key=lambda r: int(r['seed']))
        chambers = [float(r['chamber_mm']) for r in group if float(r['chamber_mm'])]
        results.append(dict(id=trial, seeds=len(group), chambers=len(chambers),
                            chamber_mm=np.mean(chambers) if chambers else 0.,
                            **{k: np.mean([float(r[k]) for r in group]) for k in
                               ('tunnel_mm', 'early', 'late', 'outline_error', 'width_error', 'distance')}))
    return sorted(results, key=lambda r: (r['distance'], r['id']))


def report(rows, out):
    out.mkdir(exist_ok=True, parents=True)
    data = [measure(r) for r in rows]
    write_csv(out/'profiles.csv', sorted(data, key=lambda r: (r['distance'], int(r['id']), int(r['seed']))))
    for label, seeds in [('all', sorted({int(r['seed']) for r in data})),
                         ('three', [17, 42, 73]), ('five', [17, 40, 41, 42, 73]),
                         ('ten', [101, 211, 307, 419, 523, 631, 743, 857, 967, 1061]),
                         ('holdout', [1201, 1301, 1409, 1511, 1601, 1709, 1801, 1901, 2003, 2111])]:
        ranking = rank(data, seeds)
        if ranking:
            write_csv(out/(label+'.csv'), ranking)


def examples(out, paths):
    """Show the top three individual runs and the validation winner at the default seed."""
    import matplotlib.pyplot as plt
    from matplotlib.colors import LinearSegmentedColormap
    from nest_study import draw_depth

    rows = records(out/'profiles.csv')
    winner = records(out/'ten.csv')[0]['id']
    chosen = rows[:3] + [next(r for r in rows if r['id'] == winner and r['seed'] == '42')]
    ink = '#163f50'
    palette = LinearSegmentedColormap.from_list('depth', ['#94cfc0', '#258592', '#103954'])
    fig, axes = plt.subplots(4, 4, figsize=(12, 12.6), facecolor='#faf9f2')
    fig.subplots_adjust(left=.15, right=.985, bottom=.08, top=.88, wspace=.025, hspace=.03)
    fig.text(.028, .954, 'Wie sich der Nestumriss verändert', color=ink, size=23, weight='bold')
    fig.text(.028, .925, 'Die drei ähnlichsten Einzelnester und die beste Regel der Gegenprobe bei Saatwert 42',
             color=ink, size=13)
    extent = 0
    for j, r in enumerate(chosen):
        seed, i = int(r['seed']), int(r['id'])
        path = next(p for p in paths if (p / f'{seed}_{i}_30000.gz').is_file())
        for col, t in enumerate((0, 7500, 15000, 30000)):
            ax = axes[j, col]
            _, _, _, mm, air = read(path, seed, i if t else -1, t)
            extent = max(extent, draw_depth(ax, air, mm, palette))
            ax.set(xticks=[], yticks=[], facecolor='#efeee6')
            for spine in ax.spines.values():
                spine.set_visible(False)
            if j == 0:
                ax.set_title('Beginn' if not t else f'+{t:,} Ticks'.replace(',', '.'), color=ink, pad=9)
            if col == 0:
                for y, text, size in [(.62, f'Regel {i}', 13), (.51, f'Saatwert {seed}', 11),
                                      (.38, 'Gegenprobe' if j == 3 else f'Platz {j+1}', 10)]:
                    ax.text(-.09, y, text, transform=ax.transAxes, ha='right', color=ink, size=size)
    radius = np.ceil(extent) + 1
    for ax in axes.flat:
        ax.set(xlim=(-radius, radius), ylim=(-radius, radius))
    axes[0, 0].plot([2-radius, 12-radius], [3-radius]*2, color=ink, lw=2)
    axes[0, 0].text(2-radius, 4-radius, '10 mm', size=9, color=ink)
    fig.text(.028, .037, 'Draufsicht der Hohlräume im gleichen Maßstab. Dunklere Bereiche reichen tiefer in den Boden.',
             color=ink, size=12)
    fig.savefig(out/'examples.png', dpi=140)
    plt.close(fig)


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('out', type=Path)
    parser.add_argument('paths', nargs='*', type=Path)
    parser.add_argument('--tables', nargs='+', type=Path)
    parser.add_argument('--examples', action='store_true')
    parser.add_argument('--profiles', type=Path)
    args = parser.parse_args()
    if args.examples and args.paths and not (args.tables or args.profiles):
        examples(args.out, args.paths)
    elif args.profiles and not (args.paths or args.tables):
        report(records(args.profiles), args.out)
    elif args.paths and args.tables and not args.profiles:
        report([profile(p, r) for p, r in samples(args.paths, args.tables)], args.out)
    else:
        parser.error('Supply --profiles or volume folders and --tables')
