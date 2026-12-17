using System;
using System.Collections.Generic;
using UnityEngine;
using Superorganism.Application;
using Superorganism.Domain;
using Vector3 = UnityEngine.Vector3;

internal sealed class LiveColonyView : IDisposable
{
    private readonly Transform root;
    private readonly Camera camera;
    private readonly Material shell, joints, soilLoad, queenShell, youngShell, broodMaterial;
    private readonly Material[] foodMaterials;
    private readonly SurfaceEcologyView ecology;
    private readonly LiveNestMesh soil;
    private readonly LiveColonySession colony = new();
    private readonly Dictionary<int, ReplayAnt> ants = new();
    private readonly Dictionary<int, Transform> brood = new();
    private readonly HashSet<int> visible = new();
    private readonly List<int> expired = new();
    private readonly List<Transform> spoil = new();
    private int revision = -1;
    private int speed = 4;
    private float ticks;
    private bool running;
    public const float PanelHeight = 177;
    public const float PanelWidth = 504;

    public LiveColonyView(Transform parent, Camera camera, Vector3 origin,
        Material shell, Material joints, Material load, Material soilMaterial, Material sectionMaterial)
    {
        this.camera = camera;
        this.shell = shell;
        this.joints = joints;
        soilLoad = load;
        root = new GameObject("Live colony").transform;
        root.SetParent(parent, false);
        root.position = origin;
        queenShell = Tint(shell, new Color(0.21f, 0.105f, 0.066f));
        youngShell = Tint(shell, new Color(0.65f, 0.43f, 0.25f));
        broodMaterial = Tint(joints, new Color(0.84f, 0.75f, 0.60f));
        foodMaterials = new[]
        {
            Tint(load, new Color(0.94f, 0.57f, 0.13f)),
            Tint(load, new Color(0.56f, 0.78f, 0.76f)),
            Tint(joints, new Color(0.28f, 0.15f, 0.083f))
        };
        ecology = new SurfaceEcologyView(root, origin, joints, soilMaterial, sectionMaterial);
        soil = new LiveNestMesh(root, sectionMaterial);
        Reset(42);
    }

    public void Update(float delta)
    {
        if (!running) return;
        ticks += delta * speed * LiveColonySession.TicksPerSecond;
        int budget = Mathf.Min((int)ticks, 48);
        if (budget == 0) return;
        for (int i = 0; i < budget; i++)
        {
            colony.Step();
            ticks--;
            // Keep each grip visible at inspection speeds even on a slow frame.
            if (speed <= 4 && revision != colony.SoilRevision)
            {
                ticks = Mathf.Min(ticks, 1);
                break;
            }
        }
        Present();
    }

    public void Reset(int seed)
    {
        colony.Reset(seed);
        running = false;
        ticks = 0;
        revision = -1;
        foreach (var ant in ants.Values) UnityEngine.Object.Destroy(ant.Root);
        ants.Clear();
        foreach (var young in brood.Values) UnityEngine.Object.Destroy(young.gameObject);
        brood.Clear();
        Present();
        FocusNest();
    }

    public void FocusQueen() => Focus(colony.Queen().Position, 0.48f);
    public void FocusChamber() => Focus(colony.Chamber, 0.72f);

    private void FocusNest()
    {
        float depth = -colony.Chamber.Y;
        Focus(new System.Numerics.Vector3(0, -depth * 0.45f, 0), depth * 0.5f + 0.68f);
    }

    private void Focus(System.Numerics.Vector3 point, float zoom)
    {
        Vector3 position = root.position + Convert(point);
        camera.transform.position = new Vector3(position.x, position.y + 0.08f, root.position.z - 35);
        camera.orthographicSize = zoom;
    }

    private static Vector3 Convert(System.Numerics.Vector3 p) => new(p.X, p.Y, p.Z);

    public void Present()
    {
        ecology.Observe(colony.Surface);
        if (revision != colony.SoilRevision)
        {
            soil.Rebuild(colony);
            revision = colony.SoilRevision;
        }

        int portions = colony.SoilPile + colony.DroppedCount;
        for (int i = 0; i < portions; i++)
        {
            if (i == spoil.Count) spoil.Add(ReplayAnt.Part(root, "Excavated soil", soilLoad));
            Transform lump = spoil[i];
            lump.gameObject.SetActive(true);
            float angle = i * 2.4f;
            float radius = Mathf.Sqrt(i) * 0.026f;
            float height = 0.02f + 0.025f * (Mathf.Sqrt(colony.SoilPile) - Mathf.Sqrt(i));
            lump.localPosition = i < colony.SoilPile
                ? Convert(colony.PilePosition) + new Vector3(Mathf.Cos(angle) * radius, height, Mathf.Sin(angle) * radius)
                : Convert(colony.DroppedPosition(i - colony.SoilPile));
            lump.localScale = new Vector3(0.066f, 0.046f, 0.057f) * Mathf.Pow(colony.SoilMass(i) / 140f, 1f / 3);
        }
        for (int i = portions; i < spoil.Count; i++) spoil[i].gameObject.SetActive(false);

        visible.Clear();
        if (colony.QueenAlive) DrawAnt(colony.Queen());
        for (int i = 0; i < colony.WorkerCount; i++) DrawAnt(colony.Worker(i));
        expired.Clear();
        foreach (var item in ants)
            if (!visible.Contains(item.Key)) expired.Add(item.Key);
        foreach (int id in expired) { UnityEngine.Object.Destroy(ants[id].Root); ants.Remove(id); }

        visible.Clear();
        for (int i = 0; i < colony.BroodCount; i++)
        {
            var young = colony.Young(i);
            visible.Add(young.Id);
            if (!brood.TryGetValue(young.Id, out Transform body))
            {
                body = ReplayAnt.Part(root, "Brood " + young.Id, broodMaterial);
                brood.Add(young.Id, body);
            }
            float size = young.Stage switch
            {
                BroodStage.Egg => 0.025f,
                BroodStage.Larva => 0.035f + young.Progress * 0.016f,
                _ => 0.067f
            };
            body.localPosition = Convert(young.Position) + Vector3.up * size * 0.51f;
            body.localScale = new Vector3(size * 1.69f, size, size * 0.88f);
        }
        expired.Clear();
        foreach (var item in brood)
            if (!visible.Contains(item.Key)) expired.Add(item.Key);
        foreach (int id in expired) { UnityEngine.Object.Destroy(brood[id].gameObject); brood.Remove(id); }
    }

    private void DrawAnt(LiveColonySession.AntView ant)
    {
        visible.Add(ant.Id);
        if (!ants.TryGetValue(ant.Id, out var model))
        {
            Material body = ant.Id == 1 ? queenShell : ant.Hardened ? shell : youngShell;
            model = new ReplayAnt(root, body, joints, soilLoad);
            ants.Add(ant.Id, model);
        }
        model.SetHardened(ant.Hardened, youngShell, shell);
        Vector3 heading = Convert(ant.Heading);
        bool vertical = Mathf.Abs(heading.y) > 0.83f;
        Vector3 normal = vertical ? Vector3.back : Vector3.up;
        var pose = new ExcavationReplay.Worker
        {
            heading = new Vector3(heading.x, heading.y, -heading.z),
            up = new Vector3(normal.x, normal.y, -normal.z),
            size = ant.Size,
            travel = ant.Travel,
            activity = ant.Contact.HasValue ? "cut" : ant.Moving ? ant.Soil || ant.Load > 0 ? "haul" : "walk" : ant.Action switch
            {
                AntAction.Dig or AntAction.Open => "cut",
                AntAction.Care or AntAction.Donate => "feed",
                AntAction.Collect => "load",
                AntAction.CarrySoil or AntAction.Return => "haul",
                AntAction.Harden => "harden",
                AntAction.Lay or AntAction.Rest => "rest",
                _ => "walk"
            },
            action_progress = (ant.ActionTicks % 16) / 16f,
            soil_load = ant.Mass
        };
        Vector3 position = root.position + Convert(ant.Position);
        // In the fine tunnels positions describe the body axis. On the surface they
        // describe the feet. Brace against the indicated face with the jaw tips.
        if (ant.Contact.HasValue && ant.Id != 1)
            position = root.position + Convert(ant.Contact.Value) - heading * (0.173f * ant.Size);
        else if (!vertical && !ant.Expanding && !ant.Contact.HasValue)
            position += normal * (0.075f * ant.Size);
        Material cargo = ant.Soil ? soilLoad : foodMaterials[(int)ant.Food];
        model.Present(pose, pose, 0, position, 0.075f * ant.Size, (float)ant.Load, cargo, 140f);
    }

    public void DrawControls(Action returnToReplay)
    {
        GUI.Box(new Rect(8, 8, 488, 180), $"Kolonie live · Tick {colony.Tick} · Saatwert {colony.Seed}");
        if (Button(16, 33, 75, running ? "Pause" : "Start")) running = !running;
        if (Button(95, 33, 83, "Einzeltick")) { running = false; colony.Step(); Present(); }
        if (Button(182, 33, 58, speed + "×")) speed = speed >= 32 ? 1 : speed * (speed < 4 ? 4 : 2);
        if (Button(244, 33, 72, "Neustart")) Reset(colony.Seed);
        if (Button(320, 33, 68, "Seed +1")) Reset(colony.Seed + 1);
        if (Button(392, 33, 96, "Grabaufnahme")) returnToReplay();

        if (Button(16, 60, 75, "Königin")) FocusQueen();
        if (Button(95, 60, 83, "Kammer")) FocusChamber();
        if (Button(182, 60, 86, "Oberfläche")) Focus(System.Numerics.Vector3.Zero, 1.37f);
        if (Button(272, 60, 117, WeatherLabel(colony.Climate)))
            colony.Climate = (Climate)(((int)colony.Climate + 1) % 3);
        if (Button(393, 60, 95, colony.Cool ? "Kühl" : "Temperiert")) colony.Cool = !colony.Cool;

        string nest = colony.Sealed ? "Verschlossen" : colony.Opened ? "Geöffnet" : "Gründung";
        string queen = colony.QueenAlive ? ActivityLabel(colony.Queen().Action) : "Verendet";
        GUI.Label(new Rect(16, 87, 472, 19), $"{nest} · Königin {queen} · Reserven {colony.Reserves:0.00} · Wasser {colony.Hydration:P0}");
        GUI.Label(new Rect(16, 107, 472, 19), $"Brut {colony.BroodCount} · Arbeiterinnen {colony.WorkerCount} · Futterübergaben {colony.Donations}");
        GUI.Label(new Rect(16, 131, 295, 23), $"Brutpflege durch Königin {colony.QueenFeeds} · Arbeiterinnen {colony.WorkerFeeds}");
        GUI.Label(new Rect(16, 155, 470, 21), $"Nestausbau {colony.ExpansionCuts} Portionen · Erdhaufen {colony.SoilPile}");
        if (Button(320, 130, 168, "Arbeiterinnen entfernen"))
        {
            colony.RemoveWorkers();
            Present();
        }
    }

    private static bool Button(int x, int y, int width, string label) =>
        GUI.Button(new Rect(x, y, width, 23), label);

    private static string WeatherLabel(Climate weather) => weather switch
    {
        Climate.Moist => "Feuchte Tage", Climate.Dry => "Trockenheit", _ => "Wechselwetter"
    };

    private static string ActivityLabel(AntAction act) => act switch
    {
        AntAction.SearchSite => "sucht", AntAction.Dig => "gräbt", AntAction.CarrySoil => "trägt Erde",
        AntAction.Seal => "verschließt", AntAction.Care => "pflegt Brut", AntAction.Lay => "legt Eier", _ => "ruht"
    };

    private static Material Tint(Material template, Color color)
    {
        var material = new Material(template);
        material.SetColor("_BaseColor", color);
        return material;
    }

    public void Dispose()
    {
        ecology.Dispose();
        soil.Release();
        UnityEngine.Object.Destroy(root.gameObject);
        foreach (Material material in foodMaterials) UnityEngine.Object.Destroy(material);
        UnityEngine.Object.Destroy(queenShell);
        UnityEngine.Object.Destroy(youngShell);
        UnityEngine.Object.Destroy(broodMaterial);
    }

    public bool AdvanceTo(int tick, System.Func<LiveColonySession, bool> condition)
    {
        while (colony.Tick < tick && !condition(colony)) colony.Step();
        Present();
        FocusNest();
        return condition(colony);
    }
}
