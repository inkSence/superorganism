"""Plot the two orthogonal projections of each held-out nest at a common scale."""
import argparse
from pathlib import Path
import numpy as np
from matplotlib import pyplot as plt
from matplotlib.colors import ListedColormap
from ibarra_study import projections
from nest_study import read


def plot(archive, validation, output):
    seeds, ids, end = (validation/'plan.txt').read_text().splitlines()
    columns = []
    if archive:
        controls, variants, horizon = (archive/'plan.txt').read_text().splitlines()
        if seeds != controls or end != horizon or set(variants.split(',')) != {'415', '698'}:
            raise ValueError('Expected paired historical controls')
        columns = [(archive, 415, 'Früherer Standard'), (archive, 698, 'Referenz 6')]
    if len(set(ids.split(','))) != 2:
        raise ValueError('Expected two finalists')
    seeds = list(map(int, seeds.split(',')))
    columns.extend((validation, i, f'Versuch {i}' if i else 'Spielstandard')
                   for i in sorted(map(int, ids.split(','))))
    paper, ink = '#f9f8f3', '#12354a'
    fig, axes = plt.subplots(len(seeds), len(columns), figsize=(12, 3.2*len(seeds)+2.2),
                             facecolor=paper, sharex=True, sharey=True, squeeze=False)
    fig.subplots_adjust(left=.085, right=.985, bottom=.08, top=.898, hspace=.08, wspace=.06)
    fig.text(.045, .956, 'Nestbau im Vergleich', color=ink, fontsize=22, weight='bold')
    fig.text(.045, .928, f'{int(end):,} Schritte ab Nestbau  ·  Gleicher Maßstab  ·  Tiefe in mm'.replace(',', '.'),
             color=ink, fontsize=13)
    palette = ListedColormap([paper, '#16634c'])
    radius, bottom = 25, 100
    panels = {}
    for j, (path, rule, title) in enumerate(columns):
        axes[0,j].set_title(title, color=ink, weight='bold', fontsize=12)
        for i, seed in enumerate(seeds):
            _, _, _, step, runs = read(path, seed, rule, int(end))
            x, y, z, hi = runs.T
            radius = max(radius, step*max(abs(x.min()), x.max(), abs(z.min()), hi.max()))
            bottom = max(bottom, step*(y.max()+1))
            panels[i,j] = projections(runs), (x.min(), z.min()), y.min(), step
    bottom = int(np.ceil(bottom/10))*10
    for (i,j), (views, starts, top, mm) in panels.items():
        ax = axes[i,j]
        for k, view in enumerate(views):
            left = (starts[k]-.5)*mm + (2*k-1)*(radius+2)
            ax.imshow(view, extent=[left, left+view.shape[1]*mm, (top+view.shape[0])*mm, top*mm],
                      cmap=palette, vmin=0, vmax=1, interpolation='nearest')
        ax.set_facecolor(paper)
        ax.set_xticks([])
        ax.set_yticks(range(0, bottom+1, 25))
        ax.tick_params(length=0, colors=ink)
        ax.spines[:].set_visible(False)
        ax.axvline(0, color=ink, alpha=.12)
        ax.grid(axis='y', color=ink, alpha=.10)
        if j == 0:
            ax.set_ylabel(f'Saat {seeds[i]}', color=ink, weight='bold')
    axes[0,0].set(xlim=(-2*radius-4,2*radius+4), ylim=(bottom+2,-2))
    fig.text(.045, .04, 'Je Nest zwei Ansichten im Winkel von 90°. Die Projektion zeigt den gesamten Hohlraum.',
             fontsize=12, color=ink)
    plt.savefig(output, dpi=130)
    plt.close(fig)


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('controls', type=Path, nargs='?')
    parser.add_argument('validation', type=Path)
    parser.add_argument('output', type=Path)
    args = parser.parse_args()
    plot(args.controls, args.validation, args.output)
