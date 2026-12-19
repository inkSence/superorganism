import unittest

import numpy as np

from nest_study import survey
from passage_study import branches, details, effects, front_history, material_map, rank, score
from test_nest_study import runs


class PassageStudyTest(unittest.TestCase):
    def test_shells_measure_orientation_and_curvature(self):
        x, y, z = np.ogrid[-32:141, -6:7, -32:141]
        for offset, bias in ((0, 1), (x, -1), (np.sin(x/11)*11, None)):
            tube = (x > 0) & ((z-offset)**2 + y*y < 16)
            data = branches(tube.astype(float), np.array([-32, -6, -32]), 1/6)
            self.assertGreater(data['path_mm'], 10)
            if bias is not None:
                self.assertAlmostEqual(data['axis_bias'], bias, delta=.01)
                self.assertAlmostEqual(data['tortuosity'], 1, delta=.01)
            else:
                self.assertGreater(data['tortuosity'], 1.03)

    def test_split_and_double_chamber(self):
        x, y, z = np.ogrid[-30:121, -30:31, -30:31]
        nest = x*x + y*y + z*z <= 18**2
        empty = survey(runs(nest), 1/6, details)
        self.assertEqual((empty['path_mm'], empty['side_core_mm3']), (0, 0))
        nest |= (x >= 0) & (y*y + (abs(z) - np.clip(x - 44, 0, 18))**2 <= 6**2)
        nest |= (x-104)**2 + y*y + (abs(z)-18)**2 <= 14**2
        result = survey(runs(nest), 1/6, details)
        self.assertEqual(result['sides'], 2)
        self.assertGreater(result['side_core_mm3'], 0)
        self.assertAlmostEqual(result['chamber_spacing'], 6, delta=.4)
        self.assertGreater(result['branch_angle'], 0)
        self.assertGreaterEqual(result['ends'], 2)

    def test_activity_moves_across_bin_edges_and_only_counts_new_air(self):
        air = np.array([[-32, 215, -11, 4], [9, 200, -32, -1]], dtype=np.int32)
        self.assertEqual(sum(material_map(air, 1/6).values()), 48)
        data = front_history([{}, {1: 500, 5: 500}, {1: 500, 5: 500, 2: 300, 10: 400}], 1/6)
        self.assertEqual(data['retention'], .5)
        self.assertEqual(data['idle_zones'], 1)
        self.assertEqual(data['new_zones'], 1)
        self.assertEqual(data['refilled_mm3'], 0)

    @staticmethod
    def trial(i, seed):
        return dict(id=i, seed=seed, initial=1, outline_at_200=1.3, at_200=8000, at_400=0,
                    at_700=0, at_1000=0, end_workers=20, early=1, middle=.8, late=.5,
                    mm3_30000=350, feeds=15, exchanges=25, returns=100, haul_per_load=50,
                    energy_per_1000=5, path_mm=10, axis_bias=0, ratio=2, chamber_mm=4.8,
                    tunnel_mm=2.4, chamber_runs=1, sides=1, toffin=60, ibarra=70,
                    arms=2, splits=1, widened_mm3=0, tortuosity=1.2, branch_angle=50, yields=5)

    def test_score_guards_and_paired_design(self):
        control = self.trial(-1, 17)
        run = dict(control, id=108, path_mm=0, chamber_mm=0, late=0)
        score(run, control)
        self.assertEqual((run['orientation'], run['contrast'], run['regulation']), (0, 0, 0))
        with self.assertRaises(ValueError):
            rank([control, run, run])
        with self.assertRaises(ValueError):
            rank([control, self.trial(108, 42)])
        rows = [control] + [dict(self.trial(i, 17), sides=(i-108) % 2) for i in range(108, 364)]
        self.assertEqual(len(rank(rows)), 257)
        contrasts = list(effects(rows))
        self.assertEqual([r['sides'] for r in contrasts], [1]+[0]*7)
        self.assertTrue(all(r['pairs'] == 128 for r in contrasts))

    def test_matched_effect_excludes_both_sides_of_an_incomplete_pair(self):
        rows = [self.trial(i, 17) for i in range(108, 364)]
        rank([self.trial(-1, 17)] + rows)
        reached = [dict(rows[0], elapsed=23000), dict(rows[1], elapsed=21000),
                   dict(rows[4], elapsed=9000)]
        contrast = list(effects(rows, reached))
        self.assertEqual(contrast[0]['pairs_700'], 1)
        self.assertEqual(contrast[0]['elapsed_700'], -2000)
        self.assertEqual(contrast[1]['pairs_700'], 0)
        self.assertEqual(contrast[1]['sides_700'], '')
