using System.Numerics;
using Superorganism.Domain;

namespace Superorganism.Application
{
    public enum Climate { Seasonal, Dry, Moist }

    public sealed class LiveColonySession
    {
        public const int TicksPerSecond = SimulationClock.TicksPerSecond;
        public const int SoilWidth = FoundingNest.Width, SoilLayers = FoundingNest.Layers, SoilMassUnit = FoundingNest.PortionUnit;
        public const int SoilDetail = FoundingNest.Detail;
        public const float SoilSpacing = FoundingNest.Spacing, SliceDepth = FoundingNest.SliceDepth;
        internal const int TicksPerSurfaceDay = SimulationClock.TicksPerSurfaceDay;
        private FoundingColony world;
        public int Seed { get; private set; } = 42;
        // Fixed for a colony's lifetime. A reset keeps it.
        public DiggingBehavior Digging { get; }
        public Climate Climate { get; set; }
        public ThermalRegime Temperature { get; set; }
        public int HeatDeaths => world.HeatDeaths;
        public SurfaceExperiment Surface { get; private set; }
        public int Tick => world.Tick;
        public int Hatched => world.Hatched;
        public int WorkerCount => world.Workers.Count;
        public bool AttendingMiddlePlant
        {
            get
            {
                foreach (var worker in world.Workers)
                    if (worker.FoodPatch == 1 && worker.AttendedId > 0 && worker.ActionTicks == 4) return true;
                return false;
            }
        }
        public int BroodCount => world.Brood.Count;
        public int WorkerExchanges => world.WorkerExchanges;
        public int LastDonorId => world.LastDonorId;
        public double SharedSugar => world.SharedSugar;
        public int TrailChoices => world.TrailChoices;
        public int SugarReturns => world.SugarReturns;
        public int MarkedReturns => world.MarkedReturns;
        public const float TrailSpacing = ForagingTrail.Interval;
        public System.Collections.Generic.IEnumerable<(Vector3 position, float strength)> Trail() => world.Trail.Active(Tick);
        public bool AphidPredation
        {
            get => world.AphidPredation;
            set => world.AphidPredation = value;
        }
        public int Captures => world.Captures;
        public int Donations => world.Donations;
        public int QueenFeeds => world.QueenFeeds;
        public int WorkerFeeds => world.WorkerFeeds;
        public double DeliveredSugar => world.DeliveredSugar;
        public bool DeferringEgg => world.DeferringEgg;
        public double FoodStock => world.FoodStock;
        public double DeliveredProtein => world.DeliveredProtein;
        public double Reserves => world.Reserves;
        public double Energy => world.Queen.Energy;
        public double Hydration => world.Hydration;
        public double QueenSupport => world.Support;
        public bool QueenAlive => world.QueenAlive;
        public bool QueenConserving => world.QueenConserving;
        public bool Opened => world.Nest.OpenedByWorker;
        public bool Sealed => world.Nest.Sealed;
        public bool MaterialBalanced => world.Nest.MaterialBalanced;
        public TerrainHistory Terrain { get; private set; }
        public int SoilRevision => world.Nest.Revision;
        public int SitesProbed => world.SitesProbed;
        public bool SiteChosen => world.Nest.HasSite;
        public Vector3 FoundingFocus => world.Nest.HasSite
            ? new Vector3(world.Nest.X, -world.Nest.ExcavatedDepth, 0) : world.Queen.Position;
        public int RootContacts => world.Nest.RootContacts;
        public int RememberedTurns => world.Nest.RememberedTurns;
        public int RootTurns => world.Nest.RootTurns;
        public Vector3 RootContact => world.Nest.RootContact;
        public int RootGrips => world.Nest.RootGrips;
        public (double density, double grain) SoilTexture(float x, float depth, float z) =>
            world.Nest.Soil.Fabric.Sample(new Vector3(x, -depth, z));
        public double SoilWater(float x, float depth, float z = 0) => world.Nest.Soil.Water(new Vector3(x, -depth, z));
        public void ReadSoilColumn(float x, float z, System.ReadOnlySpan<float> depths,
            System.Span<double> water, System.Span<(double density, double grain)> fabric)
        {
            if (!fabric.IsEmpty) world.Nest.Soil.Fabric.SampleColumn(x, z, depths, fabric);
            var profile = world.Nest.Soil.Profile(x, z);
            for (int i = 0; i < depths.Length; i++) water[i] = profile.At(depths[i]);
        }

        public int DroppedCount => world.Nest.Dropped.Count;
        public Vector3 DroppedPosition(int index) => world.Nest.Dropped[index].Position;
        public int SoilMass(int index) => index < SoilPile ? world.Nest.PortionMass(index)
            : world.Nest.Dropped[index - SoilPile].Mass;
        public (double energy, double haul, int widened, int yields) ExcavationEffort =>
            (world.Nest.DiggingEnergy, world.Nest.LoadedDistance, world.Nest.WidenedSamples, world.Nest.TrafficYields);
        internal (int trips, int empty, int recalls, int arrivals, int recallLoads, int retries, int retryLoads) WorkTrips =>
            (world.Nest.Departures, world.Nest.EmptyTrips, world.Nest.Recalls, world.Nest.Arrivals,
             world.Nest.RecallLoads, world.Nest.Retries, world.Nest.RetryLoads);
        public int ExpansionCuts => world.Nest.ExpansionCuts;
        public int SoilPile => world.Nest.Pile;
        public Vector3 PilePosition => world.Nest.Spoil;
        public Vector3 Chamber => world.Nest.Chamber;

        public LiveColonySession(int seed = 42, DiggingBehavior digging = DiggingBehavior.Established)
        {
            Digging = digging;
            Reset(seed);
        }

        internal LiveColonySession Fork()
        {
            var copy = (LiveColonySession)MemberwiseClone();
            copy.world = world.Fork();
            copy.Terrain = new TerrainHistory(copy.world.Nest);
            copy.Surface = new SurfaceExperiment(copy.world);
            return copy;
        }

        internal int WallSamples => world.Nest.WallSamples;
        public int OpenSamples => world.Nest.OpenSamples;
        public int RemovedSamples => world.Nest.RemovedSamples;
        public int DiggingWorkers => CountWorkers(w => w.Action == AntAction.Dig);
        private int CountWorkers(System.Predicate<ColonyAnt> matches)
        {
            int count = 0;
            foreach (var worker in world.Workers)
                if (matches(worker)) count++;
            return count;
        }

        internal bool Reached(ExperimentStart start) => start switch
        {
            ExperimentStart.Founding => Tick == 0,
            ExperimentStart.FirstGeneration => CountWorkers(w => w.Active) >= 4,
            ExperimentStart.Excavation => Opened && ExpansionCuts == 0 && CountWorkers(w => w.Expansion.Busy) > 0,
            ExperimentStart.Small => WorkerCount >= 20,
            ExperimentStart.Growing => WorkerCount >= 50,
            _ => throw new System.ArgumentOutOfRangeException(nameof(start))
        };

        public void Reset(int seed)
        {
            Seed = seed;
            world = new FoundingColony(seed, ExcavationSettings.For(Digging)) { AphidPredation = world?.AphidPredation ?? false };
            Terrain = new TerrainHistory(world.Nest);
            Surface = new SurfaceExperiment(world);
        }

        public void Step()
        {
            double rain = Climate switch
            {
                Climate.Dry => 0,
                Climate.Moist => 0.37,
                _ => Surface.Day % 3 == 0 ? 0 : 0.46
            };
            world.Step(Temperature, rain);
        }

        internal void SetExcavationRules(ExcavationRules rules) => world.Nest.SetExcavationRules(rules);

        public void RemoveWorkers() => world.RemoveWorkers();
        public void RemoveCarrier(int broodId) => world.RemoveCarrier(broodId);
        public System.Collections.Generic.IEnumerable<(int x, int row, int first, int last)> AirRuns(
            int top = 0, int bottom = SoilLayers - 1) => Terrain.AirRuns(top, bottom);
        public bool IsAir(int x, int layer, int z) => world.Nest.IsOpen(new FoundingNest.Cell(x, layer, z));

        public AntView Queen() => ReadAnt(world.Queen);
        public int QueenDonorId => world.Queen.Partner?.Id ?? 0;
        public AntView Worker(int index) => ReadAnt(world.Workers[index]);
        public bool TryShaftPartner(int index, out AntView partner)
        {
            var other = world.Workers[index].Partner;
            if (other == null || other == world.Queen)
            {
                partner = default;
                return false;
            }
            partner = ReadAnt(other);
            return true;
        }

        public int AttendantOf(int broodId)
        {
            foreach (var ant in world.Workers)
                if (ant.RestingBy == broodId) return ant.Id;
            return 0;
        }

        public BroodView Young(int index)
        {
            var young = world.Brood[index];
            return new BroodView(young.Id, young.Position, young.Stage, young.Length, young.CarrierId,
                young.Progress, young.EmergenceEnergy, young.Displaced, young.Crosswise, young.Upright, young.InNiche, young.Yaw, young.Visitor(Tick), young.Fullness);
        }

        private AntView ReadAnt(ColonyAnt ant) => new(ant.Id, ant.Position, ant.Heading, ant.Size,
            ant.Travel, ant.Action, ant.ActionTicks, ant.Load, ant.Food, world.SoilLoad(ant), ant.Active, ant.Moving, ant.Contact, ant.Expansion.Busy || ant.VisitChamber.Busy, ant.SupportNormal, ant.AttendedId, ant.FoodPatch, ant.NextAphidSite - 2, ant.PreyLength,
            ant.Pigmentation, (float)ant.CropFraction, (float)ant.Energy, ant.Donating ? ant.Partner.Id : 0,
            ant.PlantWalk.Leaf, ant.PlantWalk.OnPetiole, ant.PlantWalk.BladeProgress, ant.PlantWalk.Underside, ant.NursingPoint, ant.ClosingJaws);

        public readonly struct AntView
        {
            public readonly int Id, ActionTicks;
            public readonly Vector3 Position, Heading;
            public readonly float Size, Travel, PreyLength, Pigmentation;
            public readonly AntAction Action;
            public readonly double Load;
            public readonly float CropFraction, Energy;
            public readonly int RecipientId;
            public readonly int Leaf;
            public readonly bool OnPetiole;
            public readonly bool Underside;
            public readonly float BladeProgress;
            public readonly SurfaceFood Food;
            public readonly bool Hardened, Moving, InPassage, ClosingJaws;
            public readonly Vector3? Contact, SupportNormal, NursingPoint;
            public readonly int AttendedId, FoodPatch, PreviousSite;
            public readonly int Mass;
            public bool Soil => Mass > 0;
            public AntView(int id, Vector3 position, Vector3 heading, float size, float travel, AntAction action,
                int actionTicks, double load, SurfaceFood food, int soil, bool hardened, bool moving, Vector3? contact, bool inPassage, Vector3? normal, int attended, int foodPatch, int previousSite, float preyLength, float pigmentation,
                float cropFraction, float energy, int recipientId, int leaf, bool onPetiole, float bladeProgress, bool underside, Vector3? nursingPoint, bool closingJaws)
            {
                ClosingJaws = closingJaws;
                (Id, Position, Heading, Size, Travel, Action, ActionTicks, Load, Food, Mass, Hardened, Moving, Contact, InPassage, SupportNormal, AttendedId, FoodPatch, PreviousSite, PreyLength, Pigmentation, CropFraction, Energy, RecipientId) =
                    (id, position, heading, size, travel, action, actionTicks, load, food, soil, hardened, moving, contact, inPassage, normal, attended, foodPatch, previousSite, preyLength, pigmentation, cropFraction, energy, recipientId);
                (Leaf, OnPetiole, BladeProgress) = (leaf, onPetiole, bladeProgress);
                Underside = underside;
                NursingPoint = nursingPoint;
            }
        }

        public readonly struct BroodView
        {
            public readonly int Id, CarrierId, Visitor;
            public readonly Vector3 Position;
            public readonly BroodStage Stage;
            public readonly float Length, Progress, Fullness;
            public readonly double Provisioning;
            public readonly bool Displaced, Crosswise, Upright, InNiche;
            public readonly float Yaw;
            public BroodView(int id, Vector3 position, BroodStage stage, float length, int carrierId,
                float progress, double provisioning, bool displaced, bool crosswise, bool upright, bool inNiche, float yaw, int visitor, float fullness) =>
                (Id, Position, Stage, Length, CarrierId, Progress, Provisioning, Displaced, Crosswise, Upright, InNiche, Yaw, Visitor, Fullness) =
                (id, position, stage, length, carrierId, progress, provisioning, displaced, crosswise, upright, inNiche, yaw, visitor, fullness);
        }
    }
}
