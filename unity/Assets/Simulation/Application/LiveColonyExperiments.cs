using System;
using System.Collections.Generic;

namespace Superorganism.Application
{
    internal static class LiveColonyExperiments
    {
        public static string Verify()
        {
            var summaries = new List<string>();
            foreach (int seed in new[] { 17, 42, 73 })
            {
                var colony = new LiveColonySession();
                colony.Reset(seed);
                var repeated = new LiveColonySession();
                repeated.Reset(seed);
                int sealedAt = 0, hatchAt = 0, openedAt = 0, deliveryAt = 0;
                double foundingReserve = colony.Reserves;
                Require(colony.WorkerCount == 0 && colony.BroodCount == 0, "Start with queen alone");
                for (int tick = 1; tick <= 6200; tick++)
                {
                    colony.Step();
                    repeated.Step();
                    Require(colony.MaterialBalanced, "Soil mass");
                    Require(colony.Energy <= 1.351, "Sugar capacity");
                    Require(colony.Queen().Position == repeated.Queen().Position &&
                        colony.Hatched == repeated.Hatched && colony.Donations == repeated.Donations,
                        "Replay experiment with the same seed");
                    if (colony.Sealed && sealedAt == 0)
                    {
                        sealedAt = tick;
                        Require(colony.Queen().Position == colony.Chamber && colony.SoilPile == 27,
                            "Queen reached the deep chamber and deposited all spoil except the plug");
                    }
                    if (colony.Hatched > 0 && hatchAt == 0) hatchAt = tick;
                    if (colony.Opened && openedAt == 0) openedAt = tick;
                    if (colony.Donations > 0 && deliveryAt == 0) deliveryAt = tick;
                    if (colony.Sealed)
                        Require(colony.Queen().Position.Y < 0 && colony.Donations == 0, "Claustral phase");
                }

                Require(sealedAt > 0 && hatchAt > sealedAt && openedAt >= hatchAt + 35 &&
                    deliveryAt > openedAt, "Founding milestones in order");
                Require(colony.Reserves < foundingReserve && colony.QueenAlive &&
                    colony.QueenFeeds > 0 && colony.WorkerFeeds > 0 && colony.DeliveredSugar > 0,
                    "Reserve depletion, shared brood care and food transfer");
                summaries.Add($"{seed} sealed {sealedAt}, hatch {hatchAt}, opened {openedAt}, fed {deliveryAt}");
            }

            var warm = new LiveColonySession();
            var cool = new LiveColonySession { Cool = true };
            var dry = new LiveColonySession { Climate = Climate.Dry };
            for (int i = 0; i < 6200; i++)
            {
                warm.Step();
                cool.Step();
                dry.Step();
                if (warm.Hatched == 1) Require(cool.Hatched == 0, "Cooling delayed first emergence");
            }
            Require(dry.DeliveredSugar < warm.DeliveredSugar && dry.Surface.Observe(1).Moisture == 0,
                "Surface drought constrains sugar collection");

            var removal = new LiveColonySession();
            for (int i = 0; i < 4600; i++) removal.Step();
            int queenFeeds = removal.QueenFeeds;
            double priorSupport = removal.QueenSupport;
            removal.RemoveWorkers();
            Require(removal.WorkerCount == 0 && removal.MaterialBalanced, "Worker removal");
            for (int i = 0; i < 160; i++)
            {
                removal.Step();
                removal.RemoveWorkers(); // Keep newly emerged workers out of the isolation trial.
            }
            Require(removal.QueenFeeds > queenFeeds && removal.QueenSupport < priorSupport,
                "Queen resumed feeding after worker loss");
            return string.Join(" | ", summaries) +
                $" | seasonal sugar {warm.DeliveredSugar:F3} vs drought {dry.DeliveredSugar:F3}";
        }


        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
