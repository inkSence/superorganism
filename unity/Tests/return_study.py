"""Successive comparisons, with an independent final cohort and rule 415 in each stage."""
import argparse
from pathlib import Path
import subprocess
import time

import numpy as np

from nest_form import measure, records, read, survey, write_csv, outline
import nest_reference

STAGES = [
    (256, 30000, [17, 42, 73]),
    (32, 60000, [101, 211, 307, 419, 523]),
    (8, 90000, [631, 743, 857, 967, 1061, 1201, 1301, 1409, 1511, 1601]),
    (3, 150000, [2309, 2411, 2503, 2609, 2707, 2801, 2909, 3001, 3109, 3203, 3301, 3407, 3511, 3607, 3709]),
]


def metrics(path, seed, variant, horizon):
    rows = records(path/f'{seed}_{variant}.csv')
    final = rows[-1]
    viable = int(final['alive'])
    times = [0]+[int(r['checkpoint']) for r in rows if int(r['checkpoint']) > 0]
    if (int(final['id']), int(final['seed'])) != (variant, seed):
        raise ValueError('Mismatched report')
    if viable and times != [0,1500,3000,4500,6000,7500,*range(15000,horizon+1,15000)]:
        raise ValueError('Incomplete series')
    result = dict(final)
    if viable:
        shape = measure(path, seed, variant, times)
        if abs(shape['mm3'] - float(final['mm3'])) > .001 or shape['workers'] != int(final['workers']):
            raise ValueError('Mismatch between logs and measured space')
        result.update(shape)
    else:
        result.update(loss=1.)
    return result


def compare(path, seed, variant):
    """Report only actual crossings. Missing targets stay censored."""
    rows = records(path/f'{seed}_{variant}.csv')
    tick0, _, initial, _, _ = read(path,seed,-1,0)
    for row in rows:
        t = int(row['checkpoint'])
        if t >= 0:
            continue
        tick, workers, total, mm, air = read(path,seed,variant,t)
        if tick-tick0 != int(row['ticks']) or workers != int(row['workers']) or abs(
                (total-initial)*mm**3 - float(row['mm3'])) > .001:
            raise ValueError('Invalid crossing')
        if (workers if -t <= 100 else float(row['mm3'])) < -t:
            raise ValueError('Target not reached')
        x, _, lo, hi = air.T
        radius = np.hypot(x, np.maximum(abs(lo),abs(hi))).max()*mm
        yield dict(row, radius=radius, outline=outline(air), **survey(air,mm))


def rank(rows, ids, seeds):
    if len(rows) != len(ids)*len(seeds):
        raise ValueError('Incomplete stage')
    result = []
    for i in ids:
        group = [r for r in rows if int(r['id']) == i]
        if sorted(int(r['seed']) for r in group) != sorted(seeds):
            raise ValueError('Unpaired starts')
        live = [r for r in group if int(r['alive'])]
        averages = {key: np.mean([float(r[key]) for r in live]) if live else ''
                    for key in ('distance','sides','splits','tunnel_mm','mm3','workers','loads','recalls',
                                'recall_loads','retries','retry_loads','energy','haul_mm','feeds','sugar')}
        result.append(dict(id=i, completed=len(live), planned=len(group),
                           loss=np.mean([float(r['loss']) for r in group]),
                           with_chamber=sum(int(r['sides']) > 0 for r in live), **averages))
    return sorted(result, key=lambda r: (-r['completed'], r['loss'], r['id']))


def process(path, seeds, ids, horizon, process, legacy):
    pending = {(s,i) for s in seeds for i in ids}
    results = []
    while pending:
        for seed, variant in sorted(pending):
            log = path/f'{seed}_{variant}.csv'
            if not log.exists():
                continue
            target = log.with_suffix('.form')
            if not target.exists():
                row = metrics(path,seed,variant,horizon)
                temp = target.with_suffix('.new')
                write_csv(temp,[row])
                temp.replace(target)
            results.append(records(target)[0])
            pending.remove((seed,variant))
        if pending:
            if process and process.poll() is not None:
                if all((path/f'{s}_{i}.csv').exists() for s,i in pending):
                    continue
                raise RuntimeError(f'{path} missing {len(pending)} logs, see run.log')
            time.sleep(8)
    if process and process.wait():
        raise RuntimeError('Study failed')
    results.sort(key=lambda r: (int(r['id']), int(r['seed'])))
    keys = list(max(results,key=len))
    write_csv(path/'runs.csv',[{k:r.get(k,'') for k in keys} for r in results])
    if legacy:
        ranking = rank(results,ids,seeds)
    else:
        stage = int(path.name[1:])
        out = path.parent/'reference'
        nest_reference.extract(path.parent,out,[stage],2,3,3.8)
        ranking = nest_reference.report(out,stage,horizon)
    write_csv(path/'rank.csv',ranking)
    return ranking


def series(root, dll, follow, legacy=False):
    root.mkdir(exist_ok=True,parents=True)
    mode = 'design' if legacy else 'reference'
    marker = root/'selection.txt'
    if marker.exists():
        if marker.read_text().strip() != mode:
            raise ValueError('Use separate directories for different selection criteria')
    elif (root/'s1'/'rank.csv').exists() and not legacy:
        raise ValueError('Use a new directory or --legacy-design for an archived study')
    marker.write_text(mode)
    ids = [415,*range(420,675)]
    for stage,(size,horizon,seeds) in enumerate(STAGES,1):
        path = root/f's{stage}'
        path.mkdir(parents=True,exist_ok=True)
        assert len(ids) == size
        args = [','.join(map(str,seq)) for seq in [seeds,ids]]+[str(horizon)]
        with (path/'run.log').open('a') as log:
            if follow and stage == 1:
                if (path/'plan.txt').read_text() != '\n'.join(args):
                    raise ValueError('Unexpected running study')
                process_handle = None
            else:
                process_handle = subprocess.Popen(['dotnet',dll,'return-study',path,*args],
                                                  stdout=log,stderr=subprocess.STDOUT)
            ranking = process(path,seeds,ids,horizon,process_handle,legacy)
        leaders = [ranking[0]['id']] if legacy else [r['id'] for r in ranking if r.get('front')==1]
        print(f'Stage {stage}: {len(ids)*len(seeds)} trials, leaders {leaders}',flush=True)
        if stage < len(STAGES):
            size = STAGES[stage][0]
            if legacy:
                ids = [415] + [r['id'] for r in ranking if r['id'] != 415][:size-1]
            else:
                ids = nest_reference.shortlist(ranking,size)


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('root',type=Path)
    parser.add_argument('dll',type=Path)
    parser.add_argument('--follow', action='store_true',help='First stage is already running')
    parser.add_argument('--legacy-design',action='store_true',help='Reproduce the original design-based selection')
    parser.add_argument('--crossings', action='store_true',help='Survey matched population and volume checkpoints')
    args = parser.parse_args()
    if args.crossings:
        for stage in range(1,len(STAGES)+1):
            path = args.root/f's{stage}'
            rows = records(path/'runs.csv')
            write_csv(path/'matched.csv',[m for r in rows for m in compare(path,int(r['seed']),int(r['id']))])
    else:
        series(args.root,args.dll,args.follow,args.legacy_design)
