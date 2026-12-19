import unittest

import numpy as np

from nest_morphology import measure, rank, slopes


class NestMorphologyTests(unittest.TestCase):
    def test_constant_shape(self):
        np.testing.assert_allclose(slopes([20, 40, 70, 100], [1]*4), (.5, .5))

    def test_piecewise_power_law(self):
        a = np.array([20, 30, 60, 100])
        normalized = (np.minimum(a, 60)/20)**.06 * (np.maximum(a, 60)/60)**1.05
        np.testing.assert_allclose(slopes(a, normalized), (.56, 1.55))

    def test_missing_early_measurement(self):
        with self.assertRaises(ValueError):
            slopes([70, 80, 90, 100], [1]*4)

    def test_missing_chamber_and_unpaired_seeds(self):
        times = (0, 7500, 15000, 30000)
        row = dict(id=79, seed=17, chamber_mm=0, tunnel_mm=2,
                   **{f'area_{t}': a for t, a in zip(times, [20, 40, 70, 100])},
                   **{f'outline_{t}': 1 for t in times})
        first = measure(row)
        second = measure(dict(row, seed=42, chamber_mm=5))
        self.assertAlmostEqual(first['distance']-second['distance'], .25)
        self.assertFalse(rank([first, first], [17, 42]))
        self.assertFalse(rank([second], [17, 42]))
        result, = rank([first, second], [17, 42])
        self.assertEqual((result['chambers'], result['chamber_mm']), (1, 5))
