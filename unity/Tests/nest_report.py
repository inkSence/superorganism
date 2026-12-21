"""Publish measured outcomes and paired comparisons. No re-ranking after validation."""
from pathlib import Path
import argparse

import numpy as np

from nest_form import records, write_csv, read, survey
from nest_study import geometry
from return_study import STAGES


def effects(rows):
    by_key = {(int(r['id'])-419, r['seed']):r for r in rows if r['id'] != '415'}
    for bit in range(8):
        mask = 1 << bit
        pairs = [(r, by_key[j|mask,s]) for (j,s),r in by_key.items() if not (j & mask)]
        row = dict(bit=bit, pairs=len(pairs),
                   improved=sum(float(x['loss']) > float(y['loss']) for x,y in pairs),
                   same=sum(float(x['loss']) == float(y['loss']) for x,y in pairs))
        for key in ('loss','distance','sides','mm3','loads','splits','tunnel_mm',
                    'recalls','recall_loads','retries','retry_loads'):
            for index in range(2):
                row[f'{key}_{index}'] = np.mean([float(pair[index][key]) for pair in pairs])
        yield row


def paired(rows, ids):
    """Match the same starts across all three rules. Keep denominators for missing crossings."""
    fields = ('radius','sides','arms','splits','ticks','mm3','workers','loads','empty',
              'energy','haul_mm','feeds','sugar')
    for threshold in (10,25,50,75,100,250,500,1000,1500,2500,4000):
        group = {i:{r['seed']:r for r in rows if r['id']==i and int(r['checkpoint']) == -threshold}
                 for i in ids}
        common = set.intersection(*(set(g) for g in group.values()))
        for i in ids:
            yield dict(id=i, threshold=threshold, reached=len(group[i]), paired=len(common),
                       **{k: np.mean([float(group[i][s][k]) for s in sorted(common)]) if common else ''
                          for k in fields})


def trajectories(path, rows):
    """Observe growth and productivity separately for each completed time interval."""
    for r in rows:
        seed, variant = int(r['seed']), int(r['id'])
        log = records(path/f'{seed}_{variant}.csv')
        start, _, initial, _, _ = read(path,seed,-1,0)
        totals = dict.fromkeys(('loads','empty','arrivals','recall_loads','retries','retry_loads',
                                'mm3','energy','haul_mm','feeds','sugar'),0)
        for period in log:
            t = int(period['checkpoint'])
            if t <= 0 or t % 30000:
                continue
            tick, workers, total, mm, air = read(path,seed,variant,t)
            if tick-start != t or abs((total-initial)*mm**3 - float(period['mm3'])) > .001:
                raise ValueError('Mismatched longitudinal volume')
            changes = {key:float(period[key])-value for key,value in totals.items()}
            totals = {key:float(period[key]) for key in totals}
            x, _, lo, hi = air.T
            radius = np.hypot(x,np.maximum(abs(lo),abs(hi))).max()*mm
            mask, _, unit = geometry(air,mm)
            surface = sum(np.count_nonzero(np.diff(mask,axis=i)) for i in range(3))*unit**2*2/3
            yield dict(id=variant,seed=seed,ticks=t,workers=workers,radius=radius,
                       surface_mm2=surface,body_mm3=mask.sum()*unit**3,**changes)


def draw(path, ids, seed, checkpoints, out):
    """The coloured marks are measured separate cores, not inferred chambers in a silhouette."""
    import matplotlib.pyplot as plt
    from matplotlib.colors import LinearSegmentedColormap
    from nest_study import draw_depth
    ink, sand = '#163845', '#faf9f2'
    palette = LinearSegmentedColormap.from_list('depth',['#90cebf','#238b95','#0f365c'])
    fig, axes = plt.subplots(len(ids),len(checkpoints),figsize=(12,10.6),facecolor=sand)
    fig.subplots_adjust(left=.119, right=.985, bottom=.08, top=.86, wspace=.025,hspace=.04)
    fig.text(.028,.946,'Wie viel Nest entsteht aus derselben Menge Erde?',size=21,weight='bold',color=ink)
    fig.text(.028,.91,f'Saatwert {seed}   ·   Draufsicht, gleicher Maßstab   ·   Dunklere Bereiche reichen tiefer',size=13,color=ink)
    extent = 0
    for j,i in enumerate(ids):
        axes[j,0].text(-.07,.5,f'Regel {i}',transform=axes[j,0].transAxes,ha='right',color=ink,size=13,weight='bold')
        for col,target in enumerate(checkpoints):
            ax = axes[j,col]
            _,_,_,mm,air = read(path,seed,i,-target)
            extent = max(extent,draw_depth(ax,air,mm,palette))
            def mark(diameter,origin,unit,cores,main,widths):
                for label,width in enumerate(widths,1):
                    if label == main or width < 3.8:
                        continue
                    x,_,z = (np.argwhere((cores==label)&(diameter==width))[0]+origin)*unit
                    ax.scatter([x],[z],s=28,c='#fbc056',edgecolors='#753d18',linewidths=.65)
                return {}
            survey(air,mm,mark)
            if j == 0:
                ax.set_title(f'{target:,} mm³'.replace(',','.'),size=13,color=ink,pad=10)
            ax.set(xticks=[],yticks=[],facecolor='#eeede5')
            for spine in ax.spines.values():
                spine.set_visible(False)
    radius = np.ceil(extent)+2
    for ax in axes.flat:
        ax.set(xlim=(-radius,radius),ylim=(-radius,radius))
    axes[0,0].plot([3-radius,13-radius],[3-radius]*2,color=ink,lw=2)
    fig.text(.028,.035,'Balken oben links = 10 mm. Goldene Punkte markieren die erkannten Seitenkammern im 3D-Volumen.',color=ink,size=12)
    fig.savefig(out,dpi=130)
    plt.close(fig)


def dense_surveys(path, rows):
    for target in [150000,-1500]:
        for row in rows:
            seed, variant = int(row['seed']), int(row['id'])
            if target > 0 and not int(row['alive']):
                continue
            if not (path/f'{seed}_{variant}_{target}.gz').exists():
                continue
            _,_,_,mm,air = read(path,seed,variant,target)
            yield dict(id=variant,seed=seed,checkpoint=target,**survey(air,mm,density=6))


def plot_growth(intervals, ids, out):
    """Fixed survivor cohort. The success fraction pools completed trips per time window."""
    import matplotlib.pyplot as plt
    common = set.intersection(*[{r['seed'] for r in intervals if r['id']==i and r['ticks']==150000}
                                for i in ids])
    if not common:
        raise ValueError('No common survivors')
    ink, sand = '#163845', '#faf9f2'
    fig,axes = plt.subplots(1,2,figsize=(12,5.3),facecolor=sand)
    fig.subplots_adjust(left=.085,right=.97,bottom=.22,top=.72,wspace=.24)
    fig.text(.028,.90,'Erreichen die Arbeiterinnen weiter entfernte Stellen?',size=20,color=ink,weight='bold')
    fig.text(.028,.833,f'Gleiche {len(common)} Saatwerte mit überlebender Kolonie bei allen drei Regeln',size=12,color=ink)
    times = np.arange(30,151,30)
    for i,c,marker in zip(ids,['#264865','#b65421','#007661'],['o','s','^']):
        radii, success = [], []
        for t in times:
            group = [r for r in intervals if r['seed'] in common and r['id']==i and r['ticks']==t*1000]
            radii.append(np.mean([r['radius'] for r in group]))
            loads = sum(r['loads'] for r in group)
            finished = loads + sum(r['empty'] for r in group)
            success.append(100*loads/finished if finished else np.nan)
        for ax,values in zip(axes,[radii,success]):
            ax.plot(times,values,color=c,label=i,marker=marker,lw=2.2,ms=6)
    for ax,title in zip(axes,['Mittlerer horizontaler Radius in mm','Rückkehr mit Erde in %']):
        ax.set_title(title,color=ink,loc='left',pad=10)
        ax.set(xticks=times,xlabel='Tausend Ticks ab Nestbau',facecolor=sand)
        ax.grid(axis='y',color='#d9d9cf')
        ax.tick_params(colors=ink)
        ax.spines[['top','right']].set_visible(False)
    axes[0].set_ylim(16,35)
    axes[1].set_ylim(25,60)
    fig.legend(*axes[0].get_legend_handles_labels(),loc='upper right',bbox_to_anchor=(.98,.89),
               ncol=3,frameon=False)
    fig.text(.028,.046,'Radius ab Kammermitte. Die Quote fasst alle abgeschlossenen Grabausflüge der letzten 30.000 Schritte zusammen.',color=ink,size=11)
    fig.savefig(out,dpi=130)
    plt.close(fig)


def report(root, out):
    out.mkdir(exist_ok=True,parents=True)
    for n,(size,horizon,seeds) in enumerate(STAGES,1):
        p = root/f's{n}'
        rows = records(p/'runs.csv')
        ranking = records(p/'rank.csv')
        matched = records(p/'matched.csv')
        ids = sorted(r['id'] for r in ranking)
        if (len(ids)!=size or '415' not in ids or len(rows)!=size*len(seeds) or
                {(r['id'],int(r['seed'])) for r in rows} != {(i,s) for i in ids for s in seeds}):
            raise ValueError(f'Unexpected trial set at stage {n}')
        if any(int(r['alive']) and int(r['ticks'])!=horizon for r in rows):
            raise ValueError('Incorrect endpoint')
        write_csv(out/f's{n}-runs.csv',rows)
        write_csv(out/f's{n}-rank.csv',ranking)
        if n == 1:
            write_csv(out/'paired.csv',list(effects(rows)))
        if n == 4:
            intervals = list(trajectories(p,rows))
            write_csv(out/'intervals.csv',intervals)
            plot_growth(intervals,list(map(int,ids)),out/'growth.png')
            write_csv(out/'matched.csv',matched)
            write_csv(out/'thresholds.csv',list(paired(matched,ids)))
            # First seed in the preregistered order reaching 2,500 mm³ for every rule.
            seed = next(s for s in seeds if {r['id'] for r in matched if int(r['seed']) == s
                                             and r['checkpoint'] == '-2500'} == set(ids))
            draw(p,ids,seed,[500,1000,1500,2500],out/'comparison.png')


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('root',type=Path)
    parser.add_argument('out',type=Path)
    parser.add_argument('--dense',action='store_true')
    args = parser.parse_args()
    report(args.root,args.out)
    if args.dense:
        p = args.root/'s4'
        write_csv(args.out/'dense.csv',list(dense_surveys(p,records(p/'runs.csv'))))
