using System;
using System.Collections.Generic;
using Superorganism.Application;
using static Superorganism.Application.LiveColonySession;

namespace Superorganism.Presentation
{
    // Each height contributes intervals to the overhead map. Subtract the old
    // endpoints before replacing a changed row, preserving overlapping galleries.
    public sealed class NestFootprint
    {
        private readonly int size;
        private readonly int[] edges;
        private readonly bool[] open;
        private readonly List<(int start, int end)>[] rows = new List<(int, int)>[SoilLayers];
        private TerrainHistory history;
        private int revision;
        public float Center { get; private set; }
        public float Scale { get; private set; }
        public bool IsOpen(int index) => open[index];

        public NestFootprint(int size)
        {
            if (size <= 16) throw new ArgumentOutOfRangeException(nameof(size));
            this.size = size;
            edges = new int[size * size];
            open = new bool[edges.Length];
        }

        public bool Refresh(LiveColonySession session)
        {
            float center = session.Chamber.X;
            if (session.Terrain == history && session.SoilRevision == revision && center == Center) return false;
            float reach = .85f;
            for (int y = 0; y < SoilLayers; y++)
            {
                var row = session.Terrain.ReadRow(y);
                if (row.Runs.IsEmpty) continue;
                float lo = (row.MinX - SoilWidth / 2) * SoilSpacing - center;
                float hi = (row.MaxX - SoilWidth / 2) * SoilSpacing - center;
                reach = Math.Max(reach, Math.Max(-lo, hi));
                reach = Math.Max(reach, SoilSpacing * Math.Max(-row.MinZ, row.MaxZ));
            }
            float scale = (size / 2 - 8) / reach;
            bool reset = session.Terrain != history || scale != Scale || center != Center;
            for (int y = 0; y < SoilLayers; y++)
            {
                if (!reset && session.Terrain.RowRevision(y) <= revision) continue;
                var intervals = rows[y] ??= new();
                foreach (var old in intervals) { edges[old.start]--; edges[old.end]++; }
                intervals.Clear();
                foreach (var run in session.Terrain.ReadRow(y).Runs)
                {
                    int x = size / 2 + (int)MathF.Round(((run.x - SoilWidth / 2) * SoilSpacing - center) * scale);
                    int start = x + size * (size / 2 + (int)MathF.Round(run.first * SoilSpacing * scale));
                    int end = x + size * (size / 2 + (int)MathF.Round(run.last * SoilSpacing * scale) + 1);
                    intervals.Add((start, end));
                    edges[start]++;
                    edges[end]--;
                }
            }
            for (int x = 0; x < size; x++)
            {
                int count = 0;
                for (int i = x; i < edges.Length; i += size)
                {
                    count += edges[i];
                    open[i] = count > 0;
                }
            }
            (history, revision, Center, Scale) = (session.Terrain, session.SoilRevision, center, scale);
            return true;
        }
    }
}
