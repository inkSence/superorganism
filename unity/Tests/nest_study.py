"""Measure saved air volumes from the Nestbau trial. Requires NumPy and SciPy."""
import argparse
import csv
import gzip
import struct
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

import numpy as np
from scipy import ndimage as ndi

TIMES = (7500, 15000, 30000)


def read(path, seed, variant, elapsed):
    with gzip.open(path / f"{seed}_{variant}_{elapsed}.gz") as src:
        tick, workers, samples, mm = struct.unpack("<iiid", src.read(20))
        runs = np.frombuffer(src.read(), dtype="<i4").reshape(-1, 4)
    if sum_runs(runs) != samples:
        raise ValueError(f"Incomplete volume at {seed}/{variant}/{tick}")
    return tick, workers, samples, mm, runs


def sum_runs(runs):
    return int((runs[:, 3] - runs[:, 2] + 1).sum())


def footprint(runs):
    x, _, lo, hi = runs.T
    mask = np.zeros((np.ptp(x) + 3, hi.max() - lo.min() + 3), dtype=np.int32)
    np.add.at(mask, (x - x.min() + 1, lo - lo.min() + 1), 1)
    np.add.at(mask, (x - x.min() + 1, hi - lo.min() + 2), -1)
    return mask.cumsum(axis=1) > 0


def outline(runs):
    # Four-direction Crofton perimeter relative to an equal-area disk.
    m = footprint(runs)
    axial = np.count_nonzero(np.diff(m, axis=0)) + np.count_nonzero(np.diff(m, axis=1))
    diagonal = np.count_nonzero(m[1:, 1:] ^ m[:-1, :-1]) + np.count_nonzero(m[1:, :-1] ^ m[:-1, 1:])
    perimeter = np.pi / 8 * (axial + diagonal / np.sqrt(2))
    return perimeter / np.sqrt(4 * np.pi * m.sum())


def geometry(runs, mm, density=3, *, top_mm=20):
    # Default to the historical ~0.33 mm measurement spacing. Crop only the
    # upper entrance shaft. Retain the entire horizontal extent of the nest.
    x, y, lo, hi = runs.T
    if density <= 0 or density * mm > 1.00001:
        raise ValueError("Measurement density must fit the soil grid")
    stride = max(1, round(1 / (density * mm)))
    if not np.isclose(stride * mm * density, 1):
        raise ValueError("Measurement grid must divide the soil grid")
    take = (x % stride == 0) & (y % stride == 0) & (y * mm >= top_mm)
    x, y, lo, hi = x[take] // stride, y[take] // stride, (lo[take] + stride - 1) // stride, hi[take] // stride
    unit = mm * stride
    origin = np.array([x.min(), y.min(), lo.min()]) - 1
    grid = np.zeros(np.array([x.max(), y.max(), hi.max()]) - origin + 2, dtype=np.int8)
    np.add.at(grid, (x - origin[0], y - origin[1], lo - origin[2]), 1)
    np.add.at(grid, (x - origin[0], y - origin[1], hi - origin[2] + 1), -1)
    air = np.cumsum(grid, axis=2, dtype=np.int8) > 0
    return air, origin, unit


def survey(runs, mm, details=None, *, density=3):
    air, origin, unit = geometry(runs, mm, density)
    # Detect cores separated by a neck. Exclude the component containing the
    # queen's chamber. Estimate widths from local maxima of free sphere size.
    diameter = (2 * ndi.distance_transform_edt(air) - 1) * unit
    cores, count = ndi.label(diameter >= 3.0, np.ones((3, 3, 3)))
    # The founding chamber lies 220/6 mm below the surface at every density.
    main = cores[tuple(np.array([0, round((220 / 6) / unit), 0]) - origin)]
    if not main:
        raise ValueError("Missing founding chamber")
    widths = ndi.maximum(diameter, cores, np.arange(1, count + 1))
    sides = widths[(np.arange(1, count + 1) != main) & (widths >= 3.8)]
    x, _, z = np.ogrid[tuple(slice(a, a+b) for a, b in zip(origin, air.shape))]
    distance = np.hypot(x, z) * unit
    ridge = (diameter == ndi.maximum_filter(diameter, size=3)) & (distance >= 7)
    tunnels = diameter[ridge & (diameter >= 1) & (cores == 0)]
    # Count separate outward arms and splits that persist beyond the shell.
    # Label only open space, never inferred paths in the projected image.
    arms = forks = 0
    parent = None
    for radius in (7, 10, 13, 16, 19):
        parts, n = ndi.label(air & (distance >= radius), np.ones((3, 3, 3)))
        if not n:
            break
        far = np.unique(parts[(distance >= radius + 3) & air])
        arms = max(arms, len(far))
        if parent is not None and len(far):
            roots = ndi.maximum(parent, parts, far)
            forks += len(roots) - len(np.unique(roots))
        parent = parts
    result = dict(arms=arms, splits=forks, sides=len(sides),
                  chamber_mm=np.mean(sides) if len(sides) else 0,
                  tunnel_mm=np.median(tunnels) if len(tunnels) else 0)
    if details:
        result.update(details(diameter, origin, unit, cores, main, widths))
    return result


def band(value, low, high):
    return max(0, 1 - max(low - value, value - high, 0) / (high - low))


def evaluate(job, details=None, *, density=3):
    path, seed, variant = job
    start, workers, samples, mm, initial = read(path, seed, -1, 0)
    row = dict(id=variant, seed=seed, start=start, workers=workers, initial=outline(initial))
    for elapsed in TIMES:
        tick, active, opened, step, runs = read(path, seed, variant, elapsed)
        if tick != start + elapsed or step != mm or opened < samples:
            raise ValueError("Inconsistent warm-up or scale")
        row[f"outline_{elapsed}"] = outline(runs)
        row[f"mm3_{elapsed}"] = (opened - samples) * mm ** 3
    row.update(survey(runs, mm, details, density=density))
    row["end_workers"] = active
    # Heuristic preferences, not probabilities or published effect sizes.
    change = row["outline_30000"] - row["initial"]
    later = row["outline_30000"] - row["outline_7500"]
    row["toffin"] = 100 * (.30 * np.clip(change / 1.5, 0, 1) +
                           .20 * np.clip(later / .8, 0, 1) +
                           .30 * min(1, row["arms"] / 4) + .20 * min(1, row["splits"]))
    row["ibarra"] = 100 * (.25 * band(row["tunnel_mm"], 1.68, 3.67) +
                           .35 * band(row["chamber_mm"], 4.41, 7.61) +
                           .40 * min(1, row["sides"] / 3))
    row["score"] = (row["toffin"] + row["ibarra"]) / 2
    return row


def chamber_history(path, seed, variant):
    """Match the worker ledger to the evolving cavity, including early turns."""
    start, _, initial, mm, _ = read(path, seed, -1, 0)
    checkpoints = (*range(1500, 7500, 1500), *TIMES)
    with (path / f"{seed}_{variant}_work.csv").open() as src:
        ledger = [r for r in csv.DictReader(src) if int(r["ticks"]) in checkpoints]
    if [int(r["ticks"]) for r in ledger] != list(checkpoints):
        raise ValueError("Missing or repeated work checkpoint")
    previous_wall = previous_advance = 0
    for elapsed, r in zip(checkpoints, ledger):
        tick, workers, samples, step, runs = read(path, seed, variant, elapsed)
        wall, advance = int(r["wall"]), int(r["advance"])
        if (int(r["id"]) != variant or int(r["seed"]) != seed or tick != start + elapsed
                or int(r["workers"]) != workers or step != mm or wall + advance != samples - initial
                or wall < previous_wall or advance < previous_advance):
            raise ValueError("Excavation ledger disagrees with saved air volume")
        previous_wall, previous_advance = wall, advance
        yield dict(id=variant, seed=seed, ticks=elapsed, workers=workers, wall_mm3=wall*mm**3,
                   advance_mm3=advance*mm**3, area_mm2=footprint(runs).sum()*mm**2, outline=outline(runs))


def matched_volume(path, seed, variant, volume):
    start, _, initial, mm, _ = read(path, seed, -1, 0)
    tick, workers, samples, step, runs = read(path, seed, variant, -volume)
    removed = (samples - initial) * mm ** 3
    if step != mm or removed < volume or not 0 < tick - start <= 30000:
        raise ValueError("Invalid matched volume")
    return dict(id=variant, seed=seed, elapsed=tick-start, workers=workers, mm3=removed,
                outline=outline(runs), **survey(runs, mm))


def write_csv(file, rows):
    with file.open("w", newline="") as out:
        writer = csv.DictWriter(out, list(rows[0]), lineterminator="\n")
        writer.writeheader()
        for row in rows:
            writer.writerow({k: round(float(v), 4) if isinstance(v, (float, np.floating)) else v
                             for k, v in row.items()})


def atlas(path, seed):
    """Show every rule at one seed. Labels report the cross-seed scores."""
    import matplotlib.pyplot as plt
    from matplotlib.colors import ListedColormap

    with (path / "ranking.csv").open() as src:
        scores = {int(row["id"]): row for row in csv.DictReader(src)}
    variants = sorted(i for i in scores if i >= 0)
    columns = int(np.ceil(np.sqrt(len(variants))))
    rows = (len(variants) + columns - 1) // columns
    fig, axes = plt.subplots(rows, columns, squeeze=False, figsize=(2 * columns, 2 * rows + 2), facecolor="#faf8ef")
    extent = 0
    for ax in axes.flat:
        ax.set_axis_off()
    for i, ax in zip(variants, axes.flat):
        _, _, _, mm, runs = read(path, seed, i, TIMES[-1])
        x, _, lo, hi = runs.T
        bounds = np.array([x.min()-1.5, x.max()+1.5, lo.min()-1.5, hi.max()+1.5]) * mm
        extent = max(extent, np.abs(bounds).max())
        mask = footprint(runs)
        ax.imshow(np.ma.masked_equal(mask.T, False), cmap=ListedColormap(["#205364"]),
                  origin="lower", extent=bounds, interpolation="nearest")
        score = scores[i]
        ax.text(.02, .99, f"{i:02}", transform=ax.transAxes, va="top", fontsize=12, weight="bold")
        ax.text(.98, .99, f'{float(score["toffin"]):.1f}  /  {float(score["ibarra"]):.1f}',
                transform=ax.transAxes, ha="right", va="top", fontsize=10, color="#52656b")
    radius = np.ceil(extent)
    for ax in axes.flat:
        ax.set(xlim=(-radius, radius), ylim=(-radius, radius * 1.2))
    fig.subplots_adjust(left=.03, right=.97, bottom=.04, top=.92, wspace=.045, hspace=.06)
    fig.text(.035, .96, f"{len(variants)} Grabregeln   ·   Nestbau nach 30.000 Schritten", fontsize=22, weight="bold")
    fig.text(.035, .935, f"Draufsichten mit Saatwert {seed} im gleichen Maßstab.   "
             "Je Feld links die Variante, rechts die mittleren Punkte nach Toffin / García Ibarra.", fontsize=14)
    fig.text(.035, .02, "Die Projektion überlagert Gänge aller Tiefen. Die Punkte beschreiben Modellvergleiche und keine biologische Genauigkeit.", fontsize=12)
    fig.savefig(path / "atlas.png", dpi=125)
    plt.close(fig)


def draw_depth(ax, runs, mm, palette):
    x, y, lo, hi = runs.T
    # Map the deepest air sample of each XZ column, including overlaps.
    depths = np.zeros((np.ptp(x) + 1, hi.max() - lo.min() + 1))
    for u, v, a, b in zip(x - x.min(), y, lo - lo.min(), hi - lo.min()):
        line = depths[u, a:b+1]
        np.maximum(line, v, out=line)
    bounds = np.array([x.min()-.5, x.max()+.5, lo.min()-.5, hi.max()+.5]) * mm
    ax.imshow(np.ma.masked_equal(depths.T, 0) * mm, cmap=palette, vmin=34, vmax=52,
              origin="lower", extent=bounds, interpolation="nearest")
    return np.abs(bounds).max()


def compare(path, variant, seed, baseline=-1):
    """Render the observed cavities only. Both rows use the same physical scale."""
    import matplotlib.pyplot as plt
    from matplotlib.colors import LinearSegmentedColormap

    palette = LinearSegmentedColormap.from_list("depth", ["#ace2dc", "#44839d", "#15354f"])
    fig, axes = plt.subplots(2, 4, figsize=(14, 7.4), facecolor="#faf8ef")
    extent = 0
    for row, i in enumerate((baseline, variant)):
        for col, elapsed in enumerate((0,) + TIMES):
            ax = axes[row, col]
            _, workers, _, mm, runs = read(path, seed, i if elapsed else -1, elapsed)
            extent = max(extent, draw_depth(ax, runs, mm, palette))
            ax.set_facecolor("#f0eee3")
            ax.set_xticks([])
            ax.set_yticks([])
            for spine in ax.spines.values():
                spine.set_visible(False)
            if row == 0:
                ax.set_title("Nestbau" if not elapsed else f"+{elapsed:,}".replace(",", "."),
                             fontsize=13, pad=10)
            ax.text(.04, .94, f"{workers} Arbeiterinnen", transform=ax.transAxes,
                    va="top", fontsize=9, color="#354a50")
            if col == 0:
                ax.set_ylabel("Kontrolle" if i == -1 else f"Variante {i}", fontsize=14, labelpad=10)
    radius = np.ceil(extent) + 3
    for ax in axes.flat:
        ax.set(xlim=(-radius, radius), ylim=(-radius, radius))
    axes[0, 0].plot([-radius+3, -radius+13], [-radius+4]*2, color="#17354a", lw=2)
    axes[0, 0].text(-radius+3, -radius+6, "10 mm")
    fig.subplots_adjust(left=.055, right=.985, bottom=.08, top=.86, wspace=.035, hspace=.045)
    fig.text(.055, .94, f"Nestwachstum im Vergleich   ·   Saatwert {seed}", fontsize=19, weight="bold")
    fig.text(.055, .032, "Draufsicht auf den Hohlraum   ·   Schritte seit dem Start   ·   "
             "Dunklere Flächen reichen tiefer. Bei Überlagerung ist der tiefste Punkt zu sehen.", fontsize=11)
    fig.savefig(path / "comparison.png", dpi=150)
    plt.close(fig)


def summarize(path, results):
    write_csv(path / "runs.csv", results)
    # Rank the same rounded measurements that readers can inspect in the CSV.
    with (path / "runs.csv").open() as src:
        results = [{k: int(v) if k == "id" else float(v) for k, v in row.items()}
                   for row in csv.DictReader(src)]
    ranking = []
    for i in sorted({r["id"] for r in results}):
        group = [r for r in results if r["id"] == i]
        summary = {k: np.mean([r[k] for r in group]) for k in group[0]
                   if k not in ("id", "seed", "start", "workers", "initial")}
        detected = [r["chamber_mm"] for r in group if r["sides"]]
        summary["chamber_mm"] = np.mean(detected) if detected else 0
        ranking.append(dict(id=i, minimum=min(r["score"] for r in group), **summary))
    ranking.sort(key=lambda r: -r["score"])
    write_csv(path / "ranking.csv", ranking)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("path", type=Path)
    parser.add_argument("--jobs", type=int, default=3)
    parser.add_argument("--baseline", type=int, default=-1, help="Reference rule for --compare")
    parser.add_argument("--compare", type=int, nargs=2, metavar=("VARIANT", "SEED"))
    parser.add_argument("--atlas", type=int, metavar="SEED")
    parser.add_argument("--volume", type=int, metavar="MM3")
    parser.add_argument("--resurvey", type=int, choices=(3, 6), help="Measure the same final cavities again at samples/mm")
    args = parser.parse_args()
    if args.resurvey and (args.volume or args.atlas is not None or args.compare):
        parser.error("--resurvey needs an ordinary time series")
    if args.atlas is not None:
        atlas(args.path, args.atlas)
        return
    if args.compare:
        compare(args.path, *args.compare, baseline=args.baseline)
        return
    seeds = sorted(int(p.name.split("_")[0]) for p in args.path.glob("*_-1_0.gz"))
    checkpoint = -args.volume if args.volume else TIMES[0]
    ids = sorted({int(p.name.split("_")[1]) for p in args.path.glob(f"*_*_{checkpoint}.gz")})
    if not seeds or not ids:
        parser.error("No Nestbau observations found")
    tasks = [(args.path, seed, i) for i in ids for seed in seeds]
    with ThreadPoolExecutor(args.jobs) as pool:
        if args.volume:
            results = pool.map(lambda job: matched_volume(*job, args.volume), tasks)
            write_csv(args.path / f"volume-{args.volume}.csv", list(results))
            return
        if args.resurvey:
            results = pool.map(lambda job: evaluate(job, density=args.resurvey), tasks)
            write_csv(args.path / f"runs-{args.resurvey}permm.csv", list(results))
            return
        results = list(pool.map(evaluate, tasks))
    summarize(args.path, results)
    if any(args.path.glob("*_work.csv")):
        write_csv(args.path / "history.csv", [r for job in tasks for r in chamber_history(*job)])


if __name__ == "__main__":
    main()
