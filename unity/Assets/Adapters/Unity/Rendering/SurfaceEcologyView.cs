using System;
using UnityEngine;
using Superorganism.Application;


internal sealed class SurfaceEcologyView : IDisposable
{
    private readonly Transform root;
    private readonly Material anatomy, nectar, honeydew;
    private readonly Mesh[] flyMeshes = new Mesh[7];
    private readonly Mesh juvenile, adult;
    public Mesh AphidMesh(bool nymph) => nymph ? juvenile : adult;
    public Material Anatomy => anatomy;
    private readonly RootSection roots;
    private readonly Material tissue;
    private readonly Transform specimen;
    private readonly MeshFilter specimenShoot, specimenRoots, specimenHairs;
    private int specimenIndex;
    private PlantView mounted;
    private readonly MeshRenderer specimenRenderer;
    public const float SpecimenX = 96;
    private readonly PlantView[] plants;
    private readonly Material soil, section;
    private SurfaceExperiment experiment = new();
    public Vector3 Focus { get; }

    public SurfaceEcologyView(Transform parent, Vector3 surface, Material template, Material soil, Material section)
    {
        Focus = surface + Vector3.up * 5.1f;
        this.soil = soil;
        this.section = section;
        root = new GameObject("Surface ecosystem").transform;
        root.SetParent(parent, false);
        root.position = surface;
        anatomy = new Material(Resources.Load<Shader>("Bean"));
        juvenile = new SurfaceAnatomy().Aphid(true);
        adult = new SurfaceAnatomy().Aphid(false);
        for (int i = 0; i < flyMeshes.Length; i++)
            flyMeshes[i] = new SurfaceAnatomy().Fly(i / (flyMeshes.Length - 1f));
        nectar = Tint(template, new Color(0.95f, 0.59f, 0.16f));
        honeydew = Tint(template, new Color(0.55f, 0.73f, 0.71f));
        honeydew.SetFloat("_Smoothness", .95f);
        nectar.SetFloat("_Smoothness", .87f);
        roots = new RootSection(experiment.PatchCount, surface, soil, section);
        tissue = new Material(Resources.Load<Shader>("RootTissue"));
        tissue.SetVector("_SectionFront", new Vector4(0, 0, 1, -surface.z + LiveColonySession.SliceDepth * .5f));
        specimen = new GameObject("Live botanical specimen").transform;
        specimen.SetParent(root, false);
        // Keep even the tilted, fully grown taproot behind the section clip plane.
        specimen.localPosition = new Vector3(SpecimenX, 0, 19);
        specimenShoot = SpecimenPart("Shoot", anatomy);
        specimenRenderer = specimenShoot.GetComponent<MeshRenderer>();
        specimenRoots = SpecimenPart("Roots", tissue);
        specimenHairs = SpecimenPart("Root hairs", tissue);
        plants = new PlantView[experiment.PatchCount];
        for (int i = 0; i < plants.Length; i++)
        {
            var position = SurfaceExperiment.PatchPosition(i);
            Vector3 offset = new(position.X, position.Y, position.Z);
            plants[i] = new PlantView(this, offset, i);
        }
        Refresh();
    }

    private MeshFilter SpecimenPart(string name, Material material)
    {
        var part = new GameObject(name);
        part.transform.SetParent(specimen, false);
        part.AddComponent<MeshRenderer>().sharedMaterial = material;
        return part.AddComponent<MeshFilter>();
    }

    public void SetSection(Vector3 origin, Quaternion rotation, float thickness)
    {
        Vector3 normal = rotation * Vector3.forward;
        float offset = .5f * thickness - Vector3.Dot(root.position + origin, normal);
        tissue.SetVector("_SectionFront", new Vector4(normal.x, normal.y, normal.z, offset));
        tissue.SetFloat("_SectionWidth", thickness);
        roots.SetSection(origin, rotation, thickness);
    }

    public void ShowSpecimen(bool show)
    {
        specimen.gameObject.SetActive(show);
        if (show)
        {
            tissue.SetVector("_SectionFront", new Vector4(0, 0, 0, 1));
            tissue.SetFloat("_SectionWidth", 0);
        }
    }

    public void ShowAllRootDepths(bool overview) => roots.ShowAllDepths(overview);

    public Vector3 RootFocus { get; set; }

    public void MagnifyRoot(bool enabled)
    {
        var detail = enabled ? roots.RootHairs(specimenIndex, RootFocus) : null;
        if (specimenHairs.sharedMesh != detail) specimenHairs.sharedMesh = detail;
    }

    public void RotatePlant(int index, Quaternion orientation)
    {
        specimenIndex = index;
        specimen.localRotation = orientation;
        specimenShoot.sharedMesh = plants[index].Shoot;
        specimenRoots.sharedMesh = roots.At(index);
    }

    public void ReturnVisitors()
    {
        mounted?.ReturnVisitors();
        mounted = null;
    }

    public void DisplayVisitors()
    {
        mounted = plants[specimenIndex];
        mounted.DisplayVisitors(specimen, specimenRenderer);
    }

    public void AttachWorker(Transform worker, int patch)
    {
        var target = patch < 0 ? root.parent : plants[patch].Visitors;
        if (worker.parent != target) worker.SetParent(target, true);
    }

    public void Observe(SurfaceExperiment current)
    {
        experiment = current;
        Refresh();
    }

    private static Material Tint(Material template, Color color)
    {
        var material = new Material(template);
        material.SetColor("_BaseColor", color);
        return material;
    }

    public void Reset()
    {
        experiment = new SurfaceExperiment();
        Refresh();
    }

    public void Advance(Weather weather)
    {
        experiment.AdvanceDay(weather);
        Refresh();
    }

    private void Refresh()
    {
        roots.Refresh(experiment);
        var centres = Vector4.zero;
        var moisture = Vector4.zero;
        for (int i = 0; i < plants.Length; i++)
        {
            SurfaceExperiment.PatchView patch = experiment.Observe(i);
            plants[i].Present(experiment, patch);
            centres[i] = plants[i].Position.x;
            moisture[i] = (float)patch.Moisture;
        }
        if (specimenShoot.sharedMesh != plants[specimenIndex].Shoot)
            RotatePlant(specimenIndex, specimen.localRotation);
        centres.w = plants.Length;
        soil.SetVector("_WetCentres", centres);
        soil.SetVector("_Moisture", moisture);
        section.SetVector("_WetCentres", centres);
        section.SetVector("_Moisture", moisture);
    }

    public Vector3 NectarContact(int patch, int side) => plants[patch].NectarContact(side);
    public void ShadeFoliage(int patch, Transform body, float size) => plants[patch].Shade(body, size);

    public void ApplyFootfallShadows()
    {
        foreach (var plant in plants) plant.ApplyShadows();
    }

    public FoliageContact Foliage(int patch) => plants[patch].Contact;

    // The side camera looks down +Z. Test the actual triangles only when a
    // requested observation stop has a candidate, without adding colliders.
    public bool ClearView(Vector3 centre, Vector3 span)
    {
        foreach (var plant in plants)
            if (plant.Obscures(centre, span)) return false;
        return true;
    }

    public void DrawControls()
    {
        float x = 8, y = 81;
        GUI.Box(new Rect(x, y, 392, 87), $"Oberfläche · Tag {experiment.Day}");
        if (GUI.Button(new Rect(x + 8, y + 22, 111, 24), "Trockener Tag")) Advance(Weather.Dry);
        if (GUI.Button(new Rect(x + 123, y + 22, 111, 24), "Regentag")) Advance(Weather.Rain);
        if (GUI.Button(new Rect(x + 238, y + 22, 145, 24), "Versuch zurücksetzen")) Reset();
        var patch = experiment.Observe(1);
        GUI.Label(new Rect(x + 8, y + 47, 378, 20),
            $"Mittlere Pflanze · Bodenfeuchte {patch.Moisture:P0} · {patch.Height / SurfaceExperiment.Millimetre / 10:F1} cm");
        GUI.Label(new Rect(x + 8, y + 65, 384, 20),
            $"{patch.Aphids} Läuse · Honigtau {patch.Honeydew:0.0} · Nektar {patch.Nectar:0.0} · Insekt {patch.Insect:0.0}");
    }

    public void Dispose()
    {
        roots.Dispose();
        foreach (var plant in plants) plant.Release();
        UnityEngine.Object.Destroy(juvenile);
        UnityEngine.Object.Destroy(adult);
        foreach (var fly in flyMeshes) UnityEngine.Object.Destroy(fly);
        if (root) UnityEngine.Object.Destroy(root.gameObject);
        foreach (Material material in new[] { anatomy, nectar, honeydew, tissue })
            UnityEngine.Object.Destroy(material);
    }

    private sealed class PlantView
    {
        private readonly int index;
        private readonly Transform origin;
        private readonly Transform[] nectar = new Transform[2];
        private readonly MeshFilter[] flies = new MeshFilter[SurfaceExperiment.FallSites];
        private readonly Mesh[] flyMeshes;
        private readonly MeshFilter bean;
        private readonly MeshRenderer foliageRenderer;
        private readonly MaterialPropertyBlock shadows = new();
        private readonly Vector4[] bodies = new Vector4[16];
        private int bodyCount;
        private bool shaded;

        // Keep a single set of animals. Pose contacts against the upright plant
        // before rotating the whole community as one rigid group for inspection.
        public readonly Transform Visitors;
        public void ReturnVisitors() => Visitors.SetParent(origin, false);

        public void DisplayVisitors(Transform specimen, MeshRenderer shoot)
        {
            Visitors.SetParent(specimen, false);
            shoot.SetPropertyBlock(shaded ? shadows : null);
        }

        public void Shade(Transform body, float size)
        {
            if (bodyCount * 2 >= bodies.Length) return;
            Vector3 p = origin.InverseTransformPoint(body.position);
            bodies[bodyCount * 2] = new Vector4(p.x, p.y, p.z, 1f / size);
            bodies[bodyCount * 2 + 1] = origin.InverseTransformDirection(body.forward);
            bodyCount++;
        }

        public void ApplyShadows()
        {
            if (bodyCount > 0)
            {
                shadows.SetVectorArray("_Visitors", bodies);
                shadows.SetFloat("_VisitorCount", bodyCount);
                foliageRenderer.SetPropertyBlock(shadows);
            }
            else if (shaded) foliageRenderer.SetPropertyBlock(null);
            shaded = bodyCount > 0;
            bodyCount = 0;
        }

        public Mesh Shoot => bean.sharedMesh;
        public FoliageContact Contact;
        private readonly SurfaceEcologyView view;
        private readonly MeshFilter[] aphids = new MeshFilter[SurfaceExperiment.Sites];
        private readonly Transform[] drops = new Transform[SurfaceExperiment.Sites];
        private float height, vigour;
        public Vector3 Position => origin.position;
        public Vector3 NectarContact(int side) => nectar[side].position;

        public PlantView(SurfaceEcologyView view, Vector3 offset, int index)
        {
            this.index = index;
            this.view = view;
            origin = new GameObject("Broad bean " + index).transform;
            origin.SetParent(view.root, false);
            origin.localPosition = offset;
            Visitors = new GameObject("Stem community").transform;
            ReturnVisitors();
            bean = MeshPart("Stem and foliage", view.anatomy);
            foliageRenderer = bean.GetComponent<MeshRenderer>();
            MeshPart("Root tissue", view.tissue).sharedMesh = view.roots.At(index);
            for (int side = 0; side < nectar.Length; side++)
                nectar[side] = Part(Visitors, "Extrafloral nectar", view.nectar,
                    Convert(SurfaceExperiment.Nectary(side)), Vector3.zero);
            for (int i = 0; i < aphids.Length; i++)
            {
                aphids[i] = MeshPart("Black bean aphid", view.anatomy);
                aphids[i].transform.SetParent(Visitors, false);
                drops[i] = Part(Visitors, "Honeydew", view.honeydew, Vector3.zero, Vector3.zero);
            }
            flyMeshes = view.flyMeshes;
            for (int site = 0; site < flies.Length; site++)
            {
                var fly = flies[site] = MeshPart("Insect remains", view.anatomy);
                fly.transform.localScale = Vector3.one * SurfaceExperiment.FlyLength;
            }
        }

        private MeshFilter MeshPart(string name, Material material)
        {
            var part = new GameObject(name);
            part.transform.SetParent(origin, false);
            part.AddComponent<MeshRenderer>().sharedMaterial = material;
            return part.AddComponent<MeshFilter>();
        }

        public void Release() => UnityEngine.Object.Destroy(bean.sharedMesh);

        private readonly System.Collections.Generic.List<Vector3> points = new();
        private readonly System.Collections.Generic.List<int> triangles = new();
        public bool Obscures(Vector3 centre, Vector3 span)
        {
            centre -= origin.localPosition;
            bean.sharedMesh.GetVertices(points);
            bean.sharedMesh.GetTriangles(triangles, 0);
            for (int i = 0; i < triangles.Count; i += 3)
            {
                var a = points[triangles[i]];
                var u = points[triangles[i+1]] - a;
                var v = points[triangles[i+2]] - a;
                float det = u.x * v.y - u.y * v.x;
                if (Mathf.Abs(det) < 1e-8f) continue;
                for (int k = -1; k <= 1; k++)
                {
                    var d = centre + k * span - a;
                    float s = (d.x * v.y - d.y * v.x) / det;
                    float t = (u.x * d.y - u.y * d.x) / det;
                    if (s >= 0 && t >= 0 && s + t <= 1 && s * u.z + t * v.z < d.z) return true;
                }
            }
            return false;
        }

        private static Vector3 Convert(System.Numerics.Vector3 p) => new(p.X,p.Y,p.Z);

        public void Present(SurfaceExperiment surface, SurfaceExperiment.PatchView patch)
        {
            if (height != patch.Height || vigour != (float)patch.Vigour)
            {
                Release();
                height = patch.Height;
                vigour = (float)patch.Vigour;
                bean.sharedMesh = new SurfaceAnatomy().Bean(patch.Canopy, vigour, origin, out Contact);
            }
            for (int i = 0; i < aphids.Length; i++)
            {
                var current = surface.ObserveAphid(index, i);
                aphids[i].gameObject.SetActive(current.HasValue);
                if (!current.HasValue)
                {
                    drops[i].gameObject.SetActive(false);
                    continue;
                }
                var aphid = current.Value;
                var shape = view.AphidMesh(aphid.Nymph);
                if (aphids[i].sharedMesh != shape) aphids[i].sharedMesh = shape;
                var body = aphids[i].transform;
                body.localPosition = Convert(aphid.Feet);
                body.localRotation = Quaternion.FromToRotation(Vector3.right, Convert(aphid.Normal))
                    * Quaternion.AngleAxis(aphid.Tilt * Mathf.Rad2Deg, Vector3.right);
                body.localScale = Vector3.one * aphid.Length;
                drops[i].localPosition = Convert(aphid.Drop);
                UpdatePortion(drops[i], aphid.Presented, Vector3.one * .090f);
            }
            // A full gland holds half the plant's standing nectar budget.
            for (int side = 0; side < nectar.Length; side++)
            {
                var drop = nectar[side];
                UpdatePortion(drop, (side == 0 ? patch.LeftNectar : patch.RightNectar) * 2, Vector3.one * .080f);
                drop.localPosition = Convert(SurfaceExperiment.Nectary(side)
                    + SurfaceExperiment.StemNormal(side) * (.28f * drop.localScale.x));
            }
            for (int site = 0; site < flies.Length; site++)
            {
                var fly = flies[site];
                fly.gameObject.SetActive(surface.HasRemains(index, site));
                if (!fly.gameObject.activeSelf) continue;
                var location = Convert(surface.FlyOffset(index, site));
                location.y = .001f;
                if (fly.transform.localPosition != location)
                {
                    fly.transform.localPosition = location;
                    fly.transform.localRotation = Quaternion.FromToRotation(Vector3.right, -Convert(surface.FlyAxis(index, site)));
                }
                int stage = Mathf.RoundToInt(surface.TissueFraction(index, site) * (flyMeshes.Length - 1));
                if (fly.sharedMesh != flyMeshes[stage]) fly.sharedMesh = flyMeshes[stage];
            }
        }

        private static void UpdatePortion(Transform item, double amount, Vector3 fullSize)
        {
            item.gameObject.SetActive(amount > 0);
            item.localScale = fullSize * Mathf.Pow((float)amount, 1f / 3);
        }

        private static Transform Part(Transform parent, string name, Material material,
            Vector3 point, Vector3 size, float angle = 0)
        {
            Transform part = ReplayAnt.Part(parent, name, material);
            part.localPosition = point;
            part.localScale = size;
            part.localRotation = Quaternion.Euler(0, 0, angle);
            return part;
        }
    }

    public static void VerifyModel()
    {
        var dry = new SurfaceExperiment();
        var wet = new SurfaceExperiment();
        var duplicate = new SurfaceExperiment();
        for (int day = 0; day < 14; day++)
        {
            Weather weather = day % 2 == 0 ? Weather.Rain : Weather.Dry;
            dry.AdvanceDay(Weather.Dry);
            wet.AdvanceDay(weather);
            duplicate.AdvanceDay(weather);
        }
        var a = dry.Observe(1);
        var b = wet.Observe(1);
        if (b.Moisture <= a.Moisture || b.Height <= a.Height || b.Aphids <= a.Aphids ||
            b.Nectar <= a.Nectar || b.Honeydew <= a.Honeydew || b.Insect <= 0 ||
            b.Honeydew != duplicate.Observe(1).Honeydew)
            throw new InvalidOperationException("The repeatable surface experiment did not distinguish rain from drought.");
        Debug.Log($"Verified surface experiment day {wet.Day}, moisture {b.Moisture:F2} vs {a.Moisture:F2}.");
    }
}
