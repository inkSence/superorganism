using Superorganism.Domain;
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
                Vector3 p = new(Mathf.Cos(a), 0, Mathf.Sin(a));
                if (stem) r *= SurfaceExperiment.StemProfile(p.x, p.z);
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

    // Tergites share a continuous shell. Drying and feeding flatten the
    // soft abdomen against the ground without moving the feeding end.
    private void FlyAbdomen(float fullness, Color silver, Color band)
    {
        const int sides = 26;
        for (int j = 0; j <= 50; j++)
        {
            int offset = vertices.Count;
            float t = j/50f;
            float seam = j % 10 == 0 ? 1f : j % 10 == 9 ? .42f : 0;
            float profile = Mathf.Sqrt(4*t*(1-t))*(1.16f-.48f*t)*(1f-.085f*seam);
            float rise = .142f*profile*Mathf.Lerp(.16f,1,fullness);
            float width = .156f*profile*Mathf.Lerp(.67f,1,fullness);
            float centre = Mathf.Lerp(.137f,.022f,t) + .062f*profile;
            centre = Mathf.Lerp(.026f + .032f*(1-t),centre,fullness);
            for (int i = 0; i < sides; i++)
            {
                float angle = 2*Mathf.PI*i/sides;
                float y = Mathf.Sin(angle), z = Mathf.Cos(angle);
                float dorsal = Mathf.Clamp01((-y-.91f)*17);
                Color plate = Color.Lerp(new(.55f,.42f,.236f), silver,t*t);
                float tint = (.28f+.72f*fullness)*(1-.7f*seam)*(1-.84f*dorsal);
                Vertex(new(-.012f+.53f*t,centre+rise*y,width*z),Color.Lerp(band,plate,tint));
                if (j>0) Quad(offset+i,offset+(i+1)%sides,sides);
            }
        }
    }

    // Supine housefly, long axis from the head towards the feeding point.
    internal Mesh Fly(float tissue)
    {
        Color silver = new(.40f,.39f,.35f), band = new(.094f,.083f,.074f);
        Color vein = new(.22f,.207f,.17f), wing = new(.58f,.584f,.534f,.14f);
        Oval(new(-.361f,.158f,0), new(.139f,.136f,.157f), silver, 20);
        int thorax = vertices.Count;
        Oval(new(-.116f,.156f,0), new(.212f,.153f,.169f), silver, 36);
        for (int i = thorax; i < vertices.Count; i++)
        {
            Vector3 p = vertices[i];
            float flank = Mathf.Abs(p.z);
            float stripe = Mathf.Min(Mathf.Abs(flank-.04f), Mathf.Abs(flank-.116f));
            float back = Mathf.Clamp01((.165f-p.y)*11f);
            float pleura = Mathf.Clamp01((p.y-.117f)*6f);
            float suture = Mathf.Clamp01(1f-Mathf.Abs(p.x+.073f+.25f*flank)*55f);
            colors[i] = Color.Lerp(silver, band, .24f + .38f*pleura +
                back*.53f*Mathf.Clamp01((.029f-stripe)*51f)+.23f*suture);
        }
        FlyAbdomen(Mathf.Sqrt(tissue), silver, band);
        for (int s = -1; s <= 1; s += 2)
        {
            int eye = vertices.Count;
            Oval(new(-.38f,.143f,s*.112f), new(.113f,.112f,.06f), band, 26);
            for (int i = eye; i < vertices.Count; i++)
            {
                var p = vertices[i];
                float height = (p.y-.143f)/.112f;
                p.x += .019f*height + .008f*height*height;
                p.z -= s*.023f*height*height;
                vertices[i] = p;
                float light = Mathf.Clamp01(.43f + .32f*height - (p.x+.38f)*1.6f);
                colors[i] = Color.Lerp(new(.116f,.035f,.023f), new(.52f,.176f,.105f), light);
            }
            // Marginal bristles along the cheek and the side of the thorax.
            for (int k = 0; k < 9; k++)
            {
                float t = (k-4)*.25f;
                Vector3 cheek = new(-.354f+.092f*t,.246f-.037f*t*t,s*.067f);
                Rod(cheek,cheek+new Vector3(.009f,.035f,s*.023f),.0025f,.0003f,band);
                Vector3 side = new(-.116f+.164f*t,.13f,s*(.16f-.066f*t*t));
                Rod(side,side+new Vector3(.047f,.012f,s*.029f),.003f,.0003f,band);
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
                Vector3 hip = new(-.2f+.098f*k,.231f,s*.084f);
                Vector3 knee = hip + new Vector3((k-1)*.146f,.159f-.031f*k+.026f*s,s*(.064f+.042f*k));
                var foot = knee + new Vector3((1-k)*.084f+.03f*s,.039f+.029f*s-.019f*k,-s*(.10f+.056f*k));
                Rod(hip,knee,.017f,.012f,band);
                Rod(knee,foot,.012f,.008f,band);
                var ankle = foot + new Vector3(-.045f+.032f*k,-.067f,-s*.046f);
                Rod(foot,ankle,.008f,.005f,band);
                Rod(ankle,ankle+new Vector3(.02f,-.044f,.019f*s),.005f,.002f,band);
                for (int n = 1; n <= 3; n++)
                {
                    var joint = Vector3.Lerp(knee, foot, .21f*n);
                    Rod(joint, joint + new Vector3(.022f,.036f,-s*.016f),.004f,.0007f,band);
                }
            }
        }
        return Finish("Housefly");
    }

    // Narrow the abdomen towards the thorax. Wax follows the curved cuticle.
    private void AphidAbdomen(bool nymph)
    {
        Color cuticle = nymph ? new(.174f,.099f,.079f,.55f) : new(.116f,.133f,.101f,.44f);
        const int sides = 28;
        for (int j = 0; j <= 36; j++)
        {
            int offset = vertices.Count;
            float t = j / 36f;
            float y = -.487f + .78f*t;
            float width = Mathf.Sqrt(Mathf.Max(0, 4*t*(1-t))) * (1.145f-.39f*t);
            float segment = .5f + .5f*Mathf.Cos(2*Mathf.PI*(y+.302f)/.094f);
            width *= 1 - .021f*segment;
            for (int i = 0; i < sides; i++)
            {
                float a = i * 2 * Mathf.PI / sides;
                float back = Mathf.Cos(a), lateral = Mathf.Sin(a);
                var colour = cuticle * (.93f + .14f*back - .18f*segment);
                if (nymph && back > 0 && Mathf.Abs(lateral) is > .3f and < .75f && j is 11 or 16 or 21)
                    colour = new(.8f,.81f,.72f,.22f);
                Vertex(new(.34f + .262f*width*back,y,.294f*width*lateral), colour);
                if (j > 0) Quad(offset + i,offset + (i + 1) % sides,sides);
            }
        }
    }

    internal Mesh Aphid(bool nymph)
    {
        Color dark = new(.086f,.083f,.071f,.56f);
        Color leg = new(.47f,.387f,.26f,.4f);
        AphidAbdomen(nymph);
        Oval(new(.32f,.216f,0), new(.185f,.157f,.207f), dark);
        Oval(new(.303f,.375f,0), new(.141f,.125f,.162f), dark);
        Rod(new(.374f,-.44f,0),new(.36f,-.52f,0),.043f,.018f,dark);
        Rod(new(.25f,.37f,0), new(0,.255f,0), .024f,.008f,dark);
        for (int s = -1; s <= 1; s += 2)
        {
            Oval(new(.33f,.40f,s*.15f), new(.038f,.04f,.035f), new Color(.21f,.057f,.032f), 10);
            Vector3 elbow = new(.37f,.66f,.32f*s);
            Rod(new(.29f,.45f,.085f*s),elbow,.021f,.014f,leg);
            Rod(elbow,new(.21f,.85f,.48f*s),.014f,.004f,dark);
            // Paired dorsal siphunculi are separate from the posterior droplet.
            Rod(new(.47f,-.29f,.166f*s), new(.611f,-.465f,.228f*s),.035f,.021f,dark);
            Rod(new(.611f,-.465f,.228f*s),new(.62f,-.476f,.232f*s),.026f,.024f,dark);
            Oval(new(.341f,-.305f,s*.254f), new(.035f,.031f,.029f), dark, 8);
            Oval(new(.341f,.073f,s*.217f), new(.027f,.032f,.026f), dark, 8);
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

    private static Vector3 Convert(System.Numerics.Vector3 p) => new(p.X, p.Y, p.Z);

    internal Mesh Bean(BeanCanopy canopy, float vigour, Transform origin, out FoliageContact surface)
    {
        surface = new FoliageContact(origin, vertices, indices);
        float r = SurfaceExperiment.StemRadius;
        Color stem = new(.37f,.55f,.216f,.64f);
        Color green = Color.Lerp(new(.482f,.414f,.121f),new(.147f,.405f,.251f),Mathf.Pow(vigour,.36f));
        float node = SurfaceExperiment.Node;
        Rod(Vector3.down*.012f,Vector3.up*.39f,SurfaceExperiment.BasalRadius(-.012f),r,stem,true);
        Rod(Vector3.up*.39f,Vector3.up*node,r,r,stem,true);
        Vector3 Shoot(float t) => Convert(canopy.Shoot(t));
        for (int k = 0; k < 10; k++)
            Rod(Shoot(k*.1f),Shoot((k+1)*.1f),r-k*.01f,r-(k+1)*.01f,stem,true);
        surface.Include(FoliageContact.Stem, 0);
        for (int i = 0; i < canopy.Count; i++)
        {
            var branch = canopy.At(i);
            float size = branch.Scale;
            int side = branch.Side;
            if (i != 1)
                Leaf(new BeanCanopy.Blade(branch.Base, new(side*.62f,1,-.38f),.61f*size,.19f*size,side*.73f),stem);
            int petiole = indices.Count;
            Rod(Convert(branch.Base),Convert(branch.Joint),branch.Radius(0),branch.Radius(1),stem);
            surface.Include(i * 2, petiole);
            surface.Include(i * 2 + 1, petiole);
            for (int s = -1; s <= 1; s += 2)
            {
                var blade = s < 0 ? branch.Near : branch.Far;
                int start = indices.Count;
                Rod(Convert(branch.Joint),Convert(blade.Root),.037f*size,.026f*size,stem);
                Leaf(blade,Color.Lerp(green,stem,i*i*.019f) * (.81f+.081f*i));
                surface.Include(i * 2 + (s < 0 ? 0 : 1), start);
            }
        }
        for (int s = -1; s <= 1; s += 2)
        {
            Leaf(new BeanCanopy.Blade(canopy.Shoot(.91f),new(.41f*s,1,.21f*s),1.01f,.245f,.84f*s),stem);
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

    private void Leaf(BeanCanopy.Blade blade, Color color)
    {
        for (int i = 0; i <= 24; i++)
        {
            for (int j = -6; j <= 6; j++)
            {
                float x = j/6f, t = i/24f;
                Vertex(Convert(blade.Point(t,x)),color,x,t);
                if (i > 0 && j > -6) Quad(vertices.Count-2,vertices.Count-1,13);
            }
        }
    }
}
