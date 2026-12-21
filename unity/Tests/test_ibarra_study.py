import unittest
from pathlib import Path

import numpy as np

from ibarra_study import projections, score, silhouette, summary
from nest_reference import records


class ColumnComparison(unittest.TestCase):
    def test_inclusive_intervals_and_overlapping_shadows(self):
        air = np.array([[-3, 5, -4, -2], [-2, 5, -3, -1], [-2, 7, -4, -4]])
        front, side = projections(air)
        np.testing.assert_array_equal(front, [[1, 1], [0, 0], [0, 1]])
        np.testing.assert_array_equal(side, [[1, 1, 1, 1], [0]*4, [1, 0, 0, 0]])

    def test_subpixel_profile_and_scaling(self):
        self.assertRaises(ValueError, silhouette, np.zeros((2, 3)))
        shape = silhouette(np.ones((3, 6)))
        np.testing.assert_allclose(shape, [2]+[.1]*10)
        mask = np.array([[1, 0], [1, 1]])
        expected = [1]+[1/15]*5+[2/15]*5
        for scale in [1, 5]:
            np.testing.assert_allclose(silhouette(np.kron(mask, np.ones((scale, scale)))), expected)

    def test_depth_and_span_are_independent(self):
        panel = dict(day=88, cutoff=215, aspect=.5, **{f'part{i}': int(i==1) for i in range(10)})
        def compare(span, peak):
            sample = {axis+str(i): span if i==0 else int(i==peak+1)
                      for axis in 'xz' for i in range(11)}
            return score([panel], [sample], 88)
        self.assertAlmostEqual(compare(.5, 6)['depth_error'], .5)
        self.assertEqual(compare(.5, 6)['span_error'], 0)
        self.assertEqual(compare(1, 1)['depth_error'], 0)
        self.assertEqual(compare(1, 1)['span_error'], .5)

    def test_paired_cohort(self):
        base = dict(id=675, seed=7, ticks=100)
        for other in [base, dict(base, id=676, seed=8), dict(base, ticks=101)]:
            with self.assertRaises(ValueError):
                list(summary([], [base, other], 7))

    def test_reference_has_both_dates_for_every_colony(self):
        panels = records(Path(__file__).resolve().parents[2]/'docs/ibarra/panels.csv')
        colonies = {p['colony'] for p in panels}
        self.assertEqual(len(colonies), 17)
        self.assertEqual(len(panels), 102)
        for day in ['7', '88']:
            for cutoff in ['180', '215', '240']:
                group = [p for p in panels if p['day']==day and p['cutoff']==cutoff]
                self.assertEqual({p['colony'] for p in group}, colonies)
                for p in group:
                    self.assertAlmostEqual(sum(float(p[f'part{i}']) for i in range(10)), 1, places=3)
