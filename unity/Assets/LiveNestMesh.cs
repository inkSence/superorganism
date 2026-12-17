using System.Collections.Generic;
using UnityEngine;
using Superorganism.Application;

internal sealed class LiveNestMesh
{
    private readonly Mesh mesh = new() { name = "Live nest section" };
    private readonly List<Vector3> vertices = new();
    private readonly List<Vector3> shading = new();
    private readonly List<int> triangles = new();

    public LiveNestMesh(Transform parent, Material material)
    {
        var terrain = new GameObject("Live soil", typeof(MeshFilter), typeof(MeshRenderer));
        terrain.transform.SetParent(parent, false);
        terrain.GetComponent<MeshFilter>().sharedMesh = mesh;
        terrain.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    public void Rebuild(LiveColonySession session)
    {
        vertices.Clear();
        triangles.Clear();
        shading.Clear();
        const int slice = LiveColonySession.SoilDepth / 2;
        float half = LiveColonySession.SoilCellSize / 2;
        for (int z = slice; z < LiveColonySession.SoilDepth; z++)
        for (int layer = 0; layer < LiveColonySession.SoilLayers; layer++)
        for (int x = 0; x < LiveColonySession.SoilWidth; x++)
        {
            if (session.IsAir(x, layer, z)) continue;
            var centre = LiveColonySession.SoilCentre(x, layer, z);
            var p = new Vector3(centre.X, centre.Y, centre.Z);
            if (z == slice || session.IsAir(x, layer, z - 1))
                Face(p + Vector3.back * half, Vector3.up * half, Vector3.right * half, z == slice ? 0 : 0.98f);
            if (layer == 0 || session.IsAir(x, layer - 1, z))
                Face(p + Vector3.up * half, Vector3.forward * half, Vector3.right * half, layer == 0 ? 0 : 0.54f);
            if (layer == LiveColonySession.SoilLayers - 1 || session.IsAir(x, layer + 1, z))
                Face(p + Vector3.down * half, Vector3.right * half, Vector3.forward * half, 0.86f);
            if (x == 0 || session.IsAir(x - 1, layer, z))
                Face(p + Vector3.left * half, Vector3.forward * half, Vector3.up * half, 0.67f);
            if (x == LiveColonySession.SoilWidth - 1 || session.IsAir(x + 1, layer, z))
                Face(p + Vector3.right * half, Vector3.up * half, Vector3.forward * half, 0.86f);
        }
        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.SetUVs(0, shading);
        mesh.RecalculateNormals();
    }

    private void Face(Vector3 centre, Vector3 a, Vector3 b, float recess)
    {
        int first = vertices.Count;
        vertices.Add(centre - a - b);
        vertices.Add(centre + a - b);
        vertices.Add(centre + a + b);
        vertices.Add(centre - a + b);
        for (int i = 0; i < 4; i++) shading.Add(new Vector3(recess > 0 ? 1 : 0, recess, 0));
        triangles.Add(first);
        triangles.Add(first + 1);
        triangles.Add(first + 2);
        triangles.Add(first);
        triangles.Add(first + 2);
        triangles.Add(first + 3);
    }

    public void Release() => Object.Destroy(mesh);
}
