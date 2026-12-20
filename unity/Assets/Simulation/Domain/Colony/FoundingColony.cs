using System;
using System.Collections.Generic;
using System.Numerics;

namespace Superorganism.Domain
{
    public enum ThermalRegime { Temperate, Cool, Hot }

    internal sealed class FoundingColony
    {
        // Preserve shared identities (including a departing visitor's last brood)
        // while isolating all mutable state from subsequent experimental runs.
        internal FoundingColony Fork()
        {
            var copy = (FoundingColony)MemberwiseClone();
            copy.random = random.Copy();
            copy.heatExposure = heatExposure.Copy();
            copy.plantChoices = plantChoices.Copy();
            copy.search = search.Copy();
            copy.Trail = Trail.Copy();
            copy.Habitat = Habitat.Copy();
            var ants = new Dictionary<ColonyAnt, ColonyAnt>();
            var young = new Dictionary<Brood, Brood>();
            var faces = new Dictionary<SoilFace, SoilFace>();
            copy.brood = new();
            copy.Nest = Nest.Copy(copy.Habitat, copy.brood, faces);
            copy.Queen = Ant(Queen);
            copy.workers = workers.ConvertAll(Ant);
            foreach (var item in brood) copy.brood.Add(Young(item));
            return copy;

            ColonyAnt Ant(ColonyAnt original)
            {
                if (original == null) return null;
                if (ants.TryGetValue(original, out var known)) return known;
                var ant = original.Copy();
                ants.Add(original, ant);
                ant.Reconnect(Ant, Young, faces);
                return ant;
            }

            Brood Young(Brood original)
            {
                if (original == null) return null;
                if (young.TryGetValue(original, out var known)) return known;
                var child = original.Copy();
                young.Add(original, child);
                child.Reconnect(Ant);
                return child;
            }
        }

        private ColonyRandom random, heatExposure, plantChoices;
        public int HeatDeaths { get; private set; }
        private List<Brood> brood = new();
        private List<ColonyAnt> workers = new();
        private int nextId = 2, nextEgg, nextQueenFeeding, carrier, opener;
        private bool chamberClosed;
        private int watchedLarva, waitForNurse;
        private FoundingSiteSearch search = new();
        public int SitesProbed => search.Samples;
        private double fat = 6.6, muscle = 2.25, protein = 0.62;
        private double hydration = 0.82;
        public ColonyAnt Queen { get; private set; } = new(1, new Vector3(-0.88f, FoundingNest.Ground, 0), 1.65f, .62);
        public FoundingNest Nest { get; private set; }
        public ForagingTrail Trail { get; private set; } = new();
        public bool AphidPredation { get; set; }
        public int Captures { get; private set; }
        public int TrailChoices { get; private set; }
        public int SugarReturns { get; private set; }
        public int MarkedReturns { get; private set; }
        public SurfaceHabitat Habitat { get; private set; }
        public IReadOnlyList<Brood> Brood => brood;
        public IReadOnlyList<ColonyAnt> Workers => workers;
        private SimulationClock Clock { get; set; }
        public int Tick => Clock.Tick;
        public int Hatched { get; private set; }
        public int LostBrood { get; private set; }
        public int QueenFeeds { get; private set; }
        public int WorkerFeeds { get; private set; }
        public int WorkerExchanges { get; private set; }
        public int LastDonorId { get; private set; }
        public double SharedSugar { get; private set; }
        public int Donations { get; private set; }
        public double DeliveredSugar { get; private set; }
        public double DeliveredProtein { get; private set; }
        public double Support { get; private set; }
        public double Reserves => fat + muscle;
        public double Hydration => hydration;
        public bool QueenAlive { get; private set; } = true;
        public bool QueenConserving => QueenAlive && chamberClosed &&
            Queen.Action == AntAction.Rest && Queen.NeedsRecovery(fat);
        public int SoilLoad(ColonyAnt ant)
        {
            if (carrier == ant.Id || (ant == Queen && ant.Action == AntAction.Dig) ||
                opener == ant.Id)
                return Nest.FoundingLoad;
            return ant.Expansion.Mass;
        }

        public FoundingColony(int seed, ExcavationRules rules)
        {
            random = new ColonyRandom(seed);
            heatExposure = new ColonyRandom(seed ^ 0x513AB);
            plantChoices = new ColonyRandom(seed ^ 0xB3A7);
            Habitat = new SurfaceHabitat(seed);
            Habitat.AdvanceDay(0.35);
            Nest = new FoundingNest(Habitat, brood, rules);
        }

        public void Step(ThermalRegime temperature, double rain)
        {
            Clock = Clock.Next();
            if (Clock.StartsDay)
            {
                Habitat.AdvanceDay(rain, temperature);
                Nest.Soil.Infiltrate();
            }
            if (QueenAlive)
            {
                Queen.BeginStep();
                MetabolizeQueen();
                if (QueenAlive)
                {
                    if (chamberClosed) TendColony();
                    else FoundNest();
                }
            }

            // New adults keep the identity and position of their pupae.
            for (int i = brood.Count - 1; i >= 0; i--)
            {
                var young = brood[i];
                young.Develop(temperature);
                if (young.Stage == BroodStage.Emerged)
                {
                    workers.Add(young.Emerge());
                    brood.RemoveAt(i);
                    Hatched++;
                }
                else if (young.Lost)
                {
                    brood.RemoveAt(i);
                    LostBrood++;
                }
            }

            for (int i = workers.Count - 1; i >= 0; i--)
            {
                var worker = workers[i];
                worker.Metabolize();
                worker.BeginStep();
                bool heatLoss = worker.Energy > 0 && worker.SuccumbsToHeat(temperature, heatExposure);
                if (worker.Energy <= 0 || heatLoss)
                {
                    if (heatLoss) HeatDeaths++;
                    Interrupt(worker);
                    workers.RemoveAt(i);
                    continue;
                }
                Work(worker);
            }
        }

        public void RemoveWorkers()
        {
            foreach (var worker in workers) Interrupt(worker);
            workers.Clear();
        }

        public void RemoveCarrier(int broodId)
        {
            var young = brood.Find(item => item.Id == broodId);
            if (young == null || young.CarrierId == 0) return;
            var worker = workers.Find(item => item.Id == young.CarrierId);
            Interrupt(worker);
            workers.Remove(worker);
        }

        private void Interrupt(ColonyAnt worker)
        {
            if (carrier == worker.Id || opener == worker.Id)
            {
                Nest.DropFoundingLoad(worker.Position);
                carrier = opener = 0;
            }
            worker.Expansion.Interrupt(Nest, worker.Position);
            worker.VisitChamber.Interrupt(worker, Nest);
            worker.EndExchange();
        }

        private void MetabolizeQueen()
        {
            fat -= Queen.MetabolizeQueen(chamberClosed, fat);
            double histolysis = Math.Min(muscle, chamberClosed ? 0.0015 : 0.00015);
            muscle -= histolysis;
            protein += histolysis * 0.8;
            double moisture = chamberClosed ? 0.54 + Nest.Soil.Water(Queen.Position) * 0.18 : 0.49;
            hydration = Math.Max(0, Math.Min(1, hydration + (moisture - 0.53) * 0.0018 - 0.00006));
            QueenAlive = Queen.Energy > 0 && hydration > 0;
            if (!QueenAlive) DeferringEgg = false;
            if (!QueenAlive) Queen.EndExchange();
            if (!QueenAlive && !chamberClosed)
            {
                Nest.DropFoundingLoad(Queen.Position);
                carrier = 0;
            }
        }

        private void FoundNest()
        {
            if (!Nest.HasSite)
            {
                search.Search(Queen, Nest, random);
                return;
            }

            if (carrier == Queen.Id && Nest.HasWork)
            {
                Queen.Act(AntAction.CarrySoil);
                if (Move(Queen, Nest.Spoil)) { Nest.Deposit(); carrier = 0; }
                return;
            }

            if (Nest.HasWork)
            {
                Queen.Act(AntAction.Dig);
                if (!Move(Queen, Nest.WorkFace) || Queen.ActionTicks < 6) return;
                Queen.FaceSoil(Nest.DigTarget);
                Queen.CloseJaws();
                if (Nest.Excavate())
                {
                    Queen.SpendEnergy(.006);
                    carrier = Queen.Id;
                    Queen.Act(AntAction.CarrySoil);
                }
                return;
            }

            if (carrier == Queen.Id && Queen.Action != AntAction.Seal)
            {
                Queen.Act(AntAction.CarrySoil);
                if (!Move(Queen, Nest.Spoil)) return;
                Nest.Deposit();
                Nest.FetchPlugMaterial();
                Queen.Act(AntAction.Seal);
                return;
            }

            Queen.Act(AntAction.Seal);
            if (!Nest.Sealed)
            {
                if (!Move(Queen, Nest.SealPosition)) return;
                Queen.FaceSoil(Queen.Position + Vector3.UnitY * 0.28f);
                Nest.Seal();
                carrier = 0;
                return;
            }
            if (!Move(Queen, Nest.Chamber + new Vector3(-.073f, .036f, .06f))) return;
            chamberClosed = true;
            Queen.Face(Queen.Position + Vector3.UnitX);
            carrier = 0;
            nextEgg = Tick + 16;
        }

        private const double EggCost = .13, MaternalMeal = .12, MinimumMeal = .035;
        public double FoodStock => protein;
        public bool DeferringEgg { get; private set; }

        internal static bool EnoughForClutch(double stock, double unmet, double support) =>
            stock - EggCost >= (MaternalMeal + unmet) * (1 - .5 * support);

        private double LocalDeficit()
        {
            double deficit = 0;
            foreach (var young in brood)
                if (young.FoodDeficit > 0 && Vector3.DistanceSquared(Queen.Position, young.Position) < .30f)
                    deficit += young.FoodDeficit;
            return deficit;
        }

        private void TendColony()
        {
            DeferringEgg = false;
            Support *= 0.994;
            bool company = false;
            foreach (var worker in workers)
                if (worker.Active &&
                    Vector3.DistanceSquared(worker.Position, Queen.Position) < 0.21f)
                {
                    company = true;
                    if (worker.NursingPoint.HasValue) Support = Math.Min(1, Support + 0.018);
                }

            if (Queen.Partner != null) { Queen.Act(AntAction.Share); return; }
            if (Queen.NeedsRecovery(fat)) { Queen.Act(AntAction.Rest); return; }
            // A pause after a meal lets a nearby worker take the next turn.
            Brood needy = Tick < nextQueenFeeding ? null : HungryBrood(Queen);
            if (needy != null && company && protein >= MinimumMeal && !Queen.Tending(needy))
            {
                if (watchedLarva != needy.Id)
                {
                    watchedLarva = needy.Id;
                    waitForNurse = Tick + 9;
                }
                if (Tick < waitForNurse) needy = null;
            }
            if (needy != null && protein >= MinimumMeal && Queen.Energy > 0.08)
            {
                if (Queen.Nurse(needy, Nest.Chamber, Tick) && Queen.ActionTicks >= 12)
                {
                    // Smaller meals from mobilised reserves. Workers can add larger portions.
                    double dose = Math.Min(protein, MaternalMeal);
                    protein -= dose;
                    Queen.SpendEnergy(.013);
                    needy.Feed(dose);
                    QueenFeeds++;
                    nextQueenFeeding = Tick + (company ? 12 : 1) + (int)(65 * Support);
                }
                return;
            }

            const int eggInterval = 126;
            if (Tick >= nextEgg && protein >= EggCost && Queen.CanInvestInEgg(fat, eggInterval) && brood.Count < 12)
            {
                // Larval demand inhibits laying. Reliable local help softens the response.
                // Keep a first meal for the new larva as well as today's unmet needs.
                if (!EnoughForClutch(protein, LocalDeficit(), Support))
                {
                    DeferringEgg = true;
                    Queen.Act(AntAction.Rest);
                    return;
                }
                Queen.Act(AntAction.Lay);
                if (Queen.ActionTicks < 10) return;
                brood.Add(new Brood(nextId++, BroodSite()));
                protein -= EggCost;
                Queen.InvestInEgg();
                nextEgg = Tick + eggInterval;
                return;
            }
            Queen.Act(AntAction.Rest);
        }

        private Vector3 BroodSite()
        {
            // Set eggs on an exposed floor sample near the queen. Prefer a gap in the clutch.
            Vector3 best = Nest.Chamber;
            float bestGap = -1;
            for (int attempt = 0; attempt < 8; attempt++)
            {
                int x = Nest.Entrance + random.Next(-16 * FoundingNest.Detail, 16 * FoundingNest.Detail + 1);
                int z = random.Next(3) == 0 ? FoundingNest.Slice : -FoundingNest.Stroke;
                var cell = new FoundingNest.Cell(x, FoundingNest.ChamberCentre, z);
                if (!Nest.IsOpen(cell)) continue;
                int floor = cell.Layer;
                while (Nest.IsOpen(new FoundingNest.Cell(x, floor + 1, z))) floor++;
                var site = new FoundingNest.Cell(x, floor, z).Centre;
                float gap = .21f;
                foreach (var other in brood)
                    gap = Math.Min(gap, Math.Abs(other.Position.X - site.X) + .13f * Math.Abs(other.Position.Z - site.Z));
                if (gap <= bestGap) continue;
                best = site;
                bestGap = gap;
            }
            return best;
        }

        private Brood HungryBrood(ColonyAnt nurse)
        {
            Brood result = null;
            float closest = 0.30f;
            foreach (var young in brood)
            {
                if (!young.NeedsCare || !young.AccessibleTo(nurse.Id, Tick)) continue;
                float distance = Vector3.DistanceSquared(nurse.Position, young.Position);
                if (distance < .30f && nurse.Tending(young)) return young;
                if (distance < closest) { result = young; closest = distance; }
            }
            return result;
        }

        private void Work(ColonyAnt worker)
        {
            if (!worker.Active) { worker.Act(AntAction.Harden); return; }
            if (carrier == worker.Id)
            {
                worker.Act(AntAction.CarrySoil);
                if (Move(worker, Nest.Spoil)) { Nest.Deposit(); carrier = 0; }
                return;
            }
            if (Nest.Sealed)
            {
                if (opener != 0 && opener != worker.Id) { worker.Act(AntAction.Rest); return; }
                worker.Act(AntAction.Open);
                if (Move(worker, Nest.OpeningPosition))
                {
                    opener = worker.Id;
                    worker.FaceSoil(worker.Position + Vector3.UnitY * 0.16f);
                    if (worker.ActionTicks >= 12 && Nest.ClearPlug())
                    {
                        carrier = worker.Id;
                        opener = 0;
                    }
                }
                return;
            }
            if (worker.Partner != null)
            {
                if (worker.Partner == Queen)
                {
                    DeliveredSugar += worker.Share(out bool firstSip);
                    if (firstSip) Donations++;
                    if (worker.Partner == null && worker.Load > 0) worker.SeekRest(Nest, random);
                    return;
                }
                SharedSugar += worker.Share(out bool started);
                if (started)
                {
                    LastDonorId = worker.Id;
                    WorkerExchanges++;
                }
                return;
            }
            if (worker.VisitChamber.Busy) { worker.VisitChamber.Step(worker, Nest, workers, brood); return; }
            if (worker.Expansion.Busy) { worker.Expansion.Step(worker, Nest, random, workers, Tick); return; }
            if (worker.FoodPatch >= 0) { Collect(worker); return; }
            if (worker.Load > 0) { Deliver(worker); return; }

            if (worker.Position.Y <= Nest.Chamber.Y + 0.25f)
            {
                var young = HungryBrood(worker);
                // Contacts drive task choice. Nurses use the chamber's limited supplies.
                worker.SeekProtein = young != null && protein < 0.95;
                if (young != null && protein >= MinimumMeal && worker.Energy > worker.NursingThreshold)
                {
                    if (worker.Nurse(young, Nest.Chamber, Tick) &&
                        worker.ActionTicks >= 9 && worker.ActionTicks % 9 == 0)
                    {
                        double dose = Math.Min(0.15, protein);
                        protein -= dose;
                        young.Feed(dose);
                        worker.RememberFeeding(young);
                        WorkerFeeds++;
                    }
                    return;
                }

                if (young == null && worker.RemainWithBrood(protein >= MinimumMeal)) return;
                if (young == null && worker.VisitChamber.KnowsNiche && worker.Energy > .46)
                    foreach (var cocoon in brood)
                        if (worker.VisitChamber.Relocate(worker, Nest, cocoon)) return;

                if (!worker.SeekProtein && worker.Age % 3 == 0)
                {
                    int neighbours = 0;
                    bool contact = false;
                    foreach (var other in workers)
                        if (other != worker && Vector3.DistanceSquared(worker.Position, other.Position) < 0.20f &&
                            (!Nest.Rules.RequireOpenPath || SoilFace.Passage(Nest, FoundingNest.GalleryCell(worker.Position),
                                FoundingNest.GalleryCell(other.Position), 0)))
                        {
                            neighbours++;
                            if (Nest.Rules.Passage != null && Vector3.DistanceSquared(worker.Position, other.Position) <= .0225f)
                                contact = true;
                        }
                    worker.Expansion.Consider(worker, Nest, neighbours, random, contact);
                    if (worker.Expansion.Busy) return;
                }
                if (worker.WaitForForagers(workers, Nest, Queen)) return;
                if (!worker.SeekProtein && worker.CanRest && worker.Age % 5 == 0 &&
                    random.NextDouble() < (worker.Age < 800 ? .58 : .25))
                {
                    worker.SeekRest(Nest, random);
                    return;
                }
            }

            Explore(worker);
        }

        private int NearbyWorkers(ColonyAnt worker)
        {
            int contacts = 0;
            foreach (var other in workers)
                if (other != worker && Vector3.DistanceSquared(worker.Position, other.Position) < .07f)
                    contacts++;
            return contacts;
        }

        private void Deliver(ColonyAnt worker)
        {
            if (worker.ClearCarcass(Habitat, Nest.Mouth)) return;
            if (worker.CanOffer && worker.Position.Y < -.12f && worker.Position.Y > Nest.Nursery.Centre.Y + .25f)
                foreach (var other in workers)
                    if (worker.OfferTo(other)) return;

            if (worker.Sugary && worker.Position.Y > 0 && worker.Position.Y <= FoundingNest.Ground + .001f)
                worker.MarkReturn(Trail, Tick, NearbyWorkers(worker));

            // Give at physical contact. The transfer needs a sustained encounter.
            float reach = .164f * (Queen.Size + worker.Size);
            Vector3 meeting = Queen.Position + new Vector3(.84f * reach, .05f, -.543f * reach);
            if (Vector3.DistanceSquared(worker.Position, Queen.Position) < .32f)
            {
                if (Queen.Partner != null) { worker.Act(AntAction.Return); return; }
                foreach (var other in workers)
                    if (other != worker && other.Action == AntAction.Donate)
                    {
                        worker.Act(AntAction.Return);
                        return;
                    }
            }
            if (!Move(worker, meeting)) { worker.Act(AntAction.Return); return; }
            if (worker.Sugary)
            {
                if (QueenAlive && worker.OfferToQueen(Queen)) return;
                worker.KeepDeclinedSugar();
                worker.SeekRest(Nest, random);
                return;
            }
            worker.Act(AntAction.Donate);
            worker.Face(Queen.Position);
            if (Queen.Action == AntAction.Rest) Queen.Face(worker.Position);
            if (worker.ActionTicks < 8 || worker.ActionTicks % 8 != 0) return;
            double capacity = 1.85 - protein;
            if (!QueenAlive || capacity < (worker.PreyLength > 0 ? worker.Load : Math.Min(worker.Load, 0.034)))
            {
                worker.SeekRest(Nest, random);
                return;
            }
            double accepted = worker.Give(capacity);
            if (accepted <= 0) return;
            protein += accepted;
            DeliveredProtein += accepted;
            Donations++;
        }

        private void Explore(ColonyAnt worker)
        {
            worker.Act(AntAction.Explore);
            if (worker.Position.Y < -0.002f)
            {
                worker.LeavingNest = Move(worker, Nest.Mouth);
                return;
            }
            if (worker.Position.Y > 0.09f)
            {
                Move(worker, new Vector3(worker.Position.X, FoundingNest.Ground, worker.Position.Z));
                return;
            }
            bool revisiting = worker.Memory >= 0 && !worker.Avoids(worker.Memory);
            if (worker.LeavingNest)
            {
                worker.LeavingNest = false;
                if (!revisiting)
                {
                    var direction = Trail.Direction(worker.Position, Tick, random);
                    if (direction != Vector3.Zero)
                    {
                        worker.SearchTarget = Nest.Mouth + direction * 2.5f;
                        TrailChoices++;
                    }
                }
            }
            if (worker.LooksForCarrion(Tick) && TryScavenge(worker)) return;
            float stimulus = worker.Energy < 0.48 ? 1f : 0.62f;
            for (int i = 0; i < Habitat.Count; i++)
            {
                if (Vector3.DistanceSquared(worker.Position, SurfaceHabitat.Position(i)) > stimulus * stimulus * 0.32f)
                    continue;
                if (worker.Avoids(i)) continue;
                // A worker at the foot cannot know the yield several centimetres above.
                if (!worker.PreferGroundSearch && Habitat.Patch(i).Moisture > .025)
                {
                    worker.Visit(i, SurfaceFood.Nectar, (worker.Id + Tick / 170) % 2);
                    return;
                }
                worker.AvoidEmptyPatch(i);
            }
            if (revisiting && !worker.Avoids(worker.Memory))
            {
                Move(worker, SurfaceHabitat.Position(worker.Memory) + Vector3.UnitY * FoundingNest.Ground);
                return;
            }
            if (Vector3.DistanceSquared(worker.Position, worker.SearchTarget) < .0081f || worker.ActionTicks % 58 == 0)
            {
                float angle = (float)(random.NextDouble() * Math.PI * 2);
                // The worker samples the verges of the vegetation strip on both sides.
                worker.SearchTarget = Nest.Mouth + new Vector3(3.2f * MathF.Cos(angle), 0, .54f * MathF.Sin(angle));
            }
            Move(worker, worker.SearchTarget);
        }

        private bool TryScavenge(ColonyAnt worker)
        {
            const float reach = 10 * WorldScale.Millimetre;
            float limit = reach * reach;
            int bestPatch = -1, bestSite = -1;
            for (int patch = 0; patch < Habitat.Count; patch++)
            {
                var source = Habitat.Patch(patch);
                var local = worker.Position - SurfaceHabitat.Position(patch);
                for (int site = 0; site < SurfacePatch.FallSites; site++)
                {
                    var fly = source.Fly(site);
                    if (!fly.Available) continue;
                    float distance = Vector3.DistanceSquared(local, fly.FeedingPoint);
                    if (distance > limit) continue;
                    bool occupied = false;
                    foreach (var other in workers)
                        if (other.Food == SurfaceFood.Insect && other.FoodPatch == patch &&
                            other.FoodSite == site && !other.Descending)
                        {
                            occupied = true;
                            break;
                        }
                    if (occupied) continue;
                    bestSite = site;
                    bestPatch = patch;
                    limit = distance;
                }
            }
            if (bestPatch < 0) return false;
            worker.Visit(bestPatch, SurfaceFood.Insect, bestSite);
            return true;
        }

        private void Collect(ColonyAnt worker)
        {
            int index = worker.FoodPatch;
            var patch = Habitat.Patch(index);
            var root = SurfaceHabitat.Position(index);
            if (worker.PlantWalk.Scouting)
            {
                worker.PlantWalk.Scout(worker, root, patch.Plant.Canopy, plantChoices, workers);
                return;
            }
            if (worker.Descending)
            {
                worker.Act(AntAction.Return);
                if (worker.PlantWalk.Climb(worker, root, patch.Plant.Canopy, FoundingNest.Ground,
                    Vector3.Normalize(new Vector3(Nest.Mouth.X - root.X, 0, Nest.Mouth.Z - root.Z)), workers))
                {
                    worker.Dismount();
                    if (worker.Sugary)
                    {
                        SugarReturns++;
                        if (worker.MarkReturn(Trail, Tick, NearbyWorkers(worker))) MarkedReturns++;
                    }
                }
                return;
            }
            if (worker.Food == SurfaceFood.Insect)
            {
                var fly = patch.Fly(worker.FoodSite);
                var remains = root + fly.FeedingPoint;
                // Stay on the near side of the stem and work at the edge with the mandibles.
                var stance = remains - fly.Axis * (.16f * worker.Size);
                if (!Move(worker, stance)) worker.Act(AntAction.Explore);
                else
                {
                    worker.Face(remains);
                    if (worker.Attend(0)) worker.TakeFragment(fly, root, Nest.Mouth);
                }
                return;
            }
            var normal = BroadBean.Flank(worker.FoodSite);
            if (!worker.SupportNormal.HasValue)
            {
                worker.Act(AntAction.Explore);
                var radial = worker.Position - root;
                radial.Y = 0;
                if (radial.LengthSquared() > .00001f) normal = Vector3.Normalize(radial);
                float radius = patch.Plant.Canopy.Radius(FoundingNest.Ground, normal);
                if (Move(worker, root + normal * radius + Vector3.UnitY * FoundingNest.Ground))
                    worker.PlantWalk.Mount(worker, normal, plantChoices);
                return;
            }

            // Inspect the near face only. Never debit a patch-wide sugar pool.
            float reach = .164f * worker.Size;
            float mouth = worker.Position.Y + reach;
            for (int site = worker.NextAphidSite; site < BroadBean.Sites; site += 2)
            {
                var aphid = patch.Plant.Resident(site);
                if (aphid == null || aphid.Honeydew < .035 || aphid.Drop.Y < mouth - .03f ||
                    aphid.Drop.Y > mouth + .22f || !aphid.OnNearFace(worker.SupportNormal.Value)) continue;
                bool occupied = false;
                foreach (var other in workers)
                    if (other != worker && other.FoodPatch == index && other.AttendedId == aphid.Id)
                    {
                        occupied = true;
                        break;
                    }
                if (occupied) continue;
                var perch = Vector3.Normalize(new Vector3(aphid.Drop.X, 0, aphid.Drop.Z));
                bool ready = AtSource(worker, perch, aphid.Drop.Y - reach, aphid.Id);
                if (worker.AttendedId == aphid.Id) aphid.Antennate(Tick, worker.ActionTicks);
                if (ready)
                {
                    if (AphidPredation && worker.Capture(patch.Plant, aphid))
                    {
                        Captures++;
                        return;
                    }
                    worker.Milk(aphid, Tick);
                }
                return;
            }

            // Keep nectar and honeydew separate. Turn around above the last row.
            if (worker.Food == SurfaceFood.Honeydew && worker.Sugary && mouth >= BroadBean.ColonyTop)
            {
                worker.FinishHoneydewVisit();
                return;
            }
            // Only the gland on the current flank is within reach. Yield to a drinking ant.
            if (BroadBean.Node - mouth <= .22f)
                foreach (var other in workers)
                    if (other != worker && other.FoodPatch == index && other.FoodSite == worker.FoodSite &&
                        other.Action == AntAction.Collect && other.Food == SurfaceFood.Nectar &&
                        other.AttendedId == 0 && !other.Descending)
                    {
                        worker.LeaveSource(0);
                        return;
                    }
            AtSource(worker, normal, BroadBean.Node - reach, 0);
            worker.DrinkAt(patch.Plant);
        }

        private bool AtSource(ColonyAnt worker, Vector3 direction, float height, int aphidId)
        {
            var root = SurfaceHabitat.Position(worker.FoodPatch);
            bool there = worker.PlantWalk.Climb(worker, root, Habitat.Patch(worker.FoodPatch).Plant.Canopy,
                height, direction, workers);
            if (there) return worker.Attend(aphidId);
            worker.Act(AntAction.Explore);
            return false;
        }

        private bool Move(ColonyAnt ant, Vector3 target)
        {
            return ant.Walk(Nest, target, ant.Id == Queen.Id ? 0.048f : 0.046f, workers);
        }
    }
}
