using Superorganism.Presentation;
using System.Collections.Generic;
using UnityEngine;
using Superorganism.Application;

internal sealed class LiveNestMesh : ISectionSurface
{
    private readonly Mesh mesh = new() { name = "Live nest section" };
    private readonly List<Vector3> vertices = new();
    private readonly List<Vector3> shading = new();
    private readonly List<int> triangles = new();
    private const float Step = LiveColonySession.SoilSpacing;
    private readonly Transform terrainFrame;
    public void Show(bool visible) => terrainFrame.gameObject.SetActive(visible);
    private const int Width = SectionMask.Width, Rows = LiveColonySession.SoilLayers;
    private static readonly byte[] Blank = new byte[Width * Rows];
    private readonly Texture2D openings = new(Width, Rows, TextureFormat.R8, true, true)
    {
        name = "Section openings", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear
    };

    private readonly Texture2D water = new(384, 120, TextureFormat.RGBA32, false, true)
    {
        name = "Moisture, density and grain", wrapMode = TextureWrapMode.Clamp
    };

    public LiveNestMesh(Transform parent, Material material)
    {
        var terrain = new GameObject("Live soil", typeof(MeshFilter), typeof(MeshRenderer));
        terrainFrame = terrain.transform;
        terrainFrame.SetParent(parent, false);
        terrain.GetComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = terrain.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        var properties = new MaterialPropertyBlock();
        properties.SetTexture("_Openings", openings);
        properties.SetTexture("_PoreWater", water);
        properties.SetVector("_SectionScale", new Vector4(1 / (Width * Step), 1 / (Rows * Step), Step, 1));
        renderer.SetPropertyBlock(properties);
    }

    public void Paint(SoilAppearanceRegion region)
    {
        var pixels = water.GetPixelData<Color32>(0);
        int width = water.width, height = water.height;
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            var sample = region.Sample(x, y, width, height);
            pixels[y * width + x] = new Color32((byte)(255 * sample.Moisture),
                (byte)(255 * sample.Density), (byte)(255 * sample.Grain), 255);
        }
        water.Apply(false);
    }

    private static Vector3 Convert(System.Numerics.Vector3 p) => new(p.X, p.Y, p.Z);

    public void Begin(SectionGeometry geometry, SectionMask projection)
    {
        terrainFrame.localPosition = Convert(geometry.Origin);
        terrainFrame.localRotation = Quaternion.LookRotation(Convert(geometry.Forward));
        vertices.Clear();
        triangles.Clear();
        shading.Clear();
        var pixels = openings.GetPixelData<byte>(0);
        pixels.CopyFrom(Blank);
        for (int y = 0; y < Rows; y++)
            for (int x = projection.FirstAir(y); x <= projection.LastAir(y); x++)
            {
                if (!projection.IsAir(x, y)) continue;
                pixels[y * Width + x] = byte.MaxValue;
            }
        openings.Apply();
    }

    public void End()
    {
        mesh.Clear();
        mesh.indexFormat = vertices.Count > 65535 ? UnityEngine.Rendering.IndexFormat.UInt32 :
            UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.SetUVs(0, shading);
        mesh.RecalculateNormals();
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
        Object.Destroy(mesh);
    }
}
