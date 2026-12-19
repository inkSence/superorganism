using System.Collections.Generic;
using Superorganism.Application;
using UnityEngine;
using UnityEngine.Rendering;

// Share one local-space mesh per plant between live tissue, inspection and the soil imprint.
internal sealed class RootSection : System.IDisposable
{
    private const float Span = 16;
    private readonly Mesh[] meshes;
    public Mesh At(int plant) => meshes[plant];
    private readonly List<Vector3> vertices = new();
    private readonly List<Vector3> normals = new();
    private readonly List<Vector4> shades = new();
    private readonly List<Vector2> sections = new();
    private readonly List<int> triangles = new();
    private readonly Material pigment = new(Resources.Load<Shader>("RootSection"));
    private readonly RenderTexture imprint;
    private readonly float[] depths;
    private bool overview;

    public RootSection(int count, Vector3 surface, params Material[] materials)
    {
        depths = new float[count];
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
        if (!imprint.IsCreated()) imprint.Create();
        for (int i = 0; i < depths.Length; i++)
        {
            vertices.Clear();
            normals.Clear();
            shades.Clear();
            sections.Clear();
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

    private void Project()
    {
        pigment.SetFloat("_HalfDepth", overview ? 0 : .5f * LiveColonySession.SliceDepth / Span);
        using var buffer = new CommandBuffer { name = "Root section projection" };
        buffer.SetRenderTarget(imprint);
        buffer.ClearRenderTarget(true, true, Color.clear);
        for (int i = 0; i < depths.Length; i++)
        {
            var collar = SurfaceExperiment.PatchPosition(i);
            var position = new Vector3(collar.X, collar.Y, collar.Z) / Span;
            var projection = Matrix4x4.TRS(position, Quaternion.identity, Vector3.one / Span);
            buffer.DrawMesh(meshes[i], projection, pigment, 0, 0);
        }
        buffer.GenerateMips(imprint);
        Graphics.ExecuteCommandBuffer(buffer);
    }

    private void Tube(SurfaceExperiment habitat, int plant, int branch, int order, float extent)
    {
        int sides = order == 0 ? 14 : order == 1 ? 8 : 5;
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
                normals.Add((n + tangent * (.35f * youth)).normalized);
                shades.Add(new Vector4(youth, order, d, k / (float)sides));
                sections.Add(new Vector2(here.z, radius));
                if (i == 0 || k == 0) continue;
                int v = start + k, u = v - 1, step = sides + 1;
                triangles.Add(u - step); triangles.Add(u); triangles.Add(v);
                triangles.Add(u - step); triangles.Add(v); triangles.Add(v - step);
            }
            if (i == samples)
            {
                int cap = vertices.Count;
                vertices.Add(here + tangent * radius);
                normals.Add(tangent);
                shades.Add(new Vector4(1, order, d, .5f));
                sections.Add(new Vector2(here.z, radius));
                for (int k = 0; k < sides; k++)
                {
                    triangles.Add(start + k); triangles.Add(cap); triangles.Add(start + k + 1);
                }
            }
            prev = here;
            here = next;
            radius = nextRadius;
        }
    }

    public void Dispose()
    {
        foreach (var mesh in meshes) Object.Destroy(mesh);
        Object.Destroy(pigment);
        imprint.Release();
        Object.Destroy(imprint);
    }
}
