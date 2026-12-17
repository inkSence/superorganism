using System;
using System.Collections.Generic;
using Superorganism.Domain;

namespace Superorganism.Application
{
    internal static class LiveColonyExperiments
    {
        public static string Verify()
        {
            CheckSoil();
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
                int before = colony.SoilPile;
                bool digging = false, hauling = false;
                var masses = new HashSet<int>();
                for (int tick = 6201; tick <= 18000; tick++)
                {
                    colony.Step();
                    Require(colony.MaterialBalanced, "Expansion soil mass");
                    for (int i = 0; i < colony.WorkerCount; i++)
                    {
                        var worker = colony.Worker(i);
                        digging |= worker.Action == AntAction.Dig;
                        if (worker.Soil && worker.Action == AntAction.CarrySoil)
                        {
                            hauling = true;
                            masses.Add(worker.Mass);
                        }
                        Require(!worker.Soil || worker.Load == 0, "Exclusive mandible load");
                    }
                }
                Require(digging && hauling && masses.Count > 1 && colony.SoilPile > before, "Worker excavation and deposition");
                int early = VisitFront(seed, 4, out int late);
                Require(early > late && VisitFront(seed, 0, out _) == 0, "Space and contact feedback");
                summaries.Add($"{seed} pile {colony.SoilPile}, cuts per 60 visits {early}/{late}, sealed {sealedAt}, hatch {hatchAt}, opened {openedAt}, fed {deliveryAt}");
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
            for (int i = 0; i < 4260; i++) removal.Step();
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


        private static void CheckSoil()
        {
            var nest = OpenNest();
            var here = new FoundingNest.Cell(nest.Entrance + 1, nest.Nursery.Layer, nest.Nursery.Z);
            var face = new FoundingNest.Cell(here.X + 1, here.Layer, here.Z);
            Require(nest.StartCut(here, face) && !nest.StartCut(here, face), "Exclusive face");
            int mass = nest.Bite(here, face, 3);
            var section = nest.Section(face.X, face.Layer, face.Z);
            Require(section.Mass == 3 && section.Missing(0, 2) && !section.Clear, "Partial cut");
            nest.CancelCut(here, face);
            nest.DropPortion(nest.Chamber, mass);
            Require(nest.MaterialBalanced && nest.StartCut(here, face), "Resume after interrupted cut");
            int rest = nest.Bite(here, face, 36);
            nest.CancelCut(here, face);
            nest.UnloadPortion(rest);
            Require(section.Clear && section.Mass == rest + mass && section.Mass < 36 &&
                nest.MaterialBalanced && !nest.StartCut(here, face), "Uneven passage and conserved mass");
        }

        // Repeated visits at fixed crowding isolate the effect of newly opened space.
        private static FoundingNest OpenNest()
        {
            var nest = new FoundingNest();
            nest.ChooseSite(FoundingNest.Width / 2);
            while (nest.HasWork)
                if (nest.Excavate()) nest.Deposit();
            nest.FetchPlugMaterial();
            nest.Seal();
            while (nest.Sealed) nest.ClearPlug();
            nest.Deposit();
            return nest;
        }

        private static int VisitFront(int seed, int contacts, out int late)
        {
            var nest = OpenNest();
            var random = new Random(seed);
            int early = 0, middle = 0;
            for (int i = 0; i < 180; i++)
            {
                var ant = new ColonyAnt(i + 2, nest.Chamber, 1);
                for (int step = 0; step < 36; step++) ant.Metabolize();
                ant.Expansion.Consider(ant, nest, contacts, random);
                for (int step = 0; step < 400 && ant.Expansion.Busy; step++)
                    ant.Expansion.Step(ant, nest, random);
                Require(!ant.Expansion.Busy && nest.MaterialBalanced, "Excursion completed");
                if (i == 59) early = nest.ExpansionCuts;
                if (i == 119) middle = nest.ExpansionCuts;
            }
            late = nest.ExpansionCuts - middle;
            return early;
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
