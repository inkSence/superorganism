using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public sealed class ExcavationReplay : MonoBehaviour
{
    [Serializable] public sealed class Recording
    {
        public string format;
        public int tick_rate, worker, ground;
        public float cell_size, height;
        public Vector3 focus;
        public Frame[] frames;
    }

    [Serializable] public sealed class Frame
    {
        public int tick, cut, revision, removed, deposited;
        public string activity;
        public Block[] blocks;
        public Worker[] workers;
        public Pile[] piles;

        public bool OverlapsSubject(Worker worker, int subject)
        {
            foreach (var other in workers)
                if (other.id == subject)
                {
                    Vector2 projectedOffset = worker.position - other.position;
                    return projectedOffset.sqrMagnitude < 0.1f;
                }
            return false;
        }
    }

    [Serializable] public sealed class Block
    {
        public string key;
        public Surface[] surfaces;
    }

    [Serializable] public sealed class Surface
    {
        public Vector3[] vertices, shading;
        public int[] triangles;
    }

    [Serializable] public sealed class Worker
    {
        public int id, soil_load;
        public Vector3 position, heading, up;
        public float size, travel, action_progress;
        public string activity;
    }

    [Serializable] public sealed class Pile
    {
        public Vector3 cell;
        public int amount;
    }

    public Material soil, section, shell, joints, load;
    public Camera sideCamera;
    private readonly Dictionary<string, MeshFilter[]> terrain = new();
    private readonly Dictionary<int, ReplayAnt> ants = new();
    private readonly List<Transform> piles = new();
    private Recording recording;
    private int index;
    private bool playing;
    private float elapsed;
    private float speed = 0.25f;
    private int sectionDepth = -1;
    private float InitialZoom => recording.height * 0.27f;
    private Vector2? drag;
    private float pinch;
    private Vector2 pan;
    private SurfaceEcologyView ecology;
    private bool showSurface;
    private LiveColonyView live;

    public static Recording LoadRecording()
    {
        var asset = Resources.Load<TextAsset>("Excavation");
        if (!asset) throw new InvalidOperationException("Run the Godot excavation recorder first.");
        var data = JsonUtility.FromJson<Recording>(asset.text);
        if (data.format != "superorganism-excavation-v2" || data.tick_rate <= 0 ||
            data.cell_size <= 0 || data.frames == null || data.frames.Length == 0)
            throw new InvalidOperationException("Invalid excavation recording.");
        return data;
    }

    private void Start()
    {
        var soilColor = Resources.Load<Texture2D>("brown_mud_diff_2k");
        var soilNormal = Resources.Load<Texture2D>("brown_mud_nor_gl_2k");
        if (!soilColor || !soilNormal) throw new InvalidOperationException("Missing soil texture.");
        foreach (var material in new[] { soil, section })
        {
            material.SetTexture("_Loam", soilColor);
            material.SetTexture("_LoamNormal", soilNormal);
        }
        load.SetTexture("_BaseMap", soilColor);
        load.SetTextureScale("_BaseMap", new Vector2(0.14f, 0.09f));
        load.SetColor("_BaseColor", new Color(1.12f, 0.99f, 0.83f));
        load.SetFloat("_Smoothness", 0.02f);
#if UNITY_STANDALONE_LINUX || UNITY_STANDALONE_WIN
        string[] args = Environment.GetCommandLineArgs();
        bool niches = Array.IndexOf(args, "--verify-niches") >= 0;
        if (niches || Array.IndexOf(args, "--verify-colony") >= 0)
        {
            try
            {
                Debug.Log("Verified live colony: " + (niches
                    ? Superorganism.Application.LiveColonyExperiments.VerifyNiches()
                    : Superorganism.Application.LiveColonyExperiments.Verify()));
                Application.Quit();
            }
            catch (Exception problem)
            {
                Debug.LogException(problem);
                Application.Quit(1);
            }
            enabled = false;
            return;
        }
        int capture = Array.IndexOf(args, "--capture-excavation");
        if (capture >= 0 && capture + 1 < args.Length)
        {
            StartReplay();
            StartCoroutine(Capture(args[capture + 1]));
            return;
        }
        int captureExperiment = Array.IndexOf(args, "--capture-experiment");
        if (captureExperiment >= 0 && captureExperiment + 1 < args.Length)
        {
            Application.runInBackground = true;
            StartLive();
            StartCoroutine(CaptureExperiment(args[captureExperiment + 1]));
            return;
        }
        int column = Array.IndexOf(args, "--capture-column");
        if (column >= 0)
        {
            if (column + 3 >= args.Length || !int.TryParse(args[column + 2], out int seed) ||
                !int.TryParse(args[column + 3], out int ticks) || ticks < 1 || ticks > 150000)
            {
                Debug.LogError("Expected --capture-column DIRECTORY SEED TICKS [Established|Lobed|Steep]");
                Application.Quit(1);
                return;
            }
            var behavior = Superorganism.Application.DiggingBehavior.Established;
            if (column + 4 < args.Length) Enum.TryParse(args[column + 4], out behavior);
            Application.runInBackground = true;
            StartLive();
            StartCoroutine(CaptureColumn(args[column + 1], seed, ticks, behavior));
            return;
        }
        int captureSection = Array.IndexOf(args, "--capture-section");
        if (captureSection >= 0 && captureSection + 1 < args.Length)
        {
            Application.runInBackground = true;
            StartLive();
            StartCoroutine(CaptureSection(args[captureSection + 1]));
            return;
        }
        int captureColony = Array.IndexOf(args, "--capture-colony");
        if (captureColony >= 0 && captureColony + 1 < args.Length)
        {
            Application.runInBackground = true;
            StartLive();
            StartCoroutine(CaptureColony(args[captureColony + 1]));
            return;
        }
#endif
        StartLive();
    }

    private void StartLive()
    {
        playing = false;
        drag = null;
        ClearTerrain();
        foreach (var ant in ants.Values) ant.Root.SetActive(false);
        foreach (var pile in piles) pile.gameObject.SetActive(false);
        ecology?.Dispose();
        ecology = null;
        showSurface = false;
        const float ground = 9.5f;
        soil.SetFloat("_SurfaceY", ground);
        section.SetFloat("_SurfaceY", ground);
        live = LiveColonyComposition.Create(transform, sideCamera, new Vector3(0, ground, -2.5f),
            shell, joints, load, soil, section);
    }

    private void StartReplay()
    {
        live?.Dispose();
        live = null;
        sideCamera.transform.rotation = Quaternion.identity;
        recording ??= LoadRecording();
        float ground = recording.ground * recording.cell_size - 0.5f;
        soil.SetFloat("_SurfaceY", ground);
        section.SetFloat("_SurfaceY", ground);
        var surface = WorldPoint(recording.focus);
        surface.y = ground - 0.055f;
        ecology = new SurfaceEcologyView(transform, surface, joints, soil, section);
        Restart();
        Debug.Log($"Excavation ready: {recording.frames.Length} frames, {recording.frames[0].workers.Length} workers.");
    }

    private void OnDestroy()
    {
        ecology?.Dispose();
        live?.Dispose();
        ReplayAnt.ReleaseMeshes();
    }

#if UNITY_STANDALONE_LINUX || UNITY_STANDALONE_WIN
    private IEnumerator CaptureExperiment(string directory)
    {
        Directory.CreateDirectory(directory);
        while (!SplashScreen.isFinished) yield return null;
        live.SelectExperiment();
        yield return SaveCapture(directory, "Selection");
        foreach (Superorganism.Application.DiggingBehavior behavior in
            Enum.GetValues(typeof(Superorganism.Application.DiggingBehavior)))
        {
            live.BeginExperiment(Superorganism.Application.ExperimentStart.Excavation, 42, behavior);
            while (live.Preparing) yield return null;
            string entry = ExperimentPreferences.Encode(live.Bookmark);
            // Entries saved before the choice existed belong to the established behaviour.
            string older = entry.Replace($",\"digging\":{(int)behavior}", "");
            if (!live.Prepared || ExperimentPreferences.Decode(entry)?.Digging != behavior || older == entry ||
                ExperimentPreferences.Decode(older)?.Digging != Superorganism.Application.DiggingBehavior.Established)
            {
                Application.Quit(1);
                yield break;
            }
            yield return SaveCapture(directory, behavior.ToString());
        }
        live.BeginExperiment(Superorganism.Application.ExperimentStart.Founding, 42,
            Superorganism.Application.DiggingBehavior.Established);
        foreach (var stage in new[] { Superorganism.Application.ExperimentStart.FirstGeneration,
            Superorganism.Application.ExperimentStart.Excavation, Superorganism.Application.ExperimentStart.Small,
            Superorganism.Application.ExperimentStart.Growing })
        {
            live.BeginExperiment(stage, 42);
            while (live.Preparing) yield return null;
            if (!live.Prepared) { Application.Quit(1); yield break; }
            int start = live.Tick;
            yield return SaveCapture(directory, stage.ToString());
            live.StepOnce();
            if (live.Tick != start + 1) { Application.Quit(1); yield break; }
            live.AdvanceTo(start + 1200, _ => false);
            double volume = live.Excavated;
            live.FocusGalleries();
            yield return SaveCapture(directory, stage + "-later");
            live.RestoreStart();
            if (live.Tick != start || live.Excavated != 0) { Application.Quit(1); yield break; }
            yield return SaveCapture(directory, stage + "-reset");
            live.AdvanceTo(start + 1200, _ => false);
            if (live.Excavated != volume) { Application.Quit(1); yield break; }
            if (stage == Superorganism.Application.ExperimentStart.Excavation)
            {
                var saved = ExperimentPreferences.Decode(ExperimentPreferences.Encode(live.Bookmark));
                if (!saved.HasValue) { Application.Quit(1); yield break; }
                live.Recreate(saved.Value);
                while (live.Preparing) yield return null;
                if (!live.Prepared || live.Tick != start) { Application.Quit(1); yield break; }
            }
            Debug.Log($"Verified {stage} at {start}, removed {volume:F2} cubic millimetres after 1200 ticks");
        }
        Application.Quit();
    }

    private IEnumerator CaptureColumn(string directory, int seed, int ticks,
        Superorganism.Application.DiggingBehavior behavior)
    {
        Directory.CreateDirectory(directory);
        while (!SplashScreen.isFinished) yield return null;
        live.BeginExperiment(Superorganism.Application.ExperimentStart.Excavation, seed, behavior);
        while (live.Preparing) yield return null;
        if (!live.Prepared) { Application.Quit(1); yield break; }
        int target = live.Tick + ticks;
        while (live.Tick < target)
        {
            live.AdvanceTo(Math.Min(target, live.Tick + 1000), _ => false);
            yield return null;
        }
        live.FocusGalleries();
        live.Navigate(0, 0, 1, 5);
        yield return SaveCapture(directory, $"{seed}-{ticks}-{behavior}-front");
        live.Navigate(1, 0, 0, 2);
        yield return SaveCapture(directory, $"{seed}-{ticks}-{behavior}-side");
        Application.Quit();
    }

    private IEnumerator CaptureSection(string directory)
    {
        Directory.CreateDirectory(directory);
        while (!SplashScreen.isFinished) yield return null;
        live.AdvanceTo(36000, c => false);
        live.ToggleMap();
        live.FocusGalleries();
        yield return SaveCapture(directory, "front");
        live.Navigate(1, 0, 0, 1);
        yield return SaveCapture(directory, "diagonal");
        live.Navigate(1, 0, 0, 1f / 3);
        yield return SaveCapture(directory, "oblique");
        live.Navigate(1, 0, 0, 2f / 3);
        yield return SaveCapture(directory, "across");
        live.Navigate(0, 1, 0, 1);
        yield return SaveCapture(directory, "advance");
        live.Navigate(0, 1, 0, 8);
        yield return SaveCapture(directory, "outside");
        live.FocusChamber();
        live.Navigate(0, 0, -1, 1);
        yield return SaveCapture(directory, "thin");
        live.Navigate(0, 0, 1, 1 + (Superorganism.Application.SectionSettings.InitialThickness -
            Superorganism.Application.SectionSettings.MinimumThickness) / Superorganism.Application.SectionSettings.TravelMillimetres);
        live.Navigate(1, 0, 0, 2);
        yield return SaveCapture(directory, "reverse");
        live.Navigate(1, 0, 0, 4);
        live.Navigate(0, 0, -1, 1);
        live.FocusGalleries();
        yield return SaveCapture(directory, "return");
        var watch = System.Diagnostics.Stopwatch.StartNew();
        for (int i = 0; i < 48; i++)
        {
            live.Navigate(1, 0, 0, 1f / 6);
            live.Present();
        }
        Debug.Log($"Section CPU time with map, excluding GUI and frame presentation: {watch.Elapsed.TotalMilliseconds / 48:F2} ms/update");
        live.FocusQueen();
        yield return SaveCapture(directory, "queen");
        live.FocusRoots();
        yield return SaveCapture(directory, "roots");
        live.Navigate(1, 0, 0, 1);
        yield return SaveCapture(directory, "oblique-roots");
        if (live.Tick != 36000) { Application.Quit(1); yield break; }
        Debug.Log("Verified paused section at tick 36000");
        Application.Quit();
    }

    private IEnumerator CaptureColony(string directory)
    {
        Directory.CreateDirectory(directory);
        if (!Application.isBatchMode)
            while (!SplashScreen.isFinished) yield return null;
        yield return new WaitForSecondsRealtime(0.5f);
        yield return SaveCapture(directory, "foundress");
        live.FocusPlants();
        yield return SaveCapture(directory, "beans");
        live.FocusRoots();
        yield return SaveCapture(directory, "roots");
        live.FocusBean(1, 0);
        yield return SaveCapture(directory, "bean-3d");
        live.FocusBean(1, 75);
        yield return SaveCapture(directory, "bean-side");
        live.TurnBean(128, -56);
        yield return SaveCapture(directory, "bean-tilt");
        live.FocusBean(1, 25, LiveColonyView.BeanFocus.Tip);
        yield return SaveCapture(directory, "root-tip");
        live.TurnBean(204, 40);
        yield return SaveCapture(directory, "tip-tilt");
        live.FocusBean(1, 25, LiveColonyView.BeanFocus.Lateral);
        yield return SaveCapture(directory, "lateral-tip");
        live.TurnBean(105, -28);
        yield return SaveCapture(directory, "lateral-side");
        live.FocusQueen();
        yield return SaveCapture(directory, "queen-profile");
        if (live.AdvanceTo(150, c => c.SitesProbed == 1))
        {
            live.FocusGalleries();
            yield return SaveCapture(directory, "site-search");
        }
        if (!live.AdvanceTo(3000, c => c.Queen().Position.Y < -1f && c.Queen().Soil && !c.Queen().Moving))
        {
            Application.Quit(1);
            yield break;
        }
        live.FocusQueen();
        yield return SaveCapture(directory, "shaft");
        if (!live.AdvanceTo(7000, colony => colony.Sealed))
        {
            Application.Quit(1);
            yield break;
        }
        yield return SaveCapture(directory, "sealed");
        if (live.AdvanceTo(5049, c => c.Queen().NursingPoint.HasValue && c.Queen().ActionTicks >= 12))
        {
            live.FocusBrood();
            yield return SaveCapture(directory, "nursing");
        }
        live.AdvanceTo(5100, c => c.Tick >= 5050);
        live.FocusBrood();
        yield return SaveCapture(directory, "brood");
        live.AdvanceTo(5350, c => c.Tick >= 5250);
        live.FocusBrood();
        yield return SaveCapture(directory, "cocoon");
        foreach (var stage in new[] { (0f, "callow"), (.5f, "tanning") })
        {
            if (!live.AdvanceTo(8200, c => c.WorkerCount > 0 && c.Worker(0).Pigmentation >= stage.Item1))
            {
                Application.Quit(1);
                yield break;
            }
            live.FocusFirstWorker();
            yield return SaveCapture(directory, stage.Item2);
        }
        if (!live.AdvanceTo(8500, colony => colony.Donations > 0))
        {
            Application.Quit(1);
            yield break;
        }
        yield return SaveCapture(directory, "first-delivery");
        live.FocusQueen();
        yield return SaveCapture(directory, "donation");
        if (live.CaptureNextSugar(8500))
            yield return SaveCapture(directory, "queen-fed");
        if (live.AdvanceTo(8500, c => c.WorkerCount > 0 && c.Worker(0).Pigmentation >= 1))
        {
            live.FocusFirstWorker();
            yield return SaveCapture(directory, "mature");
        }
        if (!live.AdvanceTo(12000, c => c.AttendingMiddlePlant))
        {
            Application.Quit(1);
            yield break;
        }
        live.FocusAphids();
        yield return SaveCapture(directory, "aphids");
        if (live.CaptureNextPlantVisit(14000, false))
        {
            yield return SaveCapture(directory, "honeydew");
            for (int tick = 0; tick < 3; tick++) live.StepOnce();
            yield return SaveCapture(directory, "offered");
            live.StepOnce();
            yield return SaveCapture(directory, "drunk");
            live.FocusBean(1, 35, LiveColonyView.BeanFocus.Aphids, 14);
            yield return SaveCapture(directory, "bean-visit");
            live.TurnBean(215, -10);
            yield return SaveCapture(directory, "bean-back");
            live.FocusAphids();
        }
        if (live.CaptureNextPlantVisit(16000, true))
        {
            yield return SaveCapture(directory, "nectar");
            for (int tick = 0; tick < 3; tick++) live.StepOnce();
            yield return SaveCapture(directory, "nectar-end");
        }
        if (live.CaptureNextExchange(18000))
        {
            yield return SaveCapture(directory, "exchange");
            for (int tick = 0; tick < 6; tick++) live.StepOnce();
            yield return SaveCapture(directory, "after-exchange");
        }
        if (!live.AdvanceTo(42000, colony => colony.ExpansionCuts >= 60))
        {
            Application.Quit(1);
            yield break;
        }
        yield return SaveCapture(directory, "expansion");
        live.FocusRoots();
        yield return SaveCapture(directory, "grown");
        live.FocusChamber();
        yield return SaveCapture(directory, "passages");
        if (live.AdvanceTo(36000, c => LiveColonyView.HasSidePupa(c, true)))
        {
            live.FocusBrood();
            yield return SaveCapture(directory, "brood-haul");
        }
        live.AdvanceTo(36000, c => c.Tick >= 36000);
        live.FocusGalleries();
        yield return SaveCapture(directory, "galleries");
        live.FocusTrail();
        yield return SaveCapture(directory, "trail");
        if (live.AdvanceTo(60000, c => LiveColonyView.HasSidePupa(c, false)))
        {
            live.FocusBrood(true);
            yield return SaveCapture(directory, "brood-niche");
        }
        if (live.CaptureRecovery(36000))
        {
            yield return SaveCapture(directory, "displaced");
            if (live.CaptureRetrieval())
            {
                yield return SaveCapture(directory, "retrieval");
            }
        }
        live.CaptureDescent();
        yield return SaveCapture(directory, "descent");
        live.BeginPredationTrial();
        if (live.AdvanceTo(8500, c => LiveColonyView.Feeding(c, false)))
        {
            live.FocusFood(false);
            yield return SaveCapture(directory, "fly");
            live.CaptureAfterBite();
            yield return SaveCapture(directory, "fly-remains");
        }
        if (live.AdvanceTo(18000, c => LiveColonyView.Feeding(c, true)))
        {
            live.FocusFood(true);
            yield return SaveCapture(directory, "prey");
        }
        live.CaptureAphidCohort();
        yield return SaveCapture(directory, "nymphs");
        live.CaptureLeafWalk();
        yield return SaveCapture(directory, "leaf-walk");
        live.CapturePetiole();
        yield return SaveCapture(directory, "petiole");
        live.CaptureLeafWalk(true);
        yield return SaveCapture(directory, "underside");
        live.CaptureStemTraffic();
        yield return SaveCapture(directory, "stem-traffic");
        live.CaptureRootContact();
        yield return SaveCapture(directory, "root-contact");
        live.CaptureRootTurn();
        yield return SaveCapture(directory, "root-turn");
        live.CapturePassing();
        yield return SaveCapture(directory, "passing");
        live.CaptureGalleryTraffic();
        yield return SaveCapture(directory, "gallery-traffic");
        live.Reset(42);
        if (live.AdvanceTo(8000, c => c.QueenFeeds == 1 && c.Young(0).Fullness is > .3f and < .6f))
        {
            live.FocusBrood();
            yield return SaveCapture(directory, "digestion");
        }
        if (live.AdvanceTo(18000, c => c.WorkerFeeds > 0))
        {
            live.FocusBrood();
            yield return SaveCapture(directory, "worker-nursing");
        }
        if (live.AdvanceTo(18000, c =>
        {
            for (int i = 0; i < c.BroodCount; i++)
                if (c.AttendantOf(c.Young(i).Id) > 0) return true;
            return false;
        }))
        {
            live.FocusBrood();
            yield return SaveCapture(directory, "nurse-stays");
        }
        live.Reset(42);
        if (live.AdvanceTo(18000, c => c.DeferringEgg && c.WorkerCount > 0))
        {
            live.FocusQueen();
            yield return SaveCapture(directory, "egg-pause");
        }
        if (live.CaptureYoungNestmate())
            yield return SaveCapture(directory, "age-roles");
        if (live.CaptureYoungNestmate(besideTraffic: true))
            yield return SaveCapture(directory, "shaft-clearance");
        live.Reset(40);
        if (live.AdvanceTo(60000, c => c.QueenConserving))
        {
            live.FocusQueen();
            yield return SaveCapture(directory, "queen-fasting");
        }
        Debug.Log("Live colony captured from founding through worker excavation.");
        Application.Quit();
    }

    private IEnumerator SaveCapture(string directory, string name)
    {
        yield return null;
        yield return new WaitForEndOfFrame();
        var screenshot = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.Combine(directory, name + ".png"), screenshot.EncodeToPNG());
        Destroy(screenshot);
    }

    private IEnumerator Capture(string directory)
    {
        Directory.CreateDirectory(directory);
        var captured = new HashSet<string>();
        while (!SplashScreen.isFinished) yield return null;
        yield return new WaitForSecondsRealtime(0.5f);
        do
        {
            var frame = recording.frames[index];
            if (captured.Add(frame.activity) || (frame.activity == "haul" && index == recording.frames.Length / 2))
            {
                yield return null;
                yield return new WaitForEndOfFrame();
                var screenshot = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(directory, index == recording.frames.Length / 2 ? "tunnel.png" : frame.activity + ".png"), screenshot.EncodeToPNG());
                Destroy(screenshot);
            }
            if (index + 1 == recording.frames.Length) break;
            Advance();
        } while (true);
        Restart();
        SurfaceEcologyView.VerifyModel();
        SetSurfaceView(true);
        for (int day = 0; day < 5; day++)
            ecology.Advance(day % 2 == 0 ? Superorganism.Application.Weather.Rain : Superorganism.Application.Weather.Dry);
        yield return new WaitForEndOfFrame();
        var surfaceImage = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes(Path.Combine(directory, "surface.png"), surfaceImage.EncodeToPNG());
        Destroy(surfaceImage);
        SetSurfaceView(false);
        ecology.Reset();
        float startSize = sideCamera.orthographicSize;
        for (int step = 0; step < 8; step++) ZoomWheel(1f);
        float zoomedSize = sideCamera.orthographicSize;
        ZoomWheel(-8f);
        Debug.Log($"Wheel zoom sizes: {startSize} -> {zoomedSize} -> {sideCamera.orthographicSize}");
        if (!Mathf.Approximately(zoomedSize, startSize / 2f) ||
            !Mathf.Approximately(sideCamera.orthographicSize, startSize))
        {
            Application.Quit(1);
            yield break;
        }
        Debug.Log($"Captured {captured.Count} excavation states and reset to tick {recording.frames[index].tick}.");
        Application.Quit();
    }
#endif

    private Vector3 WorldPoint(Vector3 cell)
    {
        var point = (cell + Vector3.one * 0.5f) * recording.cell_size - Vector3.one * 0.5f;
        return new Vector3(point.x, point.y, -point.z);
    }

    private void Update()
    {
#if UNITY_STANDALONE && !UNITY_EDITOR
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
        {
            Application.Quit();
            return;
        }
#endif
        HandleCamera();
        if (live != null) { live.Update(Time.unscaledDeltaTime); return; }
        if (recording == null || !playing) return;
        elapsed += Time.unscaledDeltaTime;
        float interval = 1f / (speed * recording.tick_rate);
        while (playing && elapsed >= interval)
        {
            elapsed -= interval;
            Advance();
        }
        if (playing) PresentWorkers(recording.frames[index], elapsed / interval);
    }

    private void Advance()
    {
        if (index + 1 < recording.frames.Length)
            ApplyFrame(recording.frames[++index]);
        if (index + 1 >= recording.frames.Length)
            playing = false;
    }

    private void ClearTerrain()
    {
        foreach (var group in terrain.Values)
            foreach (var surface in group)
            {
                if (surface.sharedMesh) Destroy(surface.sharedMesh);
                Destroy(surface.gameObject);
            }
        terrain.Clear();
    }

    private void Restart()
    {
        ClearTerrain();
        index = 0;
        pan = Vector2.zero;
        sideCamera.orthographicSize = InitialZoom;
        elapsed = 0;
        playing = false;
        showSurface = false;
        ApplyFrame(recording.frames[index]);
    }

    private void ApplyFrame(Frame frame)
    {
        if (frame.cut != sectionDepth)
        {
            ClearTerrain();
            sectionDepth = frame.cut;
        }
        foreach (var block in frame.blocks)
        {
            if (!terrain.TryGetValue(block.key, out var meshes))
            {
                meshes = new MeshFilter[block.surfaces.Length];
                for (int i = 0; i < meshes.Length; i++)
                {
                    var part = new GameObject("Terrain " + block.key, typeof(MeshFilter), typeof(MeshRenderer));
                    part.transform.SetParent(transform);
                    meshes[i] = part.GetComponent<MeshFilter>();
                    part.GetComponent<MeshRenderer>().sharedMaterial = i == 0 ? soil : section;
                }
                terrain.Add(block.key, meshes);
            }

            for (int i = 0; i < meshes.Length; i++)
            {
                var filter = meshes[i];
                if (filter.sharedMesh) Destroy(filter.sharedMesh);
                var geometry = block.surfaces[i];
                var mesh = new Mesh { indexFormat = geometry.vertices.Length > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                mesh.vertices = geometry.vertices;
                mesh.triangles = geometry.triangles;
                mesh.SetUVs(0, geometry.shading);
                mesh.RecalculateNormals();
                filter.sharedMesh = mesh;
            }
        }

        PresentWorkers(frame, 0);
        int count = 0;
        foreach (var pile in frame.piles)
        {
            if (!InSection(pile.cell)) continue;
            for (int grain = 0; grain < pile.amount; grain++)
            {
                if (count == piles.Count) piles.Add(ReplayAnt.SoilPellet(transform, load));
                Transform pellet = piles[count++];
                pellet.gameObject.SetActive(true);
                float angle = count * 2.4f;
                float distance = Mathf.Sqrt(count % 13) * 0.041f;
                pellet.localScale = new Vector3(0.062f, 0.047f, 0.056f);
                pellet.position = WorldPoint(pile.cell) + new Vector3(
                    Mathf.Cos(angle) * distance + 0.165f, 0.005f - distance * 0.32f - recording.cell_size * 0.5f,
                    Mathf.Sin(angle) * distance);
            }
        }
        for (int i = count; i < piles.Count; i++) piles[i].gameObject.SetActive(false);
    }

    private void PresentWorkers(Frame frame, float fraction)
    {
        if (fraction == 0)
            foreach (var ant in ants.Values) ant.Root.SetActive(false);
        foreach (var worker in frame.workers)
        {
            Worker next = worker;
            if (fraction > 0)
                foreach (var candidate in recording.frames[index + 1].workers)
                    if (candidate.id == worker.id) { next = candidate; break; }
            Vector3 position = WorldPoint(Vector3.Lerp(worker.position, next.position, fraction));
            if (worker.id == recording.worker)
            {
                FocusCamera(showSurface ? ecology.Focus : position + Vector3.up * 0.05f);
            }
            if (worker.id != recording.worker)
            {
                if (!InSection(worker.position)) continue;
                // Suppress projected overlaps in this side-on close-up.
                if (frame.OverlapsSubject(worker, recording.worker)) continue;
            }
            if (!ants.TryGetValue(worker.id, out var ant))
            {
                ant = new ReplayAnt(transform, shell, load);
                ants.Add(worker.id, ant);
            }
            if (!ant.Root.activeSelf) ant.Root.SetActive(true);
            // The cut rim projects in front of the gallery floor.
            float surface = Mathf.Clamp01(position.y / recording.cell_size + 0.5f - recording.ground + 1);
            float support = recording.cell_size * Mathf.Lerp(0.445f, 0.6f, surface);
            ant.Present(worker, next, fraction, position, support);
        }
    }

    private bool InSection(Vector3 cell) =>
        cell.y >= recording.ground || cell.z <= sectionDepth + 0.5f;

    private void FocusCamera(Vector3 focus) =>
        sideCamera.transform.position = new Vector3(focus.x + pan.x, focus.y + pan.y,
            WorldPoint(recording.focus).z - 35);

    private void SetSurfaceView(bool show)
    {
        showSurface = show;
        pan = Vector2.zero;
        sideCamera.orthographicSize = show ? 6.35f : InitialZoom;
        PresentWorkers(recording.frames[index], 0);
    }

    private void HandleCamera()
    {
        var touch = Touchscreen.current;
        if (touch != null && touch.touches.Count >= 2 && touch.touches[1].press.isPressed)
        {
            float distance = Vector2.Distance(touch.touches[0].position.ReadValue(), touch.touches[1].position.ReadValue());
            if (pinch > 0 && distance > 0) Zoom(pinch / distance);
            pinch = distance;
            drag = null;
            return;
        }
        pinch = 0;
        var pointer = Pointer.current;
        var mouse = Mouse.current;
        float steps = mouse?.scroll.ReadValue().y ?? 0f;
        if (steps != 0f) ZoomWheel(steps);
        if (pointer == null || !pointer.press.isPressed)
        {
            drag = null;
            return;
        }
        Vector2 point = pointer.position.ReadValue();
        float panelWidth = live != null ? LiveColonyView.PanelWidth : 542;
        float panelHeight = live != null ? live.PanelHeight : showSurface ? 169 : 74;
        if (drag == null && live != null && live.OverMap(point)) return;
        if (drag == null && point.x < panelWidth && point.y > Screen.height - panelHeight) return;
        if (drag is Vector2 previous)
        {
            Vector2 offset = (point - previous) * (2 * sideCamera.orthographicSize / Screen.height);
            if (live != null)
            {
                live.Pan(-offset.x, -offset.y);
                drag = point;
                return;
            }
            pan -= offset;
            sideCamera.transform.position -= (Vector3)offset;
        }
        drag = point;
    }

    private void ZoomWheel(float steps) => Zoom(Mathf.Pow(2f, -steps / 8f));

    private void Zoom(float factor)
    {
        if (live != null) { live.Magnify(factor); return; }
        sideCamera.orthographicSize = Mathf.Clamp(sideCamera.orthographicSize * factor, 0.16f, 18f);
    }

    private void OnGUI()
    {
        if (live != null) { live.DrawControls(StartReplay); return; }
        if (recording == null) return;
        var frame = recording.frames[index];
        GUI.Box(new Rect(8, 8, 392, 66), $"Tick {frame.tick} · {PhaseLabel(frame.activity)} · Ablage {frame.deposited}");
        if (GUI.Button(new Rect(16, 34, 96, 28), playing ? "Pause" : "Abspielen"))
        {
            if (!playing && index == recording.frames.Length - 1) Restart();
            playing = !playing;
        }
        if (GUI.Button(new Rect(116, 34, 92, 28), "Einzeltick"))
        {
            playing = false;
            elapsed = 0;
            Advance();
        }
        if (GUI.Button(new Rect(318, 34, 72, 28), $"{speed:0.###}×"))
        {
            float previous = speed;
            speed = speed >= 1 ? 0.125f : speed * 2;
            elapsed *= previous / speed;
        }
        GUI.DrawTexture(new Rect(12, 68, 384f * (index + 1) / recording.frames.Length, 2), Texture2D.whiteTexture);
        if (GUI.Button(new Rect(212, 34, 102, 28), "Neustart")) Restart();
        if (GUI.Button(new Rect(410, 34, 102, 28), showSurface ? "Zum Bau" : "Oberfläche"))
            SetSurfaceView(!showSurface);
        if (GUI.Button(new Rect(410, 8, 131, 23), "Zur Kolonie live")) StartLive();
        if (showSurface) ecology?.DrawControls();
    }

    private static string PhaseLabel(string phase) => phase switch
    {
        "inspect" => "Untersuchen", "brace" => "Abstützen", "cut" => "Lösen",
        "load" => "Aufnehmen", "haul" => "Transportieren", "unload" => "Ablegen",
        _ => "Beendet"
    };
}
