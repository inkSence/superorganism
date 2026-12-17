using UnityEngine;

internal sealed class ReplayAnt
{
    public GameObject Root { get; }
    private readonly Transform head;
    private readonly Transform[] legs = new Transform[18];
    private readonly Transform[] antennae = new Transform[4];
    private readonly Transform[] mandibles = new Transform[4];
    private readonly Transform cargo;
    private readonly MeshFilter cargoShape;
    private readonly Mesh droplet;
    private bool promoted;
    private const float StrideLength = 0.235f;
    private const float StanceFraction = 0.62f;
    private const float FootHeight = -0.075f;

    public ReplayAnt(Transform parent, Material shell, Material joints, Material load)
    {
        Root = new GameObject("Worker");
        var body = Root.transform;
        body.SetParent(parent);
        var gaster = Part(body, "Gaster", shell);
        gaster.localPosition = new Vector3(0, 0.006f, -0.168f);
        gaster.localScale = new Vector3(0.122f, 0.1f, 0.162f);
        gaster.GetComponent<MeshFilter>().sharedMesh = GasterMesh();
        Ellipsoid(body, "Petiole stem", joints, new Vector3(0, -0.003f, -0.085f), new Vector3(0.034f, 0.034f, 0.057f));
        Ellipsoid(body, "Petiole scale", shell, new Vector3(0, 0.009f, -0.086f), new Vector3(0.033f, 0.049f, 0.027f));
        Ellipsoid(body, "Propodeum", shell, new Vector3(0, -0.005f, -0.040f), new Vector3(0.071f, 0.063f, 0.068f));
        Ellipsoid(body, "Mesonotum", shell, new Vector3(0, 0.002f, 0.001f), new Vector3(0.078f, 0.067f, 0.096f));
        Ellipsoid(body, "Pronotum", shell, new Vector3(0, 0.009f, 0.036f), new Vector3(0.087f, 0.079f, 0.062f));
        head = new GameObject("Head").transform;
        head.SetParent(body, false);
        head.localPosition = new Vector3(0, 0, 0.092f);
        Ellipsoid(head, "Head capsule", shell, Vector3.zero, new Vector3(0.095f, 0.075f, 0.088f));
        for (int side = -1; side <= 1; side += 2)
        {
            Ellipsoid(head, "Compound eye", joints, new Vector3(side * 0.041f, 0.014f, 0.007f),
                new Vector3(0.017f, 0.019f, 0.022f));
            Ellipsoid(head, "Antennal socket", shell, new Vector3(side * 0.023f, 0.024f, 0.026f),
                new Vector3(0.013f, 0.01f, 0.013f));
        }
        for (int i = 0; i < legs.Length; i++) legs[i] = Part(body, "Leg segment", joints);
        for (int i = 0; i < antennae.Length; i++) antennae[i] = Part(head, "Antenna segment", joints);
        for (int i = 0; i < mandibles.Length; i++) mandibles[i] = Part(head, "Mandible", joints);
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

    public void Present(ExcavationReplay.Worker state, ExcavationReplay.Worker next,
        float fraction, Vector3 position, float supportDistance, float foodLoad = 0, Material foodMaterial = null, float soilUnit = 1f)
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
        head.localRotation = Quaternion.Euler(pitch, 0, 0);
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
                float fore = (1 - pair) * 0.031f;
                Vector3 hip = new(sign * 0.032f, 0, fore);
                float reach = pair == 1 ? 0.14f : 0.112f;
                Vector3 knee = new(sign * reach * 0.65f, 0.033f + lift * 0.22f, fore * 1.9f + stroke * 0.62f);
                Vector3 foot = new(sign * reach, FootHeight + lift, fore * 3.7f + stroke);
                if (pair == 0 && (state.activity == "brace" || state.activity == "cut"))
                    foot.z = 0.154f + swing * 0.012f;
                Vector3 ankle = Vector3.Lerp(knee, foot, 0.84f) + Vector3.down * 0.015f;
                ankle.z -= (1 - pair) * 0.022f;
                int joint = (side * 3 + pair) * 3;
                Segment(legs[joint], hip, knee, 0.016f);
                Segment(legs[joint + 1], knee, ankle, 0.011f);
                Segment(legs[joint + 2], ankle, foot, 0.006f);
            }
            float probePhase = planted ? progress * Mathf.PI * 2 : cycle * Mathf.PI * 2;
            float probe = Mathf.Sin(probePhase + side * 2.4f) * (state.activity == "inspect" ? 0.03f : 0.012f);
            Vector3 elbow = new(sign * (0.071f + probe * 0.53f), 0.048f + probe * 0.35f, 0.063f);
            Segment(antennae[side * 2], new Vector3(sign * 0.023f, 0.024f, 0.026f), elbow, 0.007f);
            Segment(antennae[side * 2 + 1], elbow,
                new Vector3(sign * (0.079f + probe), 0.015f + probe, 0.152f), 0.005f);
            float opening = state.activity switch
            {
                "cut" => 0.63f + 0.37f * swing,
                "load" => 1f - progress,
                "feed" => 0.21f + 0.12f * Mathf.Sin(progress * Mathf.PI * 2),
                "unload" => progress,
                _ => 0.11f
            };
            Vector3 jointPoint = new(sign * (0.032f + 0.022f * opening), -0.016f, 0.065f);
            Segment(mandibles[side * 2], new Vector3(sign * 0.028f, -0.016f, 0.034f), jointPoint, 0.02f);
            Segment(mandibles[side * 2 + 1], jointPoint,
                new Vector3(sign * (0.012f + 0.029f * opening), -0.02f, 0.088f), 0.013f);
        }
        cargo.gameObject.SetActive(state.soil_load > 0 || foodLoad > 0);
        if (!cargo.gameObject.activeSelf) return;
        var shape = state.soil_load > 0 ? ClodMesh(droplet) : droplet;
        if (cargoShape.sharedMesh != shape) cargoShape.sharedMesh = shape;
        if (foodMaterial)
            cargo.GetComponent<MeshRenderer>().sharedMaterial = foodMaterial;
        cargo.localPosition = new Vector3(0, -0.023f, 0.089f);
        float lump = state.soil_load > 0 ? 0.063f * Mathf.Pow(state.soil_load / soilUnit, 1f / 3)
            : 0.064f * Mathf.Pow(foodLoad, 1f / 3);
        cargo.localScale = new Vector3(1.05f, 0.78f, 1.15f) * lump;
    }

    private static bool IsPlanted(ExcavationReplay.Worker state) =>
        state.activity is "inspect" or "brace" or "cut" or "load" or "unload" or "rest" or "feed" or "harden";

    private static Mesh gasterMesh;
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

    private static Mesh GasterMesh()
    {
        if (gasterMesh) return gasterMesh;
        // A longitudinal profile with a broad front and a taper at the rear.
        float[] radii = { 0f, 0.20f, 0.36f, 0.47f, 0.50f, 0.465f, 0.34f, 0.16f, 0f };
        const int sides = 20;
        var vertices = new Vector3[radii.Length * sides];
        var indices = new int[(radii.Length - 1) * sides * 6];
        int index = 0;
        for (int ring = 0; ring < radii.Length; ring++)
        for (int side = 0; side < sides; side++)
        {
            float angle = side * Mathf.PI * 2 / sides;
            float z = ring / (radii.Length - 1f) - 0.5f;
            int current = ring * sides + side;
            vertices[current] = new Vector3(Mathf.Cos(angle) * radii[ring],
                Mathf.Sin(angle) * radii[ring] + z * 0.11f, z);
            if (ring == radii.Length - 1) continue;
            int adjacent = ring * sides + (side + 1) % sides;
            indices[index++] = current;
            indices[index++] = adjacent;
            indices[index++] = current + sides;
            indices[index++] = adjacent;
            indices[index++] = adjacent + sides;
            indices[index++] = current + sides;
        }
        gasterMesh = new Mesh { name = "Worker gaster", vertices = vertices, triangles = indices };
        gasterMesh.RecalculateNormals();
        return gasterMesh;
    }

    public void SetHardened(bool hardened, Material young, Material mature)
    {
        if (!hardened || promoted) return;
        foreach (MeshRenderer renderer in Root.GetComponentsInChildren<MeshRenderer>())
            if (renderer.sharedMaterial == young) renderer.sharedMaterial = mature;
        promoted = true;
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

    private static void Ellipsoid(Transform parent, string name, Material material, Vector3 point, Vector3 scale)
    {
        var part = Part(parent, name, material);
        part.localPosition = point;
        part.localScale = scale;
    }

    private static void Segment(Transform part, Vector3 start, Vector3 end, float width)
    {
        part.localPosition = (start + end) / 2;
        part.localRotation = Quaternion.FromToRotation(Vector3.up, end - start);
        part.localScale = new Vector3(width, Vector3.Distance(start, end) + width * 0.4f, width);
    }
}
