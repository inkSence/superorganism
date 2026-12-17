using System.Collections.Generic;
using UnityEngine;
using Superorganism.Application;

// Plant geometry is in world units. The insect mesh is a unit body length,
// with +Y towards the head and +X away from the stem.
internal sealed class SurfaceAnatomy
{
    private readonly List<Vector3> vertices = new();
    private readonly List<Vector2> uv = new();
    private readonly List<Color> colors = new();
    private readonly List<int> indices = new();

    private void Vertex(Vector3 point, Color color, float across = 0, float along = -1)
    {
        vertices.Add(point);
        colors.Add(color);
        uv.Add(new Vector2(across, along));
    }

    private void Quad(int i, int j, int stride)
    {
        indices.Add(i); indices.Add(j); indices.Add(i - stride);
        indices.Add(j); indices.Add(j - stride); indices.Add(i - stride);
    }

    private Mesh Finish(string name)
    {
        var mesh = new Mesh { name = name };
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uv);
        mesh.SetColors(colors);
        mesh.SetTriangles(indices, 0);
        mesh.RecalculateNormals();
        return mesh;
    }

    private void Rod(Vector3 from, Vector3 to, float start, float end, Color color, bool stem = false)
    {
        var rotation = stem ? Quaternion.identity : Quaternion.FromToRotation(Vector3.up, to - from);
        int count = stem ? 40 : 7;
        for (int ring = 0; ring < 2; ring++)
        {
            int offset = vertices.Count;
            for (int i = 0; i < count; i++)
            {
                float a = i * 2 * Mathf.PI / count;
                float r = ring == 0 ? start : end;
                if (stem) r *= 1 - .07f * Mathf.Cos(4*a);
                Vector3 p = new(Mathf.Cos(a), 0, Mathf.Sin(a));
                Vertex((ring == 0 ? from : to) + rotation * p * r, color, 0, stem ? -2 : -1);
                if (ring > 0) Quad(offset + i, offset + (i + 1) % count, count);
            }
        }
    }

    private void Oval(Vector3 centre, Vector3 radii, Color color, int sides = 14)
    {
        for (int j = 0; j <= sides; j++)
        {
            int offset = vertices.Count;
            float a = j * Mathf.PI / sides;
            for (int i = 0; i < sides; i++)
            {
                float b = i * 2 * Mathf.PI / sides;
                Vector3 p = new(Mathf.Sin(a)*Mathf.Cos(b), -Mathf.Cos(a), Mathf.Sin(a)*Mathf.Sin(b));
                Vertex(centre + Vector3.Scale(radii, p), color);
                if (j > 0) Quad(offset + i, offset + (i + 1) % sides, sides);
            }
        }
    }

    internal Mesh Aphid()
    {
        Color dark = new(.077f,.084f,.065f,.55f), olive = new(.109f,.131f,.078f,.84f);
        Color leg = new(.41f,.334f,.208f,.4f), wax = new(.43f,.46f,.38f,.25f);
        Oval(new(.355f,-.137f,0), new(.268f,.36f,.299f), olive, 24);
        Oval(new(.33f,.175f,0), new(.205f,.203f,.216f), dark);
        Oval(new(.303f,.375f,0), new(.145f,.125f,.162f), dark);
        Rod(new(.25f,.37f,0), new(0,.255f,0), .024f,.008f,dark);
        for (int s = -1; s <= 1; s += 2)
        {
            Oval(new(.33f,.40f,s*.15f), new(.038f,.04f,.035f), new Color(.21f,.057f,.032f), 10);
            Vector3 elbow = new(.37f,.66f,.32f*s);
            Rod(new(.29f,.45f,.085f*s),elbow,.021f,.014f,leg);
            Rod(elbow,new(.21f,.85f,.48f*s),.014f,.004f,dark);
            // Paired dorsal siphunculi are separate from the posterior droplet.
            Rod(new(.49f,-.30f,.177f*s), new(.63f,-.49f,.215f*s),.039f,.022f,dark);
            for (int k = 0; k < 4; k++)
            {
                float y = .06f - k*.108f;
                float x = .355f + .268f*Mathf.Sqrt(.75f-Mathf.Pow((y+.137f)/.36f,2));
                Oval(new(x,y,.144f*s), new(.018f,.019f,.044f), wax, 7);
            }
            for (int k = 0; k < 3; k++)
            {
                float y = .23f - k*.117f;
                float stride = .21f - k*.32f;
                Vector3 knee = new(.29f,y+stride*.61f,.355f*s);
                Vector3 ankle = new(-.007f,y+stride,.346f*s);
                Rod(new(.224f,y,.11f*s),knee,.034f,.023f,leg);
                Rod(knee,ankle,.019f,.011f,leg);
                Rod(ankle,new(-.011f,y+stride+.067f,.35f*s),.013f,.008f,dark);
            }
        }
        return Finish("Aphis fabae");
    }

    internal Mesh Bean(int index, float height, float vigour)
    {
        float r = SurfaceExperiment.StemRadius;
        Color stem = new(.34f,.527f,.167f,.8f);
        Color green = Color.Lerp(new(.427f,.428f,.162f),new(.143f,.396f,.217f),Mathf.Sqrt(vigour));
        float node = SurfaceExperiment.Nectary.Y;
        Rod(Vector3.down*.002f,Vector3.up*node,r,r,stem,true);
        Vector3 Shoot(float t) => new((index-1)*.86f*t*t+.13f*Mathf.Sin(t*5),
            node+(height-node)*t,.22f*Mathf.Sin(t*4));
        for (int k = 0; k < 10; k++)
            Rod(Shoot(k*.1f),Shoot((k+1)*.1f),r-k*.01f,r-(k+1)*.01f,stem,true);
        var random = new System.Random(87 + index * 13);
        for (int i = 0; i < 5; i++)
        {
            int side = (i + index) % 2 == 0 ? 1 : -1;
            Vector3 start = i == 0 ? Vector3.up*(1.22f+.22f*index) : Shoot((i-1)*.28f);
            float size = i == 0 ? .87f : i == 1 ? 1 : Mathf.Min(1,(height-node)*.25f) * (1.22f-.13f*i);
            var axis = new Vector3(side, .41f + .13f*i, .04f + .81f*(float)random.NextDouble()).normalized;
            var joint = start + axis * (.94f*size);
            Rod(start,joint,.058f*size,.036f*size,stem);
            for (int s = -1; s <= 1; s += 2)
            {
                var tip = joint + new Vector3(side*.1f,.04f,s*.24f)*size;
                Rod(joint,tip,.037f*size,.026f*size,stem);
                float rise = .37f + (float)random.NextDouble()*.59f - (1-vigour)*.34f;
                var dir = new Vector3(side * (s < 0 ? 1.24f : .27f),rise,s*.74f);
                Leaf(tip,dir,2.73f*size,.87f*size,green*(.79f+.105f*i),side*(s < 0 ? .86f : -.32f));
            }
        }
        for (int s = -1; s <= 1; s += 2)
        {
            Leaf(Shoot(.91f),new Vector3(.41f*s,1,.21f*s),1.01f,.245f,stem,.84f*s);
            Leaf(Vector3.up*(node-.22f), new Vector3(.74f*s,1,-.54f),.65f,.208f,stem,.87f*s);
        }
        var spot = SurfaceExperiment.Nectary;
        Oval(new Vector3(spot.X,spot.Y,spot.Z),new(.081f,.094f,.043f),new Color(.063f,.009f,.021f));
        return Finish("Vicia faba");
    }

    private void Leaf(Vector3 root, Vector3 direction, float length, float width, Color color, float roll)
    {
        var axis = direction.normalized;
        var across = Quaternion.AngleAxis(roll*60,axis) * Vector3.Cross(axis,Vector3.up).normalized;
        for (int i = 0; i <= 24; i++)
        {
            float t = i/24f;
            float w = width * Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*Mathf.PI)),.64f) * (.79f+.38f*t);
            var mid = root + length * (axis*t - Vector3.up*(.225f*t*t*t + .04f*t));
            for (int j = -6; j <= 6; j++)
            {
                float x = j/6f;
                var p = mid + w * (across*x + Vector3.up*(.126f*Mathf.Abs(x)+.023f*x*Mathf.Sin(t*19)));
                Vertex(p,color,x,t);
                if (i > 0 && j > -6) Quad(vertices.Count-2,vertices.Count-1,13);
            }
        }
    }
}
