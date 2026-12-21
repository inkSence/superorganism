"""Re-measure Nestbau trials against published L. niger observations, outside the game."""
import argparse
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

import numpy as np
from scipy import ndimage as ndi

from nest_morphology import records
from nest_study import footprint, geometry, outline, read, write_csv

# Garcia Ibarra et al. (2024), section 2.4. Ranges of means, not individual bounds.
BANDS = {'tunnel': (1.68, 3.67), 'chamber': (4.41, 7.61)}


def covering_spheres(radii):
    """Largest digital ball covering each voxel. Exclude the nearest background centre."""
    radii = np.ascontiguousarray(radii)
    out = np.zeros_like(radii)
    steps = np.array(radii.strides) // radii.itemsize
    centres = np.flatnonzero(radii)
    squares = np.rint(radii.flat[centres]**2).astype(int)
    order = np.argsort(squares)
    sizes, starts = np.unique(squares[order], return_index=True)
    for d, group in zip(sizes, np.split(centres[order], starts[1:])):
        n = int(np.ceil(np.sqrt(d)))
        x, y, z = np.ogrid[1-n:n, 1-n:n, 1-n:n]
        offsets = (x*steps[0]+y*steps[1]+z)[x*x+y*y+z*z < d]
        batch = max(1, 200000 // len(offsets))
        for i in range(0, len(group), batch):
            out.ravel()[group[i:i+batch, None]+offsets] = np.sqrt(d)
    return out


def mean_thickness(mask, unit):
    """Measure each segmented volume independently, averaging over foreground voxels."""
    if not mask.any():
        return None
    balls = covering_spheres(ndi.distance_transform_edt(mask))
    return float((2*balls[mask].mean()-1)*unit)


def chamber_mask(air, unit, threshold=3.8):
    # Reuse the neck criterion in nest_study. Include the founding chamber.
    # Grow the cores back to the wall before separating the remaining tunnels.
    edt = ndi.distance_transform_edt(air)
    diameter = (2*edt-1)*unit
    labels, count = ndi.label(diameter >= 3, np.ones((3,3,3)))
    peaks = ndi.maximum(diameter, labels, np.arange(1,count+1))
    centres = np.r_[False, peaks >= threshold][labels]
    return covering_spheres(np.where(centres, edt, 0)) > 0


def thickness(air, unit, threshold=3.8):
    chamber = chamber_mask(air, unit, threshold)
    return dict(chamber=mean_thickness(chamber, unit), tunnel=mean_thickness(air & ~chamber, unit))


def measure(job):
    path, seed, variant, horizon, density, threshold = job
    log = records(path/f'{seed}_{variant}.csv')
    last = log[-1]
    if (int(last['seed']) != seed or int(last['id']) != variant
            or int(last['ticks']) > horizon or (int(last['alive']) and int(last['ticks']) != horizon)):
        raise ValueError('Mismatched or unfinished trial')
    start, _, initial, step, air = read(path, seed, -1, 0)
    checkpoints = {int(r['checkpoint']):r for r in log if int(r['checkpoint']) > 0}
    samples = []
    for t in (0,1500,3000,4500,6000,7500,*range(15000,horizon+1,15000)):
        if t:
            if t not in checkpoints:
                if int(last['ticks']) > t or int(last['alive']):
                    raise ValueError('Missing checkpoint')
                break
            tick, workers, total, mm, air = read(path, seed, variant, t)
            if (tick != start+t or step != mm or workers != int(checkpoints[t]['workers'])
                    or abs((total-initial)*mm**3 - float(checkpoints[t]['mm3'])) > .001):
                raise ValueError('Inconsistent saved nest')
        area = footprint(air).sum()*step**2
        perimeter = outline(air)*np.sqrt(4*np.pi*area)
        samples.append(dict(id=variant, seed=seed, ticks=t, area=area, perimeter=perimeter))
    rows = []
    for t in ([60000,horizon] if horizon == 150000 else [horizon]):
        widths = dict(chamber='',tunnel='')
        if t in checkpoints and int(checkpoints[t]['alive']):
            _,_,_,mm,runs = read(path,seed,variant,t)
            mask, _, unit = geometry(runs, mm, density)
            widths = {k:v if v is not None else '' for k,v in thickness(mask,unit,threshold).items()}
        rows.append(dict(id=variant, seed=seed, ticks=t, alive=int(t in checkpoints and
                         int(checkpoints[t]['alive'])), **widths))
    return samples, rows


def extract(root, out, stages, jobs, density, threshold):
    out.mkdir(exist_ok=True, parents=True)
    with ThreadPoolExecutor(jobs) as pool:
        for stage in stages:
            path = root/f's{stage}'
            seeds, ids, horizon = (path/'plan.txt').read_text().splitlines()
            work = [(path,int(s),int(i),int(horizon),density,threshold)
                    for i in ids.split(',') for s in seeds.split(',')]
            samples, rows = [], []
            for series, final in pool.map(measure, work):
                samples.extend(series)
                rows.extend(final)
            write_csv(out/f's{stage}-profiles.csv',samples)
            write_csv(out/f's{stage}-widths.csv',rows)
            print(f'Stage {stage}: {len(work)} runs', flush=True)


def sensitivity(path, out, jobs=2):
    """Repeat the last 3D measurements without reprojecting the growth histories."""
    widths = [r for r in records(out/'s4-widths.csv') if r['ticks']=='150000']
    lost = {r['seed'] for r in widths if r['alive']!='1'}
    def repeat(r):
        rows = []
        _,_,_,mm,runs = read(path,int(r['seed']),int(r['id']),150000)
        for density, threshold in ((3,4.2), (4,3.8)):
            air, _, unit = geometry(runs, mm, density)
            rows.append(dict(id=r['id'], seed=r['seed'], density=density, threshold=threshold,
                             **thickness(air, unit, threshold)))
        return rows
    with ThreadPoolExecutor(jobs) as pool:
        groups = pool.map(repeat, [r for r in widths if r['seed'] not in lost])
        write_csv(out/'sensitivity.csv',[row for group in groups for row in group])


# Toffin et al. (2009), 50 workers, Table 1 and text. Areas in square mm.
PIVOT = 1260.
SHARE = 12/20


def growth(profile, limit, pivot=PIVOT):
    """Mean absolute log growth residual over log area, without extrapolating data."""
    area, perimeter = np.asarray(profile, dtype=float).T
    if (np.any(np.diff(area) < 0) or not 0 < area[0] < limit <= area[-1]
            or np.any(perimeter <= 0) or pivot <= area[0]):
        raise ValueError('Invalid projection or unmatched area')
    # Identical footprints between observations carry no weight.
    x, y = np.log(area), np.log(perimeter/perimeter[0])
    points = np.unique(np.r_[area[area < limit], limit, pivot if pivot < limit else limit])
    grid = np.log(points)
    observed = np.interp(grid, x, y)
    delta = grid - grid[0]

    def distance(expected):
        # Integrate the absolute value of each linear segment, splitting at zero.
        residual = observed - expected
        left, right = residual[:-1], residual[1:]
        height = (abs(left)+abs(right))/2
        cross = left*right < 0
        height[cross] += (left*right)[cross]/(2*height[cross])
        return np.dot(height, np.diff(grid))/delta[-1]

    kink = np.maximum(0,grid - np.log(pivot))
    return dict(smooth=distance(.61*delta), change=distance(.56*delta+(1.55-.56)*kink),
                exponent=observed[-1]/delta[-1])


def mixture(pairs, share=SHARE):
    """Minimum mean cost to the two published profiles at fixed reference proportions."""
    if not pairs or not 0 <= share <= 1:
        raise ValueError('No valid reference distribution')
    smooth, change = np.array(pairs).T
    # Allocate the fixed transition mass to runs with the smallest extra cost.
    increments = np.sort(change-smooth)
    weights = np.clip(share*len(pairs)-np.arange(len(pairs)),0,1)
    return smooth.mean() + weights @ increments/len(pairs)


def deviation(value, band):
    lo, hi = band
    return max(0., lo-value, value-hi)


def compare(profiles, widths, ticks):
    """Compare only shared starts. Keep both reference studies in their own units."""
    data = {}
    last = {}
    for r in profiles:
        if int(r['ticks']) <= ticks:
            key = int(r['id']), int(r['seed'])
            if int(r['ticks']) <= last.get(key, -1):
                raise ValueError('Unordered checkpoint')
            last[key] = int(r['ticks'])
            data.setdefault(key, []).append((float(r['area']),float(r['perimeter'])))
    groups = {}
    for r in widths:
        if int(r['ticks']) != ticks:
            continue
        i, s = int(r['id']), int(r['seed'])
        if s in groups.setdefault(i, {}):
            raise ValueError('Duplicate start')
        if int(r['alive']) and last.get((i,s)) != ticks:
            raise ValueError('Missing endpoint')
        groups[i][s] = r
    if not groups or set(data) != {(i,s) for i in groups for s in groups[i]}:
        raise ValueError('Unmatched profiles and endpoints')
    seeds = set(next(iter(groups.values())))
    if any(set(g) != seeds for g in groups.values()):
        raise ValueError('Missing start')
    shared = sorted(s for s in seeds if all(int(g[s]['alive']) and g[s]['chamber']
                    and g[s]['tunnel'] for g in groups.values()))
    limits = {s:min(data[i,s][-1][0] for i in groups) for s in shared}
    shared = [s for s in shared if all(data[i,s][0][0] < limits[s] for i in groups)]
    results = []
    for i, group in groups.items():
        row = dict(id=i, ticks=ticks, planned=len(group), survived=sum(int(r['alive']) for r in group.values()),
                   paired=len(shared))
        if not shared:
            results.append(row)
            continue
        profiles_i = [data[i,s] for s in shared]
        def costs(pivot):
            fitted = [growth(data[i,s],limits[s],pivot) for s in shared]
            return [(v['smooth'], v['change']) for v in fitted]
        pairs = costs(PIVOT)
        row.update(toffin=mixture(pairs), pivot_low=mixture(costs(625)), pivot_high=mixture(costs(1895)),
                   smooth=np.mean(pairs,axis=0)[0], change=np.mean(pairs,axis=0)[1],
                   common_area=np.mean([limits[s] for s in shared]),
                   exponent=np.mean([growth(data[i,s], limits[s])['exponent'] for s in shared]),
                   reached=sum(p[-1][0] >= PIVOT for p in profiles_i),
                   paired_reached=sum(limits[s] >= PIVOT for s in shared))
        both = np.ones(len(shared),bool)
        for k, band in BANDS.items():
            values = [float(group[s][k]) for s in shared]
            errors = np.array([deviation(v,band) for v in values])
            row[k+'_mm'] = np.mean(values)
            row[k+'_outside_mm'] = errors.mean()
            both &= errors == 0
        row.update(both_inside=int(both.sum()),
                   ibarra_mm=(row['chamber_outside_mm']+row['tunnel_outside_mm'])/2)
        results.append(row)
    if shared:
        # Pareto layers preserve ties. No conversion between log growth and millimetres.
        remaining = list(results)
        level = 1
        while remaining:
            def dominates(a,b):
                return (a['toffin'] <= b['toffin'] and a['ibarra_mm'] <= b['ibarra_mm']
                        and (a['toffin'] < b['toffin'] or a['ibarra_mm'] < b['ibarra_mm']))
            front = [r for r in remaining if not any(dominates(q,r) for q in remaining)]
            for r in front:
                r['front'] = level
                remaining.remove(r)
            level += 1
    return sorted(results, key=lambda r:(r.get('front',0), r['id']))


def shortlist(rows, size):
    """Keep 415 as control. Sample both extremes if a Pareto layer is cut."""
    if not rows or 'front' not in rows[0]:
        raise ValueError('No common starts for selecting further rules')
    result = [415]
    for level in sorted({r['front'] for r in rows}):
        layer = sorted((r for r in rows if r['front']==level and r['id']!=415),
                       key=lambda r:(r['toffin'], r['id']))
        # Alternate profiles and thicknesses, without a scalar exchange rate.
        while layer and len(result) < size:
            result.append(layer.pop(0)['id'])
            if layer and len(result) < size:
                result.append(layer.pop()['id'])
    return result


def report(out, stage, horizon):
    profiles, widths = [records(out/f's{stage}-{name}.csv') for name in ('profiles','widths')]
    times = sorted({int(r['ticks']) for r in widths})
    if times[-1] != horizon:
        raise ValueError('Incorrect endpoint')
    for t in times:
        rows = compare(profiles,widths,t)
        write_csv(out/f's{stage}-{t}.csv',rows)
    return rows


def robustness(out):
    """Keep the original paired cohorts when checking exclusion and segmentation effects."""
    profiles = records(out/'s4-profiles.csv')
    widths = records(out/'s4-widths.csv')
    checks = []
    for t in (60000,150000):
        group = [r for r in widths if int(r['ticks']) == t]
        lost = {r['seed'] for r in group if not int(r['alive'])}
        for seed in sorted({r['seed'] for r in group} - lost):
            ranking = compare([r for r in profiles if r['seed'] != seed],
                              [r for r in group if r['seed'] != seed], t)
            checks.extend(dict(excluded=seed, **r) for r in ranking)
    write_csv(out/'leave-one-out.csv', checks)
    if (out/'sensitivity.csv').exists():
        extra = records(out/'sensitivity.csv')
        checks = []
        for density, threshold in ((3,4.2), (4,3.8)):
            updated = [dict(ticks=150000,alive=1,**r) for r in extra
                       if int(r['density']) == density and float(r['threshold']) == threshold]
            ranking = compare([r for r in profiles if r['seed'] not in lost],updated,150000)
            checks.extend(dict(density=density, threshold=threshold, **r) for r in ranking)
        write_csv(out/'resolution.csv',checks)


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('out',type=Path)
    parser.add_argument('--raw',type=Path,help='Reconstruct profiles from the four return-study stages')
    parser.add_argument('--jobs',type=int,default=2)
    parser.add_argument('--sensitivity',action='store_true')
    args = parser.parse_args()
    if args.raw:
        extract(args.raw,args.out,range(1,5),args.jobs,3,3.8)
        if args.sensitivity:
            sensitivity(args.raw/'s4',args.out,args.jobs)
    elif args.sensitivity:
        parser.error('--sensitivity requires --raw')
    for stage,horizon in enumerate((30000,60000,90000,150000),1):
        report(args.out,stage,horizon)
    robustness(args.out)
