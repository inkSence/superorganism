using UnityEngine;
using Superorganism.Domain;

// A longitudinal profile per stage, shared by every individual in that stage.
internal static class BroodAnatomy
{
    internal static Mesh Build(BroodStage stage)
    {
        const int slices = 72, sides = 18;
        var vertices = new Vector3[(slices + 1) * sides];
        var indices = new int[slices * sides * 6];
        var colors = new Color[vertices.Length];
        int cursor = 0;
        for (int j = 0; j <= slices; j++)
        {
            float t = (float)j / slices;
            float round = Mathf.Sqrt(Mathf.Max(0, 4 * t * (1 - t)));
            float radius = .31f * round, axis = .31f;
            Color pigment = new(.92f, .84f, .69f, 1);
            if (stage == BroodStage.Larva)
            {
                float grooves = Mathf.Pow(.5f + .5f * Mathf.Cos(20 * Mathf.PI * t), 2);
                radius = .25f * round * (1.2f - .54f * t) * (1 - .09f * grooves);
                axis = .22f + .8f * (t - .39f) * (t - .39f);
                pigment = Color.Lerp(new Color(.82f, .72f, .49f), new Color(.37f, .18f, .052f),
                    Mathf.SmoothStep(0, 1, (t - .81f) * 9)) * (1 - grooves * .09f);
            }
            if (stage == BroodStage.Pupa)
            {
                radius = .205f * Mathf.Pow(round, .61f) * (1.05f - .11f * t);
                axis = .205f;
                pigment = Color.Lerp(new Color(.11f, .045f, .012f), new Color(.69f, .50f, .284f),
                    Mathf.SmoothStep(0, 1, t * 24));
                pigment.a = .15f;
            }
            for (int s = 0; s < sides; s++)
            {
                float a = s * 2 * Mathf.PI / sides;
                int u = j * sides + s, v = j * sides + (s + 1) % sides;
                vertices[u] = new Vector3(t - .5f, axis + radius * Mathf.Cos(a), radius * Mathf.Sin(a));
                colors[u] = pigment;
                if (j == 0) continue;
                indices[cursor++] = u - sides;
                indices[cursor++] = v - sides;
                indices[cursor++] = u;
                indices[cursor++] = v - sides;
                indices[cursor++] = v;
                indices[cursor++] = u;
            }
        }
        var mesh = new Mesh { name = stage.ToString(), vertices = vertices, colors = colors, triangles = indices };
        mesh.RecalculateNormals();
        return mesh;
    }
}
