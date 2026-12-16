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
        public int tick, revision, removed, deposited;
        public string activity;
        public Block[] blocks;
        public Worker[] workers;
        public Pile[] piles;
    }

    [Serializable] public sealed class Block
    {
        public string key;
        public Surface[] surfaces;
    }

    [Serializable] public sealed class Surface
    {
        public Vector3[] vertices;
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
    private Vector2? drag;
    private float pinch;
    private Vector2 pan;

    public static Recording LoadRecording()
    {
        var asset = Resources.Load<TextAsset>("Excavation");
        if (!asset) throw new InvalidOperationException("Run the Godot excavation recorder first.");
        var data = JsonUtility.FromJson<Recording>(asset.text);
        if (data.format != "superorganism-excavation-v1" || data.tick_rate <= 0 ||
            data.cell_size <= 0 || data.frames == null || data.frames.Length == 0)
            throw new InvalidOperationException("Invalid excavation recording.");
        return data;
    }

    private void Start()
    {
        recording = LoadRecording();
        sideCamera.orthographicSize = recording.height / 2;
        ApplyFrame(recording.frames[0]);
        Debug.Log($"Excavation ready: {recording.frames.Length} frames, {recording.frames[0].workers.Length} workers.");
#if UNITY_STANDALONE_LINUX
        string[] args = Environment.GetCommandLineArgs();
        int capture = Array.IndexOf(args, "--capture-excavation");
        if (capture >= 0 && capture + 1 < args.Length)
            StartCoroutine(Capture(args[capture + 1]));
#endif
    }

#if UNITY_STANDALONE_LINUX
    private IEnumerator Capture(string directory)
    {
        Directory.CreateDirectory(directory);
        var captured = new HashSet<string>();
        yield return new WaitForSecondsRealtime(1f);
        do
        {
            var frame = recording.frames[index];
            if (captured.Add(frame.activity))
            {
                yield return null;
                yield return new WaitForEndOfFrame();
                var screenshot = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(directory, frame.activity + ".png"), screenshot.EncodeToPNG());
                Destroy(screenshot);
            }
            if (index + 1 == recording.frames.Length) break;
            Advance();
        } while (true);
        Restart();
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
        if (recording == null) return;
        HandleCamera();
        if (!playing) return;
        elapsed += Time.unscaledDeltaTime;
        // Quarter speed makes the individual excavation actions observable.
        float interval = 4f / recording.tick_rate;
        while (playing && elapsed >= interval)
        {
            elapsed -= interval;
            Advance();
        }
    }

    private void Advance()
    {
        if (index + 1 < recording.frames.Length)
            ApplyFrame(recording.frames[++index]);
        if (index + 1 >= recording.frames.Length)
            playing = false;
    }

    private void Restart()
    {
        foreach (var group in terrain.Values)
            foreach (var surface in group)
            {
                if (surface.sharedMesh) Destroy(surface.sharedMesh);
                Destroy(surface.gameObject);
            }
        terrain.Clear();
        index = 0;
        pan = Vector2.zero;
        sideCamera.orthographicSize = recording.height / 2;
        elapsed = 0;
        playing = false;
        ApplyFrame(recording.frames[index]);
    }

    private void ApplyFrame(Frame frame)
    {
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
                var uv = new Vector2[geometry.vertices.Length];
                for (int vertex = 0; vertex < uv.Length; vertex++)
                {
                    Vector3 point = geometry.vertices[vertex];
                    uv[vertex] = new Vector2(point.x + point.z * 0.61f, point.y + point.z * 0.37f) * 2f;
                }
                mesh.uv = uv;
                mesh.RecalculateNormals();
                filter.sharedMesh = mesh;
            }
        }

        foreach (var ant in ants.Values) ant.Root.SetActive(false);
        foreach (var worker in frame.workers)
        {
            if (worker.id == recording.worker)
            {
                Vector3 focus = WorldPoint(worker.position);
                sideCamera.transform.position = new Vector3(focus.x + pan.x, focus.y + pan.y + 0.05f,
                    WorldPoint(recording.focus).z - 35);
            }
            if (!InSection(worker.position)) continue;
            if (!ants.TryGetValue(worker.id, out var ant))
            {
                ant = new ReplayAnt(transform, shell, joints, load);
                ants.Add(worker.id, ant);
            }
            ant.Root.SetActive(true);
            ant.Present(worker, WorldPoint(worker.position), recording.cell_size);
        }
        while (piles.Count < frame.piles.Length)
            piles.Add(ReplayAnt.Part(transform, "Soil pile", load));
        for (int i = 0; i < piles.Count; i++)
        {
            var pile = piles[i];
            bool visible = i < frame.piles.Length && InSection(frame.piles[i].cell);
            pile.gameObject.SetActive(visible);
            if (!visible) continue;
            var state = frame.piles[i];
            float radius = 0.07f * Mathf.Pow(state.amount, 1f / 3);
            pile.localScale = new Vector3(radius * 1.5f, radius * 0.7f, radius * 1.3f);
            pile.position = WorldPoint(state.cell) + Vector3.down * (recording.cell_size * 0.5f - radius * 0.3f);
        }
    }

    private bool InSection(Vector3 cell) =>
        cell.y >= recording.ground || cell.z <= recording.focus.z + 0.49f;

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
        if (mouse != null)
            Zoom(Mathf.Exp(-mouse.scroll.ReadValue().y * 0.001f));
        if (pointer == null || !pointer.press.isPressed)
        {
            drag = null;
            return;
        }
        Vector2 point = pointer.position.ReadValue();
        if (drag == null && point.y > Screen.height - 70) return;
        if (drag is Vector2 previous)
        {
            Vector2 offset = (point - previous) * (2 * sideCamera.orthographicSize / Screen.height);
            pan -= offset;
            sideCamera.transform.position -= (Vector3)offset;
        }
        drag = point;
    }

    private void Zoom(float factor) =>
        sideCamera.orthographicSize = Mathf.Clamp(sideCamera.orthographicSize * factor, 0.16f, 18f);

    private void OnGUI()
    {
        if (recording == null) return;
        var frame = recording.frames[index];
        GUI.Box(new Rect(8, 8, 315, 62), $"Tick {frame.tick} · {PhaseLabel(frame.activity)} · Ablage {frame.deposited}");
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
        if (GUI.Button(new Rect(212, 34, 102, 28), "Neustart")) Restart();
    }

    private static string PhaseLabel(string phase) => phase switch
    {
        "inspect" => "Untersuchen", "brace" => "Abstützen", "cut" => "Lösen",
        "load" => "Aufnehmen", "haul" => "Transportieren", "unload" => "Ablegen",
        _ => "Beendet"
    };
}
