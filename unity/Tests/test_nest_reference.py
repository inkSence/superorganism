import unittest

import numpy as np
from scipy import ndimage as ndi

from nest_reference import compare, covering_spheres, growth, mixture, thickness


class ReferenceTest(unittest.TestCase):
    def test_sizes_reach_the_walls_without_leaving_the_nest(self):
        x,y,z = np.ogrid[-16:17,-16:17,-16:17]
        ball = x*x+y*y+z*z < 12**2
        sizes = covering_spheres(ndi.distance_transform_edt(ball))
        self.assertTrue(np.all(sizes[ball] == 12))
        self.assertFalse(sizes[~ball].any())
        self.assertIsNone(thickness(ball, .25)['tunnel'])

    def test_founder_and_passage_have_distinct_mean_thickness(self):
        x,y,z = np.ogrid[-16:81,-16:17,-16:17]
        nest = (x*x+y*y+z*z < 12**2) | ((x>0) & (x<72) & (y*y+z*z < 5**2))
        widths = thickness(nest,.25)
        self.assertAlmostEqual(widths['chamber'],5.75,delta=.25)
        self.assertAlmostEqual(widths['tunnel'],2.25,delta=.25)

    def test_both_published_trajectories_and_matched_cutoff(self):
        area = np.array([100,300,600,1260,1700,2000])
        smooth = list(zip(area, 20*area**.61))
        kinked = list(zip(area, 9*area**.56 * np.maximum(1, area/1260)**.99))
        self.assertAlmostEqual(growth(smooth,1700)['smooth'],0)
        self.assertAlmostEqual(growth(kinked,1800)['change'],0)
        self.assertAlmostEqual(growth(kinked,900)['exponent'],.56)
        self.assertAlmostEqual(growth([(100,1),(200,2)],200)['smooth'],.39*np.log(2)/2)
        with self.assertRaises(ValueError):
            growth(smooth,2100)
        with self.assertRaises(ValueError):
            growth(smooth,100)

    def test_mixture_uses_fixed_mass_without_rounding_or_requiring_every_nest_to_branch(self):
        self.assertAlmostEqual(mixture([(1,0)]*3 + [(0,1)]*2),0)
        self.assertAlmostEqual(mixture([(0,1),(1,0)]),.1)
        self.assertAlmostEqual(mixture([(1,0)]),.4)

    def test_matched_cohort_excludes_losses_and_uses_no_design_proxies(self):
        profiles, widths = [], []
        for i in [1,2,3]:
            for seed in [11,22]:
                for t,area in [(0,100),(30,300*i)]:
                    profiles.append(dict(id=i,seed=seed,ticks=t,area=area,
                                         perimeter=area**(.61 if i==1 else 1)))
                widths.append(dict(id=i,seed=seed,ticks=30,alive=int(i!=3 or seed==11),
                                   chamber=4 if i==1 else 5,tunnel=2,sides=100*i))
        result = compare(profiles,widths,30)
        self.assertEqual([r['front'] for r in result],[1,1,1])
        self.assertEqual([r['paired'] for r in result],[1]*3)
        self.assertTrue(all(r['common_area']==300 for r in result))
        self.assertAlmostEqual(result[0]['ibarra_mm'],.205)
        self.assertEqual(result[-1]['ibarra_mm'],0)
        widths[0]['chamber'] = 5
        self.assertEqual([r['front'] for r in compare(profiles,widths,30)],[1,2,2])
        widths[0]['alive'] = 0
        self.assertFalse(any('front' in r for r in compare(profiles,widths,30)))
        with self.assertRaises(ValueError):
            compare(profiles,widths[:-1],30)

    def test_selection_preserves_the_control_and_competing_reference_profiles(self):
        from nest_reference import shortlist
        rows = [dict(id=i,front=1,toffin=i) for i in [420,421,422]]
        rows.append(dict(id=415,front=2,toffin=1))
        self.assertEqual(shortlist(rows,3),[415,420,422])
        with self.assertRaises(ValueError):
            shortlist([dict(id=415,paired=0)],1)

    def test_published_tables_can_be_reproduced_from_profiles(self):
        from pathlib import Path
        from nest_reference import records
        path = Path(__file__).resolve().parents[2]/'docs'/'nest-reference'
        for stage,ticks in [(1,30000),(2,60000),(3,90000),(4,60000),(4,150000)]:
            widths = records(path/f's{stage}-widths.csv')
            profiles = records(path/f's{stage}-profiles.csv')
            results = compare(profiles,widths,ticks)
            expected = records(path/f's{stage}-{ticks}.csv')
            self.assertEqual(len(expected),len(results))
            for actual, stored in zip(results,expected):
                for key in ('id','paired','front','toffin','ibarra_mm','both_inside'):
                    self.assertEqual(round(float(actual[key]),4),float(stored[key]))
