"""Plot the matched final trajectories and widths from nest_reference.py."""
from pathlib import Path
import sys
import matplotlib.pyplot as plt
import numpy as np
from nest_reference import BANDS, records


def plot(path):
    data = records(path/'s4-profiles.csv')
    widths = [r for r in records(path/'s4-widths.csv') if r['ticks']=='150000' and r['alive']=='1']
    rules = ['415','425','464']
    shared = sorted(set.intersection(*[{r['seed'] for r in widths if r['id']==i} for i in rules]))
    sand, ink = '#faf9f2', '#163845'
    fig, axes = plt.subplots(1,2,figsize=(12,5.8),facecolor=sand,gridspec_kw={'width_ratios':[1.45,1]})
    fig.subplots_adjust(left=.07,right=.97,top=.75,bottom=.22,wspace=.22)
    fig.text(.028,.91,'Der Umfang wächst schon früh zu schnell',color=ink,size=20,weight='bold')
    fig.text(.028,.837,f'{len(shared)} gemeinsame Starts bis 150.000 Schritte   ·   Jede dünne Linie und jeder Punkt stehen für ein Nest.',size=12,color=ink)
    growth, chamber = axes
    for ax in axes:
        ax.set_facecolor(sand)
        ax.spines[['top','right']].set_visible(False)
        ax.grid(axis='y',color='#d9d9cf')
        ax.tick_params(colors=ink)
    for n,(rule,color) in enumerate(zip(rules,['#235787','#b65421','#007661'])):
        for seed in shared:
            rows = [r for r in data if r['id']==rule and r['seed']==seed]
            a,p = np.array([(float(r['area']),float(r['perimeter'])) for r in rows]).T
            growth.plot(a/a[0],p/p[0],color=color,lw=1,alpha=.6)
        values = sorted(float(r['chamber']) for r in widths if r['id']==rule and r['seed'] in shared)
        chamber.scatter(n+np.linspace(-.14,.14,len(values)),values,color=color,s=42,zorder=3)
        chamber.plot([n-.25,n+.25],[np.mean(values)]*2,color=color,lw=2.5)
    x = np.linspace(1,14,100)
    for power,style,label in [(.56,'-','Toffin · vor Formwechsel'),(.61,'--','Toffin · rund geblieben')]:
        growth.plot(x,x**power,style,color=ink,lw=2,label=label)
    growth.legend(loc='upper left',frameon=False)
    growth.set(xlabel='Fläche relativ zum Start',ylabel='Umfang relativ zum Start',xlim=(1,16),ylim=(0,13))
    lo,hi = BANDS['chamber']
    chamber.axhspan(lo,hi,color='#cce6d6',alpha=.6)
    chamber.text(1,4.59,'García Ibarra · ab 4,41 mm',color=ink,ha='center')
    chamber.set(xticks=range(3),xticklabels=rules,ylim=(4.12,4.65),xlim=(-.55,2.55),
                xlabel='Regel   ·   Querstrich = Mittelwert',ylabel='Mittlere Kammerdicke in mm')
    for tick,color in zip(chamber.get_xticklabels(),['#235787','#b65421','#007661']):
        tick.set_color(color)
        tick.set_weight('bold')
    fig.text(.028,.05,'Links sind die vollständigen Projektionen zu sehen. Für den Zahlenvergleich endet jede Gruppe bei ihrer gemeinsamen Fläche.',color=ink,size=11)
    fig.savefig(path/'comparison.png',dpi=140)
    plt.close(fig)


if __name__ == '__main__':
    plot(Path(sys.argv[1]))
