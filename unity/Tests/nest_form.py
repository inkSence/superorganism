"""Measure excavated space offline. No metric is visible to an ant."""
from pathlib import Path
from concurrent.futures import ThreadPoolExecutor
import argparse

import numpy as np
from scipy import ndimage as ndi

from nest_morphology import error, records, slopes
from nest_study import footprint, outline, read, survey, write_csv
from passage_study import details, material_map, front_history

WEIGHTS = dict(global_shape=15, chambers=25, galleries=20, topology=15, change=15, access=10)


def spatial(diameter, origin, unit, cores, main, widths):
    """Estimate isotropic area from face transitions, including the cut across the entrance."""
    air = diameter > 0
    volume = air.sum() * unit**3
    area = sum(np.count_nonzero(np.diff(air, axis=i)) for i in range(3)) * unit**2 * 2/3
    loc = np.nonzero(air)
    span = [(np.ptp(axis)+1)*unit for axis in loc]
    connected, _ = ndi.label(diameter >= 1)
    centre = connected[tuple(np.array([0, round(220/6/unit), 0]) - origin)]
    accessible = np.count_nonzero(connected == centre)/np.count_nonzero(connected) if centre else 0
    return dict(**details(diameter, origin, unit, cores, main, widths),
                accessible=accessible, surface_mm2=area, body_mm3=volume,
                area_per_mm3=area/volume, compactness=(36*np.pi*volume**2)**(1/3)/area,
                vertical_mm=span[1], horizontal_mm=max(span[0], span[2]),
                depth_mm=(origin[1]+loc[1].max()+1)*unit)


def transition(areas, outlines):
    """Find an interior change in log perimeter, with a continuous broken line."""
    x = np.log(areas)
    y = np.log(outlines) + .5*x
    if len(np.unique(x)) < 5:
        return dict(pivot=0., before=0., after=0., gain=0.)
    design = np.column_stack((np.ones(len(x)), x))
    def fit(matrix):
        coef = np.linalg.lstsq(matrix, y, rcond=None)[0]
        return np.sum((y - matrix @ coef)**2), coef
    base, _ = fit(design)
    candidates = []
    for i, v in enumerate(x):
        if x[1] < v < x[-2]:
            residual, coef = fit(np.column_stack((design, np.maximum(0, x-v))))
            candidates.append((residual, i, coef))
    residual, i, coef = min(candidates, key=lambda result: result[0])
    return dict(pivot=areas[i]/areas[-1], before=coef[1], after=coef[1]+coef[2],
                gain=1-residual/base if base > 1e-10 else 0.)


def score(row):
    """Keep the original distance distinct from an exploratory design preference."""
    c, t = row['chamber_mm'], row['tunnel_mm']
    cw, tw = error(c, 4.41, 7.61), error(t, 1.68, 3.67)
    trajectory = (error(row['early'], .56, .56) + error(row['late'], 1.55, 1.55))/2
    # Soft preferences for distinct pockets and branches saturate. Neither a
    # perfectly round cavity nor maximum ramification is an optimization goal.
    penalties = dict(
        global_shape=error(row['compactness'], .25, .65),
        chambers=.5*cw + .25*(1-min(1, row['sides']/2)) +
                 .25*error(c/max(.01, t), 1.6, 4),
        galleries=.65*tw + .35*abs(row['axis_bias']),
        topology=.5*(1-min(1, row['arms']/3)) + .5*(row['splits'] == 0),
        change=trajectory,
        access=1-row['accessible'])
    return dict(distance=(2*trajectory+cw+tw)/4, **penalties,
                loss=sum(WEIGHTS[k]*v for k, v in penalties.items())/100)


def measure(path, seed, variant, times, density=3):
    areas, outlines, maps = [], [], []
    first_side = first_fork = 0
    for t in times:
        tick, workers, samples, mm, air = read(path, seed, variant if t else -1, t)
        if not t:
            start, initial = tick, samples
        if tick != start+t or samples < initial:
            raise ValueError('Inconsistent time or volume')
        areas.append(footprint(air).sum()*mm**2)
        outlines.append(outline(air))
        maps.append(material_map(air, mm))
        if t and t < times[-1] and t >= 7500 and not (first_side and first_fork):
            shape = survey(air, mm, density=density)
            if shape['sides'] and not first_side:
                first_side = t
            if shape['splits'] and not first_fork:
                first_fork = t
    row = survey(air, mm, spatial, density=density)
    if row['sides'] and not first_side:
        first_side = times[-1]
    if row['splits'] and not first_fork:
        first_fork = times[-1]
    # Preserve the old four checkpoints for direct comparison at 30k.
    indices = [i for i,t in enumerate(times) if t == 0 or t >= 7500]
    valid = areas[0] < .6*areas[-1]
    early, late = slopes([areas[i] for i in indices], [outlines[i] for i in indices]) if valid else (0.,0.)
    row.update(id=variant, seed=seed, ticks=times[-1], workers=workers, mm3=(samples-initial)*mm**3,
               first_side=first_side, first_fork=first_fork, early=early, late=late,
               valid=int(valid), **transition(areas, outlines), **front_history(maps, mm))
    row.update(score(row))
    return row


def archive(job):
    path, seed, variant = job
    return measure(path, seed, variant, (0,1500,3000,4500,6000,7500,15000,30000))


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('out', type=Path)
    parser.add_argument('paths', type=Path, nargs='+')
    parser.add_argument('--jobs', type=int, default=2)
    args = parser.parse_args()
    jobs = [(p, int(r['seed']), int(r['id'])) for p in args.paths for r in records(p/'runs.csv')]
    with ThreadPoolExecutor(args.jobs) as pool:
        write_csv(args.out, list(pool.map(archive, jobs)))
