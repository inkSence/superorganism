import unittest
from pathlib import Path
from tempfile import TemporaryDirectory
from unittest.mock import patch

import numpy as np

from nest_study import chamber_history, outline, survey


def runs(air):
    edges = np.diff(np.pad(air.astype(int), ((0, 0), (0, 0), (1, 1))), axis=2)
    x, y, start = np.where(edges > 0)
    end = np.where(edges < 0)[2] - 1
    return np.column_stack((x - 30, y + 190, start - 30, end - 30))


class NestStudyTest(unittest.TestCase):
    def test_chamber_history_requires_matching_growth_at_each_checkpoint(self):
        ticks = [1500, 3000, 4500, 6000, 7500, 15000, 30000]
        header = "id,seed,ticks,workers,wall,advance\n"
        rows = [f"387,42,{t},6,{t},{t}\n" for t in ticks]

        def volume(path, seed, variant, elapsed):
            count = 10 + elapsed * 2
            return 500 + elapsed, 6, count, .5, np.array([[0, 1, 0, count - 1]])

        with TemporaryDirectory() as root, patch("nest_study.read", volume):
            path = Path(root)
            ledger = path / "42_387_work.csv"
            ledger.write_text(header + "".join(rows))
            history = list(chamber_history(path, 42, 387))
            self.assertEqual([r["ticks"] for r in history], ticks)
            self.assertEqual(history[-1]["wall_mm3"], 3750)
            for incorrect in (rows[1:], rows + rows[-1:], [rows[0].replace(",1500,1500", ",1500,1499"), *rows[1:]]):
                ledger.write_text(header + "".join(incorrect))
                with self.assertRaises(ValueError):
                    list(chamber_history(path, 42, 387))

    def test_neck_separates_a_second_chamber(self):
        x, y, z = np.ogrid[-30:121, -30:31, -30:31]
        nest = x*x + y*y + z*z <= 18**2
        initial = outline(runs(nest))
        self.assertAlmostEqual(initial, 1, delta=.06)
        nest |= (x >= 0) & (x <= 100) & (y*y + z*z <= 7**2)
        passage = survey(runs(nest), 1 / 6)
        self.assertEqual(passage["sides"], 0)
        self.assertEqual(passage["arms"], 1)
        self.assertAlmostEqual(passage["tunnel_mm"], 2.33, delta=.35)
        nest |= (x - 100)**2 + y*y + z*z <= 16**2
        result = survey(runs(nest), 1 / 6)
        self.assertEqual(result["sides"], 1)
        self.assertAlmostEqual(result["chamber_mm"], 5.33, delta=.35)
        self.assertGreater(outline(runs(nest)), initial)

    def test_same_geometry_at_double_resolution(self):
        x, y, z = np.ogrid[-30:121, -30:31, -30:31]
        nest = (x*x + y*y + z*z <= 18**2) | ((x - 100)**2 + y*y + z*z <= 16**2)
        nest |= (x >= 0) & (x <= 100) & (y*y + z*z <= 7**2)
        coarse = runs(nest)
        # Each run spans twice the depth and covers four columns at 12 samples/mm.
        fine = np.vstack([2 * coarse + [dx, dy, 0, 1] for dx in (0, 1) for dy in (0, 1)])
        self.assertEqual(survey(coarse, 1 / 6), survey(fine, 1 / 12))
        denser = survey(fine, 1 / 12, density=6)
        self.assertEqual(denser, survey(coarse, 1 / 6, density=6))
        self.assertEqual(denser["sides"], 1)
        self.assertAlmostEqual(denser["chamber_mm"], 5.33, delta=.2)
        with self.assertRaises(ValueError):
            survey(coarse, 1 / 6, density=12)
        with self.assertRaises(ValueError):
            survey(fine, 1 / 12, density=5)

    def test_a_fork_in_space_is_detected(self):
        x, y, z = np.ogrid[-30:121, -30:31, -30:31]
        nest = x*x + y*y + z*z <= 18**2
        nest |= (x >= 0) & (y*y + (abs(z) - np.clip(x - 44, 0, 22))**2 <= 6**2)
        result = survey(runs(nest), 1 / 6)
        self.assertEqual((result["arms"], result["splits"]), (2, 1))
        self.assertEqual(result["sides"], 0)
