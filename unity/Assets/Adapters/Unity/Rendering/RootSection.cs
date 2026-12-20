using System.Collections.Generic;
using Superorganism.Application;
using UnityEngine;
using UnityEngine.Rendering;

// Share one local-space mesh per plant between live tissue, inspection and the soil imprint.
internal sealed class RootSection : System.IDisposable
{
    private const float Span = 16;
    private const int TapSides = 14;
    private readonly Mesh hairs = new() { name = "Root differentiation zones" };
    private readonly List<(int first, int sides, float extent, int branch)>[] tubes;
    private Vector3 hairyFocus;
    private int hairyPlant = -1;
    private readonly Mesh[] meshes;
    public Mesh At(int plant) => meshes[plant];
    private readonly List<Vector3> vertices = new();
    private readonly List<Vector3> normals = new();
    private readonly List<Vector4> shades = new();
    private readonly List<Vector3> sections = new();
    private readonly List<int> triangles = new();
    private readonly Material pigment = new(Resources.Load<Shader>("RootSection"));
    private readonly RenderTexture imprint;
    private readonly float[] depths;
    private bool overview;

    public RootSection(int count, Vector3 surface, params Material[] materials)
    {
        depths = new float[count];
        tubes = new List<(int, int, float, int)>[count];
        for (int i = 0; i < count; i++) tubes[i] = new();
        meshes = new Mesh[count];
        for (int i = 0; i < count; i++) meshes[i] = new Mesh { name = $"Bean {i} roots" };
        int resolution = Application.isMobilePlatform || Application.platform == RuntimePlatform.WebGLPlayer ? 1024 : 2048;
        imprint = new RenderTexture(resolution, resolution, 16, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear)
        {
            name = "Root relief", useMipMap = true, autoGenerateMips = false,
            filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp
        };
        foreach (var material in materials)
        {
            material.SetTexture("_RootMap", imprint);
            material.SetVector("_RootOrigin", new Vector4(surface.x, surface.y, 1 / Span, 0));
        }
    }

    public void Refresh(SurfaceExperiment habitat)
    {
        bool changed = !imprint.IsCreated();
        for (int i = 0; i < depths.Length; i++)
        {
            float depth = habitat.Observe(i).RootDepth;
            changed |= depth != depths[i];
            depths[i] = depth;
        }
        if (!changed) return;
        hairyPlant = -1;
        if (!imprint.IsCreated()) imprint.Create();
        for (int i = 0; i < depths.Length; i++)
        {
            vertices.Clear();
            normals.Clear();
            shades.Clear();
            sections.Clear();
            tubes[i].Clear();
            triangles.Clear();
            int count = habitat.Observe(i).RootBranches;
            for (int j = 0; j < count; j++)
            {
                var (order, extent) = habitat.RootBranch(i, j);
                if (extent > .15f) Tube(habitat, i, j, order, extent);
            }
            var mesh = meshes[i];
            mesh.Clear();
            mesh.indexFormat = vertices.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, shades);
            mesh.SetUVs(1, sections);
            mesh.SetTriangles(triangles, 0);
        }
        Project();
    }

    public void ShowAllDepths(bool enabled)
    {
        if (overview == enabled) return;
        overview = enabled;
        Project();
    }

    private Quaternion inverse = Quaternion.identity;
    private Vector3 origin;
    private float thickness = LiveColonySession.SliceDepth;

    public void SetSection(Vector3 center, Quaternion rotation, float width)
    {
        origin = center;
        inverse = Quaternion.Inverse(rotation);
        thickness = width;
        Project();
    }

    private void Project()
    {
        pigment.SetFloat("_HalfDepth", overview ? 0 : .5f * thickness / Span);
        using var buffer = new CommandBuffer { name = "Root section projection" };
        buffer.SetRenderTarget(imprint);
        buffer.ClearRenderTarget(true, true, Color.clear);
        for (int i = 0; i < depths.Length; i++)
        {
            var collar = SurfaceExperiment.PatchPosition(i);
            var position = inverse * (new Vector3(collar.X, collar.Y, collar.Z) - origin) / Span;
            var projection = Matrix4x4.TRS(position, inverse, Vector3.one / Span);
            buffer.DrawMesh(meshes[i], projection, pigment, 0, 0);
        }
        buffer.GenerateMips(imprint);
        Graphics.ExecuteCommandBuffer(buffer);
    }

    private void Tube(SurfaceExperiment habitat, int plant, int branch, int order, float extent)
    {
        int sides = order == 0 ? TapSides : order == 1 ? 8 : 5;
        tubes[plant].Add((vertices.Count, sides, extent, branch));
        int samples = Mathf.CeilToInt(extent);
        var across = Vector3.right;
        Vector3 Point(float d, out float radius)
        {
            var sample = habitat.RootSample(plant, branch, d);
            var p = sample.point;
            radius = sample.radius;
            return new Vector3(p.X, p.Y, p.Z);
        }
        Vector3 here = Point(0, out float radius);
        Vector3 prev = here;
        for (int i = 0; i <= samples; i++)
        {
            float d = Mathf.Min(i, extent);
            Vector3 next = Point(Mathf.Min(i + 1, extent), out float nextRadius);
            var tangent = (next - prev).normalized;
            var normal = Vector3.Cross(tangent, across).normalized;
            across = Vector3.Cross(normal, tangent);
            float youth = 1 - Mathf.SmoothStep(0, 1, (extent - d - 1) / 7);
            int start = vertices.Count;
            // Duplicate the texture seam so axial grain does not reverse on the last face.
            for (int k = 0; k <= sides; k++)
            {
                float a = (k % sides) * (2 * Mathf.PI / sides);
                Vector3 n = across * Mathf.Cos(a) + normal * Mathf.Sin(a);
                float ripple = 1 + .026f * Mathf.Sin(.71f * d + 3 * a) + .041f * Mathf.Cos(.43f * d + a);
                vertices.Add(here + n * (radius * ripple));
                normals.Add((n + tangent * (.1f * youth)).normalized);
                shades.Add(new Vector4(youth, order, d, k / (float)sides));
                sections.Add(new Vector3(here.x, here.z, radius));
                if (i == 0 || k == 0) continue;
                int v = start + k, u = v - 1, step = sides + 1;
                triangles.Add(u - step); triangles.Add(u); triangles.Add(v);
                triangles.Add(u - step); triangles.Add(v); triangles.Add(v - step);
            }
            if (i == samples)
            {
                // Round the cap from the final tissue ring, keeping its seam
                // and surface variation continuous into the terminal pole.
                int rim = start;
                for (int ring = 1; ring <= 3; ring++)
                {
                    float angle = ring * Mathf.PI / 8;
                    int band = vertices.Count;
                    for (int k = 0; k <= sides; k++)
                    {
                        Vector3 radial = vertices[start + k] - here;
                        Vector3 axial = tangent * Mathf.Sin(angle);
                        vertices.Add(here + radial * Mathf.Cos(angle) + axial * radius);
                        normals.Add((radial.normalized * Mathf.Cos(angle) + axial).normalized);
                        shades.Add(shades[start + k]);
                        sections.Add(new Vector3(here.x, here.z, radius * Mathf.Cos(angle)));
                        if (k == 0) continue;
                        triangles.Add(rim + k - 1); triangles.Add(band + k - 1); triangles.Add(band + k);
                        triangles.Add(rim + k - 1); triangles.Add(band + k); triangles.Add(rim + k);
                    }
                    rim = band;
                }
                int cap = vertices.Count;
                vertices.Add(here + tangent * radius);
                normals.Add(tangent);
                shades.Add(new Vector4(1, order, d, .5f));
                sections.Add(new Vector3(here.x, here.z, radius));
                for (int k = 0; k < sides; k++)
                {
                    triangles.Add(rim + k); triangles.Add(cap); triangles.Add(rim + k + 1);
                }
            }
            prev = here;
            here = next;
            radius = nextRadius;
        }
    }

    // Sample the actual triangles of each growing axis near the focal point.
    // Only the magnified specimen needs these sub-millimetre structures.
    public Mesh RootHairs(int plant, Vector3 focus)
    {
        if (plant == hairyPlant && focus == hairyFocus) return hairs;
        hairyPlant = plant;
        hairyFocus = focus;
        var skin = new List<Vector3>();
        meshes[plant].GetVertices(skin);
        vertices.Clear();
        normals.Clear();
        shades.Clear();
        triangles.Clear();
        foreach (var t in tubes[plant])
            HairZone(skin, plant, t.first, t.sides, t.extent, t.branch, focus);
        hairs.Clear();
        hairs.indexFormat = vertices.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16;
        hairs.SetVertices(vertices);
        hairs.SetNormals(normals);
        hairs.SetUVs(0, shades);
        hairs.SetTriangles(triangles, 0);
        return hairs;
    }

    private void HairZone(List<Vector3> skin, int plant, int first, int sides, float extent,
        int branch, Vector3 focus)
    {
        const float mm = SurfaceExperiment.Millimetre;
        int stride = sides + 1;
        for (int d = Mathf.Max(0, Mathf.FloorToInt(extent - 22)); d < extent - 5; d++)
        {
            if ((skin[first + d * stride] - focus).sqrMagnitude > 400 * mm * mm) continue;
            var random = new System.Random(plant * 7919 + d + branch * 104729);
            float Sample() => (float)random.NextDouble();
            for (int k = 0; k < sides; k++)
            {
                int j = first + d * stride + k;
                var axis = (skin[j + stride] - skin[j]).normalized;
                for (int face = 0; face < 2; face++)
                {
                    var a = skin[j];
                    var b = skin[j + (face == 0 ? stride : 1 + stride)] - a;
                    var c = skin[j + (face == 0 ? 1 + stride : 1)] - a;
                    var cross = Vector3.Cross(b, c);
                    int count = Mathf.FloorToInt(.5f * cross.magnitude * 26.9f / (mm * mm) + Sample());
                    var n = -cross.normalized;
                    var side = Vector3.Cross(axis, n);
                    for (int h = 0; h < count; h++)
                    {
                        float u = Sample(), v = Sample();
                        if (u + v > 1) { u = 1 - u; v = 1 - v; }
                        float age = extent - d - u - (face == 0 ? v : 0);
                        float growth = Mathf.SmoothStep(0, 1, (age - 5 - Sample()) / 3)
                            * Mathf.SmoothStep(0, 1, (22 - age) / 6);
                        float length = mm * .545f * (.64f + .72f * Sample()) * growth;
                        var bend = axis * (.9f * Sample() - .68f) + side * (.8f * Sample() - .4f);
                        if (length < .035f * mm) continue;
                        Hair(a + b * u + c * v, n, axis, side, bend, length);
                    }
                }
            }
        }
    }

    private void Hair(Vector3 point, Vector3 n, Vector3 axis, Vector3 side, Vector3 bend, float length)
    {
        const float mm = SurfaceExperiment.Millimetre;
        for (int s = 0; s <= 3; s++)
        {
            float t = s / 3f;
            if (s > 0) point += (n + bend * t).normalized * (length / 3);
            int ring = vertices.Count;
            for (int l = 0; l < 3; l++)
            {
                float angle = l * (2 * Mathf.PI / 3);
                var radial = axis * Mathf.Cos(angle) + side * Mathf.Sin(angle);
                vertices.Add(point + radial * (mm * .008f * (1 - .68f * t * t)));
                normals.Add((n + radial * .4f).normalized);
                shades.Add(new Vector4(t, -1, 0, 0));
                if (s == 0) continue;
                int x = ring + l, y = ring + (l + 1) % 3;
                triangles.Add(x - 3); triangles.Add(x); triangles.Add(y);
                triangles.Add(x - 3); triangles.Add(y); triangles.Add(y - 3);
            }
        }
    }

    public void Dispose()
    {
        Object.Destroy(hairs);
        foreach (var mesh in meshes) Object.Destroy(mesh);
        Object.Destroy(pigment);
        imprint.Release();
        Object.Destroy(imprint);
    }
}
