using Superorganism.Application;
using Superorganism.Presentation;
using UnityEngine;

// Plan view of the union over all heights. It is an orientation aid, not a pathfinder.
internal sealed class SectionMap : System.IDisposable
{
    private const int Size = 192;
    private const float Step = LiveColonySession.SoilSpacing;
    private readonly Color32[] pixels = new Color32[Size * Size];
    private readonly Texture2D texture = new(Size, Size, TextureFormat.RGBA32, false)
        { name = "Nest plan", wrapMode = TextureWrapMode.Clamp };
    private int revision = -1;
    private float scale;
    private Vector2 pivot;
    public bool Visible { get; set; }
    public void Invalidate() => revision = -1;
    public void Dispose() => Object.Destroy(texture);

    private void Refresh(LiveColonySession colony)
    {
        if (revision == colony.SoilRevision && pivot.x == colony.Chamber.X) return;
        pivot = new Vector2(colony.Chamber.X, 0);
        revision = colony.SoilRevision;
        float reach = .85f;
        foreach (var run in colony.AirRuns())
        {
            float x = (run.x - LiveColonySession.SoilWidth / 2) * Step - pivot.x;
            reach = Mathf.Max(reach, Mathf.Max(Mathf.Abs(x), Step * Mathf.Max(-run.first, run.last)));
        }
        scale = (Size / 2 - 8) / reach;
        System.Array.Fill(pixels, new Color32(33, 30, 26, 245));
        foreach (var run in colony.AirRuns())
        {
            int x = Size / 2 + Mathf.RoundToInt(((run.x - LiveColonySession.SoilWidth / 2) * Step - pivot.x) * scale);
            int last = Size / 2 + Mathf.RoundToInt(run.last * Step * scale);
            for (int z = Size / 2 + Mathf.RoundToInt(run.first * Step * scale); z <= last; z++)
                pixels[z * Size + x] = new Color32(173, 141, 98, 255);
        }
        texture.SetPixels32(pixels);
        texture.Apply();
    }

    public bool Contains(Vector2 screenPoint) => new Rect(Screen.width - Size - 16, 54, Size, Visible ? 266 : 49)
        .Contains(new Vector2(screenPoint.x, Screen.height - screenPoint.y));

    public void Draw(SectionViewModel view, LiveColonySession colony)
    {
        float x = Screen.width - Size - 16;
        if (GUI.Button(new Rect(x, 54, Size, 24), Visible ? "Draufsicht aus  [M]" : "Draufsicht  [M]")) Visible = !Visible;
        if (Event.current.type != EventType.Repaint) return;
        const float mm = SurfaceExperiment.Millimetre;
        float yaw = Mathf.Repeat(view.Yaw, 360);
        GUI.Box(new Rect(x, 79, Size, 24), $"{yaw:0}°   ·   Schnitt {view.Thickness / mm:0.#} mm");
        if (!Visible) return;
        Refresh(colony);
        GUI.BeginGroup(new Rect(x, 104, Size, Size));
        // Keep the observer in view even after leaving the excavated region.
        float distance = Mathf.Max(Mathf.Abs(view.Center.X - pivot.x), Mathf.Abs(view.Center.Z));
        float units = Mathf.Min(scale, (Size / 2 - 25) / Mathf.Max(.001f, distance));
        float margin = Size * .5f * (1 - units / scale);
        var background = GUI.color;
        GUI.color = new Color(.13f, .12f, .10f, .96f);
        GUI.DrawTexture(new Rect(0, 0, Size, Size), Texture2D.whiteTexture);
        GUI.color = background;
        GUI.DrawTexture(new Rect(margin, margin, Size - 2 * margin, Size - 2 * margin), texture);
        Vector2 Point(System.Numerics.Vector3 p) => new(Size / 2 + (p.X - pivot.x) * units, Size / 2 - p.Z * units);
        Vector2 center = Point(view.Center);
        var saved = GUI.matrix;
        var colour = GUI.color;
        var pixel = Texture2D.whiteTexture;
        GUIUtility.RotateAroundPivot(yaw, center);
        float w = view.Width * units, h = view.Thickness * units;
        GUI.color = new Color(.36f, .84f, .89f, .18f);
        GUI.DrawTexture(new Rect(center.x - w / 2, center.y - h / 2, w, h), pixel);
        GUI.color = new Color(.47f, .89f, .89f);
        for (int side = -1; side <= 1; side += 2)
        {
            GUI.DrawTexture(new Rect(center.x - w / 2, center.y + side * h / 2, w, 1), pixel);
            GUI.DrawTexture(new Rect(center.x + side * w / 2, center.y - h / 2, 1, h), pixel);
        }
        GUI.DrawTexture(new Rect(center.x - w / 2, center.y, w, 1), pixel);
        GUI.DrawTexture(new Rect(center.x - 1, center.y - 20, 2, 20), pixel);
        for (int i = 0; i < 6; i++)
            GUI.DrawTexture(new Rect(center.x - i, center.y - 24 + i, 2 * i + 1, 1), pixel);
        GUI.matrix = saved;
        if (colony.QueenAlive)
        {
            var queen = Point(colony.Queen().Position);
            GUI.color = new Color(1, .77f, .18f);
            GUI.DrawTexture(new Rect(queen.x - 3, queen.y - 3, 7, 7), pixel);
        }
        GUI.color = colour;
        GUI.EndGroup();
        GUI.Box(new Rect(x, 296, Size, 24), "Gold · Königin   Türkis · Blick");
    }
}
