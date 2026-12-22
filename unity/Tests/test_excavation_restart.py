import unittest

from excavation_restart import CHECKPOINTS, compare, ranking


class RestartTests(unittest.TestCase):
    def test_outages_and_ties(self):
        def entry(i, error, deep, survived=4):
            return dict(id=i, checkpoint=60000, n=4, paired=3, survived=survived,
                        span_error=error, depth_error=error, shortfall=error, deep_nests=deep, workers=20)
        rows = [entry(1, .2, 0), entry(2, .2, 2), entry(3, .1, 0), entry(4, 0, 3, 3)]
        self.assertEqual([r['id'] for r in ranking(rows)], [3, 2, 1])

    def test_missing_checkpoints_are_paired_and_counted(self):
        rows = [dict(id=i, checkpoint=cp, seed=10, reached=i-1, alive=1)
                for i in (1, 2) for cp in CHECKPOINTS]
        report = list(compare(rows, []))
        self.assertEqual(len(report), 8)
        self.assertTrue(all(r['paired'] == 0 and r['reached'] == r['id']-1 for r in report))
        with self.assertRaises(ValueError):
            list(compare(rows[:-1], []))
        with self.assertRaises(ValueError):
            list(compare(rows + rows[:1], []))
