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

    // Supine housefly, long axis from the head towards the feeding point.
    internal Mesh Fly(float tissue)
    {
        Color silver = new(.40f,.39f,.35f), band = new(.094f,.083f,.074f);
        Color vein = new(.22f,.207f,.17f), wing = new(.58f,.584f,.534f,.14f);
        Oval(new(-.36f,.162f,0), new(.14f,.145f,.172f), silver);
        Oval(new(-.11f,.175f,0), new(.18f,.175f,.169f), silver);
        for (int stripe = -3; stripe <= 3; stripe += 2)
        {
            float z = stripe * .043f;
            Vector3 Dorsum(float x) => new(-.11f + x, .175f * (1 - Mathf.Sqrt(
                1 - x*x/(.18f*.18f) - z*z/(.169f*.169f))), z);
            for (int n = -3; n < 3; n++)
                Rod(Dorsum(n*.036f), Dorsum((n+1)*.036f), .012f,.012f,band);
        }
        // The soft abdomen collapses between the harder segment plates.
        float fullness = Mathf.Sqrt(tissue);
        for (int i = 0; i < 5; i++)
        {
            float radius = .14f - .005f * i * i;
            float rise = radius * Mathf.Lerp(.25f, 1, fullness);
            float width = radius * Mathf.Lerp(.65f, 1, fullness);
            Vector3 point = new(.10f + i*.082f, rise + .005f + .001f*i*i, 0);
            Color side = Color.Lerp(new(.51f,.418f,.271f), silver, i*.25f);
            Oval(point, new(.092f,rise,width*.94f), Color.Lerp(band, side, .18f + .82f*fullness));
            Oval(point + Vector3.right*.034f, new(.019f,rise*1.02f,width*.97f), Color.Lerp(band, silver, .33f));
        }
        for (int s = -1; s <= 1; s += 2)
        {
            int eye = vertices.Count;
            Oval(new(-.38f,.154f,s*.122f), new(.112f,.121f,.069f), band, 20);
            for (int i = eye; i < vertices.Count; i++)
            {
                var p = vertices[i];
                float light = Mathf.Clamp01((p.y - .48f * p.x - .22f)*3.9f);
                colors[i] = Color.Lerp(new(.174f,.028f,.022f), new(.52f,.107f,.065f), light);
            }
            // Short flagellum with a tapered arista and paired pads on the proboscis.
            Vector3 feeler = new(-.518f,.124f,s*.044f);
            Rod(new(-.48f,.135f,s*.028f), feeler,.015f,.011f,band);
            Rod(feeler,feeler + new Vector3(-.052f,-.046f,s*.035f),.004f,.001f,band);
            Rod(new(-.437f,.238f,0), new(-.483f,.296f,s*.009f),.025f,.015f,band);
            Oval(new(-.483f,.296f,s*.014f), new(.03f,.017f,.015f), band, 8);
            Vector3 hinge = new(-.07f,.066f,s*.13f);
            Vector3 tip = new(.54f,.033f,s*.38f);
            var mid = (hinge + tip)*.5f;
            // Tilt the long axis of the wing into the plane of the soil.
            int start = vertices.Count;
            Oval(mid, new(.35f,.009f,.115f), wing);
            for (int i = start; i < vertices.Count; i++)
                vertices[i] = mid + Quaternion.Euler(0,-s*22,0) * (vertices[i]-mid);
            Rod(hinge,tip,.008f,.003f,vein);
            var fork = mid + Vector3.forward*(s*.095f);
            Rod(hinge,fork,.006f,.003f,vein);
            Rod(fork,tip,.004f,.002f,vein);
            Rod(fork,mid,.003f,.002f,vein);
            var bend = Vector3.Lerp(mid, tip, .61f) - Vector3.forward * (s*.075f);
            Rod(mid, bend, .005f,.003f,vein);
            Rod(bend, tip, .003f,.002f,vein);
            for (int k = 0; k < 3; k++)
            {
                Vector3 hip = new(-.2f+.098f*k,.26f,s*.084f);
                Vector3 knee = hip + new Vector3((k-1)*.146f,.158f-.026f*k,s*(.064f+.042f*k));
                var foot = knee + new Vector3((1-k)*.084f+.03f*s,.049f+.019f*s,-s*(.10f+.056f*k));
                Rod(hip,knee,.017f,.012f,band);
                Rod(knee,foot,.012f,.008f,band);
                Rod(foot,foot + new Vector3(-.045f+.032f*k,-.067f,-s*.046f),.008f,.003f,band);
                for (int n = 1; n <= 3; n++)
                {
                    var joint = Vector3.Lerp(knee, foot, .21f*n);
                    Rod(joint, joint + new Vector3(.022f,.036f,-s*.016f),.004f,.0007f,band);
                }
            }
        }
        return Finish("Housefly");
    }

    internal Mesh Aphid(bool nymph)
    {
        Color dark = new(.052f,.055f,.046f,.45f);
        Color abdomen = nymph ? new(.15f,.073f,.062f,.6f) : new(.043f,.052f,.035f,.35f);
        Color leg = new(.41f,.334f,.208f,.4f), wax = new(.82f,.83f,.72f,.22f);
        Oval(new(.355f,-.137f,0), new(.268f,.36f,.299f), abdomen, 24);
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
            for (int k = 0; nymph && k < 3; k++)
            {
                float y = .025f - k*.133f;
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
        Color stem = new(.37f,.55f,.216f,.64f);
        Color green = Color.Lerp(new(.482f,.414f,.121f),new(.147f,.405f,.251f),Mathf.Pow(vigour,.36f));
        float node = SurfaceExperiment.Node;
        Rod(Vector3.down*.012f,Vector3.up*.39f,r*1.07f,r,stem,true);
        Rod(Vector3.up*.39f,Vector3.up*node,r,r,stem,true);
        Vector3 Shoot(float t) => new((index-1)*.86f*t*t+.086f*Mathf.Sin(t*5+index)*t,
            node+(height-node)*t,.22f*Mathf.Sin(t*4));
        for (int k = 0; k < 10; k++)
            Rod(Shoot(k*.1f),Shoot((k+1)*.1f),r-k*.01f,r-(k+1)*.01f,stem,true);
        var random = new System.Random(87 + index * 13);
        for (int i = 0; i < 6; i++)
        {
            int side = (i + index) % 2 == 0 ? 1 : -1;
            if (i == 0 && index == 0) side = -1;
            Vector3 start = i == 0 ? Vector3.up*(1.18f+.36f*index) : Shoot((i-1)*.216f);
            float size = i == 0 ? .78f : i == 1 ? 1 : Mathf.Clamp01((height-node-.61f*(i-2))*.29f) * (1.24f-.123f*i);
            if (size < .13f) continue;
            var axis = new Vector3(side, .26f + .12f*i, -.31f + 1.15f*(float)random.NextDouble()).normalized;
            // Keep the paired blades behind the neighbouring stem at the feeding node.
            if (i == 1) axis = new Vector3(side, .53f, .68f).normalized;
            var joint = start + axis * ((.84f+.42f*(float)random.NextDouble())*size);
            if (i != 1)
                Leaf(start, new Vector3(side*.62f,1,-.38f),.61f*size,.19f*size,stem,side*.73f);
            Rod(start,joint,.058f*size,.036f*size,stem);
            for (int s = -1; s <= 1; s += 2)
            {
                var tip = joint + new Vector3(side*.1f,.04f,s*.24f)*size;
                Rod(joint,tip,.037f*size,.026f*size,stem);
                float rise = .21f + .13f*i + (float)random.NextDouble()*.42f - (1-vigour)*.49f;
                var dir = new Vector3(side * (s < 0 ? 1.21f : .37f),rise,s*.74f);
                if (i == 1 && s < 0) dir.z = -.12f;
                if (i == 0) dir.y = Mathf.Max(-.12f, dir.y - .22f);
                float curl = .63f+.34f*(float)random.NextDouble();
                var pigment = Color.Lerp(green,stem,i*i*.019f) * (.81f+.081f*i);
                Leaf(tip,dir,(2.25f+.68f*curl)*size,.81f*size,pigment,side*(s < 0 ? curl : -.42f));
            }
        }
        for (int s = -1; s <= 1; s += 2)
        {
            Leaf(Shoot(.91f),new Vector3(.41f*s,1,.21f*s),1.01f,.245f,stem,.84f*s);
            Stipule(s < 0 ? 0 : 1, Color.Lerp(green, stem, .62f));
        }
        return Finish("Vicia faba");
    }

    // The secretory field is on the blade itself. Row 10, column 0 is
    // the shared attachment point of the pigmented hairs and the droplet.
    private void Stipule(int side, Color color)
    {
        for (int i = 0; i <= 25; i++)
            for (int j = -8; j <= 8; j++)
            {
                Vertex(StipulePoint(side, i, j), color, j/8f, i/25f - 4);
                if (i > 0 && j > -8) Quad(vertices.Count-2,vertices.Count-1,17);
            }
    }

    internal static Vector3 StipulePoint(int side, int row, int column)
    {
        var spot = SurfaceExperiment.Nectary(side);
        var normal = SurfaceExperiment.StemNormal(side);
        Vector3 centre = new(spot.X, spot.Y, spot.Z);
        Vector3 outward = new(normal.X, 0, normal.Z);
        Vector3 tangent = Vector3.Cross(Vector3.up, outward) * (side == 0 ? 1 : -1);
        float t = row / 25f, h = t - .4f;
        float width = .18f * Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.PI*t)), .68f) * (1 - .15f*h);
        float fan = Mathf.Lerp(.11f, .25f, Mathf.SmoothStep(0, 1, (h+.05f)*5));
        float x = column / 8f;
        float across = x * width;
        float roll = -.42f*across*across + .016f*x*width*Mathf.Sin(21*t);
        return centre + outward * (fan*h + roll - .085f*h*h)
            + tangent * (across + fan*h) + Vector3.up * (.56f*h - .28f*across);
    }

    private void Leaf(Vector3 root, Vector3 direction, float length, float width, Color color, float roll)
    {
        var axis = direction.normalized;
        var across = Quaternion.AngleAxis(roll*60,axis) * Vector3.Cross(axis,Vector3.up).normalized;
        for (int i = 0; i <= 24; i++)
        {
            float t = i/24f;
            float w = width * Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*Mathf.PI)),.64f) * (.79f+.38f*t);
            float curve = .21f + .099f * Mathf.Cos(7*root.y+root.x);
            var mid = root + length * (axis*t - Vector3.up*(curve*t*t*t + .04f*t)
                + across*(.041f*Mathf.Sin(3.9f*t)*roll));
            Vector3 face = Vector3.Cross(across, axis);
            if (face.y < 0) face = -face;
            for (int j = -6; j <= 6; j++)
            {
                float x = j/6f;
                float fold = .16f*Mathf.Abs(x) + x*(.36f*(t-.5f)*roll + .031f*Mathf.Sin(t*19+root.y));
                var p = mid + w * (across*x + face*(fold + .025f*x*x*Mathf.Sin(t*33 + x*3)));
                Vertex(p,color,x,t);
                if (i > 0 && j > -6) Quad(vertices.Count-2,vertices.Count-1,13);
            }
        }
    }
}
