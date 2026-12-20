using Superorganism.Presentation;
using System.Collections.Generic;
using UnityEngine;
using Superorganism.Application;

internal sealed class LiveNestMesh : ISectionSurface
{
    private readonly Dictionary<int, Mesh> parts = new();
    private readonly Material material;
    private readonly MaterialPropertyBlock properties = new();
    private Mesh mesh;
    private readonly List<Vector3> vertices = new();
    private readonly List<Vector3> shading = new();
    private readonly List<int> triangles = new();
    private const float Step = LiveColonySession.SoilSpacing;
    private readonly Transform terrainFrame;
    public void Show(bool visible) => terrainFrame.gameObject.SetActive(visible);
    private const int Width = SectionMask.Width, Rows = LiveColonySession.SoilLayers;
    private readonly int[] left = new int[Rows], end = new int[Rows];
    private bool uploaded;
    private readonly Texture2D openings = new(Width, Rows, TextureFormat.RGBA32, true, true)
    {
        name = "Opening, back wall, cavity span and loose soil", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear
    };

    private readonly Texture2D water = new(384, 120, TextureFormat.RGBA32, false, true)
    {
        name = "Moisture, density and grain", wrapMode = TextureWrapMode.Clamp
    };

    public LiveNestMesh(Transform parent, Material material)
    {
        this.material = material;
        System.Array.Fill(left, Width);
        System.Array.Fill(end, -1);
        openings.GetPixelData<Color32>(0).CopyFrom(new Color32[Width * Rows]);
        terrainFrame = new GameObject("Live soil").transform;
        terrainFrame.SetParent(parent, false);
        properties.SetTexture("_Openings", openings);
        properties.SetTexture("_PoreWater", water);
        properties.SetVector("_SectionScale", new Vector4(1 / (Width * Step), 1 / (Rows * Step), Step, 1));
    }

    public void Paint(SoilAppearanceRegion region)
    {
        var pixels = water.GetPixelData<Color32>(0);
        int width = water.width, height = water.height;
        var samples = region.Samples(width, height);
        for (int i = 0; i < samples.Length; i++)
        {
            var sample = samples[i];
            pixels[i] = new Color32((byte)(255 * sample.Moisture),
                (byte)(255 * sample.Density), (byte)(255 * sample.Grain), 255);
        }
        water.Apply(false);
    }

    private static Vector3 Convert(System.Numerics.Vector3 p) => new(p.X, p.Y, p.Z);

    public void Begin(SectionGeometry geometry, SectionMask projection, SectionRegion? region)
    {
        terrainFrame.localPosition = Convert(geometry.Origin);
        terrainFrame.localRotation = Quaternion.LookRotation(Convert(geometry.Forward));
        bool changed = !uploaded;
        var pixels = openings.GetPixelData<Color32>(0);
        for (int y = region?.Top ?? 0; y <= (region?.Bottom ?? Rows - 1); y++)
        {
            if (!projection.Changed(y)) continue;
            int from = System.Math.Min(left[y], projection.FirstSample(y));
            int to = System.Math.Max(end[y], projection.LastSample(y));
            for (int x = from; x <= to; x++)
            {
                int i = y * Width + x;
                var profile = projection.Profile(x, y);
                var value = new Color32(profile.Layers != 0 ? byte.MaxValue : (byte)0,
                    profile.EncodedBack, profile.EncodedSpan, profile.Detached);
                Color32 old = pixels[i];
                if (old.r == value.r && old.g == value.g && old.b == value.b && old.a == value.a) continue;
                pixels[i] = value;
                changed = true;
            }
            left[y] = projection.FirstSample(y);
            end[y] = projection.LastSample(y);
        }
        // The rear wall can move while the silhouette stays still.
        if (changed) openings.Apply();
        uploaded = true;
    }

    public void BeginPart(int index)
    {
        End();
        if (!parts.TryGetValue(index, out mesh))
        {
            mesh = new Mesh { name = $"Section part {index}" };
            mesh.MarkDynamic();
            parts.Add(index, mesh);
            var part = new GameObject(mesh.name, typeof(MeshFilter), typeof(MeshRenderer));
            part.transform.SetParent(terrainFrame, false);
            part.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = part.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.SetPropertyBlock(properties);
        }
        vertices.Clear();
        triangles.Clear();
        shading.Clear();
    }

    public void End()
    {
        if (mesh == null) return;
        mesh.Clear();
        mesh.indexFormat = vertices.Count > 65535 ? UnityEngine.Rendering.IndexFormat.UInt32 :
            UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.SetUVs(0, shading);
        mesh.RecalculateNormals();
        mesh = null;
    }

    public void Polygon(System.ReadOnlySpan<System.Numerics.Vector3> outline, float recess, bool shoulder)
    {
        int first = vertices.Count;
        for (int i = 0; i < outline.Length; i++)
        {
            vertices.Add(Convert(outline[i]));
            shading.Add(new Vector3(recess > 0 ? 1 : 0, recess, shoulder ? (i < 2 ? 1 : .01f) : 0));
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
        foreach (var part in parts.Values) Object.Destroy(part);
    }
}
