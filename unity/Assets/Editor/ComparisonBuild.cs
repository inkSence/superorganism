using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class ComparisonBuild
{
    private const string Generated = "Assets/Generated";
    private const string ScenePath = Generated + "/Excavation.unity";

    [MenuItem("Superorganism/Prepare excavation scene")]
    public static void Prepare()
    {
        VerifyRecording();
        Directory.CreateDirectory(Generated);
        AssetDatabase.Refresh();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var root = new GameObject("Excavation replay");
        var replay = root.AddComponent<ExcavationReplay>();

        string rendererPath = Generated + "/Renderer.asset";
        var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
        if (!renderer)
        {
            renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer, rendererPath);
        }
        ResourceReloader.ReloadAllNullIn(renderer, "Packages/com.unity.render-pipelines.universal");
        EditorUtility.SetDirty(renderer);
        string pipelinePath = Generated + "/URP.asset";
        var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);
        if (!pipeline)
        {
            pipeline = UniversalRenderPipelineAsset.Create(renderer);
            AssetDatabase.CreateAsset(pipeline, pipelinePath);
        }
        GraphicsSettings.defaultRenderPipeline = pipeline;
        QualitySettings.renderPipeline = pipeline;

        var texture = SoilTexture();
        replay.soil = Lit("Soil", new Color(0.30f, 0.19f, 0.12f), texture);
        replay.section = Lit("Section", new Color(0.68f, 0.46f, 0.30f), texture);
        replay.shell = Lit("Ant shell", new Color(0.27f, 0.18f, 0.13f), null, 0.43f);
        replay.joints = Lit("Ant joints", new Color(0.22f, 0.12f, 0.076f), null, 0.26f);
        replay.load = Lit("Carried earth", new Color(0.58f, 0.38f, 0.20f), texture);

        var camera = new GameObject("Side camera").AddComponent<Camera>();
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.37f, 0.47f, 0.43f);
        replay.sideCamera = camera;

        var key = new GameObject("Sunlight").AddComponent<Light>();
        key.type = LightType.Directional;
        key.color = new Color(1f, 0.89f, 0.73f);
        key.intensity = 1.6f;
        key.shadows = LightShadows.Soft;
        key.transform.rotation = Quaternion.Euler(35, -28, 0);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.47f, 0.52f, 0.55f);
        PlayerSettings.defaultScreenWidth = 960;
        PlayerSettings.defaultScreenHeight = 540;
        PlayerSettings.defaultWebScreenWidth = 960;
        PlayerSettings.defaultWebScreenHeight = 540;
        PlayerSettings.productName = "Superorganism Excavation";
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
    }

    private static Material Lit(string name, Color color, Texture texture, float smoothness = 0.12f)
    {
        string path = Generated + "/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!material)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!shader) throw new InvalidOperationException("URP Lit shader unavailable.");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", color);
        material.SetTexture("_BaseMap", texture);
        material.SetFloat("_Smoothness", smoothness);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Texture2D SoilTexture()
    {
        const string path = Generated + "/Soil grain.asset";
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        bool newTexture = !texture;
        if (newTexture)
            texture = new Texture2D(128, 128, TextureFormat.RGBA32, true);
        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Trilinear;
        var random = new System.Random(42);
        for (int y = 0; y < texture.height; y++)
            for (int x = 0; x < texture.width; x++)
            {
                float band = Mathf.Sin(y * Mathf.PI / 16 + 0.45f * Mathf.Sin(x * Mathf.PI / 32));
                float clusters = Mathf.PerlinNoise(x * 0.13f, y * 0.13f);
                float grain = 0.62f + band * 0.025f + clusters * 0.25f + (float)random.NextDouble() * 0.18f;
                texture.SetPixel(x, y, new Color(grain, grain, grain, 1));
            }
        texture.Apply();
        if (newTexture) AssetDatabase.CreateAsset(texture, path);
        EditorUtility.SetDirty(texture);
        return texture;
    }

    public static void VerifyRecording()
    {
        var replay = ExcavationReplay.LoadRecording();
        string[] phases = { "inspect", "brace", "cut", "load", "haul", "unload" };
        int phase = 0;
        var first = replay.frames[0];
        var last = replay.frames[^1];
        int revision = first.revision;
        for (int i = 0; i < replay.frames.Length; i++)
        {
            var frame = replay.frames[i];
            var worker = frame.workers.Single(ant => ant.id == replay.worker);
            if (frame.tick != first.tick + i || frame.revision < revision || worker.soil_load < 0)
                throw new InvalidOperationException("Non-consecutive ticks or invalid excavation state.");
            revision = frame.revision;
            if (phase < phases.Length && frame.activity == phases[phase]) phase++;
        }
        if (phase != phases.Length || last.deposited <= first.deposited || last.removed <= first.removed ||
            last.revision <= first.revision || !replay.frames.Any(frame =>
                frame.workers.Any(ant => ant.id == replay.worker && ant.soil_load > 0)))
            throw new InvalidOperationException("Recording does not show a complete excavation.");
        Debug.Log($"Verified {replay.frames.Length} ticks and all six phases for worker {replay.worker}.");
    }

    public static void Linux() => Build(BuildTarget.StandaloneLinux64, "../build/unity/linux/Superorganism.x86_64");
    public static void Web() => Build(BuildTarget.WebGL, "../build/unity/web");

    private static void Build(BuildTarget target, string output)
    {
        Prepare();
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        if (target == BuildTarget.WebGL)
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, output, target, BuildOptions.StrictMode);
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException(report.summary.ToString());
    }
}
