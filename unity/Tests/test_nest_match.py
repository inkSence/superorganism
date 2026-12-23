import tempfile
import unittest
from pathlib import Path

import numpy as np

import nest_match as match
from nest_morphology import records


def shaft(rooms=()):
    """A 2 mm shaft of 100 mm at 1 mm per pixel, with optional 20 × 10 mm rooms."""
    image = np.zeros((100, 60), bool)
    image[:, 29:31] = True
    for top in rooms:
        image[top:top+10, 20:40] = True
    return image


class NestMatchTest(unittest.TestCase):
    def test_features_follow_known_shapes(self):
        plain = match.features(shaft(), 1)
        rooms = match.features(shaft((30, 70)), 1)
        self.assertAlmostEqual(plain['depth'], 100, delta=match.PIXEL)
        self.assertEqual(plain['levels'], 0)
        self.assertEqual(plain['bulk'], 0)
        self.assertEqual(rooms['levels'], 2)
        self.assertGreater(rooms['bulk'], .5)
        self.assertGreater(rooms['aspect'], plain['aspect'])
        self.assertGreater(rooms['unevenness'], plain['unevenness'])

    def test_depth_does_not_depend_on_sampling(self):
        fine = np.kron(shaft((30,)), np.ones((4, 4), bool))
        coarse, dense = match.features(shaft((30,)), 1), match.features(fine, .25)
        for key in ('depth', 'aspect', 'centroid', 'breadth'):
            self.assertAlmostEqual(coarse[key], dense[key], delta=.05*max(1, coarse[key]))

    def test_identical_groups_have_no_distance(self):
        target = [r for r in records(Path(__file__).parents[2]/'docs/nest-match/reference.csv')
                  if int(r['day']) == 7 and int(r['cutoff']) == 215]
        self.assertEqual(len(target), 17)
        self.assertAlmostEqual(match.distances(target, target)['score'], 0)
        shifted = [dict(r, depth=float(r['depth'])+30) for r in target]
        self.assertGreater(match.distances(shifted, target)['depth'], .5)
        few, many = match.noise(target, 3, 60)[0], match.noise(target, 17, 60)[0]
        self.assertGreater(few, many)

    def test_unpaired_starts_are_rejected(self):
        target = [dict.fromkeys(match.FEATURES, v) for v in (1, 2)]
        row = dict(dict.fromkeys(match.FEATURES, 1), axis='x', workers=1, nest=1)
        with self.assertRaises(ValueError):
            match.compare([dict(row, id=1, seed=1), dict(row, id=2, seed=2)], target)

    def test_lost_colony_removes_its_start(self):
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder)
            (path/'plan.txt').write_text('1\n5\n10\n')
            self.assertEqual(match.collect([path], 0, 1), [])


if __name__ == '__main__':
    unittest.main()
