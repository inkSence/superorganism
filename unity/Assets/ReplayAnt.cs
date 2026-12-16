using UnityEngine;

internal sealed class ReplayAnt
{
    public GameObject Root { get; }
    private readonly Transform head;
    private readonly Transform[] legs = new Transform[12];
    private readonly Transform[] antennae = new Transform[4];
    private readonly Transform[] mandibles = new Transform[2];
    private readonly Transform cargo;

    public ReplayAnt(Transform parent, Material shell, Material joints, Material load)
    {
        Root = new GameObject("Worker");
        var body = Root.transform;
        body.SetParent(parent);
        Ellipsoid(body, "Gaster", shell, new Vector3(0, 0, -0.13f), new Vector3(0.13f, 0.105f, 0.18f));
        Ellipsoid(body, "Petiole", joints, new Vector3(0, 0, -0.065f), new Vector3(0.055f, 0.06f, 0.06f));
        Ellipsoid(body, "Thorax", shell, Vector3.zero, new Vector3(0.094f, 0.076f, 0.135f));
        head = new GameObject("Head").transform;
        head.SetParent(body, false);
        head.localPosition = new Vector3(0, 0, 0.092f);
        Ellipsoid(head, "Head capsule", shell, Vector3.zero, new Vector3(0.095f, 0.082f, 0.093f));
        for (int i = 0; i < legs.Length; i++) legs[i] = Part(body, "Leg segment", joints);
        for (int i = 0; i < antennae.Length; i++) antennae[i] = Part(head, "Antenna segment", joints);
        for (int i = 0; i < mandibles.Length; i++) mandibles[i] = Part(head, "Mandible", joints);
        cargo = Part(head, "Earth in mandibles", load);
    }

    public void Present(ExcavationReplay.Worker state, Vector3 position, float cellSize)
    {
        var body = Root.transform;
        Vector3 heading = new(state.heading.x, state.heading.y, -state.heading.z);
        Vector3 up = new(state.up.x, state.up.y, -state.up.z);
        body.SetPositionAndRotation(position - up * (cellSize * 0.5f - 0.07f), Quaternion.LookRotation(heading, up));
        body.localScale = Vector3.one * (state.size > 0 ? state.size : 1f);

        float swing = state.activity == "cut" ? Mathf.Sin(state.action_progress * Mathf.PI * 4) : 0;
        head.localRotation = Quaternion.Euler(state.activity == "unload" ? 22 : 14 * swing, 0, 0);
        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? -1 : 1;
            for (int pair = 0; pair < 3; pair++)
            {
                float phase = state.travel * 8 + (side + pair) * Mathf.PI;
                float stride = Mathf.Sin(phase);
                float fore = (1 - pair) * 0.038f;
                Vector3 hip = new(sign * 0.032f, 0, fore);
                Vector3 knee = new(sign * 0.085f, -0.014f, fore * 1.7f + stride * 0.037f);
                Vector3 foot = new(sign * 0.138f, -0.057f + Mathf.Max(0, Mathf.Cos(phase)) * 0.021f, fore * 2.4f + stride * 0.048f);
                int joint = (side * 3 + pair) * 2;
                Segment(legs[joint], hip, knee, 0.013f);
                Segment(legs[joint + 1], knee, foot, 0.008f);
            }
            float probe = Mathf.Sin(state.action_progress * 4 + side) * (state.activity == "inspect" ? 0.029f : 0.009f);
            Vector3 elbow = new(sign * (0.067f + probe), 0.036f, 0.077f);
            Segment(antennae[side * 2], new Vector3(sign * 0.026f, 0.019f, 0.031f), elbow, 0.008f);
            Segment(antennae[side * 2 + 1], elbow, new Vector3(sign * (0.088f + probe), 0.026f, 0.142f), 0.005f);
            float grip = state.activity == "unload" ? 0.031f : 0.012f + 0.006f * swing;
            Segment(mandibles[side], new Vector3(sign * 0.026f, -0.014f, 0.035f),
                new Vector3(sign * grip, -0.021f, 0.079f), 0.017f);
        }
        cargo.gameObject.SetActive(state.soil_load > 0);
        cargo.localPosition = new Vector3(0, -0.023f, 0.089f);
        cargo.localScale = new Vector3(1.05f, 0.78f, 1.15f) * (0.063f * Mathf.Pow(state.soil_load, 1f / 3));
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
