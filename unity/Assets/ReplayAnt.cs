using Shape = AntAnatomy.Shape;
using UnityEngine;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
internal sealed class ReplayAnt
{
    public GameObject Root { get; }
    private readonly Transform head;
    private static readonly Vector3 JawGrip = new(0, -.023f, .082f);
    public Vector3 Mouth => head.TransformPoint(JawGrip);

    public void HoldCocoon(Transform cocoon, float length)
    {
        cocoon.rotation = head.rotation * Quaternion.Euler(0, 29, 0);
        cocoon.position = head.TransformPoint(JawGrip) - cocoon.up * (.205f * length);
    }

    private readonly MeshRenderer trunk;
    private readonly MaterialPropertyBlock crop = new();
    private float fullness;
    public void ShowCrop(float amount)
    {
        if (fullness == amount) return;
        fullness = amount;
        crop.SetFloat("_Crop", queen ? .55f * amount : amount);
        trunk.SetPropertyBlock(crop);
    }

    private readonly Transform[] legs = new Transform[18];
    private readonly Transform[] antennae = new Transform[4];
    private readonly Transform[] mandibles = new Transform[4];
    private readonly Transform cargo;
    private readonly MeshFilter cargoShape;
    private readonly Mesh droplet;
    private Material cuticle;
    private const float StrideLength = 0.235f;
    private const float StanceFraction = 0.62f;
    private const float FootHeight = -0.075f;

    private readonly bool queen;

    internal static void ReleaseMeshes()
    {
        Object.Destroy(clodMesh);
        clodMesh = null;
        AntAnatomy.Release();
    }

    public ReplayAnt(Transform parent, Material shell, Material load, bool queen = false)
    {
        this.queen = queen;
        cuticle = shell;
        Root = new GameObject(queen ? "Dealate queen" : "Worker");
        var body = Root.transform;
        body.SetParent(parent, false);
        trunk = Anatomy(body, queen ? Shape.Queen : Shape.Worker, shell).GetComponent<MeshRenderer>();
        head = Anatomy(body, queen ? Shape.QueenHead : Shape.WorkerHead, shell);
        head.localPosition = new Vector3(0, 0, queen ? 0.102f : 0.098f);
        if (queen) head.localScale = new Vector3(.84f, .86f, .86f);
        for (int i = 0; i < legs.Length; i++)
            legs[i] = Anatomy(body, (i % 3) switch { 0 => Shape.Femur, 1 => Shape.Tibia, _ => Shape.Tarsus }, shell);
        for (int i = 0; i < antennae.Length; i++)
            antennae[i] = Anatomy(head, i % 2 == 0 ? Shape.Scape : Shape.Flagellum, shell);
        for (int i = 0; i < mandibles.Length; i++) mandibles[i] = Anatomy(head, Shape.Jaw, shell);
        cargo = Part(head, "Earth in mandibles", load);
        cargoShape = cargo.GetComponent<MeshFilter>();
        droplet = cargoShape.sharedMesh;
    }

    private static Quaternion Orientation(ExcavationReplay.Worker state)
    {
        Vector3 heading = new(state.heading.x, state.heading.y, -state.heading.z);
        Vector3 up = new(state.up.x, state.up.y, -state.up.z);
        return Quaternion.LookRotation(heading, up);
    }

    public float FlatGap { get; private set; }
    private int stance;

    public void Present(ExcavationReplay.Worker state, ExcavationReplay.Worker next,
        float fraction, Vector3 position, float supportDistance, float foodLoad = 0, Material foodMaterial = null,
        float soilUnit = 1f, Mesh prey = null, float preyLength = 0, bool fragment = false,
        Vector3? exchangePoint = null, bool tending = false, Vector3? stem = null, float stemRadius = 0,
        int stipule = -1, FoliageContact foliage = null, int leaf = -1)
    {
        var body = Root.transform;
        var rotation = Quaternion.Slerp(Orientation(state), Orientation(next), fraction);
        float size = state.size > 0 ? state.size : 1f;
        body.SetPositionAndRotation(position - rotation * Vector3.up * (supportDistance - 0.075f * size), rotation);
        body.localScale = Vector3.one * size;
        float progress = Mathf.Lerp(state.action_progress,
            state.activity == next.activity ? next.action_progress : 1, fraction);
        float travel = Mathf.Lerp(state.travel, next.travel, fraction);
        float swing = state.activity == "cut" ? Mathf.Sin(progress * Mathf.PI * 4) : 0;
        float carried = state.soil_load > 0 ? 1f : 0f;
        float stepDistance = StrideLength * size;
        float cycle = Mathf.Repeat(travel, stepDistance) / stepDistance;
        stance = 0;
        FlatGap = 0;
        bool planted = IsPlanted(state);
        float gait = Mathf.Lerp(planted ? 0f : 1f, IsPlanted(next) ? 0f : 1f, fraction);
        float pitch = state.activity switch
        {
            "unload" => 12 + 19 * progress,
            "load" => 20 * (1 - progress),
            "feed" => 8 + 4 * Mathf.Sin(progress * Mathf.PI * 2),
            "brace" => 8 * progress,
            "cut" => 8 + 14 * swing,
            "haul" => carried * 4,
            _ => 0
        };
        head.localPosition = new Vector3(0, 0, queen ? .102f : .098f);
        head.localRotation = Quaternion.Euler(pitch + 9, 0, 0);
        if (exchangePoint.HasValue)
        {
            // Raise the jaws together during the approach, keeping the feet planted.
            Vector3 target = body.InverseTransformPoint(exchangePoint.Value);
            Vector3 grip = Vector3.Scale(JawGrip, head.localScale);
            float elevation = Mathf.Asin(Mathf.Clamp(target.y / grip.magnitude, -.85f, .85f));
            float angle = Mathf.Atan2(grip.y, grip.z) - elevation;
            Quaternion aligned = Quaternion.Euler(angle * Mathf.Rad2Deg, 0, 0);
            float blend = Mathf.SmoothStep(0, 1, progress * 4);
            head.localRotation = Quaternion.Slerp(head.localRotation, aligned, blend);
            head.localPosition = Vector3.Lerp(head.localPosition, target - aligned * grip, blend);
        }
        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? -1 : 1;
            for (int pair = 0; pair < 3; pair++)
            {
                float phase = Mathf.Repeat(cycle + (side + pair) * 0.5f, 1f);
                float swingProgress = Mathf.Clamp01((phase - StanceFraction) / (1 - StanceFraction));
                // In stance the foot moves back in body space at walking speed.
                float halfStroke = StrideLength * StanceFraction * 0.5f;
                float stroke = phase < StanceFraction ? halfStroke - StrideLength * phase :
                    Mathf.Lerp(-halfStroke, halfStroke, Mathf.SmoothStep(0f,1f,swingProgress));
                float lift = Mathf.Sin(Mathf.PI * swingProgress) * 0.027f * gait;
                stroke *= gait;
                float fore = (1 - pair) * 0.038f;
                Vector3 hip = new(sign * 0.022f, queen ? -0.022f : -0.014f, fore);
                float reach = pair == 1 ? 0.14f : 0.112f;
                float kneeZ = pair == 0 ? 0.065f + stroke * .28f : fore * 2.24f + stroke * .56f;
                Vector3 knee = new(sign * reach * 0.65f, 0.016f + lift * 0.24f, kneeZ);
                Vector3 foot = new(sign * reach, FootHeight + lift, fore * 3.55f + stroke);
                if (pair == 0 && (state.activity == "brace" || state.activity == "cut"))
                    foot.z = 0.154f + swing * 0.012f;
                if (foliage != null)
                {
                    foot.y = FootHeight;
                    var target = body.TransformPoint(foot);
                    var grip = foliage.Grip(leaf, target);
                    if (lift <= 0)
                    {
                        FlatGap = Mathf.Max(FlatGap, Vector3.Distance(target, grip));
                        stance |= 1 << (side * 3 + pair);
                    }
                    foot = body.InverseTransformPoint(grip) + Vector3.up * lift;
                }
                else if (stem.HasValue)
                {
                    // Wrap the stance around the stem. Lift the swinging foot radially.
                    foot.y = FootHeight;
                    Vector3 point = body.TransformPoint(foot);
                    Vector3 axis = new(stem.Value.x, point.y, stem.Value.z);
                    foot = body.InverseTransformPoint(axis + (point - axis).normalized * (stemRadius + lift * size));
                    if (pair == 0 && stipule >= 0)
                    {
                        Vector3 grip = stem.Value + Forefoot(stipule, side);
                        foot = Vector3.Lerp(foot, body.InverseTransformPoint(grip), Mathf.SmoothStep(0, 1, progress * 4));
                    }
                }
                Vector3 ankle = Vector3.Lerp(knee, foot, 0.83f) + Vector3.down * 0.012f;
                ankle.z -= (1 - pair) * 0.026f;
                ankle.x -= sign * 0.012f;
                int joint = (side * 3 + pair) * 3;
                Segment(legs[joint], hip, knee, 0.014f);
                Segment(legs[joint + 1], knee, ankle, 0.009f);
                Segment(legs[joint + 2], ankle, foot, 0.006f);
            }
            float probePhase = planted ? progress * Mathf.PI * 2 : cycle * Mathf.PI * 2;
            float probe = Mathf.Sin(probePhase + side * 2.4f) * (state.activity == "inspect" ? 0.03f : 0.012f);
            Vector3 elbow = new(sign * (0.071f + probe * 0.53f), 0.064f + probe * 0.65f + sign * .007f, 0.084f);
            Segment(antennae[side * 2], new Vector3(sign * 0.019f, 0.022f, 0.025f), elbow, 0.007f);
            Vector3 tip = new(sign * (0.079f + probe), 0.018f + probe + sign * .019f, 0.176f - sign * .006f);
            if (tending)
            {
                float stroke = .75f + .25f * sign * Mathf.Cos(probePhase * 4);
                tip = Vector3.Lerp(tip, new Vector3(sign * .034f, -.012f, .136f), stroke);
            }
            Segment(antennae[side * 2 + 1], elbow, tip, 0.006f);
            float opening = state.activity switch
            {
                "cut" => 0.63f + 0.37f * swing,
                "load" => 1f - progress,
                "feed" => 0.21f + 0.12f * Mathf.Sin(progress * Mathf.PI * 2),
                "unload" => progress,
                _ => 0.11f
            };
            Vector3 jointPoint = new(sign * (0.023f + 0.022f * opening), -0.017f, 0.059f);
            Segment(mandibles[side * 2], new Vector3(sign * 0.028f, -0.016f, 0.034f), jointPoint, 0.017f);
            Segment(mandibles[side * 2 + 1], jointPoint,
                new Vector3(sign * (0.002f + 0.029f * opening), -0.024f, 0.078f), 0.012f);
        }
        cargo.gameObject.SetActive(state.soil_load > 0 || foodLoad > 0);
        if (!cargo.gameObject.activeSelf) return;
        var shape = state.soil_load > 0 || fragment ? ClodMesh(droplet) : prey ? prey : droplet;
        if (cargoShape.sharedMesh != shape) cargoShape.sharedMesh = shape;
        if (foodMaterial)
            cargo.GetComponent<MeshRenderer>().sharedMaterial = foodMaterial;
        if (prey)
        {
            cargo.localRotation = Quaternion.Euler(0, 27, -90);
            cargo.localScale = Vector3.one * (preyLength / size);
            cargo.localPosition = JawGrip - cargo.localRotation * Vector3.right * (.32f * preyLength / size);
            return;
        }
        cargo.localRotation = Quaternion.identity;
        cargo.localPosition = JawGrip;
        float lump = state.soil_load > 0 ? 0.063f * Mathf.Pow(state.soil_load / soilUnit, 1f / 3)
            : (fragment ? .11f / size : .064f) * Mathf.Pow(foodLoad, 1f / 3);
        cargo.localScale = new Vector3(1.05f, 0.78f, 1.15f) * lump;
    }

    private static bool IsPlanted(ExcavationReplay.Worker state) =>
        state.activity is "inspect" or "brace" or "cut" or "load" or "unload" or "rest" or "feed" or "harden";

    private static Mesh clodMesh;

    internal static Transform SoilPellet(Transform parent, Material material)
    {
        var pellet = Part(parent, "Soil pellet", material);
        var filter = pellet.GetComponent<MeshFilter>();
        filter.sharedMesh = ClodMesh(filter.sharedMesh);
        return pellet;
    }

    private static Mesh ClodMesh(Mesh sphere)
    {
        if (clodMesh) return clodMesh;
        clodMesh = Object.Instantiate(sphere);
        clodMesh.name = "Broken soil aggregate";
        var vertices = clodMesh.vertices;
        for (int i = 0; i < vertices.Length; i++)
        {
            var p = vertices[i];
            // Use position rather than vertex index so UV seams stay closed.
            float ridge = Mathf.Sin(15 * p.x + 7 * p.z) * Mathf.Cos(12 * p.y - p.z);
            float chips = Mathf.Sin(37 * p.y + 23 * p.z) * Mathf.Sin(29 * p.x - p.y);
            vertices[i] *= 1 + 0.16f * ridge + 0.09f * chips;
        }
        clodMesh.vertices = vertices;
        clodMesh.RecalculateNormals();
        clodMesh.RecalculateBounds();
        return clodMesh;
    }

    public void SetCuticle(Material material)
    {
        if (material == cuticle) return;
        foreach (MeshRenderer renderer in Root.GetComponentsInChildren<MeshRenderer>())
            if (renderer.sharedMaterial == cuticle) renderer.sharedMaterial = material;
        cuticle = material;
    }

    internal static Transform Part(Transform parent, string name, Material material)
    {
        var part = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        part.name = name;
        Object.Destroy(part.GetComponent<Collider>());
        part.transform.SetParent(parent, false);
        part.GetComponent<MeshRenderer>().sharedMaterial = material;
        return part.transform;
    }

    private static Transform Anatomy(Transform parent, Shape shape, Material material)
    {
        var part = new GameObject(shape.ToString());
        part.transform.SetParent(parent, false);
        part.AddComponent<MeshFilter>().sharedMesh = AntAnatomy.Get(shape);
        part.AddComponent<MeshRenderer>().sharedMaterial = material;
        return part.transform;
    }

    private static Vector3 Forefoot(int stipule, int legSide) =>
        SurfaceAnatomy.StipulePoint(stipule, 8, legSide == stipule ? -4 : 4);

    public float MaxLeafGap(FoliageContact surface, int leaf)
    {
        float error = 0;
        if (stance == 0) return float.PositiveInfinity;
        for (int i = 0; i < 6; i++)
        {
            if ((stance & (1 << i)) == 0) continue;
            var toe = legs[3 * i + 2].TransformPoint(Vector3.forward * (1.013f / 1.026f));
            error = Mathf.Max(error, Vector3.Distance(toe, surface.Grip(leaf, toe)));
        }
        return error;
    }

    public float MaxFootGap(Vector3 stem, float radius, int stipule = -1)
    {
        float error = 0;
        for (int i = 2; i < legs.Length; i += 3)
        {
            var toe = legs[i].TransformPoint(Vector3.forward * (1.013f / 1.026f)) - stem;
            if (stipule >= 0 && i % 9 == 2)
            {
                error = Mathf.Max(error, Vector3.Distance(toe, Forefoot(stipule, i / 9)));
                continue;
            }
            toe.y = 0;
            error = Mathf.Max(error, Mathf.Abs(toe.magnitude - radius));
        }
        return error;
    }

    private static void Segment(Transform part, Vector3 start, Vector3 end, float width)
    {
        Vector3 span = end - start;
        part.localPosition = start - span * .013f;
        part.localRotation = Quaternion.LookRotation(span, Vector3.up);
        part.localScale = new Vector3(width, width, span.magnitude * 1.026f);
    }
}
