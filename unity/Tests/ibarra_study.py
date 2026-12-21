"""Compare complete vertical silhouettes with García Ibarra's supplemental CT views."""
import argparse
from pathlib import Path
import subprocess
import numpy as np


from nest_study import read, write_csv, geometry
from nest_reference import chamber_mask, mean_thickness, records

# Panels in a 1024 px high rendering of the thesis, PDF pp. 94-96.
PANELS = [
    ('A',94,1,[119,239,369,480,626,755,861],[(236,329),(520,624)]),
    ('B',95,1,[115,218,347,468,616,724,851],[(243,338),(530,628)]),
    ('C',96,2,[143,259,405,551,698,817],[(224,321),(549,655)])]


def silhouette(mask):
    """Horizontal span per unit height and fractions of visible area by depth decile."""
    y,x = np.nonzero(mask)
    if not len(y):
        raise ValueError("Empty silhouette")
    height = int(np.ptp(y))+1
    # Divide boundary rows proportionately, even in a small published panel.
    cumulative = np.r_[0,np.cumsum(np.bincount(y-y.min()))]/len(y)
    profile = np.diff(np.interp(np.linspace(0,height,11),np.arange(height+1),cumulative))
    return np.r_[(np.ptp(x)+1)/height,profile]


def panels(pdf):
    from PIL import Image
    from io import BytesIO
    for group,page,first,edges,columns in PANELS:
        png = subprocess.check_output(['pdftoppm','-scale-to','3072','-f',str(page),'-l',str(page),
                                       '-singlefile','-png',str(pdf)])
        grey = np.asarray(Image.open(BytesIO(png)).convert('L'))
        for j,(top,bottom) in enumerate(zip(edges,edges[1:]),first):
            for day,(left,right) in zip((7,88),columns):
                panel = grey[3*top:3*bottom,3*left:3*right]
                for cutoff in (180,215,240):
                    mask = panel < cutoff
                    if mask[[0,-1]].any() or mask[:,[0,-1]].any():
                        raise ValueError(f'Check frame {group}{j} day {day} at {cutoff}')
                    shape = silhouette(mask)
                    yield dict(colony=group+str(j),day=day,cutoff=cutoff,aspect=shape[0],
                               **{f'part{i}':v for i,v in enumerate(shape[1:])})


def projections(runs):
    # Exact orthogonal projections. Runs are inclusive Z intervals.
    x,y,a,b = runs.T
    i = y-y.min()
    front = np.zeros((int(i.max()+1), int(np.ptp(x)+1)),bool)
    front[i,x-x.min()] = True
    side = np.zeros((int(i.max()+1),int(b.max()-a.min()+2)),np.int32)
    np.add.at(side,(i,a-a.min()),1)
    np.add.at(side,(i,b-a.min()+1),-1)
    return front, side[:, :-1].cumsum(axis=1)>0


def measure(path, seed, rule, t, checkpoint=None):
    start,_,initial,step,_ = read(path,seed,-1,0)
    tick,n,total,mm,runs = read(path,seed,rule,t if checkpoint is None else checkpoint)
    if tick-start!=t or step!=mm or total<initial:
        raise ValueError('Mismatched checkpoint')
    shapes = np.array([silhouette(mask) for mask in projections(runs)])
    x,y,lo,hi = runs.T
    peak = np.bincount(y,weights=hi-lo+1).argmax()
    return dict(id=rule,seed=seed,ticks=t,workers=n,volume=(total-initial)*mm**3,
                depth=(y.max()+1)*mm,peak=(peak+.5)*mm,
                **{f'{name}{j}':v for name,shape in zip(('x','z'),shapes)
                   for j,v in enumerate(shape)})


def score(panels, observations, day, cutoff=215):
    """Distance between distributions of aspect ratios, and between their mean depth profiles."""
    from scipy.stats import wasserstein_distance
    reference = np.array([[float(r[k]) for k in ['aspect',*[f'part{i}' for i in range(10)]]]
                          for r in panels if int(r['day'])==day and int(r['cutoff'])==cutoff])
    sample = np.array([[float(r[f'{axis}{i}']) for i in range(11)] for r in observations for axis in ['x','z']])
    def cumulative(series):
        bins = series[:,1:].mean(axis=0)
        return np.cumsum(bins/bins.sum())[:-1]
    return dict(aspect=sample[:,0].mean(),lower=sample[:,6:].sum(axis=1).mean(),
                span_error=wasserstein_distance(sample[:,0], reference[:,0]),
                depth_error=np.abs(cumulative(reference)-cumulative(sample)).sum()/10)


def summary(ref, rows, day, cutoff=215):
    if not rows or len({int(r['ticks']) for r in rows}) != 1:
        raise ValueError("Expected one time point")
    ids = sorted({int(r['id']) for r in rows})
    groups = {i:[r for r in rows if int(r['id'])==i] for i in ids}
    seeds = sorted(int(r['seed']) for r in groups[ids[0]])
    if len(set(seeds))!=len(seeds) or any(sorted(int(r['seed']) for r in g)!=seeds for g in groups.values()):
        raise ValueError('Unpaired starts')
    for rule,g in groups.items():
        yield dict(id=rule,day=day,cutoff=cutoff,ticks=g[0]['ticks'],n=len(g),
                   **{key:np.mean([float(r[key]) for r in g]) for key in ['depth','peak','volume','workers']},
                   **score(ref,g,day,cutoff))


def analyze(out, label, paths, amount=None):
    data = []
    matched = []
    for path in paths:
        seeds,ids,end = (path/'plan.txt').read_text().splitlines()
        for rule in map(int,ids.split(',')):
            for seed in map(int,seeds.split(',')):
                log = records(path/f'{seed}_{rule}.csv')
                if (not log or int(log[-1]['seed']) != seed or int(log[-1]['id']) != rule
                        or not int(log[-1]['alive']) or int(log[-1]['ticks'])!=int(end)):
                    raise ValueError('Compare complete cohorts only')
                if amount:
                    tick = next(int(r['ticks']) for r in log if int(r['checkpoint']) == -amount)
                    observed = measure(path,seed,rule,tick,-amount)
                    if observed['volume'] < amount:
                        raise ValueError('Early volume checkpoint')
                    observed['elapsed'] = observed['ticks']
                    observed['ticks'] = -amount
                    matched.append(observed)
                for t in (15000,int(end)):
                    data.append(measure(path,seed,rule,t))
    write_csv(out/f'{label}-runs.csv',data)
    if amount:
        write_csv(out/f'{label}-matched-runs.csv',matched)


def report(out, label, ref):
    data = records(out/f'{label}-runs.csv')
    result = []
    for t in sorted({int(r['ticks']) for r in data}):
        rows = [r for r in data if int(r['ticks'])==t]
        for day in [7,88]:
            for cutoff in (215,180,240):
                result.extend(summary(ref,rows,day,cutoff))
    write_csv(out/f'{label}-comparison.csv',result)


def segment(path,seed,rule,end):
    _,_,_,mm,runs = read(path,seed,rule,int(end))
    air, origin, step = geometry(runs,mm,top_mm=0)
    chamber = chamber_mask(air,step)
    tunnels = air & ~chamber
    y = (origin[1] + np.arange(air.shape[1])) * step
    deep = chamber[:, y > 45, :].sum() * step**3
    projection = (air.any(2).T.astype(int)+chamber.any(2).T,origin,step)
    return projection, dict(id=rule,seed=seed,ticks=end,chamber=mean_thickness(chamber,step),
                     tunnel=mean_thickness(tunnels,step),fraction=chamber.sum()/air.sum(),
                     below45=deep)


def volumes(out, label, paths):
    """Use the whole column. Preserve physical units and the entrance shaft."""
    rows = []
    projections = {}
    for path in paths:
        seeds,ids,end = (path/'plan.txt').read_text().splitlines()
        for rule in map(int,ids.split(',')):
            for seed in map(int,seeds.split(',')):
                projections[rule,seed], metrics = segment(path, seed, rule, end)
                rows.append(metrics)
    write_csv(out/f'{label}-volumes.csv',rows)
    plot(out, label, projections, list(map(int,seeds.split(','))), end)


def plot(out, label, projections, seeds, end):
    """Show comparable orthographic elevations, including every hole in the depth axis."""
    import matplotlib.pyplot as plt
    from matplotlib.colors import ListedColormap
    ids = sorted({key[0] for key in projections})
    paper, ink = '#f9f8f3','#12354a'
    fig, axes = plt.subplots(len(seeds), len(ids), figsize=(2.25*len(ids),4*len(seeds)),facecolor=paper,
                             squeeze=False,sharex=True,sharey=True)
    fig.subplots_adjust(left=.07,right=.98,bottom=.07,top=.89,wspace=.04,hspace=.08)
    fig.text(.04,.95,'Wo entstehen die Kammern?',fontsize=22,color=ink,weight='bold')
    fig.text(.04,.92,f'{int(end):,} Schritte ab Nestbau   ·   Alle Ansichten im selben Maßstab   ·   Tiefe in mm'.replace(',','.'),fontsize=12,color=ink)
    palette = ListedColormap([paper,'#236297','#cf681c'])
    radius, bottom = 40, 120
    for j,rule in enumerate(ids):
        for i,seed in enumerate(seeds):
            image,origin,step = projections[rule,seed]
            ax = axes[i,j]
            rows,cols = image.shape
            x,y,_ = (origin-.5)*step
            radius = max(radius, abs(x), abs(x+cols*step))
            bottom = max(bottom, y+rows*step)
            ax.imshow(image,cmap=palette,vmin=0,vmax=2,
                      extent=[x,x+cols*step,y+rows*step,y],interpolation='nearest')
            ax.set_facecolor(paper)
            ax.set_xticks([])
            ax.set_yticks([0,40,80,120,160])
            ax.tick_params(length=0,colors=ink)
            ax.spines[:].set_visible(False)
            if i==0:
                ax.set_title(f'Regel {rule}',weight='bold',color=ink)
            if j==0:
                ax.set_ylabel(f'Seed {seed}',color=ink)
            ax.grid(axis='y',color=ink,alpha=.09)
    axes[0,0].set(xlim=(-radius,radius),ylim=(bottom+2,-2))
    fig.text(.04,.035,'Orange zeigt erkannte Kammern, Blau die übrigen Gänge. In der Projektion können sich getrennte Räume überdecken.',fontsize=11,color=ink)
    fig.savefig(out/f'{label}-elevations.png',dpi=115)
    plt.close(fig)


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('out',type=Path)
    parser.add_argument('--pdf',type=Path)
    parser.add_argument('--label',default='screen')
    parser.add_argument('--raw',nargs='+',type=Path)
    parser.add_argument('--volumes',action='store_true')
    parser.add_argument('--amount',type=int,choices=[250,500,1000,1500,2500,4000])
    args = parser.parse_args()
    args.out.mkdir(exist_ok=True,parents=True)
    if args.pdf:
        write_csv(args.out/'panels.csv',list(panels(args.pdf)))
    ref = records(args.out/'panels.csv')
    if args.raw:
        analyze(args.out,args.label,args.raw,args.amount)
        if args.volumes:
            volumes(args.out,args.label,args.raw)
    report(args.out,args.label,ref)
    if args.amount:
        report(args.out,args.label+'-matched',ref)
