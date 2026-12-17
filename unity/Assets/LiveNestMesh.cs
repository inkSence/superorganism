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

    private readonly Dictionary<Vector3Int, Vector3> offsets = new();

    public void Rebuild(LiveColonySession session)
    {
        vertices.Clear();
        triangles.Clear();
        shading.Clear();
        const int slice = LiveColonySession.SoilDepth / 2;
        float half = LiveColonySession.SoilCellSize / 2;
        const int n = LiveColonySession.Resolution;
        float small = half / n;
        for (int layer = 0; layer < LiveColonySession.SoilLayers; layer++)
        for (int x = 0; x < LiveColonySession.SoilWidth; x++)
        {
            var centre = LiveColonySession.SoilCentre(x, layer, slice);
            var p = new Vector3(centre.X, centre.Y, centre.Z);
            if (!session.Worked(x, layer, slice) &&
                !(x > 0 && session.Worked(x - 1, layer, slice)) &&
                !(x + 1 < LiveColonySession.SoilWidth && session.Worked(x + 1, layer, slice)) &&
                !(layer > 0 && session.Worked(x, layer - 1, slice)) &&
                !(layer + 1 < LiveColonySession.SoilLayers && session.Worked(x, layer + 1, slice)))
            {
                Face(p + Vector3.back * half, Vector3.up * half, Vector3.right * half, 0);
                if (layer == 0) Face(p + Vector3.up * half, Vector3.forward * half, Vector3.right * half, 0.54f);
                continue;
            }

            // Only subdivide exposed excavation fronts. Trace each column into the 3D nest.
            for (int v = 0; v < n; v++)
            for (int u = 0; u < n; u++)
            {
                Vector3 point = p + new Vector3((2 * u + 1 - n) * small, (n - 1 - 2 * v) * small, -half);
                int depth = slice;
                while (depth < LiveColonySession.SoilDepth && session.Removed(x, layer, depth, u, v)) depth++;
                float recess = depth == slice ? 0 : depth == slice + 1 ? 0.88f : 0.98f;
                Face(point + Vector3.forward * ((depth - slice) * 2 * half),
                    Vector3.up * small, Vector3.right * small, recess);
                for (int z = slice; z < depth; z++)
                {
                    Vector3 middle = point + Vector3.forward * ((z - slice) * 2 + 1) * half;
                    int col = x * n + u, row = layer * n + v;
                    if (!Air(session, col - 1, row, z))
                        Face(middle + Vector3.left * small, Vector3.up * small, Vector3.forward * half, 0.67f);
                    if (!Air(session, col + 1, row, z))
                        Face(middle + Vector3.right * small, Vector3.forward * half, Vector3.up * small, 0.86f);
                    if (row > 0 && !Air(session, col, row - 1, z))
                        Face(middle + Vector3.up * small, Vector3.right * small, Vector3.forward * half, 0.86f);
                    if (!Air(session, col, row + 1, z))
                        Face(middle + Vector3.down * small, Vector3.forward * half, Vector3.right * small, 0.54f);
                }
                if (layer == 0 && v == 0 && depth == slice)
                    Face(point + Vector3.up * small + Vector3.forward * half,
                        Vector3.forward * half, Vector3.right * small, 0.54f);
            }
        }
        SmoothEdges(session);
        mesh.indexFormat = vertices.Count > 65535 ? UnityEngine.Rendering.IndexFormat.UInt32 :
            UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.SetUVs(0, shading);
        mesh.RecalculateNormals();
    }

    // Move shared rim corners toward the centre of a lone solid or empty quadrant.
    // Quantise only the lookup key so adjacent wall and front vertices stay joined.
    private void SmoothEdges(LiveColonySession session)
    {
        const int n = LiveColonySession.Resolution;
        const float spacing = LiveColonySession.SoilCellSize / n;
        const int slice = LiveColonySession.SoilDepth / 2;
        offsets.Clear();
        for (int i = 0; i < vertices.Count; i++)
        {
            Vector3 p = vertices[i];
            int x = Mathf.RoundToInt(p.x / spacing + LiveColonySession.SoilWidth * n * 0.5f);
            int y = Mathf.RoundToInt(-p.y / spacing);
            int z = Mathf.RoundToInt(p.z / LiveColonySession.SoilCellSize + 0.5f) + slice;
            if (x <= 0 || y <= 0 || x >= LiveColonySession.SoilWidth * n ||
                y >= LiveColonySession.SoilLayers * n || z >= LiveColonySession.SoilDepth) continue;
            var key = new Vector3Int(x, y, z);
            if (!offsets.TryGetValue(key, out Vector3 offset))
            {
                int count = 0;
                for (int u = -1; u <= 0; u++)
                for (int v = -1; v <= 0; v++)
                {
                    if (!Air(session, x + u, y + v, z)) continue;
                    count++;
                    offset += new Vector3(2 * u + 1, -2 * v - 1, 0);
                }
                offset *= count == 1 ? spacing * 0.32f : count == 3 ? -spacing * 0.32f : 0;
                offsets.Add(key, offset);
            }
            vertices[i] += offset;
        }
    }

    private static bool Air(LiveColonySession session, int col, int row, int z)
    {
        const int n = LiveColonySession.Resolution;
        return session.Removed(col / n, row / n, z, col % n, row % n);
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
