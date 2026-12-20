using System;
using System.Collections.Generic;
using System.Numerics;

namespace Superorganism.Domain
{
    public enum AntAction { SearchSite, Dig, CarrySoil, Seal, Lay, Care, Rest, Harden, Open, Explore, Collect, Return, Donate, Share, CarryBrood, InspectRoot }

    internal sealed class ColonyAnt
    {
        internal ColonyAnt Copy() => (ColonyAnt)MemberwiseClone();

        internal void Reconnect(Func<ColonyAnt, ColonyAnt> ant, Func<Brood, Brood> young,
            Dictionary<SoilFace, SoilFace> faces)
        {
            Partner = ant(Partner);
            nursing = young(nursing);
            attended = young(attended);
            VisitChamber = VisitChamber.Copy(young);
            Expansion = Expansion.Copy(faces);
            PlantWalk = PlantWalk.Copy();
        }

        public int Id { get; }
        public NestExpansion Expansion { get; private set; } = new();
        public ChamberVisit VisitChamber { get; private set; } = new();
        public PlantWalk PlantWalk { get; private set; } = new();
        private int nextRest;
        public bool CanRest => Energy > .42 && Age >= nextRest;
        public void SeekRest(FoundingNest nest, Random random)
        {
            nextRest = Age + 600;
            VisitChamber.Start(this, nest, random);
        }

        public ColonyAnt Partner { get; private set; }
        private int lastExchange, lastSip, nextOffer = 90;
        private double sipVolume;
        private const int ContactTicks = 4, Sips = 4;
        private const double Satisfied = .73;
        private const double ReturnEnergy = .46;
        private const double GutPassagePerTick = .0035;
        private double energyTarget = ReturnEnergy;
        public double Capacity => .34 * Size;
        public double AvailableFor(SurfaceFood kind) => Load > 0 && Food != kind ? 0 : Capacity - Load;
        public double CropFraction => Sugary ? Load / Capacity : 0;
        public bool Donating => Partner != null && sipVolume > 0;
        public bool Sugary => Load > 0 && Food != SurfaceFood.Insect;
        public bool CanOffer => Sugary && Load > .065 && Energy > .30 && Age >= nextOffer &&
            energyTarget == ReturnEnergy;

        public bool OfferTo(ColonyAnt hungry)
        {
            if (!CanOffer || Partner != null || hungry.Partner != null || hungry.Energy >= Satisfied ||
                !hungry.Active || hungry.Load > 0 || hungry.Action != AntAction.Explore ||
                hungry.FoodPatch >= 0 || hungry.Expansion.Busy || hungry.VisitChamber.Busy) return false;
            var gap = Position - hungry.Position;
            float reach = .164f * (Size + hungry.Size);
            if (gap.Y <= 0 || Math.Abs(gap.Length() - reach) > .046f) return false;
            BeginExchange(hungry, Load * .46);
            Heading = -Vector3.Normalize(gap);
            hungry.Heading = -Heading;
            return true;
        }

        public bool OfferToQueen(ColonyAnt queen)
        {
            if (Id == 1 || queen.Id != 1 || !Sugary || energyTarget != ReturnEnergy ||
                Partner != null || queen.Partner != null || queen.Action != AntAction.Rest ||
                queen.AvailableFor(Food) < Math.Min(Load, .034)) return false;
            float reach = .164f * (Size + queen.Size);
            if (Math.Abs(Vector3.Distance(Position, queen.Position) - reach) > .025f) return false;
            BeginExchange(queen, Math.Min(Load, queen.AvailableFor(Food)));
            Face(queen.Position);
            queen.Face(Position);
            return true;
        }

        private void BeginExchange(ColonyAnt receiver, double ration)
        {
            Partner = receiver;
            receiver.Partner = this;
            nextOffer = Age + 90;
            lastExchange = Age;
            lastSip = Age;
            sipVolume = ration / Sips;
            Act(AntAction.Share);
            receiver.Act(AntAction.Share);
        }

        public double Share(out bool started)
        {
            started = false;
            if (Partner == null) return 0;
            Act(AntAction.Share);
            // Only the donor advances flow. Never debit twice for the same tick.
            if (!Donating || Age <= lastExchange + ContactTicks || lastSip == Age) return 0;
            bool last = Age >= lastExchange + ContactTicks + Sips;
            double portion = last && Load <= sipVolume + 1e-12 ? Load : sipVolume;
            double dose = Give(Math.Min(portion, Partner.AvailableFor(Food)));
            started = dose > 0 && lastSip == lastExchange;
            lastSip = Age;
            Partner.Receive(Food, dose);
            if (last || Partner.Load >= Partner.Capacity || Load <= 0)
                EndExchange();
            return dose;
        }

        public void EndExchange()
        {
            if (Partner == null) return;
            // Both partners may break contact. Only the receiver draws on the new ration.
            var receiver = Donating ? Partner : this;
            if (receiver.Id != 1 && receiver.Sugary) receiver.energyTarget = Satisfied;
            receiver.nextOffer = Math.Max(receiver.nextOffer, receiver.Age + ContactTicks);
            sipVolume = Partner.sipVolume = 0;
            Partner.Partner = null;
            Partner = null;
        }

        public Vector3? Contact { get; private set; }
        public bool ClosingJaws { get; private set; }
        public void CloseJaws() => ClosingJaws = true;

        public void FaceSoil(Vector3 target)
        {
            Vector3 delta = target - Position;
            if (delta.LengthSquared() < 0.000001f) return;
            Contact = target;
            Vector3 aim = Vector3.Normalize(delta);
            Heading = Vector3.Dot(aim, Heading) > 0.4f ?
                Vector3.Normalize(Vector3.Lerp(Heading, aim, 0.35f)) : aim;
        }

        public void PayForDigging(double fraction) => SpendEnergy(0.025 * Size * fraction);

        public void SpendEnergy(double amount)
        {
            if (!(amount >= 0) || double.IsInfinity(amount)) throw new ArgumentOutOfRangeException(nameof(amount));
            Energy = Math.Max(0, Energy - amount);
        }

        // Avoid committing to another egg when the incoming liquid no
        // longer covers maintenance and stored tissue is depleted.
        private const double ShelteredCost = .00055;
        private const double RestCost = .000032;
        public bool NeedsRecovery(double availableFat) =>
            availableFat <= 0 && Energy < ReturnEnergy && !Sugary;
        private const double EggCost = .046;
        public bool CanInvestInEgg(double availableFat, int interval) =>
            Energy >= .20 && Energy + availableFat >= .60 + EggCost + interval * ShelteredCost;

        public void InvestInEgg() => SpendEnergy(EggCost);

        public double MetabolizeQueen(bool sheltered, double availableFat)
        {
            if (!(availableFat >= 0)) throw new ArgumentOutOfRangeException(nameof(availableFat));
            // Quiet, fasting queens still pay for maintenance. Approximate
            // their resting demand by worker cost scaled by body volume.
            bool conserving = sheltered && Action == AntAction.Rest && NeedsRecovery(availableFat);
            SpendEnergy(conserving ? RestCost * Size * Size * Size : sheltered ? ShelteredCost : .00105);
            // Draw slowly on stored liquid before mobilising tissue.
            Sip(.90);
            double release = Math.Min(Math.Min(availableFat, .0028), Math.Max(0, .60 - Energy));
            Energy += release;
            return release;
        }
        public float Size { get; }
        public Vector3 Position { get; private set; }
        public Vector3 Heading { get; private set; } = Vector3.UnitX;
        public float Travel { get; private set; }
        public AntAction Action { get; private set; }
        public int ActionTicks { get; private set; }
        public int FoodPatch { get; private set; } = -1;
        public int FoodSite { get; private set; }
        public int NextAphidSite { get; private set; }
        public bool Descending { get; private set; }
        public int AttendedId { get; private set; }
        public Vector3? SupportNormal { get; private set; }

        public void Visit(int patch, SurfaceFood kind, int site)
        {
            FoodPatch = patch;
            Food = kind;
            FoodSite = NextAphidSite = site;
        }

        public void Cling(Vector3 normal) => SupportNormal = normal;

        public bool Attend(int aphidId)
        {
            if (AttendedId != aphidId) ActionTicks = 0;
            AttendedId = aphidId;
            Act(AntAction.Collect);
            return ActionTicks >= ContactTicks + Sips;
        }

        public void DrinkAt(BroadBean plant)
        {
            if (Descending || FoodPatch != plant.Id || Food != SurfaceFood.Nectar ||
                !SupportNormal.HasValue || AttendedId != 0 || Action != AntAction.Collect ||
                ActionTicks <= ContactTicks || lastSip == Age) return;
            lastSip = Age;
            double limit = Math.Min(AvailableFor(Food), Capacity / Sips);
            Receive(Food, plant.DrinkNectar(FoodSite, limit));
            if (ActionTicks < ContactTicks + Sips) return;
            if (Load > 0) Memory = FoodPatch;
            else AvoidEmptyPatch(FoodPatch);
            Descending = true;
        }

        public float PreyLength { get; private set; }

        public bool Capture(BroadBean host, BlackBeanAphid aphid)
        {
            // Experimental response to a remembered protein shortage. Most contacts
            // still yield sugar, and immature aphids are left on the host.
            if (!SeekProtein || !aphid.Adult || Energy <= .55 || !SupportNormal.HasValue ||
                FoodPatch != host.Id || (Id + aphid.Id + Age / 120) % 5 != 0 ||
                Action != AntAction.Collect || ActionTicks < 8 || Load > 0 || AttendedId != aphid.Id ||
                aphid.Protein > Size * .34 || !host.RemoveAphid(aphid)) return false;
            Food = SurfaceFood.Insect;
            PreyLength = aphid.Length;
            LeaveSource(aphid.Protein);
            return true;
        }

        public void Milk(BlackBeanAphid aphid, int tick)
        {
            if (Descending || !SupportNormal.HasValue || AttendedId != aphid.Id ||
                Action != AntAction.Collect || ActionTicks < 8 || aphid.Site < NextAphidSite ||
                aphid.Site % 2 != FoodSite || (Load > 0 && Food != SurfaceFood.Honeydew)) return;
            double dose = aphid.Drink(Capacity - Load, tick);
            if (dose <= 0) return;
            Receive(SurfaceFood.Honeydew, dose);
            Memory = FoodPatch;
            AttendedId = 0;
            NextAphidSite = aphid.Site + 2;
            // Keep climbing this flank for another drop unless satisfied or tired.
            if (CropFraction >= .62 + .04 * (Id % 6) || Energy < ReturnEnergy || NextAphidSite >= BroadBean.Sites)
                FinishHoneydewVisit();
        }

        public void FinishHoneydewVisit()
        {
            if (!Sugary || Food != SurfaceFood.Honeydew || !SupportNormal.HasValue || Descending) return;
            Descending = true;
        }

        private int backingSteps;
        private Vector3? flank;
        private Vector3? farEnd;

        public void TakeFragment(FallenFly fly, Vector3 root, Vector3 home)
        {
            if (Food != SurfaceFood.Insect || Load > 0 || FoodPatch < 0 ||
                Vector3.Distance(Position + Heading * (.16f * Size), root + fly.FeedingPoint) > .005f) return;
            LeaveSource(fly.Take(Capacity));
            if (Load <= 0) return;
            backingSteps = 3;
            // A direct turn towards the head would swing the load through the abdomen.
            Vector3 direction = home - Position;
            if (Vector3.Dot(direction, fly.Axis) <= .2f * direction.Length()) return;
            var side = new Vector3(-fly.Axis.Z, 0, fly.Axis.X);
            if (Vector3.Dot(side, direction) < 0) side = -side;
            var edge = root + fly.Offset + side * (.14f + .08f * Size);
            flank = edge - fly.Axis * .32f;
            if (Vector3.Dot(home - edge, fly.Axis) > 0) farEnd = edge + fly.Axis * .24f;
        }

        public bool ClearCarcass(SurfaceHabitat habitat, Vector3 home)
        {
            if (Food != SurfaceFood.Insect || Math.Abs(Position.Y - FoundingNest.Ground) > .0001f) return false;
            if (backingSteps == 0 && !flank.HasValue) flank = habitat.PassLitter(Position, home);
            if (backingSteps > 0)
            {
                backingSteps--;
                Position -= Heading * .035f;
                Travel += .035f;
                Moving = true;
            }
            else if (flank.HasValue)
            {
                if (Move(flank.Value, .046f)) { flank = farEnd; farEnd = null; }
            }
            else return false;
            Act(AntAction.Return);
            return true;
        }

        public void LeaveSource(double amount)
        {
            AttendedId = 0;
            if (amount > 0)
            {
                Memory = FoodPatch;
                Receive(Food, amount);
            }
            else AvoidEmptyPatch(FoodPatch);
            if (SupportNormal.HasValue) Descending = true;
            else FoodPatch = -1;
        }

        public void Dismount()
        {
            lastMark = null;
            SupportNormal = null;
            Descending = false;
            FoodPatch = -1;
        }

        // A stable individual acceptance threshold, independent of the order of visits.
        private double RecruitmentThreshold => .25 + (Id * 37 % 101) * .005;
        private (int x, int z)? lastMark;

        public bool MarkReturn(ForagingTrail trail, int tick, int contacts)
        {
            var cell = ForagingTrail.Index(Position);
            if (CropFraction < RecruitmentThreshold ||
                cell == lastMark || SupportNormal.HasValue) return false;
            trail.Mark(Position, tick, contacts);
            lastMark = cell;
            return true;
        }
        public SurfaceFood Food { get; set; }
        public double Load { get; private set; }
        public double Energy { get; private set; }
        public int Age { get; private set; }
        public bool Moving { get; private set; }
        private Brood nursing;
        private Brood attended;
        public int RestingBy => Action == AntAction.Rest ? attended?.Id ?? 0 : 0;
        private int attendingUntil;
        public void RememberFeeding(Brood larva)
        {
            attended = larva;
            attendingUntil = Age + Math.Max(0, 76 - Age / 32);
        }

        public bool RemainWithBrood(bool foodAvailable)
        {
            if (attended == null) return false;
            if (Age >= attendingUntil || !foodAvailable || Energy <= NursingThreshold ||
                attended.FoodDeficit == 0 || attended.Lost ||
                Vector3.DistanceSquared(attended.Position, Position) > .3f)
            {
                attended = null;
                return false;
            }
            Act(AntAction.Rest);
            Face(attended.Mouth);
            return true;
        }

        public bool Tending(Brood larva) => nursing == larva;
        public Vector3? NursingPoint => Action == AntAction.Care && !Moving ? nursing?.Mouth : null;

        public void BeginStep() { Moving = false; Contact = null; ClosingJaws = false; }

        public bool Nurse(Brood larva, Vector3 chamber, int tick)
        {
            if (!larva.Approach(Id, tick)) return false;
            // Brace on the inward side of the clutch with the jaws at the raised tip.
            Vector3 mouth = larva.Mouth;
            Vector3 facing = new(mouth.X >= chamber.X ? .8f : -.8f, 0, mouth.Z < -.125f ? -.6f : .6f);
            Vector3 stance = mouth - .164f * Size * facing;
            Act(AntAction.Care);
            if (nursing != larva) ActionTicks = 0;
            nursing = larva;
            if (Vector3.DistanceSquared(Position, stance) > .009f * .009f)
            {
                Move(stance, .043f);
                ActionTicks = 0;
                return false;
            }
            Face(mouth);
            return ActionTicks >= 5;
        }

        public void Face(Vector3 target)
        {
            Vector3 delta = target - Position;
            delta.Y = 0;
            if (delta.LengthSquared() > 0.0001f) Heading = Vector3.Normalize(delta);
        }
        public bool Active => Age >= 36;
        // A foundress is already pigmented. Workers continue tanning after becoming mobile.
        public float Pigmentation => Id == 1 ? 1f : Math.Min(1f, Age / 720f);
        // A recent encounter with a laden nestmate lets a callow stay near
        // the brood. Without new deliveries even a young worker can set out.
        private int provisionedUntil;
        public bool WaitForForagers(IReadOnlyList<ColonyAnt> neighbours, FoundingNest nest, ColonyAnt queen)
        {
            if (Age >= 600 + Id % 5 * 60 || Memory >= 0 || Energy < .42) return false;
            if (Age % 8 == 0)
                foreach (var other in neighbours)
                    if (other != this && other.Load > .03 &&
                        Vector3.DistanceSquared(Position, other.Position) < .20f)
                    {
                        provisionedUntil = Age + 216;
                        break;
                    }
            if (Age >= 120 + Id % 5 * 20 && Age >= provisionedUntil) return false;
            SettleNearBrood(nest, neighbours, queen);
            return true;
        }

        private Vector3? restingSpot;

        private void SettleNearBrood(FoundingNest nest, IReadOnlyList<ColonyAnt> neighbours, ColonyAnt queen)
        {
            // Leave the central track only after close contact. Once clear, stay put.
            var destination = restingSpot;
            if (!destination.HasValue && Math.Abs(Position.Z) <= .06f && Math.Abs(Position.X - nest.X) <= .13f &&
                (Action != AntAction.Rest || (ActionTicks + 1) % 8 == 0) && Clearance(Position) < .12f)
            {
                float best = .12f;
                int preferred = Id % 2 == 0 ? 1 : -1;
                for (int i = 0; i < 2; i++)
                {
                    int side = i == 0 ? preferred : -preferred;
                    var target = new Vector3(Position.X, Position.Y, side * .19f);
                    float space = Clearance(target);
                    if (space <= best || !nest.HasFlank(Position, side, Size)) continue;
                    destination = target;
                    best = space;
                }
            }
            if (destination is not Vector3 spot || Clearance(spot) < .09f)
            {
                Act(AntAction.Rest);
                return;
            }
            Act(AntAction.Explore);
            if (!Move(spot, .032f)) restingSpot = spot;
            else Face(Position + (Id % 2 == 0 ? Vector3.UnitX : -Vector3.UnitX));

            float Clearance(Vector3 point)
            {
                float gap = Math.Min(.24f, Vector3.Distance(point, queen.Position) - .055f);
                foreach (var other in neighbours)
                    if (other != this) gap = Math.Min(gap, Vector3.Distance(point, other.Position));
                return gap;
            }
        }

        public int Memory { get; set; } = -1;
        private int emptyPatch = -1, avoidUntil;
        public bool Avoids(int patch) => patch == emptyPatch && Age < avoidUntil;
        public bool LeavingNest { get; set; }
        public void AvoidEmptyPatch(int patch)
        {
            emptyPatch = patch;
            avoidUntil = Age + 280;
            SearchTarget = new Vector3(Position.X < 0 ? 2.8f : -2.2f, FoundingNest.Ground, -Position.Z);
        }
        public Vector3 SearchTarget { get; set; }
        public bool SeekProtein { get; set; }
        // Briefly search beyond a stem for prey before accepting a sugar detour.
        public bool PreferGroundSearch => SeekProtein && Energy >= .48 && ActionTicks <= 120;
        public bool LooksForCarrion(int tick) => Energy > .39 && (SeekProtein || (Id + tick / 95) % 5 == 0);
        public double NursingThreshold => 0.26 + (Id % 5) * 0.10;

        public ColonyAnt(int id, Vector3 position, float size, double energy = 1)
        {
            if (!(energy > 0 && energy <= 1)) throw new ArgumentOutOfRangeException(nameof(energy));
            Energy = energy;
            (Id, Position, Size) = (id, position, size);
            SearchTarget = new Vector3(position.X, FoundingNest.Ground, position.Z);
        }

        public void Act(AntAction action)
        {
            if (action != AntAction.Care) nursing = null;
            restingSpot = null;
            if (action != AntAction.Rest) attended = null;
            if (action != AntAction.Collect) AttendedId = 0;
            ActionTicks = Action == action ? ActionTicks + 1 : 0;
            Action = action;
        }

        // Feel nearby traffic within the founding shaft. A passing pair keeps
        // to opposite flanks while its bodies overlap along the shaft axis.
        public bool Walk(FoundingNest nest, Vector3 target, float stride, IReadOnlyList<ColonyAnt> traffic)
        {
            if (Id != 1 && nest.OpenedByWorker && traffic != null &&
                Position.Y < -stride && Position.Y > FoundingNest.ShaftBottom && Math.Abs(Position.X - nest.X) < .1f &&
                (target.Y >= 0 || target.Y < FoundingNest.ShaftBottom))
            {
                int direction = target.Y >= 0 ? 1 : -1;
                float contact = 0;
                foreach (var other in traffic)
                {
                    if (other == this) continue;
                    var gap = other.Position - Position;
                    float ahead = gap.Y * direction;
                    if (ahead < -.32f || ahead > .48f || gap.LengthSquared() > .245f) continue;
                    if (other.Partner != null || other.Heading.Y * direction < 0)
                    {
                        contact = Math.Max(contact, Math.Clamp((.46f - Math.Abs(ahead)) / .22f, 0, 1));
                        continue;
                    }
                    if (ahead > 0 && ahead < .145f * (Size + other.Size) &&
                        gap.X * gap.X + gap.Z * gap.Z < .009f)
                        stride = Math.Min(stride, Math.Max(.022f, ahead * .20f));
                }
                float y = Position.Y + direction * stride;
                contact *= Math.Clamp(Math.Min(-y, y - FoundingNest.ShaftBottom) / .24f, 0, 1);
                float flank = direction * contact;
                float x = nest.ShaftOffset(y, Size, flank);
                var aim = nest.ShaftAxis(y) + new Vector3(x, 0, flank * .035f);
                // Limit the transverse step so forward progress survives dense traffic.
                var delta = aim - Position;
                delta.X = Math.Clamp(delta.X, -stride * .38f, stride * .38f);
                delta.Z = Math.Clamp(delta.Z, -stride * .32f, stride * .32f);
                Move(Position + delta, stride);
                return false;
            }
            Move(nest.NextLeg(Position, target), stride);
            return Vector3.DistanceSquared(Position, target) < .00001f;
        }

        public bool Move(Vector3 target, float distance)
        {
            Vector3 delta = target - Position;
            float remaining = delta.Length();
            if (remaining < 0.00001f) return true;
            Vector3 heading = delta / remaining;
            Vector3 eased = Vector3.Lerp(Heading, heading, 0.42f);
            Heading = SupportNormal.HasValue || eased.LengthSquared() < 0.05f ? heading : Vector3.Normalize(eased);
            var step = Math.Min(remaining, distance);
            Position += heading * step;
            Travel += step;
            Moving = true;
            return remaining <= distance;
        }

        // Added adult hazard in the heat experiment only. Sampling a dedicated
        // stream keeps unrelated behavioural draws independent of exposure.
        public bool SuccumbsToHeat(ThermalRegime temperature, Random exposure) =>
            temperature == ThermalRegime.Hot && exposure.NextDouble() < 1.0 / 48000;

        public void Metabolize()
        {
            Age++;
            // Draw on the crop as the forager travels. Leave a contact ration intact.
            if (Sugary && Partner == null && (Descending || FoodPatch < 0))
                Sip(energyTarget);
            double cost = Action == AntAction.Rest || Action == AntAction.Harden ? RestCost :
                Moving ? .000112 : .000064;
            SpendEnergy(cost);
        }
        public void Receive(SurfaceFood kind, double amount)
        {
            if (!(amount >= 0 && amount <= Capacity - Load) || (Load > 0 && Food != kind))
                throw new ArgumentOutOfRangeException(nameof(amount));
            Food = kind;
            Load += amount;
        }
        public double Give(double capacity)
        {
            double amount = Math.Min(Load, Math.Max(0, capacity));
            Load -= amount;
            if (Load == 0)
            {
                PreyLength = 0;
                energyTarget = ReturnEnergy;
            }
            return amount;
        }
        public void KeepDeclinedSugar()
        {
            if (Sugary && Partner == null && Energy < .82) energyTarget = .82;
        }

        private void Sip(double target)
        {
            if (!Sugary) return;
            double demand = Math.Max(0, (target - Energy) / .8);
            Energy += Give(Math.Min(GutPassagePerTick, demand)) * .8;
            if (demand <= GutPassagePerTick) energyTarget = ReturnEnergy;
        }
    }
}
