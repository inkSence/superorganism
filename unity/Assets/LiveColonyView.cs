using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Superorganism.Presentation;
using Superorganism.Application;
using Superorganism.Domain;
using Vector3 = UnityEngine.Vector3;

internal sealed class LiveColonyView : IDisposable
{
    private readonly Transform root;
    private readonly Camera camera;
    private readonly SectionViewModel section = new();
    private readonly Transform meadow;
    private readonly Vector3 meadowHome;
    private readonly Material joints, soilLoad, queenShell, broodMaterial;
    private readonly Material[] workerShells = new Material[17];
    private readonly Material[] foodMaterials;
    private readonly Mesh[] broodShapes = { BroodAnatomy.Build(BroodStage.Egg),
        BroodAnatomy.Build(BroodStage.Larva), BroodAnatomy.Build(BroodStage.Pupa) };
    private bool showTrail, frameChanged;
    private readonly SectionMap map = new();
    public void ToggleMap() => map.Visible = !map.Visible;
    public int Tick => colony.Tick;
    private Vector3 soilOrigin, soilNormal;
    private float soilThickness = -1;
    private bool pauseOnSharing, pauseOnHaul, pauseOnHoneydew, watchingAphids;
    private bool pauseOnSugar, pauseOnNectar, pauseOnLeaf, watchingQueen;
    private bool seekUnderside;
    private int observedLeaf, observedDigger;
    private bool pauseOnRoot;
    private bool pauseOnDescent, observingDescent;
    private float departureEnergy, departureCrop;
    private int observedForager, observedAphid;
    private int interruptedBrood;
    private int observedDonor, observedRecipient, observedAt;
    private float receivedAtEnergy;
    private readonly SurfaceEcologyView ecology;
    private readonly LiveNestMesh soil;
    private readonly ExcavationExperiment experiment = new();
    private LiveColonySession colony => experiment.Session;
    private static readonly string[] Starts = { "Gründung", "Erste Generation", "Nestbau", "Kleine Kolonie", "Wachsende Kolonie" };
    private bool selecting;
    private ExperimentBookmark? saved = ExperimentPreferences.Read();
    private string bookmarkStatus = "";
    private string seedText = "42";
    private string trialText = ExcavationSettings.DefaultTrial.ToString();
    private static readonly string[] Responses = { "Breite", "Treue", "Kontakt", "Geradeaus",
        "Frische", "Spurdauer", "Weiten", "Toleranz" };
    private bool EditingRule => !running && experiment.CanChooseTrial;
    private ExperimentStart selection;
    private int surveyedRevision = -1, surveyedTick, chambers;
    public bool Preparing => experiment.Preparing;
    public bool Prepared => !Preparing && !experiment.Failed;
    public double Excavated => experiment.Excavated;
    private readonly Dictionary<int, ReplayAnt> ants = new();
    private readonly Dictionary<int, Transform> brood = new();
    private readonly HashSet<int> visible = new();
    private readonly List<int> expired = new();
    private readonly List<Transform> spoil = new();
    private readonly float[,] mound = new float[3, 17];
    private int presentedPile = -1, firstMass, presentedDrops;
    private int revision = -1;
    private int speed = 4;
    private float ticks;
    private bool running, watchingRoots, watchingGalleries, watchingBrood;
    private LiveColonySession.BroodView observedBrood;
    private int waterDay;
    private Vector3 trackedFrame;
    private float trackedZoom;
    private bool watchingBean;
    public enum BeanFocus { Whole, Tip, Lateral, Aphids }
    private BeanFocus beanFocus;
    private int beanIndex = 1;
    private float rotation, tilt;
    private readonly Color sky;
    public float PanelHeight => ControlsHeight + (selecting ? 176 : experiment.Start == ExperimentStart.Excavation ? (EditingRule && experiment.PassageTrial ? 144 : 90) : 61);
    private int ControlsHeight => watchingBean ? 292 : watchingGalleries || watchingRoots || watchingBrood || watchingAphids || watchingQueen ? 266 : 240;
    public const float PanelWidth = 504;

    public LiveColonyView(Transform parent, Camera camera, Vector3 origin,
        Material shell, Material joints, Material load, Material soilMaterial, Material sectionMaterial)
    {
        this.camera = camera;
        sky = camera.backgroundColor;
        meadow = GameObject.Find("Meadow behind section").transform;
        meadowHome = meadow.position;
        this.joints = joints;
        soilLoad = load;
        root = new GameObject("Live colony").transform;
        root.SetParent(parent, false);
        root.position = origin;
        queenShell = Tint(shell, new Color(0.154f, 0.132f, 0.124f));
        int mature = workerShells.Length - 1;
        workerShells[mature] = shell;
        for (int i = 0; i < mature; i++)
            workerShells[i] = Tint(shell, Color.Lerp(new Color(.79f, .59f, .35f),
                shell.GetColor("_BaseColor"), Mathf.SmoothStep(0, 1, i / (float)mature)));
        broodMaterial = new Material(Resources.Load<Shader>("Brood"));
        foodMaterials = new[]
        {
            Tint(joints, new Color(0.94f, 0.57f, 0.13f)),
            Tint(joints, new Color(0.56f, 0.78f, 0.76f)),
            Tint(joints, new Color(0.28f, 0.15f, 0.083f))
        };
        ecology = new SurfaceEcologyView(root, origin, joints, soilMaterial, sectionMaterial);
        soil = new LiveNestMesh(root, sectionMaterial);
        ShowStart();
    }

    public void Update(float delta)
    {
        section.Aspect = camera.aspect;
        if (Preparing)
        {
            // Keep the current view intact and spend a bounded slice of each frame on warm-up.
            var until = Time.realtimeSinceStartupAsDouble + .012;
            do experiment.Advance(32);
            while (Preparing && Time.realtimeSinceStartupAsDouble < until);
            if (Prepared) ShowStart();
            return;
        }
        var keys = Keyboard.current;
        if (keys != null && !watchingBean && !selecting)
        {
            if (keys.mKey.wasPressedThisFrame) ToggleMap();
            int Axis(bool positive, bool negative) => (positive ? 1 : 0) - (negative ? 1 : 0);
            Navigate(Axis(keys.rightArrowKey.isPressed, keys.leftArrowKey.isPressed),
                Axis(keys.upArrowKey.isPressed, keys.downArrowKey.isPressed),
                Axis(keys.pageUpKey.isPressed, keys.pageDownKey.isPressed), delta);
        }
        ecology.MagnifyRoot(Mathf.Abs(camera.transform.position.x - root.position.x -
            SurfaceEcologyView.SpecimenX) < 10 && camera.orthographicSize < 1.6f);
        if (!running)
        {
            if (frameChanged) Present();
            return;
        }
        ticks += delta * speed * LiveColonySession.TicksPerSecond;
        int budget = Mathf.Min((int)ticks, 48);
        if (budget == 0)
        {
            if (frameChanged) Present();
            return;
        }
        for (int i = 0; i < budget; i++)
        {
            if (StepToEvent()) break;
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

    private bool StepToEvent()
    {
        int exchanges = colony.WorkerExchanges;
        double sugar = colony.DeliveredSugar;
        int contacts = colony.RootContacts;
        colony.Step();
        if (pauseOnRoot && colony.RootContacts > contacts)
        {
            for (int i = 0; i < colony.WorkerCount; i++)
            {
                var worker = colony.Worker(i);
                if (worker.Action != AntAction.InspectRoot || worker.ActionTicks != 0 ||
                    worker.Contact is not { } target) continue;
                pauseOnRoot = running = false;
                ticks = 0;
                Focus(target, .48f);
                observedDigger = worker.Id;
                return true;
            }
        }
        if (pauseOnSugar && colony.DeliveredSugar > sugar)
        {
            pauseOnSugar = running = false;
            ticks = 0;
            FocusQueen();
            return true;
        }
        if (pauseOnHaul && HasSidePupa(colony, true))
        {
            pauseOnHaul = running = false;
            ticks = 0;
            interruptedBrood = 0;
            FocusBrood();
            return true;
        }
        if (pauseOnHoneydew || pauseOnNectar || pauseOnDescent || pauseOnLeaf)
        {
            for (int i = 0; i < colony.WorkerCount; i++)
            {
                var ant = colony.Worker(i);
                if (pauseOnLeaf && ant.Underside == seekUnderside && ant.BladeProgress > .24f && ant.BladeProgress < .74f &&
                    ant.SupportNormal is { Z: < -.46f } && Mathf.Abs(ant.Heading.Z) < .7f)
                {
                    ecology.Observe(colony.Surface);
                    if (!ecology.ClearView(Convert(ant.Position + ant.SupportNormal.Value * (.075f * ant.Size)),
                        Convert(ant.Heading) * (.145f * ant.Size))) continue;
                    pauseOnLeaf = running = false;
                    ticks = 0;
                    Focus(ant.Position - System.Numerics.Vector3.UnitY * (seekUnderside ? .16f : 0f), .55f);
                    observedLeaf = ant.Id;
                    return true;
                }
                if (pauseOnDescent && ant.Action == AntAction.Return && ant.SupportNormal.HasValue &&
                    ant.CropFraction > .10f && ant.Energy < .44f && ant.Position.Y > .38f)
                {
                    pauseOnDescent = running = false;
                    ticks = 0;
                    Focus(ant.Position - System.Numerics.Vector3.UnitY * .25f, .52f);
                    observingDescent = true;
                    observedForager = ant.Id;
                    observedAphid = 0;
                    observedAt = colony.Tick;
                    departureEnergy = ant.Energy;
                    departureCrop = ant.CropFraction;
                    return true;
                }
                bool nectar = ant.Action == AntAction.Collect && ant.SupportNormal.HasValue &&
                    ant.Food == SurfaceFood.Nectar && ant.ActionTicks == 5;
                bool milking = ant.AttendedId > 0 && ant.ActionTicks == 4;
                if (ant.CropFraction <= 0 || !(pauseOnNectar && nectar || pauseOnHoneydew && milking)) continue;
                pauseOnNectar = pauseOnHoneydew = running = false;
                ticks = 0;
                Focus(ant.Position + System.Numerics.Vector3.UnitY * .04f, nectar ? .46f : .38f);
                observedForager = ant.Id;
                observedAphid = ant.AttendedId;
                observedAt = colony.Tick;
                return true;
            }
        }
        if (!pauseOnSharing || exchanges == colony.WorkerExchanges) return false;
        pauseOnSharing = running = false;
        ticks = 0;
        FocusExchange();
        return true;
    }

    public void Reset(int seed)
    {
        BeginExperiment(ExperimentStart.Founding, seed);
    }

    public void BeginExperiment(ExperimentStart stage, int seed)
    {
        running = selecting = false;
        experiment.Prepare(stage, seed);
        if (Prepared) ShowStart();
    }

    public void SelectExperiment()
    {
        selecting = true;
        running = false;
        seedText = colony.Seed.ToString();
        selection = experiment.Start;
        bookmarkStatus = "";
    }

    public ExperimentBookmark Bookmark => experiment.Bookmark;

    public void Recreate(ExperimentBookmark bookmark)
    {
        running = selecting = false;
        experiment.Recreate(bookmark);
        if (Prepared) ShowStart();
    }

    public void RestoreStart()
    {
        experiment.Restore();
        ShowStart();
    }

    private void ShowStart()
    {
        trialText = experiment.Trial.ToString();
        selecting = false;
        surveyedRevision = -1;
        map.Invalidate();
        section.Reset();
        pauseOnRoot = pauseOnLeaf = pauseOnHaul = pauseOnSharing = pauseOnHoneydew = pauseOnSugar = pauseOnNectar = pauseOnDescent = false;
        interruptedBrood = 0;
        running = false;
        ticks = 0;
        waterDay = revision = presentedPile = -1;
        foreach (var ant in ants.Values) UnityEngine.Object.Destroy(ant.Root);
        ants.Clear();
        foreach (var young in brood.Values) UnityEngine.Object.Destroy(young.gameObject);
        brood.Clear();
        if (experiment.Start == ExperimentStart.Founding) FocusNest();
        else FocusGalleries();
        Present();
    }

    public void FocusPlants() => Focus(System.Numerics.Vector3.UnitY * 5.2f, 6.35f);

    public void FocusRoots()
    {
        float shoot = 0, depth = 0;
        for (int i = 0; i < colony.Surface.PatchCount; i++)
        {
            var plant = colony.Surface.Observe(i);
            shoot = Mathf.Max(shoot, plant.Height);
            depth = Mathf.Max(depth, plant.RootDepth);
        }
        Focus(System.Numerics.Vector3.UnitY * ((shoot - depth) * .5f + .55f), (shoot + depth) * .5f + 1.65f, true);
        watchingRoots = true;
        trackedFrame = camera.transform.position;
        trackedZoom = camera.orthographicSize;
    }

    public void FocusBean(int index, float degrees, BeanFocus focus = BeanFocus.Whole, float elevation = 0)
    {
        beanIndex = index;
        rotation = degrees;
        section.FaceFront();
        tilt = elevation;
        var orientation = Quaternion.Euler(tilt, degrees, 0);
        beanFocus = focus;
        var plant = colony.Surface.Observe(index);
        bool inspectRoot = focus == BeanFocus.Tip || focus == BeanFocus.Lateral;
        if (inspectRoot)
        {
            int branch = focus == BeanFocus.Tip ? 0 : 1;
            float extent = colony.Surface.RootBranch(index, branch).extent;
            float distance = Mathf.Max(0, extent - (branch == 0 ? 5 : 8));
            var sample = colony.Surface.RootSample(index, branch, distance);
            ecology.RootFocus = Convert(sample.point);
            var local = orientation * ecology.RootFocus;
            Focus(new System.Numerics.Vector3(SurfaceEcologyView.SpecimenX + local.x, local.y - .08f, 0),
                branch == 0 ? .58f : .45f);
        }
        else if (focus == BeanFocus.Aphids)
        {
            var centre = orientation * Convert(SurfaceExperiment.ColonyCentre);
            Focus(new System.Numerics.Vector3(SurfaceEcologyView.SpecimenX + centre.x, centre.y - .08f, 0), .79f);
        }
        else Focus(new System.Numerics.Vector3(SurfaceEcologyView.SpecimenX,
            (plant.Height - plant.RootDepth) * .5f * Mathf.Cos(tilt * Mathf.Deg2Rad), 0),
            (plant.Height + plant.RootDepth) * .55f + .5f);
        watchingBean = true;
        camera.backgroundColor = inspectRoot ? new Color(.22f, .26f, .27f) : new Color(.88f, .88f, .85f);
        trackedFrame = camera.transform.position;
        trackedZoom = camera.orthographicSize;
        ecology.RotatePlant(index, orientation);
        ecology.DisplayVisitors();
    }

    public void TurnBean(float degrees, float elevation)
    {
        if (section.Tracking && camera.transform.position == trackedFrame && camera.orthographicSize == trackedZoom)
            FocusBean(beanIndex, degrees, beanFocus, elevation);
        else
        {
            rotation = degrees;
            tilt = elevation;
            ecology.RotatePlant(beanIndex, Quaternion.Euler(tilt, rotation, 0));
        }
    }

    public void FocusAphids()
    {
        Focus(SurfaceExperiment.PatchPosition(1) + SurfaceExperiment.ColonyCentre - System.Numerics.Vector3.UnitY*.22f, 1.03f);
        watchingAphids = true;
        trackedFrame = camera.transform.position;
        trackedZoom = camera.orthographicSize;
    }

    public void FocusFirstWorker() => Focus(colony.Worker(0).Position, .32f);
    public void FocusQueen()
    {
        Focus(colony.Queen().Position, .48f);
        watchingQueen = true;
        trackedFrame = camera.transform.position;
        trackedZoom = camera.orthographicSize;
    }
    public void FocusTrail()
    {
        showTrail = true;
        Focus(System.Numerics.Vector3.Zero, 1.94f);
    }

    public bool CaptureYoungNestmate(bool besideTraffic = false)
    {
        if (!besideTraffic) return FindYoungNestmate(42, false);
        return FindYoungNestmate(40, true) || FindYoungNestmate(17, true) || FindYoungNestmate(73, true);
    }

    private bool FindYoungNestmate(int seed, bool besideTraffic)
    {
        Reset(seed);
        System.Numerics.Vector3 centre = default;
        if (!AdvanceTo(besideTraffic ? 36000 : 24000, c =>
        {
            for (int i = 0; i < c.WorkerCount; i++)
            {
                var young = c.Worker(i);
                if (young.Action != AntAction.Rest || young.Load > 0 || young.InPassage || young.ActionTicks < 12) continue;
                if (besideTraffic)
                {
                    if (Mathf.Abs(young.Position.Z + .19f) > .001f ||
                        Mathf.Abs(young.Position.X - c.Chamber.X) > .13f) continue;
                }
                else if (young.Pigmentation is < .34f or > .7f) continue;
                for (int j = 0; j < c.WorkerCount; j++)
                {
                    var courier = c.Worker(j);
                    if (besideTraffic && (!courier.Moving || Mathf.Abs(courier.Position.Z) > .05f ||
                        courier.Position.Y - young.Position.Y < .14f)) continue;
                    if (courier.Load < .04 || courier.Pigmentation < 1 ||
                        System.Numerics.Vector3.DistanceSquared(young.Position, courier.Position) > .2f) continue;
                    centre = (young.Position + courier.Position)*.5f;
                    return true;
                }
            }
            return false;
        })) return false;
        Focus(centre, .39f);
        return true;
    }

    public static bool Feeding(LiveColonySession session, bool prey)
    {
        for (int i = 0; i < session.WorkerCount; i++)
            if (AtFood(session.Worker(i), prey)) return true;
        return false;
    }

    private static bool AtFood(LiveColonySession.AntView ant, bool prey) => prey ?
        ant.PreyLength > 0 && ant.SupportNormal.HasValue && ant.Action == AntAction.Return :
        ant.Food == SurfaceFood.Insect && !ant.SupportNormal.HasValue &&
        ant.Action == AntAction.Collect && ant.ActionTicks == 5;

    public void FocusFood(bool prey)
    {
        for (int i = 0; i < colony.WorkerCount; i++)
        {
            var ant = colony.Worker(i);
            if (!AtFood(ant, prey)) continue;
            Focus(ant.Position + ant.Heading * (prey ? .08f : .185f), .38f);
            return;
        }
    }

    public void BeginPredationTrial()
    {
        Reset(42);
        colony.AphidPredation = true;
    }

    public void CaptureAphidCohort()
    {
        Reset(42);
        colony.AphidPredation = false;
        colony.Temperature = ThermalRegime.Cool;
        AdvanceTo(3000, c => c.Surface.Day >= 9);
        FocusAphids();
    }

    public void CaptureAfterBite()
    {
        // Keep the frame fixed as the forager breaks contact and turns.
        for (int i = 0; i < 6; i++) colony.Step();
        Present();
    }

    private void FocusExchange()
    {
        for (int i = 0; i < colony.WorkerCount; i++)
        {
            var ant = colony.Worker(i);
            if (ant.Id != colony.LastDonorId) continue;
            if (!colony.TryShaftPartner(i, out var partner)) continue;
            Focus(ExchangeAxis(ant, partner), .42f);
            observedDonor = ant.Id;
            observedRecipient = ant.RecipientId;
            receivedAtEnergy = partner.Energy;
            observedAt = colony.Tick;
            break;
        }
    }
    public void FocusChamber() => Focus(colony.Chamber, 0.72f);

    public static bool HasSidePupa(LiveColonySession session, bool carried)
    {
        for (int i = 0; i < session.BroodCount; i++)
        {
            var young = session.Young(i);
            if (young.Stage == BroodStage.Pupa && (young.CarrierId != 0) == carried &&
                Mathf.Abs(young.Position.X - session.Chamber.X) > .47f) return true;
        }
        return false;
    }

    public void FocusBrood(bool restingOnly = false)
    {
        observedBrood = default;
        int priority = 0;
        for (int i = 0; i < colony.BroodCount; i++)
        {
            var young = colony.Young(i);
            if (restingOnly && young.CarrierId != 0) continue;
            int rank = young.Id == interruptedBrood ? 7 :
                young.CarrierId != 0 ? Mathf.Abs(young.Position.X - colony.Chamber.X) > .47f ? 6 : 5 :
                Mathf.Abs(young.Position.X - colony.Chamber.X) > .47f
                ? 4 : young.Visitor > 1 || colony.AttendantOf(young.Id) > 0 ? 3 :
                young.Visitor == 1 ? 2 : (int)young.Stage + 1;
            if (rank <= priority && !(rank == priority && young.Visitor != 0 && observedBrood.Visitor == 0)) continue;
            observedBrood = young;
            priority = rank;
        }
        Focus(priority == 0 ? colony.Chamber : observedBrood.Position, .35f);
        watchingBrood = true;
        trackedFrame = camera.transform.position;
        trackedZoom = camera.orthographicSize;
    }

    public void FocusGalleries()
    {
        const float spacing = LiveColonySession.SoilSpacing;
        if (!colony.Opened && !colony.Sealed)
        {
            var face = colony.FoundingFocus;
            Focus(new System.Numerics.Vector3(face.X, face.Y * .5f, 0), .54f - face.Y * .5f);
            watchingGalleries = true;
            trackedFrame = camera.transform.position;
            trackedZoom = camera.orthographicSize;
            return;
        }
        var pivot = colony.Chamber;
        float left = -.55f, right = .55f;
        float bottom = pivot.Y - .1f, top = pivot.Y + .56f;
        foreach (var run in colony.AirRuns())
        {
            float dx = (run.x - LiveColonySession.SoilWidth / 2) * spacing - pivot.X;
            if (Mathf.Abs(dx) <= .18f && run.first >= -10 && run.last <= 9) continue;
            float a = dx * section.Right.X + run.first * spacing * section.Right.Z;
            float b = dx * section.Right.X + run.last * spacing * section.Right.Z;
            left = Mathf.Min(left, Mathf.Min(a, b));
            right = Mathf.Max(right, Mathf.Max(a, b));
            top = Mathf.Max(top, -run.row * spacing);
            bottom = Mathf.Min(bottom, -(run.row + 1) * spacing);
        }
        float zoom = Mathf.Max((right - left + .45f) / (2 * camera.aspect), (top - bottom) * .75f + .18f);
        pivot.Y = (top + bottom) * .5f;
        Focus(pivot + section.Right * ((left + right) * .5f), zoom);
        watchingGalleries = true;
        trackedFrame = camera.transform.position;
        trackedZoom = camera.orthographicSize;
    }

    private void FocusNest()
    {
        float depth = -colony.Chamber.Y;
        Focus(new System.Numerics.Vector3(0, -depth * 0.45f, 0), depth * 0.5f + 0.68f);
    }

    private void Focus(System.Numerics.Vector3 point, float zoom, bool allRootDepths = false)
    {
        ecology.ReturnVisitors();
        ecology.ShowAllRootDepths(allRootDepths);
        camera.backgroundColor = sky;
        observingDescent = false;
        observedDigger = observedLeaf = 0;
        observedDonor = observedRecipient = observedForager = 0;
        watchingBean = watchingRoots = watchingGalleries = watchingBrood = watchingAphids = watchingQueen = false;
        section.Focus(point + System.Numerics.Vector3.UnitY * .08f, zoom);
        ApplySection();

    }

    public bool OverMap(Vector2 screenPoint) => !watchingBean && map.Contains(screenPoint);

    private void ApplySection()
    {
        frameChanged = true;
        var direction = Convert(section.Forward);
        var orientation = Quaternion.LookRotation(direction);
        var center = root.position + Convert(section.Center);
        camera.transform.SetPositionAndRotation(center - 35 * direction, orientation);
        camera.orthographicSize = section.Zoom;
        var skyPoint = center + direction * 22;
        skyPoint.y = meadowHome.y;
        meadow.SetPositionAndRotation(skyPoint, orientation);
    }

    public void Navigate(int turn, int travel, int widen, float seconds)
    {
        if (turn == 0 && travel == 0 && widen == 0) return;
        section.Navigate(turn, travel, widen, seconds);
        ApplySection();
    }

    public void Pan(float x, float y)
    {
        if (x == 0 && y == 0) return;
        section.Pan(x, y);
        ApplySection();
    }

    public void Magnify(float factor)
    {
        section.Magnify(factor);
        ApplySection();
    }

    private static Vector3 Convert(System.Numerics.Vector3 p) => new(p.X, p.Y, p.Z);

    public void Present()
    {
        if (running) observedDigger = observedLeaf = observedDonor = observedRecipient = observedForager = 0;
        // Preserve manual pans and wheel/pinch zoom while the scene grows.
        if (section.Tracking && camera.transform.position == trackedFrame && camera.orthographicSize == trackedZoom)
        {
            if (watchingRoots) FocusRoots();
            if (watchingBean) FocusBean(beanIndex, rotation, beanFocus, tilt);
            if (watchingQueen) FocusQueen();
            if (watchingBrood) FocusBrood();
            if (watchingGalleries && (revision != colony.SoilRevision || (!colony.Opened && !colony.Sealed))) FocusGalleries();
        }
        else
        {
            if (watchingRoots) ecology.ShowAllRootDepths(false);
            watchingRoots = watchingGalleries = watchingBrood = watchingAphids = watchingQueen = false;
        }
        frameChanged = false;
        ecology.ReturnVisitors();
        ecology.Observe(colony.Surface);
        ecology.ShowSpecimen(watchingBean);
        soil.Show(!watchingBean);
        meadow.gameObject.SetActive(!watchingBean);
        if (watchingBean)
        {
            soilThickness = -1;
        }
        else UpdateSection();

        PresentSpoil();
        visible.Clear();
        int donor = colony.QueenDonorId;
        Vector3? contact = null;
        if (colony.QueenAlive)
        {
            var queen = colony.Queen();
            if (donor != 0)
                contact = root.position + Convert(queen.Position) +
                    (.164f * Convert(queen.Heading) + .09f * Vector3.up) * queen.Size;
            DrawAnt(queen, contact);
        }
        for (int i = 0; i < colony.WorkerCount; i++)
        {
            var worker = colony.Worker(i);
            Vector3? target = worker.Id == donor ? contact : null;
            if (worker.Action == AntAction.Share && colony.TryShaftPartner(i, out var partner))
            {
                // Flex both necks towards the shaft wall as the gap closes.
                float span = worker.Size + partner.Size;
                float reach = System.Numerics.Vector3.Distance(worker.Position, partner.Position) / span;
                float bend = Mathf.Clamp(.054f + .95f * (.164f - reach), .023f, .063f);
                target = root.position + Convert(ExchangeAxis(worker, partner)) + Vector3.forward * (bend * span * .5f);
            }
            DrawAnt(worker, target);
        }
        ecology.ApplyFootfallShadows();
        if (watchingBean) ecology.DisplayVisitors();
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
            body.gameObject.SetActive(section.Includes(young.Position));
            float length = young.Length;
            body.GetComponent<MeshFilter>().sharedMesh = broodShapes[(int)young.Stage];
            if (young.CarrierId != 0)
                ants[young.CarrierId].HoldCocoon(body, length);
            else
            {
                body.localPosition = Convert(young.Position) - Vector3.up * (.5f * LiveColonySession.SoilSpacing);
                body.localRotation = Quaternion.Euler(0, young.Yaw * Mathf.Rad2Deg, 0);
            }
            body.localScale = Vector3.one * length;
        }
        expired.Clear();
        foreach (var item in brood)
            if (!visible.Contains(item.Key)) expired.Add(item.Key);
        foreach (int id in expired) { UnityEngine.Object.Destroy(brood[id].gameObject); brood.Remove(id); }
    }

    private void UpdateSection()
    {
        var right = Convert(section.Right);
        var normal = Convert(section.Forward);
        var center = Convert(section.Center);
        // Keep the sampled plane still while panning along it. Recenter
        // the mesh only after travelling several centimetres sideways.
        float lateral = Mathf.Round(Vector3.Dot(center, right) / 4) * 4;
        var origin = normal * Vector3.Dot(center, normal) + right * lateral;
        bool moved = normal != soilNormal || origin != soilOrigin || section.Thickness != soilThickness;
        var orientation = Quaternion.LookRotation(normal);
        if (moved)
        {
            soilNormal = normal;
            soilOrigin = origin;
            soilThickness = section.Thickness;
            ecology.SetSection(origin, orientation, soilThickness);
            for (int i = 0; i < presentedPile + presentedDrops; i++) CullPellet(spoil[i]);
        }
        if (moved || waterDay != colony.Surface.Day)
        {
            waterDay = colony.Surface.Day;
            soil.UpdateWater(colony, origin, right);
        }
        if (moved || revision != colony.SoilRevision)
        {
            soil.Rebuild(colony, section, origin, orientation);
            revision = colony.SoilRevision;
        }
    }

    private void CullPellet(Transform lump) =>
        lump.gameObject.SetActive(Mathf.Abs(Vector3.Dot(lump.localPosition - soilOrigin, soilNormal)) <= soilThickness * .5f);

    private void PresentSpoil()
    {
        // The queen can reclaim part of the first load to seal the chamber.
        int mass = colony.SoilPile == 0 ? 0 : colony.SoilMass(0);
        if (presentedPile == colony.SoilPile && presentedDrops == colony.DroppedCount && firstMass == mass)
            return;
        presentedPile = colony.SoilPile;
        presentedDrops = colony.DroppedCount;
        firstMass = mass;
        Array.Clear(mound, 0, mound.Length);
        int portions = presentedPile + presentedDrops;
        for (int i = 0; i < portions; i++)
        {
            if (i == spoil.Count) spoil.Add(ReplayAnt.SoilPellet(root, soilLoad));
            Transform lump = spoil[i];

            lump.localScale = new Vector3(0.066f, 0.046f, 0.057f) * Mathf.Pow(colony.SoilMass(i) / (140f * LiveColonySession.SoilMassUnit), 1f / 3);
            lump.localRotation = Quaternion.Euler(12 * Mathf.Sin(i), 137 * i, 19 * Mathf.Cos(i * 5));
            lump.localPosition = i < presentedPile
                ? new Vector3(colony.PilePosition.X, 0, colony.PilePosition.Z) + StackPellet(i, lump.localScale.y)
                : Convert(colony.DroppedPosition(i - presentedPile));
            CullPellet(lump);
        }
        for (int i = portions; i < spoil.Count; i++) spoil[i].gameObject.SetActive(false);
    }

    private Vector3 StackPellet(int index, float height)
    {
        // Rest each visible load on the ground or a previous pellet, sloping away from the deposit.
        int row = index % mound.GetLength(0);
        int centre = mound.GetLength(1) / 2;
        int column = centre;
        float best = float.MaxValue;
        for (int x = 0; x < mound.GetLength(1); x++)
        {
            float cost = mound[row, x] + Mathf.Abs(x - centre) * 0.022f + 0.005f * Mathf.Sin(x * 13 + index);
            if (cost >= best) continue;
            best = cost;
            column = x;
        }
        float bottom = mound[row, column];
        mound[row, column] += height * 0.77f;
        return new Vector3((column - centre) * 0.038f + 0.007f * Mathf.Sin(index * 3),
            bottom + height * 0.38f, (row - 1) * 0.037f);
    }

    private static System.Numerics.Vector3 ExchangeAxis(LiveColonySession.AntView a, LiveColonySession.AntView b)
        => (a.Position * b.Size + b.Position * a.Size) / (a.Size + b.Size);

    // The simulation's perch is the point below the mouth. Make room for the
    // worker's thorax on either side of that line when another aphid sits below.
    private void BraceOnStem(LiveColonySession.AntView ant, Vector3 stem, Vector3 drop, float contact,
        ref Vector3 position, ref Vector3 normal, ref Vector3 heading)
    {
        Vector3 axis = new(stem.x, position.y, stem.z);
        Vector3 across = Vector3.Cross(Vector3.up, normal);
        float side = 0;
        for (int i = 0; i < SurfaceExperiment.Sites; i++)
        {
            if (colony.Surface.ObserveAphid(ant.FoodPatch, i) is not { } neighbour || neighbour.Id == ant.AttendedId)
                continue;
            Vector3 body = stem + Convert(neighbour.Feet + neighbour.Normal * (.35f * neighbour.Length));
            Vector3 delta = body - position;
            float clearance = .048f * ant.Size + .32f * neighbour.Length;
            delta.y = Mathf.Max(0, Mathf.Abs(delta.y) - .08f * ant.Size - .15f * neighbour.Length);
            float overlap = Mathf.Clamp01(1 - delta.magnitude / clearance);
            if (overlap > Mathf.Abs(side)) side = -Mathf.Sign(Vector3.Dot(across, delta)) * overlap;
        }
        if (side == 0) return;
        float bend = Mathf.SmoothStep(0, 1, contact) * Mathf.Clamp(side * 2.5f, -1, 1);
        normal = Quaternion.AngleAxis(26f * bend, Vector3.up) * normal;
        float radius = SurfaceExperiment.StemRadius * SurfaceExperiment.StemProfile(normal.x, normal.z) + .075f * ant.Size;
        position = axis + normal * radius + Vector3.up * (.022f * bend * bend);
        Vector3 lateral = Vector3.ProjectOnPlane(drop - position, normal);
        lateral.y = .164f * ant.Size - .022f * bend * bend;
        heading = lateral.normalized;
    }

    private static int Gland(LiveColonySession.AntView ant) => ant.SupportNormal.Value.X < 0 ? 0 : 1;

    private void DrawAnt(LiveColonySession.AntView ant, Vector3? exchangePoint)
    {
        visible.Add(ant.Id);
        Material body = ant.Id == 1 ? queenShell :
            workerShells[Mathf.RoundToInt(ant.Pigmentation * (workerShells.Length - 1))];
        if (!ants.TryGetValue(ant.Id, out var model))
        {
            model = new ReplayAnt(root, body, soilLoad, ant.Id == 1);
            ants.Add(ant.Id, model);
        }
        model.Root.SetActive(watchingBean || section.Includes(ant.Position));
        model.SetCuticle(body);
        Vector3 heading = Convert(ant.Heading);
        bool vertical = Mathf.Abs(heading.y) > 0.83f;
        Vector3 normal = vertical ? Vector3.back : Vector3.up;
        if (ant.SupportNormal.HasValue)
        {
            normal = Convert(ant.SupportNormal.Value);
            heading = Vector3.ProjectOnPlane(heading, normal);
            if (ant.Action == AntAction.Collect || heading.sqrMagnitude < .0001f)
                heading = ant.Action == AntAction.Return ? Vector3.down : Vector3.up;
            heading.Normalize();
        }
        var pose = new ExcavationReplay.Worker
        {
            heading = new Vector3(heading.x, heading.y, -heading.z),
            up = new Vector3(normal.x, normal.y, -normal.z),
            size = ant.Size,
            travel = ant.Travel,
            activity = ant.Action == AntAction.InspectRoot ? "inspect" : ant.Contact.HasValue ? "cut" : ant.Moving ? ant.Soil || ant.Load > 0 || ant.Action == AntAction.CarryBrood ? "haul" : "walk" : ant.Action switch
            {
                AntAction.Dig or AntAction.Open => "cut",
                AntAction.Care or AntAction.Donate or AntAction.Share => "feed",
                AntAction.Collect => ant.SupportNormal.HasValue ? "feed" : "load",
                AntAction.CarrySoil or AntAction.Return => "haul",
                AntAction.CarryBrood => "load",
                AntAction.Harden => "harden",
                AntAction.Lay or AntAction.Rest => "rest",
                _ => "walk"
            },
            action_progress = ant.Action == AntAction.InspectRoot ? ant.ActionTicks / 6f : (ant.ActionTicks % 16) / 16f,
            soil_load = Mathf.CeilToInt(ant.Mass / (float)LiveColonySession.SoilMassUnit)
        };
        Vector3 position = root.position + Convert(ant.Position);
        Vector3? stem = ant.SupportNormal.HasValue && !ant.OnPetiole
            ? root.position + Convert(SurfaceExperiment.PatchPosition(ant.FoodPatch)) : null;
        int stipule = -1;
        // In the fine tunnels positions describe the body axis. On the surface they
        // describe the feet. Brace against the indicated face with the jaw tips.
        if (stem.HasValue)
        {
            position += normal * (.075f * ant.Size);
            float contact = ant.ActionTicks / 4f;
            Vector3? drop = null;
            if (ant.AttendedId > 0 && colony.Surface.FindAphid(ant.FoodPatch, ant.AttendedId) is { } aphid)
                exchangePoint = drop = stem.Value + Convert(aphid.Drop);
            else if (ant.Food == SurfaceFood.Nectar && ant.Action == AntAction.Collect)
            {
                stipule = Gland(ant);
                exchangePoint = ecology.NectarContact(ant.FoodPatch, stipule);
            }
            else if (ant.Food == SurfaceFood.Honeydew && ant.Load > 0 && ant.PreviousSite >= 0 &&
                ant.Action != AntAction.Return && colony.Surface.ObserveAphid(ant.FoodPatch, ant.PreviousSite) is { } previous)
            {
                // The crop fills before the feet leave the perch. Straighten over the next stride.
                drop = stem.Value + Convert(previous.Drop);
                contact = 1 - Mathf.Abs(position.y + .164f * ant.Size - drop.Value.y) / (.16f * ant.Size);
                if (ant.Action == AntAction.Collect) exchangePoint = drop;
            }
            if (drop.HasValue && contact > 0)
            {
                BraceOnStem(ant, stem.Value, drop.Value, contact, ref position, ref normal, ref heading);
                pose.heading = new Vector3(heading.x, heading.y, -heading.z);
                pose.up = new Vector3(normal.x, normal.y, -normal.z);
            }
        }
        else if (ant.OnPetiole) position += normal * (.075f * ant.Size);
        else if (ant.Contact.HasValue && ant.Id != 1)
            position = root.position + Convert(ant.Contact.Value) -
                heading * ((ant.Action == AntAction.InspectRoot ? .212f : .173f) * ant.Size);
        else if (!vertical && !ant.InPassage && !ant.Contact.HasValue)
        {
            // The walking plane is slightly above the irregular turf mesh.
            float clearance = ant.Position.Y >= 0 && ant.Position.Y <= LiveColonySession.SoilSpacing
                ? Mathf.Max(0, ant.Position.Y - 0.003f) : 0;
            position += normal * (0.075f * ant.Size - clearance);
        }
        if (ant.NursingPoint is { } mouth)
        {
            exchangePoint = root.position + Convert(mouth);
            pose.action_progress = Mathf.Min(.5f, ant.ActionTicks / 16f);
        }
        bool liquid = ant.Food != SurfaceFood.Insect && ant.Load > 0;
        model.ShowCrop(ant.CropFraction);
        // A single meniscus at mouth contact. In transit the crop holds the liquid.
        float external = !liquid ? (float)ant.Load : (ant.Action == AntAction.Collect && ant.AttendedId == 0 && stipule < 0) ||
            ant.RecipientId != 0 && ant.ActionTicks >= 5 ? Mathf.Min(.028f, (float)ant.Load) : 0;
        Material cargo = ant.Soil ? soilLoad : ant.PreyLength > 0 ? ecology.Anatomy : foodMaterials[(int)ant.Food];
        model.Present(pose, pose, 0, position, 0.075f * ant.Size, external, cargo, 140f,
            ant.PreyLength > 0 ? ecology.AphidMesh(false) : null, ant.PreyLength,
            fragment: ant.Food == SurfaceFood.Insect && !ant.Soil && ant.PreyLength == 0 && ant.Load > 0,
            exchangePoint: exchangePoint, tending: stem.HasValue && exchangePoint.HasValue,
            stem: stem, stipule: stipule,
            foliage: ant.OnPetiole || stem.HasValue
                ? ecology.Foliage(ant.FoodPatch) : null,
            leaf: ant.OnPetiole ? ant.Leaf : FoliageContact.Stem);
        ecology.AttachWorker(model.Root.transform, ant.OnPetiole || stem.HasValue ? ant.FoodPatch : -1);
        if (ant.OnPetiole || stem.HasValue)
            ecology.ShadeFoliage(ant.FoodPatch, model.Root.transform, ant.Size);
    }

    private void DrawScale()
    {
        float pixels = SurfaceExperiment.Millimetre * camera.pixelHeight / (2 * camera.orthographicSize);
        float target = Mathf.Min(144, Screen.width * .15f) / pixels;
        float step = Mathf.Pow(10, Mathf.Floor(Mathf.Log10(target)));
        float mm = step * (target >= step * 5 ? 5 : target >= step * 2 ? 2 : 1);
        float width = pixels * mm;
        float x = Screen.width - width - 25;
        if (x < 516) return;
        GUI.Box(new Rect(x - 12, 8, width + 24, 39), mm >= 10 ? $"{mm / 10:g3} cm" : $"{mm:g3} mm");
        GUI.DrawTexture(new Rect(x, 35, width, 2), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(x, 31, 1, 8), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(x + width - 1, 31, 1, 8), Texture2D.whiteTexture);
    }

    public void DrawControls(Action returnToReplay)
    {
        if (Event.current.type == EventType.Repaint) DrawScale();
        if (!watchingBean) map.Draw(section, colony);
        if (showTrail && Event.current.type == EventType.Repaint)
        {
            Color prior = GUI.color;
            float width = LiveColonySession.TrailSpacing * camera.pixelHeight / (2 * camera.orthographicSize);
            foreach (var (position, amount) in colony.Trail())
            {
                if (!section.Includes(position)) continue;
                Vector3 p = camera.WorldToScreenPoint(root.position + Convert(position));
                GUI.color = new Color(.35f, 1, .77f, .8f * Mathf.Sqrt(amount));
                GUI.DrawTexture(new Rect(p.x - width * .5f, Screen.height - p.y, width, 2 + 5 * amount), Texture2D.whiteTexture);
            }
            GUI.color = prior;
            float left = Screen.width - 329;
            float top = Screen.height - 65;
            GUI.Box(new Rect(left, top, 321, 56), "Duftspur · seit Gründung");
            GUI.color = new Color(.47f, 1, .81f);
            GUI.Label(new Rect(left + 15, top + 19, 305, 19),
                $"{colony.MarkedReturns} von {colony.SugarReturns} Zuckerwegen markiert");
            GUI.color = prior;
            GUI.Label(new Rect(left + 15, top + 36, 305, 19),
                $"{colony.TrailChoices} Richtungswahlen nach Duft");
        }
        DrawExperiment();
        bool enabled = GUI.enabled;
        GUI.enabled = enabled && !Preparing && !selecting;
        DrawColony(returnToReplay);
        GUI.enabled = enabled;
    }

    private void DrawExperiment()
    {
        int y = ControlsHeight;
        GUI.Box(new Rect(8, y, 488, PanelHeight - y), GUIContent.none);
        y += 5;
        if (Preparing || experiment.Failed)
        {
            string label = Preparing ? $"Vorlauf · {Starts[(int)experiment.Target]} · Tick {experiment.PreparedTicks}" :
                "Start weicht ab oder Ziel nicht erreicht";
            GUI.Label(new Rect(16, y, 340, 23), label);
            if (Button(370, y, 118, Preparing ? "Abbrechen" : "OK")) experiment.Cancel();
            GUI.Label(new Rect(16, y + 24, 470, 22), "Bisheriger Lauf bleibt bis zum erfolgreichen Start erhalten.");
            return;
        }
        if (selecting)
        {
            GUI.Label(new Rect(16, y, 234, 23), "Ausgangszustand · Saatwert");
            seedText = GUI.TextField(new Rect(242, y, 111, 23), seedText, 11);
            if (Button(362, y, 126, "Abbrechen")) selecting = false;
            selection = (ExperimentStart)GUI.SelectionGrid(new Rect(16, y + 28, 472, 76),
                (int)selection, Starts, 3);
            string hint = selection switch
            {
                ExperimentStart.Founding => "Eine Königin auf Nestsuche",
                ExperimentStart.FirstGeneration => "Vier arbeitsfähige Arbeiterinnen",
                ExperimentStart.Excavation => "Erster Vorstoß vor dem ersten Abtrag",
                ExperimentStart.Small => "20 Arbeiterinnen",
                _ => "50 Arbeiterinnen"
            };
            bool valid = int.TryParse(seedText, out int seed);
            GUI.Label(new Rect(16, y + 106, 325, 22), valid ? hint : "Ganze Zahl als Saatwert eingeben");
            if (valid && Button(348, y + 106, 140, "Vorbereiten")) BeginExperiment(selection, seed);
            if (Button(16, y + 138, 197, bookmarkStatus.Length == 0 ? "Aktuellen Start merken" : bookmarkStatus))
            {
                if (ExperimentPreferences.Save(Bookmark))
                {
                    saved = Bookmark;
                    bookmarkStatus = "Start gemerkt";
                }
                else bookmarkStatus = "Speichern fehlgeschlagen";
            }
            if (saved is { } mark && Button(218, y + 138, 270, $"Laden · {Starts[(int)mark.Start]} · {mark.Seed}"))
                Recreate(mark);
            return;
        }
        if (Button(16, y, 212, $"Experiment · {Starts[(int)experiment.Start]}"))
            SelectExperiment();
        GUI.Label(new Rect(237, y, 91, 23), $"+{experiment.Elapsed} Ticks");
        if (Button(328, y, 160, "Zum Ausgangszustand")) RestoreStart();
        if (experiment.Start == ExperimentStart.Excavation)
        {
            int row = y + 53;
            string rule = experiment.Trial == ExcavationSettings.Control ? "Kontrolle" : experiment.Trial.ToString();
            GUI.Label(new Rect(16, row, 134, 23), $"Grabregel · {rule}");
            if (EditingRule)
            {
                if (Button(152, row, 78, "Kontrolle")) experiment.ChooseTrial(ExcavationSettings.Control);
                if (Button(234, row, 39, "Neu"))
                {
                    experiment.ChooseTrial(ExcavationSettings.FirstPassageTrial);
                    trialText = experiment.Trial.ToString();
                }
                if (Button(276, row, 32, "25")) experiment.ChooseTrial(25);
                if (Button(311, row, 32, "56")) experiment.ChooseTrial(56);
                if (Button(346, row, 32, "79")) experiment.ChooseTrial(79);
                trialText = GUI.TextField(new Rect(381, row, 42, 23), trialText, 3);
                if (int.TryParse(trialText, out int id) && id >= 0 && id <= ExcavationSettings.LastTrial)
                {
                    if (Button(427, row, 61, "Setzen")) experiment.ChooseTrial(id);
                }
                else GUI.Label(new Rect(427, row, 61, 23), $"0–{ExcavationSettings.LastTrial}");
                if (experiment.PassageTrial)
                    for (int bit = 0; bit < Responses.Length; bit++)
                    {
                        string level = experiment.HighResponse(bit) ? "hoch" : "gering";
                        if (!Button(16 + bit % 4 * 119, row + 27 + bit / 4 * 27, 115, $"{Responses[bit]} · {level}")) continue;
                        experiment.ToggleResponse(bit);
                        trialText = experiment.Trial.ToString();
                    }
            }
            else if (experiment.PassageTrial)
                GUI.Label(new Rect(152, row, 336, 23),
                    $"Seitlich {experiment.Widened:F1} mm³  ·  Ausgewichen {colony.ExcavationEffort.yields}×");
            else GUI.Label(new Rect(152, row, 336, 23), "Regelwechsel am Ausgangszustand");
        }
        if (Event.current.type != EventType.Repaint) return;
        if (surveyedRevision != colony.SoilRevision && (surveyedRevision < 0 || !running || colony.Tick - surveyedTick >= 120))
        {
            chambers = ChamberSurvey.Count(colony);
            surveyedRevision = colony.SoilRevision;
            surveyedTick = colony.Tick;
        }
        GUI.Label(new Rect(16, y + 26, 472, 23),
            $"Grabend {colony.DiggingWorkers}  ·  Abtrag {experiment.Excavated:F1} mm³  ·  Nest {experiment.NestVolume:F1} mm³  ·  Seitenkammern ≈ {chambers}");
    }

    private void DrawColony(Action returnToReplay)
    {
        GUI.Box(new Rect(8, 8, 488, ControlsHeight - 8), $"Kolonie live · Tick {colony.Tick} · Saatwert {colony.Seed}");
        if (Button(16, 33, 75, running ? "Pause" : "Start")) running = !running;
        if (Button(95, 33, 83, "Einzeltick")) StepOnce();
        if (Button(182, 33, 58, speed + "×")) speed = speed >= 32 ? 1 : speed * (speed < 4 ? 4 : 2);
        if (Button(244, 33, 72, "Neustart")) BeginExperiment(experiment.Start, colony.Seed);
        if (Button(320, 33, 68, "Seed +1")) BeginExperiment(experiment.Start, unchecked(colony.Seed + 1));
        if (Button(392, 33, 96, "Grabaufnahme")) returnToReplay();

        if (Button(16, 60, 75, "Königin")) FocusQueen();
        if (Button(95, 60, 83, "Kammer")) FocusChamber();
        if (Button(182, 60, 86, "Oberfläche")) FocusPlants();
        if (Button(272, 60, 117, WeatherLabel(colony.Climate)))
            colony.Climate = (Climate)(((int)colony.Climate + 1) % 3);
        string temperature = colony.Temperature switch
        {
            ThermalRegime.Cool => "Kühl",
            ThermalRegime.Hot => "Hitze",
            _ => "Temperiert"
        };
        if (Button(393, 60, 95, temperature))
            colony.Temperature = (ThermalRegime)(((int)colony.Temperature + 1) % 3);

        if ((observedRecipient != 0 || observedForager != 0) &&
            colony.Tick - observedAt < (observingDescent || observedRecipient != 0 ? 9 : 5))
        {
            for (int i = 0; i < colony.WorkerCount; i++)
            {
                var ant = colony.Worker(i);
                bool donor = ant.Id == observedDonor;
                bool collecting = ant.Id == observedForager;
                if (!collecting && !donor && ant.Id != observedRecipient) continue;
                if (observingDescent)
                {
                    float bottom = Screen.height - 89;
                    string liquid = ant.Food == SurfaceFood.Honeydew ? "Honigtau" : "Nektar";
                    GUI.Box(new Rect(8, bottom, 381, 80), $"Abstieg · Sammlerin #{ant.Id} · {liquid}");
                    GUI.Label(new Rect(20, bottom + 24, 350, 22), $"Energie      {departureEnergy:P1}   →   {ant.Energy:P1}");
                    GUI.Label(new Rect(20, bottom + 48, 350, 22), $"Kropf          {departureCrop:P1}   →   {ant.CropFraction:P1}");
                    continue;
                }
                float y = Screen.height - (donor ? 110 : 59);
                string role = collecting ? "Sammlerin" : donor ? "Geberin" : "Empfängerin";
                string source = collecting && observedAphid > 0 ? $"Laus #{observedAphid}" :
                    ant.Food == SurfaceFood.Honeydew ? "Honigtau" : "Nektar";
                GUI.Box(new Rect(8, y, 335, 49), GUIContent.none);
                GUI.Label(new Rect(20, y, 224, 21), $"{role} #{ant.Id}   ·   Energie {ant.Energy:P1}");
                if (collecting && colony.Surface.FindAphid(ant.FoodPatch, observedAphid) is { } aphid)
                    GUI.Box(new Rect(8, y - 32, 335, 28), $"Angebotener Honigtau   {aphid.Presented:F3} von {aphid.Honeydew:F3}");
                if (ant.Id == observedRecipient)
                {
                    string change = ant.Energy > receivedAtEnergy
                        ? $"Energie seit erstem Schluck   {receivedAtEnergy:P1}   →   {ant.Energy:P1}"
                        : "Zucker gelangt in den Sozialmagen";
                    GUI.Box(new Rect(8, y - 81, 335, 28), change);
                }
                GUI.Label(new Rect(20, y + 20, 200, 21), $"Sozialmagen {ant.CropFraction:P1}");
                Color prior = GUI.color;
                GUI.color = ant.Food == SurfaceFood.Honeydew ? new Color(.64f,.95f,.95f) : new Color(1,.74f,.35f);
                GUI.DrawTexture(new Rect(195, y + 27, 135 * ant.CropFraction, 6), Texture2D.whiteTexture);
                GUI.Label(new Rect(244, y, 88, 21), source);
                GUI.color = prior;
            }
        }
        if (watchingQueen && colony.QueenAlive)
        {
            if (Button(16, 233, 210, pauseOnSugar ? "Zuckerstopp · an" : "Stopp bei Zuckerübergabe"))
                pauseOnSugar = !pauseOnSugar;
            var ant = colony.Queen();
            bool dew = ant.Food == SurfaceFood.Honeydew;
            string source = ant.CropFraction == 0 ? "" : dew ? " · Honigtau" : " · Nektar";
            float y = Screen.height - 65;
            GUI.Box(new Rect(8, y, 381, 55), GUIContent.none);
            GUI.Label(new Rect(20, y + 4, 225, 21), $"Königin · Energie {ant.Energy:P1}");
            GUI.Label(new Rect(20, y + 26, 225, 21), $"Kropf {ant.CropFraction:P1}{source}");
            Color prior = GUI.color;
            GUI.color = new Color(.8f, .93f, .63f);
            GUI.DrawTexture(new Rect(240, y + 12, 132 * ant.Energy, 6), Texture2D.whiteTexture);
            GUI.color = dew ? new Color(.64f,.95f,.95f) : new Color(1,.74f,.35f);
            GUI.DrawTexture(new Rect(240, y + 34, 132 * ant.CropFraction, 6), Texture2D.whiteTexture);
            GUI.color = prior;
            if (colony.DeferringEgg && ant.Action == AntAction.Rest)
                GUI.Box(new Rect(8, y - 32, 381, 30), $"Eiablage pausiert · Brutvorrat {colony.FoodStock:F2} zu knapp");
            else if (colony.QueenConserving)
                GUI.Box(new Rect(8, y - 32, 381, 30), "Reserven erschöpft · Königin ruht und spart Energie");
            if (ant.Action == AntAction.Share)
                for (int i = 0; i < colony.WorkerCount; i++)
                {
                    var sender = colony.Worker(i);
                    if (sender.RecipientId != ant.Id) continue;
                    GUI.Box(new Rect(8, y - 32, 381, 30), GUIContent.none);
                    GUI.Label(new Rect(20, y - 29, 225, 21), $"Geberin #{sender.Id} · Kropf {sender.CropFraction:P1}");
                    GUI.color = sender.Food == SurfaceFood.Honeydew ? new Color(.64f,.95f,.95f) : new Color(1,.74f,.35f);
                    GUI.DrawTexture(new Rect(240, y - 22, 132 * sender.CropFraction, 6), Texture2D.whiteTexture);
                    GUI.color = prior;
                    break;
                }
        }
        if (watchingAphids && Button(16, 233, 116, pauseOnHoneydew ? "Honigtau · an" : "Stopp Laus"))
        {
            pauseOnHoneydew = !pauseOnHoneydew;
            pauseOnLeaf = pauseOnNectar = pauseOnDescent = false;
        }
        if (watchingAphids && Button(136, 233, 106, pauseOnDescent ? "Abstieg · an" : "Abstieg"))
        {
            pauseOnDescent = !pauseOnDescent;
            pauseOnLeaf = pauseOnHoneydew = pauseOnNectar = false;
        }
        if (watchingAphids && Button(246, 233, 120, pauseOnNectar ? "Nektar · an" : "Stopp Nektar"))
        {
            pauseOnNectar = !pauseOnNectar;
            pauseOnLeaf = pauseOnHoneydew = pauseOnDescent = false;
        }
        if (watchingAphids && Button(370, 233, 118, !pauseOnLeaf ? "Stopp Blatt" :
            seekUnderside ? "Unten · an" : "Oben · an"))
        {
            seekUnderside = pauseOnLeaf && !seekUnderside;
            pauseOnLeaf = !pauseOnLeaf || seekUnderside;
            pauseOnHoneydew = pauseOnNectar = pauseOnDescent = false;
        }
        if (observedLeaf != 0)
            GUI.Box(new Rect(8, Screen.height - 41, 360, 32),
                $"Erkunderin #{observedLeaf}   ·   {(seekUnderside ? "Blattunterseite" : "Blattoberseite")}");
        if (watchingBrood)
        {
            if (Button(16, 233, 196, pauseOnHaul ? "Transportstopp · an" : "Stopp beim Transport"))
                pauseOnHaul = !pauseOnHaul;
            if (observedBrood.CarrierId != 0 && Button(320, 233, 168, "Trägerin entfernen"))
                InterruptTransport();
        }
        if (watchingBrood && observedBrood.Id != 0)
        {
            var young = observedBrood;
            string stage = young.Stage switch
            {
                BroodStage.Egg => "Ei", BroodStage.Larva => "Larve", _ => "Kokon"
            };
            string status = young.Stage switch
            {
                BroodStage.Egg => "Noch keine Fütterung",
                BroodStage.Larva => $"Versorgt {young.Provisioning:P0} · Satt {young.Fullness:P0}",
                _ => $"Energie beim Schlupf {young.Provisioning:P0}"
            };
            float mm = young.Length / SurfaceExperiment.Millimetre;
            int attendant = colony.AttendantOf(young.Id);
            string location = young.Displaced ? " · im Gang zurückgeblieben" :
                young.CarrierId != 0 ? $" · bei Arbeiterin #{young.CarrierId}" :
                young.Visitor == 1 ? " · Pflege durch Königin" :
                young.Visitor > 1 ? $" · Pflege durch Arbeiterin #{young.Visitor}" :
                attendant > 0 ? $" · Arbeiterin #{attendant} bleibt bei der Brut" : "";
            GUI.Box(new Rect(8, Screen.height - 59, 420, 50), $"{stage} #{young.Id}   ·   {mm:F2} mm{location}");
            GUI.Label(new Rect(20, Screen.height - 38, 405, 23), $"Fortschritt im Stadium {young.Progress:P0}   ·   {status}");
        }
        if (observedDigger != 0)
        {
            for (int i = 0; i < colony.WorkerCount; i++)
            {
                var worker = colony.Worker(i);
                if (worker.Id != observedDigger) continue;
                string detail = worker.Action == AntAction.InspectRoot ? "prüft die Wurzel mit den Fühlern" :
                    worker.Action == AntAction.Dig ? "löst Erde neben der Wurzel" : ActivityLabel(worker.Action);
                GUI.Box(new Rect(8, Screen.height - 59, 410, 50), $"Arbeiterin #{worker.Id} · {detail}");
                GUI.Label(new Rect(20, Screen.height - 38, 390, 23), $"Erdladung {worker.Mass}   ·   Mit Einzeltick den Weg verfolgen");
                break;
            }
        }
        if (watchingGalleries)
        {
            if (Button(16, 233, 138, pauseOnRoot ? "Wurzelstopp · an" : "Stopp Wurzel"))
                pauseOnRoot = !pauseOnRoot;
            GUI.Label(new Rect(164, 233, 321, 23), "Bei der nächsten Wurzelprüfung anhalten");
            float x = colony.SiteChosen ? colony.Chamber.X : colony.Queen().Position.X;
            string below = colony.Opened || colony.Sealed
                ? $"Kammer {colony.SoilWater(x, -colony.Chamber.Y):F2}   ·   Wurzel {colony.RootContacts} · Sofort {colony.RootTurns} · Erinnert {colony.RememberedTurns}"
                : $"Standorte geprüft {colony.SitesProbed}   ·   Tiefe {Mathf.Max(0, -colony.Queen().Position.Y) / SurfaceExperiment.Millimetre:F1} mm";
            GUI.Box(new Rect(8, Screen.height - 59, 515, 50), "Bodenfeuchte · Modellindex 0–1");
            GUI.Label(new Rect(20, Screen.height - 38, 495, 23), $"Oberfläche {colony.SoilWater(x, 0):F2}   ·   {below}");
        }
        if (watchingAphids && observedForager == 0 && observedRecipient == 0)
        {
            var plant = colony.Surface.Observe(1);
            GUI.Box(new Rect(8, Screen.height - 59, 395, 50), $"Mittlere Ackerbohne · Tag {colony.Surface.Day}");
            GUI.Label(new Rect(20, Screen.height - 38, 375, 23),
                $"Nymphen {plant.Nymphs}   ·   Erwachsene {plant.Aphids - plant.Nymphs}   ·   Honigtau {plant.Honeydew:F3}");
        }
        if (watchingRoots || watchingBean)
        {
            if (watchingRoots)
            {
                if (Button(16, 233, 160, "Pflanze 3D")) FocusBean(1, 25);
                GUI.Label(new Rect(188, 233, 285, 23), "Wurzeln aller Tiefen eingeblendet");
            }
            else
            {
                if (Button(16, 233, 108, $"Bohne {beanIndex + 1} von 3"))
                    FocusBean((beanIndex + 1) % colony.Surface.PatchCount, rotation, beanFocus, tilt);
                if (Button(352, Screen.height - 48, 132, beanFocus == BeanFocus.Tip ? "Ganze Pflanze" : "Wurzelspitze"))
                    FocusBean(beanIndex, rotation, beanFocus == BeanFocus.Tip ? BeanFocus.Whole : BeanFocus.Tip, tilt);
                if (Button(490, Screen.height - 48, 132, beanFocus == BeanFocus.Aphids ? "Ganze Pflanze" : "Am Stängel"))
                    FocusBean(beanIndex, rotation, beanFocus == BeanFocus.Aphids ? BeanFocus.Whole : BeanFocus.Aphids, tilt);
                if (Button(628, Screen.height - 48, 132, beanFocus == BeanFocus.Lateral ? "Ganze Pflanze" : "Seitenwurzel"))
                    FocusBean(beanIndex, rotation, beanFocus == BeanFocus.Lateral ? BeanFocus.Whole : BeanFocus.Lateral, tilt);
                float degrees = GUI.HorizontalSlider(new Rect(137, 241, 238, 20), rotation, 0, 360);
                float elevation = GUI.HorizontalSlider(new Rect(137, 267, 238, 20), tilt, -72, 72);
                if (Button(16, 259, 108, "Seitenansicht")) elevation = 0;
                if (rotation != degrees || tilt != elevation) TurnBean(degrees, elevation);
                GUI.Label(new Rect(384, 233, 100, 23), $"Drehen {rotation:F0}°");
                GUI.Label(new Rect(384, 259, 100, 23), $"Neigen {tilt:F0}°");
            }
            int index = watchingBean ? beanIndex : 1;
            var plant = colony.Surface.Observe(index);
            const float cm = 10 * SurfaceExperiment.Millimetre;
            GUI.Box(new Rect(8, Screen.height - 59, 336, 50), $"Ackerbohne {index + 1} · Wachstumszyklus {colony.Surface.Day}");
            GUI.Label(new Rect(20, Screen.height - 38, 315, 23),
                $"Spross {plant.Height / cm:F1} cm   ·   Wurzeltiefe {plant.RootDepth / cm:F1} cm");
        }
        if (Button(16, 181, 182, pauseOnSharing ? "Stopp beim Teilen · an" :
            $"Stopp beim Teilen ({colony.WorkerExchanges})")) pauseOnSharing = !pauseOnSharing;
        if (Button(204, 181, 110, "Brut folgen")) FocusBrood();
        if (Button(320, 181, 168, showTrail ? "Duftspur ausblenden" : "Duftspur zeigen")) showTrail = !showTrail;
        int residents = 0;
        for (int i = 0; i < colony.Surface.PatchCount; i++) residents += colony.Surface.Observe(i).Aphids;
        GUI.Label(new Rect(16, 207, 295, 21), $"Blattläuse {residents} · erbeutet seit Start {colony.Captures}");
        if (Button(320, 207, 168, colony.AphidPredation ? "Läuse als Beute · an" : "Läuse als Beute · aus"))
            colony.AphidPredation = !colony.AphidPredation;
        if (Button(236, 155, 81, "Nestbau")) FocusGalleries();
        if (Button(321, 155, 83, "Wurzeln")) FocusRoots();
        if (Button(408, 155, 80, "Blattläuse")) FocusAphids();
        string nest = colony.Sealed ? "Verschlossen" : colony.Opened ? "Geöffnet" : "Gründung";
        string queen = colony.QueenAlive ? ActivityLabel(colony.Queen().Action) : "Verendet";
        GUI.Label(new Rect(16, 87, 472, 19), $"{nest} · Königin {queen} · Reserven {colony.Reserves:0.00} · Wasser {colony.Hydration:P0}");
        string losses = colony.HeatDeaths > 0 || colony.Temperature == ThermalRegime.Hot
            ? $" · Hitzeverluste {colony.HeatDeaths}" : "";
        GUI.Label(new Rect(16, 107, 472, 19), $"Brut {colony.BroodCount} · Arbeiterinnen {colony.WorkerCount} · Übergaben {colony.Donations}{losses}");
        GUI.Label(new Rect(16, 131, 295, 23), $"Brutpflege durch Königin {colony.QueenFeeds} · Arbeiterinnen {colony.WorkerFeeds}");
        GUI.Label(new Rect(16, 155, 220, 21), $"Ausbau {colony.ExpansionCuts} · Erdhaufen {colony.SoilPile}");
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
        AntAction.InspectRoot => "prüft Wurzel", AntAction.SearchSite => "sucht", AntAction.Dig => "gräbt", AntAction.CarrySoil => "trägt Erde",
        AntAction.Seal => "verschließt", AntAction.Care => "pflegt Brut", AntAction.Lay => "legt Eier",
        AntAction.Share => "trinkt", _ => "ruht"
    };

    private static Material Tint(Material template, Color color)
    {
        var material = new Material(template);
        material.SetColor("_BaseColor", color);
        return material;
    }

    public void Dispose()
    {
        map.Dispose();
        if (meadow)
        {
            meadow.gameObject.SetActive(true);
            meadow.SetPositionAndRotation(meadowHome, Quaternion.identity);
        }
        if (camera) camera.backgroundColor = sky;
        ecology.Dispose();
        soil.Release();
        if (root) UnityEngine.Object.Destroy(root.gameObject);
        foreach (Mesh mesh in broodShapes) UnityEngine.Object.Destroy(mesh);
        foreach (Material material in foodMaterials) UnityEngine.Object.Destroy(material);
        UnityEngine.Object.Destroy(queenShell);
        for (int i = 0; i < workerShells.Length - 1; i++) UnityEngine.Object.Destroy(workerShells[i]);
        UnityEngine.Object.Destroy(broodMaterial);
    }

    public bool CaptureNextSugar(int limit)
    {
        pauseOnSugar = true;
        while (colony.Tick < limit && !StepToEvent()) { }
        bool stopped = !pauseOnSugar;
        pauseOnSugar = false;
        Present();
        if (stopped && (colony.QueenDonorId == 0 ||
            Vector3.Distance(ants[colony.QueenDonorId].Mouth, ants[colony.Queen().Id].Mouth) > .001f))
            throw new InvalidOperationException("The queen and donor must meet at the meniscus");
        return stopped;
    }

    public void StepOnce()
    {
        running = false;
        StepToEvent();
        Present();
    }

    public bool CaptureNextPlantVisit(int limit, bool nectar)
    {
        pauseOnNectar = nectar;
        pauseOnHoneydew = !nectar;
        while (colony.Tick < limit && !StepToEvent()) { }
        bool stopped = !pauseOnHoneydew && !pauseOnNectar;
        pauseOnNectar = pauseOnHoneydew = false;
        Present();
        if (stopped)
        {
            for (int i = 0; i < colony.WorkerCount; i++)
            {
                var ant = colony.Worker(i);
                if (ant.Id != observedForager) continue;
                Vector3 target;
                if (nectar)
                    target = ecology.NectarContact(ant.FoodPatch, Gland(ant));
                else if (colony.Surface.FindAphid(ant.FoodPatch, observedAphid) is { } source)
                    target = root.position + Convert(SurfaceExperiment.PatchPosition(ant.FoodPatch) + source.Drop);
                else throw new InvalidOperationException("No aphid at the feeding point");
                float gap = Vector3.Distance(ants[ant.Id].Mouth, target);
                Debug.Log($"Feeding contact {ant.Food}: {gap / SurfaceExperiment.Millimetre:F4} mm");
                if (gap > .001f) throw new InvalidOperationException("Mouth misses the offered drop");
                float gripGap = ants[ant.Id].MaxFootGap(root.position + Convert(SurfaceExperiment.PatchPosition(ant.FoodPatch)),
                    ecology.Foliage(ant.FoodPatch), out float cylinderGap, nectar ? Gland(ant) : -1);
                Debug.Log($"Stem contact {ant.Food} in mm: circular {cylinderGap / SurfaceExperiment.Millimetre:F4}, mesh {gripGap / SurfaceExperiment.Millimetre:F4}");
                if (gripGap > .001f)
                    throw new InvalidOperationException("Tarsi do not grip the plant");
                return true;
            }
            throw new InvalidOperationException("Missing observed forager");
        }
        return stopped;
    }

    public void CaptureGalleryTraffic()
    {
        while (colony.Tick < 48000)
        {
            colony.Step();
            for (int i = 0; i < colony.WorkerCount; i++)
            {
                var a = colony.Worker(i);
                if (!a.InPassage || a.Action != AntAction.Rest || Mathf.Abs(a.Position.X - colony.Chamber.X) < .64f) continue;
                for (int j = 0; j < colony.WorkerCount; j++)
                {
                    var b = colony.Worker(j);
                    if (!b.InPassage || b.Action != AntAction.Explore || !b.Moving) continue;
                    var gap = a.Position - b.Position;
                    if (Mathf.Abs(gap.Y) > .09f || Mathf.Abs(gap.Z) < .104f ||
                        gap.X * b.Heading.X < .13f || Mathf.Abs(gap.X) > .22f) continue;
                    Focus((a.Position + b.Position) * .5f, .34f);
                    Present();
                    return;
                }
            }
        }
        throw new InvalidOperationException("No gallery traffic near a resting worker");
    }

    public void CaptureStemTraffic()
    {
        while (colony.Tick < 36000)
        {
            colony.Step();
            for (int i = 0; i < colony.WorkerCount; i++)
            {
                var a = colony.Worker(i);
                if (!a.Moving || a.Heading.Y < .75f || a.Position.Y < .6f || a.Position.Y > 2.2f ||
                    a.SupportNormal is not { Z: < -.65f }) continue;
                for (int j = 0; j < colony.WorkerCount; j++)
                {
                    var b = colony.Worker(j);
                    if (!b.Moving || b.Heading.Y > -.75f || a.FoodPatch != b.FoodPatch ||
                        b.SupportNormal is not { Z: < -.65f } || Mathf.Abs(a.Position.Y - b.Position.Y) > .05f ||
                        Mathf.Abs(a.Position.X - b.Position.X) < .102f) continue;
                    Focus((a.Position + b.Position) * .5f, .43f);
                    Present();
                    return;
                }
            }
        }
        throw new InvalidOperationException("No visible passing encounter on a stem");
    }

    public void CapturePassing()
    {
        while (colony.Tick < 36000)
        {
            colony.Step();
            for (int i = 0; i < colony.WorkerCount; i++)
            {
                var a = colony.Worker(i);
                if (!a.Moving || a.Heading.Y < .95f || a.Position.Y > -.55f || a.Position.Y < -2) continue;
                for (int j = 0; j < colony.WorkerCount; j++)
                {
                    var b = colony.Worker(j);
                    if (!b.Moving || b.Heading.Y > -.95f || Mathf.Abs(a.Position.Y - b.Position.Y) > .066f ||
                        Mathf.Abs(a.Position.X - b.Position.X) < .108f) continue;
                    Focus((a.Position + b.Position) * .5f, .43f);
                    Present();
                    return;
                }
            }
        }
        throw new InvalidOperationException("No passing encounter in the shaft");
    }

    public void CaptureRootContact()
    {
        Reset(42);
        FocusGalleries();
        pauseOnRoot = true;
        while (colony.Tick < 36000 && !StepToEvent()) { }
        if (pauseOnRoot || observedDigger == 0 || running) throw new InvalidOperationException("No root inspection");
        Debug.Log($"Root inspection #{observedDigger} at {colony.Tick}, turns {colony.RootTurns}");
        Present();
    }

    public void CaptureRootTurn()
    {
        int turns = colony.RootTurns;
        for (int i = 0; i < 7 && colony.RootTurns == turns; i++) StepOnce();
        if (colony.RootTurns == turns) throw new InvalidOperationException("No fresh turn in the reference scene");
        Debug.Log($"Root turn at {colony.Tick}, turns {colony.RootTurns}");
    }

    public void CaptureLeafWalk(bool underside = false)
    {
        Reset(42);
        seekUnderside = underside;
        pauseOnLeaf = true;
        while (colony.Tick < 36000 && !StepToEvent()) { }
        if (pauseOnLeaf) throw new InvalidOperationException("No scout on a leaflet");
        Present();
        VerifyFoliage();
    }

    public void CapturePetiole()
    {
        while (colony.Tick < 36000)
        {
            colony.Step();
            for (int i = 0; i < colony.WorkerCount; i++)
            {
                var ant = colony.Worker(i);
                if (!ant.OnPetiole || ant.BladeProgress > 0 || ant.SupportNormal is not { Y: > .45f }) continue;
                var offset = ant.Position - SurfaceExperiment.PatchPosition(ant.FoodPatch);
                if (offset.X * offset.X + offset.Z * offset.Z < .36f || Mathf.Abs(ant.Heading.Z) > .6f) continue;
                ecology.Observe(colony.Surface);
                if (!ecology.ClearView(Convert(ant.Position + ant.SupportNormal.Value * (.075f * ant.Size)),
                    Convert(ant.Heading) * (.145f * ant.Size))) continue;
                Focus(ant.Position, .42f);
                Present();
                VerifyFoliage();
                return;
            }
        }
        throw new InvalidOperationException("No visible scout on a petiole");
    }

    private void VerifyFoliage()
    {
        float flat = 0, actual = 0;
        int count = 0;
        for (int i = 0; i < colony.WorkerCount; i++)
        {
            var ant = colony.Worker(i);
            if (!ant.OnPetiole) continue;
            var model = ants[ant.Id];
            flat = Mathf.Max(flat, model.FlatGap);
            actual = Mathf.Max(actual, model.MaxLeafGap(ecology.Foliage(ant.FoodPatch), ant.Leaf));
            count++;
        }
        Debug.Log($"Foliage stance {count} scouts, flat {flat / SurfaceExperiment.Millimetre:F4} mm, mesh {actual / SurfaceExperiment.Millimetre:F4} mm");
        if (count == 0 || !(actual < .002f * SurfaceExperiment.Millimetre))
            throw new InvalidOperationException("Scout foot missed plant");
    }

    public void CaptureDescent()
    {
        Reset(42);
        pauseOnDescent = true;
        while (colony.Tick < 36000 && !StepToEvent()) { }
        if (!observingDescent) throw new InvalidOperationException("No hungry descending forager");
        for (int step = 0; step < 6; step++) colony.Step();
        Present();
        for (int i = 0; i < colony.WorkerCount; i++)
        {
            var ant = colony.Worker(i);
            if (ant.Id == observedForager && ant.Energy > departureEnergy && ant.CropFraction < departureCrop) return;
        }
        throw new InvalidOperationException("No crop draw during descent");
    }

    public bool CaptureNextExchange(int limit)
    {
        pauseOnSharing = true;
        while (colony.Tick < limit && !StepToEvent()) { }
        bool stopped = !pauseOnSharing;
        pauseOnSharing = false;
        Present();
        if (stopped && (observedRecipient == 0 ||
            Vector3.Distance(ants[observedDonor].Mouth, ants[observedRecipient].Mouth) > .001f))
            throw new InvalidOperationException("Sharing workers must meet at one meniscus in the shaft");
        return stopped;
    }

    public void InterruptTransport()
    {
        running = false;
        interruptedBrood = observedBrood.Id;
        colony.RemoveCarrier(interruptedBrood);
        Present();
    }

    public bool CaptureRecovery(int limit)
    {
        Reset(73);
        pauseOnHaul = true;
        while (colony.Tick < limit && !StepToEvent()) { }
        int first = observedBrood.Id;
        // A later transport can meet another worker already exploring this passage.
        while (colony.Tick < limit && observedBrood.Id == first)
        {
            pauseOnHaul = true;
            StepToEvent();
        }
        Present();
        if (pauseOnHaul || observedBrood.Id == first) return false;
        InterruptTransport();
        return observedBrood.Displaced;
    }

    public bool CaptureRetrieval()
    {
        int carried = 0;
        for (int step = 0; step < 300; step++)
        {
            colony.Step();
            for (int i = 0; i < colony.BroodCount; i++)
            {
                var young = colony.Young(i);
                if (young.Id != interruptedBrood || young.CarrierId == 0) continue;
                if (++carried < 9) break;
                Present();
                return observedBrood.Id == interruptedBrood && observedBrood.CarrierId == young.CarrierId;
            }
        }
        return false;
    }

    public bool AdvanceTo(int tick, System.Func<LiveColonySession, bool> condition)
    {
        while (colony.Tick < tick && !condition(colony)) colony.Step();
        FocusNest();
        Present();
        return condition(colony);
    }
}
