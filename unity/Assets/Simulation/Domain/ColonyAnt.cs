using System;
using System.Numerics;

namespace Superorganism.Domain
{
    internal enum AntAction { SearchSite, Dig, CarrySoil, Seal, Lay, Care, Rest, Harden, Open, Explore, Collect, Return, Donate }

    internal sealed class ColonyAnt
    {
        public int Id { get; }
        public NestExpansion Expansion { get; } = new();
        public Vector3? Contact { get; private set; }

        public void FaceSoil(Vector3 target)
        {
            Vector3 delta = target - Position;
            if (delta.LengthSquared() < 0.000001f) return;
            Contact = target;
            Vector3 aim = Vector3.Normalize(delta);
            Heading = Vector3.Dot(aim, Heading) > 0.4f ?
                Vector3.Normalize(Vector3.Lerp(Heading, aim, 0.35f)) : aim;
        }

        public void PayForDigging(double fraction) => Energy = Math.Max(0, Energy - 0.025 * Size * fraction);
        public float Size { get; }
        public Vector3 Position { get; private set; }
        public Vector3 Heading { get; private set; } = Vector3.UnitX;
        public float Travel { get; private set; }
        public AntAction Action { get; private set; }
        public int ActionTicks { get; private set; }
        public int FoodPatch { get; private set; } = -1;
        public int StemSide { get; private set; }
        public bool Descending { get; private set; }
        public int AttendedId { get; private set; }
        public Vector3? SupportNormal { get; private set; }

        public void Visit(int patch, SurfaceFood kind, int side)
        {
            FoodPatch = patch;
            Food = kind;
            StemSide = side;
        }

        public void Cling(Vector3 normal) => SupportNormal = normal;

        public bool Attend(int aphidId)
        {
            if (AttendedId != aphidId) ActionTicks = 0;
            AttendedId = aphidId;
            Act(AntAction.Collect);
            return ActionTicks >= 8;
        }

        public void LeaveSource(double amount)
        {
            AttendedId = 0;
            if (amount > 0)
            {
                Memory = FoodPatch;
                Receive(Food, amount);
                Sip();
            }
            else MemoryPause = 80;
            if (SupportNormal.HasValue) Descending = true;
            else FoodPatch = -1;
        }

        public void Dismount()
        {
            SupportNormal = null;
            Descending = false;
            FoodPatch = -1;
        }
        public SurfaceFood Food { get; set; }
        public double Load { get; private set; }
        public double Energy { get; private set; } = 1;
        public int Age { get; private set; }
        public bool Moving { get; private set; }
        public void BeginStep() { Moving = false; Contact = null; }

        public void Face(Vector3 target)
        {
            Vector3 delta = target - Position;
            delta.Y = 0;
            if (delta.LengthSquared() > 0.0001f) Heading = Vector3.Normalize(delta);
        }
        public bool Active => Age >= 36;
        public int Memory { get; set; } = -1;
        public int MemoryPause { get; set; }
        public float SearchX { get; set; }
        public bool SeekProtein { get; set; }
        public double NursingThreshold => 0.26 + (Id % 5) * 0.10;

        public ColonyAnt(int id, Vector3 position, float size)
        {
            (Id, Position, Size) = (id, position, size);
            SearchX = position.X;
        }

        public void Act(AntAction action)
        {
            if (action != AntAction.Collect) AttendedId = 0;
            ActionTicks = Action == action ? ActionTicks + 1 : 0;
            Action = action;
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

        public void Metabolize() { Age++; Energy = Math.Max(0, Energy - 0.00017); }
        public void Receive(SurfaceFood kind, double amount) { Food = kind; Load = amount; }
        public double Give(double capacity)
        {
            double amount = Math.Min(Load, Math.Max(0, capacity));
            Load -= amount;
            return amount;
        }
        public void Sip()
        {
            if (Food == SurfaceFood.Insect || Load <= 0) return;
            double amount = Math.Min(Load, Math.Max(0, (0.72 - Energy) / 0.8));
            Energy += amount * 0.8;
            Load -= amount;
        }
    }
}
