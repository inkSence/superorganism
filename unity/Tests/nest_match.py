"""Compare simulated nests with published CT elevations of Lasius niger.

One operator measures both sides: a vertical silhouette on a 2 mm grid. The
score is a distance in units of the natural spread between real nests.
See docs/NEST_MATCH.md for definitions, sources and limits.
"""
import argparse
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path

import numpy as np
from scipy import ndimage as ndi
from scipy.stats import wasserstein_distance

from ibarra_study import PANELS, projections
from nest_morphology import records
from nest_study import read, write_csv

PIXEL = 2.0  # mm. Native pitch of the bitmaps embedded in the thesis.
COVERAGE = .42  # Grey 215 between white paper (255) and a nest (about 160).
# Garcia Ibarra et al. (2024), Results. Mean maximum depth in mm at day 88.
DEPTHS = {'A': 193, 'B': 172, 'C': 137}
FEATURES = ('depth', 'aspect', 'centroid', 'breadth', 'unevenness', 'levels', 'bulk', 'tips')


def trim(mask):
    y, x = np.nonzero(mask)
    if not len(y):
        raise ValueError('Empty silhouette')
    return mask[y.min():y.max()+1, x.min():x.max()+1]


def resample(mask, unit, coverage=COVERAGE):
    """Area-average onto the common grid, then apply the same threshold as the figure."""
    mask = mask.astype(float)
    def weights(n):
        m = int(np.ceil(n*unit/PIXEL - 1e-9))
        edges = np.minimum(np.arange(m+1)*PIXEL/unit, n)
        cells = np.arange(n)
        overlap = np.minimum(edges[1:, None], cells+1) - np.maximum(edges[:-1, None], cells)
        return np.clip(overlap, 0, None)*unit/PIXEL
    return weights(mask.shape[0]) @ mask @ weights(mask.shape[1]).T >= coverage


def skeleton_tips(mask):
    from skimage.morphology import skeletonize
    line = np.pad(skeletonize(mask), 1)
    neighbours = ndi.convolve(line.astype(int), np.ones((3, 3), int)) - 1
    return int((line & (neighbours == 1)).sum())


def features(mask, unit, coverage=COVERAGE):
    """Eight scalars per elevation. `mask` may hold fractional coverage, `unit` is its pixel size in mm."""
    image = trim(resample(mask, unit, coverage))
    height, width = image.shape
    rows = image.sum(1).astype(float)
    smooth = ndi.uniform_filter1d(rows, 3, mode='nearest')
    # A level is a run of rows at least twice as wide as the typical passage.
    wide = np.r_[False, smooth >= 2*max(1, np.median(rows)), False]
    starts, ends = np.flatnonzero(np.diff(wide.astype(int)) == 1), np.flatnonzero(np.diff(wide.astype(int)) == -1)
    # Share of the silhouette that holds a 6 mm square. Published tunnels average below 3.7 mm.
    bulk = ndi.binary_opening(np.pad(image, 2), np.ones((3, 3))).sum()/image.sum()
    return dict(depth=height*PIXEL, aspect=width/height,
                centroid=float((rows*(np.arange(height)+.5)).sum()/rows.sum()/height),
                breadth=rows.mean()*PIXEL, unevenness=rows.std()/rows.mean(),
                levels=int(((ends-starts) >= 2).sum()), bulk=float(bulk), tips=skeleton_tips(image))


def reference(pdf, cutoff=215):
    """Measure the 34 published elevations. Scale each plate by its reported depth."""
    import pypdfium2
    document = pypdfium2.PdfDocument(str(pdf))
    for group, page, first, edges, columns in PANELS:
        sheet = document[page-1]
        height = sheet.get_height()
        plate = max((o for o in sheet.get_objects() if o.type == 3), key=lambda o: o.get_bounds()[2]-o.get_bounds()[0])
        grey = np.asarray(plate.get_bitmap().to_pil().convert('L')).astype(float)
        x0, y0, x1, y1 = plate.get_bounds()
        column = lambda px: int(round((px*height/1024-x0)*grey.shape[1]/(x1-x0)))
        row = lambda px: int(round((px*height/1024-(height-y1))*grey.shape[0]/(y1-y0)))
        crops = {(j, day): grey[max(0, row(top)):row(bottom), column(left):column(right)]
                 for j, (top, bottom) in enumerate(zip(edges, edges[1:]), first)
                 for day, (left, right) in zip((7, 88), columns)}
        # Published scale bars and depths disagree by up to 30 %. Text values win.
        unit = DEPTHS[group]/np.mean([trim(g < cutoff).shape[0] for (_, day), g in crops.items() if day == 88])
        for (j, day), g in crops.items():
            image = g < cutoff
            # The plate already is a coverage image at its own pitch. Only equalise that pitch.
            yield dict(colony=f'{group}{j}', day=day, cutoff=cutoff, mm_per_px=unit, **features(image, unit, .5))


def observe(job):
    path, seed, variant, checkpoint, coverage = job
    start, _, initial, _, _ = read(path, seed, -1, 0)
    tick, workers, samples, mm, runs = read(path, seed, variant, checkpoint)
    rows = []
    for axis, mask in zip('xz', projections(runs)):
        rows.append(dict(id=variant, seed=seed, checkpoint=checkpoint, ticks=tick-start, axis=axis, workers=workers,
                         nest=samples*mm**3, removed=(samples-initial)*mm**3, **features(mask, mm, coverage)))
    return rows


def distances(sample, target):
    """Wasserstein distance per feature, relative to the spread between real nests."""
    out = {}
    for key in FEATURES:
        real = np.array([float(r[key]) for r in target])
        ours = np.array([float(r[key]) for r in sample])
        out[key] = wasserstein_distance(ours, real)/real.std(ddof=1)
    out['score'] = float(np.mean([out[k] for k in FEATURES]))
    return out


def noise(target, size, draws=400):
    """Score of `size` real nests drawn from the same published group: the attainable floor."""
    random = np.random.default_rng(1)
    scores = [distances([target[i] for i in random.integers(len(target), size=size)], target)['score']
              for _ in range(draws)]
    return float(np.mean(scores)), float(np.quantile(scores, .95))


def compare(rows, target):
    ids = sorted({int(r['id']) for r in rows})
    seeds = [{int(r['seed']) for r in rows if int(r['id']) == i} for i in ids]
    if any(s != seeds[0] for s in seeds):
        raise ValueError('Unpaired starts')
    result = []
    for i in ids:
        group = [r for r in rows if int(r['id']) == i]
        nests = [r for r in group if r['axis'] == 'x']
        mean = lambda key, data=group: float(np.mean([float(r[key]) for r in data]))
        result.append(dict(id=i, n=len(nests), **distances(group, target),
                           **{f'mean_{k}': mean(k) for k in FEATURES},
                           workers=mean('workers', nests), nest=mean('nest', nests),
                           per_worker=float(np.mean([float(r['nest'])/max(1, float(r['workers'])) for r in nests]))))
    return sorted(result, key=lambda r: r['score'])


def collect(paths, checkpoint, jobs, coverage=COVERAGE, screen=False):
    """Pair starts across variants. A lost colony removes its start, or its variant when screening."""
    work, lost = [], []
    for path in paths:
        seeds, ids, end = (path/'plan.txt').read_text().splitlines()
        for i in map(int, ids.split(',')):
            for s in map(int, seeds.split(',')):
                job = (path, s, i, checkpoint or int(end), coverage)
                (work if (path/f'{s}_{i}_{job[3]}.gz').exists() else lost).append(job)
    if lost:
        print('No nest at this checkpoint (variant/start):', *(f'{i}/{s}' for _, s, i, *_ in lost))
    column = 2 if screen else 1
    dropped = {job[column] for job in lost}
    with ProcessPoolExecutor(jobs) as pool:
        return [r for rows in pool.map(observe, (w for w in work if w[column] not in dropped)) for r in rows]


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('paths', nargs='*', type=Path, help='return-study directories')
    parser.add_argument('--pdf', type=Path, help='Measure the thesis again and rewrite the reference')
    parser.add_argument('--reference', type=Path, default=Path('docs/nest-match/reference.csv'))
    parser.add_argument('--day', type=int, choices=(7, 88), default=7)
    parser.add_argument('--cutoff', type=int, choices=(195, 215, 230), default=215)
    parser.add_argument('--checkpoint', type=int, default=0)
    parser.add_argument('--screen', action='store_true', help='Discard variants that lost a colony')
    parser.add_argument('--out', type=Path)
    parser.add_argument('--jobs', type=int, default=6)
    args = parser.parse_args()
    if args.pdf:
        args.reference.parent.mkdir(parents=True, exist_ok=True)
        write_csv(args.reference, [r for c in (195, 215, 230) for r in reference(args.pdf, c)])
    target = [r for r in records(args.reference) if int(r['day']) == args.day and int(r['cutoff']) == args.cutoff]
    if args.paths:
        rows = collect(args.paths, args.checkpoint, args.jobs, (255-args.cutoff)/95, args.screen)
        table = compare(rows, target)
        floor = noise(target, len({r['seed'] for r in rows}))
        print(f'real nests, same sample size: {floor[0]:.3f} mean, {floor[1]:.3f} 95 %')
        print('id score |', *FEATURES, '| depth levels workers mm3/worker')
        for r in table:
            print(f"{r['id']:>3} {r['score']:.3f} |", *(f'{r[k]:.2f}' for k in FEATURES),
                  f"| {r['mean_depth']:.0f} {r['mean_levels']:.1f} {r['workers']:.0f} {r['per_worker']:.0f}")
        if args.out:
            args.out.mkdir(parents=True, exist_ok=True)
            write_csv(args.out/'runs.csv', rows)
            write_csv(args.out/'summary.csv', table)
