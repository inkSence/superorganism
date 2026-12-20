using System;
using static Superorganism.Domain.FoundingNest;

namespace Superorganism.Domain
{
    // Inclusive sample bounds. A change can cover a grip, a seal or a reopened plug.
    internal readonly struct TerrainRegion
    {
        public Cell Min { get; }
        public Cell Max { get; }
        private TerrainRegion(Cell min, Cell max) => (Min, Max) = (min, max);
        public TerrainRegion(Cell cell) : this(cell, cell) { }

        public TerrainRegion Include(Cell cell) => new(
            new Cell(Math.Min(Min.X, cell.X), Math.Min(Min.Layer, cell.Layer), Math.Min(Min.Z, cell.Z)),
            new Cell(Math.Max(Max.X, cell.X), Math.Max(Max.Layer, cell.Layer), Math.Max(Max.Z, cell.Z)));

        public TerrainRegion Union(TerrainRegion other) => Include(other.Min).Include(other.Max);
    }

    internal readonly struct TerrainChange
    {
        public int Revision { get; }
        public TerrainRegion Region { get; }
        public TerrainChange(int revision, TerrainRegion region) => (Revision, Region) = (revision, region);
    }
}
