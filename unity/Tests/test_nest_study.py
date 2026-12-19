import unittest

import numpy as np

from nest_study import outline, survey


def runs(air):
    edges = np.diff(np.pad(air.astype(int), ((0, 0), (0, 0), (1, 1))), axis=2)
    x, y, start = np.where(edges > 0)
    end = np.where(edges < 0)[2] - 1
    return np.column_stack((x - 30, y + 190, start - 30, end - 30))


class NestStudyTest(unittest.TestCase):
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

    def test_a_fork_in_space_is_detected(self):
        x, y, z = np.ogrid[-30:121, -30:31, -30:31]
        nest = x*x + y*y + z*z <= 18**2
        nest |= (x >= 0) & (y*y + (abs(z) - np.clip(x - 44, 0, 22))**2 <= 6**2)
        result = survey(runs(nest), 1 / 6)
        self.assertEqual((result["arms"], result["splits"]), (2, 1))
        self.assertEqual(result["sides"], 0)
