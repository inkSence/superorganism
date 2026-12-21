import unittest
import numpy as np

from nest_form import transition, score, spatial
from nest_study import survey
from test_nest_study import runs
from return_study import rank, STAGES


class FormTest(unittest.TestCase):
    def test_free_transition(self):
        a = np.array([10, 15, 20, 35, 40, 60, 100])
        y = (np.minimum(a, 35)/10)**.06 * (np.maximum(a, 35)/35)**1.05
        r = transition(a,y)
        np.testing.assert_allclose([r[k] for k in ('pivot','before','after','gain')], [.35,.56,1.55,1])
        self.assertEqual(transition(a,np.ones_like(a))['gain'],0)
        self.assertEqual(transition([5]*6,[1]*6)['gain'],0)

    def test_three_dimensional_reachability(self):
        x,y,z = np.ogrid[-30:121,-30:31,-30:31]
        nest = x*x+y*y+z*z <= 18**2
        sphere = survey(runs(nest),1/6,spatial)
        self.assertAlmostEqual(sphere['compactness'],1,delta=.03)
        self.assertEqual(sphere['accessible'],1)
        nest |= (x-90)**2+y*y+z*z <= 16**2
        detached = survey(runs(nest),1/6,spatial)
        self.assertLess(detached['accessible'],.7)
        nest |= (x >= 0) & (x <= 90) & (y*y+z*z <= 7**2)
        joined = survey(runs(nest),1/6,spatial)
        self.assertAlmostEqual(joined['accessible'],1)
        self.assertGreater(joined['surface_mm2'],sphere['surface_mm2'])
        self.assertEqual(joined['sides'],1)

    def test_distance_is_independent_of_design(self):
        base = dict(chamber_mm=5,tunnel_mm=2,early=.56,late=1.55,compactness=.45,
                    sides=2,axis_bias=0,arms=3,splits=1,accessible=1.)
        self.assertEqual(score(base)['loss'],0)
        axial = score(dict(base,axis_bias=1))
        self.assertEqual(axial['distance'],0)
        self.assertGreater(axial['loss'],0)
        self.assertEqual(score(dict(base,chamber_mm=0,sides=0))['distance'],.25)

    def test_independent_seeds_and_incomplete_runs(self):
        seeds = [s for _,_,group in STAGES for s in group]
        self.assertEqual(len(seeds),len(set(seeds)))
        self.assertEqual(sum(n*len(group) for n,_,group in STAGES),1053)
        lost = dict(id=555,seed=1,alive=0,loss=1.)
        self.assertEqual(rank([lost],[555],[1])[0]['completed'],0)
        with self.assertRaises(ValueError):
            rank([lost,lost],[555],[1,2])

    def test_matched_comparison_uses_common_starts_only(self):
        from nest_report import paired
        def row(i, seed, radius):
            return dict(id=i, seed=seed, checkpoint=-500, radius=radius, sides=1,
                        arms=1, splits=0, ticks=20000, mm3=500, workers=25, loads=7,
                        empty=2, energy=3, haul_mm=300, feeds=5, sugar=2)
        results = list(paired([row('A',1,10), row('B',1,9), row('A',2,100)], ['A','B']))
        a,b = [r for r in results if r['threshold']==500]
        self.assertEqual((a['reached'], b['reached'], a['paired']), (2,1,1))
        self.assertEqual(a['radius'],10)
        self.assertEqual(results[-1]['radius'],'')
