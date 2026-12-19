using System.Collections.Generic;
using UnityEngine;
using Superorganism.Application;

internal sealed class LiveNestMesh
{
    private readonly Mesh mesh = new() { name = "Live nest section" };
    private readonly List<Vector3> vertices = new();
    private readonly List<Vector3> shading = new();
    private readonly List<int> triangles = new();
    private readonly Vector3[] corners = new Vector3[4];
    private readonly Vector3[] crossings = new Vector3[4];
    private readonly float[] support = new float[4];
    private readonly Vector3[] outline = new Vector3[8];
    private const float Step = LiveColonySession.SoilSpacing;
    private const float Depth = LiveColonySession.SliceDepth;
    private const int Width = LiveColonySession.SoilWidth, Rows = LiveColonySession.SoilLayers;
    private const int Slice = LiveColonySession.SoilDepth / 2;
    private readonly int[] nearFloor = new int[Width];
    private readonly Texture2D openings = new(Width, Rows, TextureFormat.R8, true, true)
    {
        name = "Section openings", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear
    };

    private readonly Texture2D water = new(96, 56, TextureFormat.R8, false, true)
    {
        name = "Soil moisture", wrapMode = TextureWrapMode.Clamp
    };

    public LiveNestMesh(Transform parent, Material material)
    {
        var terrain = new GameObject("Live soil", typeof(MeshFilter), typeof(MeshRenderer));
        terrain.transform.SetParent(parent, false);
        terrain.GetComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = terrain.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        var properties = new MaterialPropertyBlock();
        properties.SetTexture("_Openings", openings);
        properties.SetTexture("_PoreWater", water);
        properties.SetVector("_SectionScale", new Vector4(1 / (Width * Step), 1 / (Rows * Step), Step, 1));
        renderer.SetPropertyBlock(properties);
    }

    public void UpdateWater(LiveColonySession session)
    {
        var pixels = water.GetPixelData<byte>(0);
        int width = water.width, height = water.height;
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            float horizontal = ((x + .5f) / width - .5f) * Width * Step;
            float depth = (y + .5f) / height * Rows * Step;
            pixels[y * width + x] = (byte)(255 * session.SoilWater(horizontal, depth));
        }
        water.Apply(false);
    }

    public void Rebuild(LiveColonySession session)
    {
        vertices.Clear();
        triangles.Clear();
        shading.Clear();
        // Reuse the front sample plane for contact shadows. Bounds include resealed cells.
        var pixels = openings.GetPixelData<byte>(0);
        if (session.Tick == 0)
            for (int i = 0; i < pixels.Length; i++) pixels[i] = 0;
        for (int y = 0; y < Rows; y++)
        {
            int last = session.LastAir(y, Slice);
            for (int x = session.FirstAir(y, Slice); x <= last; x++)
                pixels[y * Width + x] = session.IsAir(x, y, Slice) ? byte.MaxValue : (byte)0;
        }
        openings.Apply();
        // March between sample centres. Merge solid runs and skip untouched margins.
        for (int z = Slice; z < LiveColonySession.SoilDepth; z++)
        {
            float depth = (z - Slice - 0.5f) * Depth;
            float recess = z == Slice ? 0 : z == Slice + 1 ? 0.88f : 0.98f;
            for (int y = -1; y < Rows - 1; y++)
            {
                float top = y < 0 ? 0 : -(y + 0.5f) * Step;
                float bottom = -(y + 1.5f) * Step;
                int a = Mathf.Max(0, y), b = y + 1;
                int first = Mathf.Min(session.FirstAir(a, z), session.FirstAir(b, z)) - 1;
                int last = Mathf.Max(session.LastAir(a, z), session.LastAir(b, z));
                int start = 0;
                for (int x = first; x <= last; x++)
                {
                    int mask = (session.IsAir(x, a, z) ? 1 : 0) | (session.IsAir(x + 1, a, z) ? 2 : 0)
                        | (session.IsAir(x + 1, b, z) ? 4 : 0) | (session.IsAir(x, b, z) ? 8 : 0);
                    if (mask == 0) continue;
                    if (start < x) Strip(start, x, top, bottom, depth, recess);
                    start = x + 1;
                    if (mask == 15) continue;
                    float left = (x - Width / 2) * Step;
                    corners[0] = new Vector3(left, top, depth);
                    float right = (x + 1 - Width / 2) * Step;
                    corners[1] = new Vector3(right, top, depth);
                    corners[2] = new Vector3(right, bottom, depth);
                    corners[3] = new Vector3(left, bottom, depth);
                    support[0] = Support(session, x, a, z, (mask & 1) != 0);
                    support[1] = Support(session, x + 1, a, z, (mask & 2) != 0);
                    support[2] = Support(session, x + 1, b, z, (mask & 4) != 0);
                    support[3] = Support(session, x, b, z, (mask & 8) != 0);
                    Boundary(mask, recess);
                }
                if (start < Width - 1) Strip(start, Width - 1, top, bottom, depth, recess);
            }
        }
        ProjectNearFloor(session);
        // Continue the darkening soil beyond the playable section at overview zoom.
        const int margin = 2000;
        const float floor = -(Rows - 0.5f) * Step;
        Strip(-margin, 0, 0, floor, -Depth / 2, 0);
        Strip(Width - 1, Width + margin, 0, floor, -Depth / 2, 0);
        Strip(-margin, Width + margin, floor, -margin * Step, -Depth / 2, 0);
        mesh.Clear();
        mesh.indexFormat = vertices.Count > 65535 ? UnityEngine.Rendering.IndexFormat.UInt32 :
            UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.SetUVs(0, shading);
        mesh.RecalculateNormals();
    }

    // Project the cut-away shoulder behind the occupants so both depths remain readable.
    // Only the relief is projected. Its crest follows the actual near-side floor.
    private void ProjectNearFloor(LiveColonySession session)
    {
        System.Array.Clear(nearFloor, 0, Width);
        for (int y = 0; y < Rows; y++)
        {
            int last = session.LastAir(y, Slice - 1);
            for (int x = session.FirstAir(y, Slice - 1); x <= last; x++)
                if (session.IsAir(x, y, Slice - 1)) nearFloor[x] = y + 1;
        }
        for (int x = 1; x < Width; x++)
        {
            int a = nearFloor[x - 1], b = nearFloor[x];
            if (a == 0 || b == 0 || Mathf.Abs(a - b) > 5) continue;
            float left = (x - 1 - Width / 2) * Step;
            outline[0] = new Vector3(left, -a * Step, .45f * Depth);
            outline[1] = new Vector3(left + Step, -b * Step, .45f * Depth);
            var slope = new Vector3(0, -Step * 10, -.10f * Depth);
            outline[2] = outline[1] + slope;
            outline[3] = outline[0] + slope;
            Polygon(4, .75f);
            for (int i = 1; i <= 4; i++)
                shading[shading.Count - i] = new Vector3(1, .75f, i <= 2 ? .01f : 1);
        }
    }

    private void Strip(int from, int to, float top, float bottom, float z, float recess)
    {
        if (top == 0 && to - from > 1 && from >= 0 && to < Width)
        {
            for (int x = from; x < to; x++) Strip(x, x + 1, top, bottom, z, recess);
            return;
        }
        float left = (from - Width / 2) * Step, right = (to - Width / 2) * Step;
        outline[0] = new Vector3(left, top, z);
        outline[1] = new Vector3(right, top, z);
        outline[2] = new Vector3(right, bottom, z);
        outline[3] = new Vector3(left, bottom, z);
        Polygon(4, recess);
    }

    // Smooth only the magnitude of the signed air/soil samples. Keep their signs
    // even on isolated grains or one-cell passages so no connectivity changes.
    private static float Support(LiveColonySession session, int x, int y, int z, bool air)
    {
        int value = 4;
        for (int dy = -1; dy <= 1; dy++)
        for (int dx = -1; dx <= 1; dx++)
        {
            if (dx == 0 && dy == 0) continue;
            int weight = dx == 0 || dy == 0 ? 2 : 1;
            value += session.IsAir(x + dx, Mathf.Max(0, y + dy), z) == air ? weight : -weight;
        }
        return Mathf.Max(3, value);
    }

    private void Boundary(int air, float recess)
    {
        int count = 0;
        // Each air corner cuts a separate bevel in the diagonal cases.
        Vector3 enter = default, leave = default;
        for (int i = 0; i < 4; i++)
        {
            int next = (i + 1) % 4;
            bool solid = (air & (1 << i)) == 0;
            if (solid) outline[count++] = corners[i];
            if (solid == ((air & (1 << next)) == 0)) continue;
            // Use identical arithmetic on both sides of each shared edge.
            int a = solid ? i : next, b = solid ? next : i;
            var crossing = Vector3.Lerp(corners[a], corners[b], support[a] / (support[a] + support[b]));
            outline[count++] = crossings[i] = crossing;
            if (solid) enter = crossing;
            else leave = crossing;
        }
        Polygon(count, recess);
        if (air == 5 || air == 10)
        {
            for (int i = air == 5 ? 0 : 1; i < 4; i += 2)
                Wall(crossings[i], crossings[(i + 3) % 4]);
        }
        else Wall(leave, enter);
    }

    private void Wall(Vector3 leave, Vector3 enter)
    {
        outline[0] = leave;
        outline[1] = enter;
        outline[2] = enter + Vector3.forward * Depth;
        outline[3] = leave + Vector3.forward * Depth;
        Polygon(4, 0.7f);
    }

    private void Polygon(int count, float recess)
    {
        int first = vertices.Count;
        for (int i = 0; i < count; i++)
        {
            vertices.Add(outline[i]);
            shading.Add(new Vector3(recess > 0 ? 1 : 0, recess, 0));
            if (i < 2) continue;
            triangles.Add(first);
            triangles.Add(first + i - 1);
            triangles.Add(first + i);
        }
    }

    public void Release()
    {
        Object.Destroy(openings);
        Object.Destroy(water);
        Object.Destroy(mesh);
    }
}
