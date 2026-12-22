"""Paired Nestbau cohorts. Use the same frozen study runner for all treatments."""
import argparse
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path
import numpy as np
from scipy.stats import rankdata
from nest_study import read, survey, outline, write_csv
from ibarra_study import measure, records, score, segment

ARCHIVE = (79, 387, 415, 464, 675, 698, 699, 700)
CHECKPOINTS = (15000, -500, -10, 60000)


def observe(job):
    path, seed, variant, archive = job
    log = records(path / f"{seed}_{variant}.csv")
    if not log or any(int(r['id']) != variant or int(r['seed']) != seed for r in log):
        raise ValueError('Wrong run')
    last = log[-1]
    if int(last['alive']) and int(last['ticks']) != 60000:
        raise ValueError('Incomplete run')
    rows = []
    for cp in CHECKPOINTS:
        line = next((r for r in log if int(r['checkpoint']) == cp), None)
        row = dict(id=ARCHIVE.index(variant)+1 if archive else variant, seed=seed, checkpoint=cp,
                   reached=int(line is not None), alive=int(last['alive']), end=int(last['ticks']))
        if line:
            elapsed = int(line['ticks'])
            metrics = measure(path, seed, variant, elapsed, cp)
            metrics.pop('id')
            if cp < 0 and float(line['mm3'] if cp == -500 else line['workers']) < -cp:
                raise ValueError('Premature checkpoint')
            row.update(metrics)
            for key in ('loads', 'trips', 'empty', 'arrivals', 'energy', 'feeds', 'sugar', 'brood', 'haul_mm'):
                row[key] = float(line[key])
            _, _, _, mm, runs = read(path, seed, variant, cp)
            row['outline'] = outline(runs)
            if cp == 60000:
                row.update(survey(runs, mm))
                _, widths = segment(path, seed, variant, cp)
                for key in ('chamber', 'tunnel', 'below45'):
                    row[key] = widths[key]
        rows.append(row)
    return rows


def compare(rows, panels):
    groups = sorted({r['id'] for r in rows})
    seeds = {r['seed'] for r in rows}
    for cp in CHECKPOINTS:
        paired = seeds.copy()
        for i in groups:
            group = [r for r in rows if r['id'] == i and r['checkpoint'] == cp]
            if len(group) != len(seeds) or {r['seed'] for r in group} != seeds:
                raise ValueError('Unpaired or duplicate starts')
            paired &= {r['seed'] for r in group if r['reached']}
        for i in groups:
            group = [r for r in rows if r['id'] == i and r['checkpoint'] == cp]
            sample = [r for r in group if r['seed'] in paired]
            result = dict(id=i, checkpoint=cp, n=len(seeds), survived=sum(r['alive'] for r in group),
                          reached=sum(r['reached'] for r in group), paired=len(sample))
            if sample:
                result.update(score(panels, sample, 7 if cp == 15000 else 88))
                for key in ('depth', 'volume', 'ticks', 'workers', 'outline', 'loads', 'trips', 'empty',
                            'arrivals', 'energy', 'feeds', 'sugar', 'brood', 'haul_mm',
                            'arms', 'splits', 'sides', 'chamber', 'tunnel', 'below45'):
                    if key in sample[0]:
                        result[key] = np.mean([r[key] for r in sample])
                if cp == 60000:
                    result['deep_nests'] = sum(r['below45'] > 0 for r in sample)
                    result['shortfall'] = max(0, 137 - result['depth'])
            yield result


def ranking(summary):
    complete = [r for r in summary if r['checkpoint'] == 60000 and r['survived'] == r['n'] and r['paired']]
    if not complete:
        return []
    ranks = np.mean([rankdata([r[k] for r in complete])
                     for k in ('span_error', 'depth_error', 'shortfall')], axis=0)
    for r, rank in zip(complete, ranks):
        r['mean_rank'] = rank
    return sorted(complete, key=lambda r: (r['mean_rank'], -r['deep_nests'], -r['workers'], r['id']))


def table(path, rows):
    keys = dict.fromkeys(k for r in rows for k in r)
    write_csv(path, [{**keys, **r} for r in rows])


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('path', type=Path)
    parser.add_argument('output', type=Path)
    parser.add_argument('--archive', action='store_true')
    parser.add_argument('--jobs', type=int, default=2)
    args = parser.parse_args()
    seeds, ids, end = (args.path/'plan.txt').read_text().splitlines()
    if end != '60000':
        raise ValueError('Expected 60000 ticks')
    jobs = [(args.path, seed, variant, args.archive)
            for variant in map(int, ids.split(',')) for seed in map(int, seeds.split(','))]
    with ThreadPoolExecutor(args.jobs) as pool:
        rows = [r for result in pool.map(observe, jobs) for r in result]
    report = list(compare(rows, records(Path('docs/ibarra/panels.csv'))))
    for r in ranking(report):
        print(r['id'], *(round(r[k], 4) for k in ('mean_rank','span_error','depth_error','depth',
              'deep_nests','workers','sides','arrivals')))
    args.output.mkdir(parents=True, exist_ok=True)
    table(args.output/'runs.csv', rows)
    table(args.output/'summary.csv', report)
