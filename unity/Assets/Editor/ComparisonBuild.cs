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
        replay.soil = Lit("Soil", new Color(0.37f, 0.225f, 0.14f), texture);
        replay.section = Lit("Section", new Color(0.59f, 0.405f, 0.26f), texture);
        replay.shell = Lit("Ant shell", new Color(0.178f, 0.148f, 0.13f), null);
        replay.joints = Lit("Ant joints", new Color(0.22f, 0.12f, 0.076f), null, 0.26f);
        replay.load = Lit("Carried earth", new Color(0.85f, 0.51f, 0.25f), texture);

        string path = Generated + "/Meadow.mat";
        var meadow = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!meadow)
        {
            meadow = new Material(Shader.Find("Superorganism/Meadow"));
            AssetDatabase.CreateAsset(meadow, path);
        }
        var backdrop = GameObject.CreatePrimitive(PrimitiveType.Quad);
        backdrop.name = "Meadow behind section";
        UnityEngine.Object.DestroyImmediate(backdrop.GetComponent<Collider>());
        backdrop.GetComponent<MeshRenderer>().sharedMaterial = meadow;
        var data = ExcavationReplay.LoadRecording();
        backdrop.transform.position = new Vector3(0, data.ground * data.cell_size - 0.5f, 3);
        backdrop.transform.localScale = new Vector3(120, 60, 1);

        var camera = new GameObject("Side camera").AddComponent<Camera>();
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.64f, 0.73f, 0.64f);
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
        var shader = Shader.Find(name == "Soil" || name == "Section"
            ? "Superorganism/Soil" : name == "Ant shell" ? "Superorganism/Cuticle" : "Universal Render Pipeline/Lit");
        if (!shader || ShaderUtil.ShaderHasError(shader))
            throw new InvalidOperationException($"Shader unavailable for {name}.");
        if (!material)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = shader;
        material.SetColor("_BaseColor", color);
        if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", texture);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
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
                // Blend the edges of the noise field for seamless repetition.
                float u = x / (float)texture.width;
                float v = y / (float)texture.height;
                float Noise(float a, float b) => Mathf.PerlinNoise(a * 31, b * 31);
                float clumps = Mathf.Lerp(
                    Mathf.Lerp(Noise(u,v), Noise(u-1,v), u),
                    Mathf.Lerp(Noise(u,v-1), Noise(u-1,v-1), u), v);
                float relief = 0.5f + 1.6f * (clumps - 0.5f) + (float)random.NextDouble() * 0.32f - 0.16f;
                texture.SetPixel(x, y, new Color(grain, grain, grain, Mathf.Clamp01(relief)));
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
            if (Mathf.Abs(worker.position.z - frame.cut) > 0.5f ||
                ((i == 0 || frame.cut != replay.frames[i-1].cut) && frame.blocks.Length == 0))
                throw new InvalidOperationException($"Section misses worker at tick {frame.tick}.");
            if (frame.blocks.SelectMany(block => block.surfaces).Any(surface =>
                surface.shading.Length != surface.vertices.Length))
                throw new InvalidOperationException("Incomplete terrain shading.");
            foreach (var block in frame.blocks)
            {
                var section = block.surfaces[1];
                var vertices = section.vertices;
                var indices = section.triangles;
                for (int face = 0; face < indices.Length; face += 3)
                {
                    Vector3 a = vertices[indices[face]];
                    Vector3 b = vertices[indices[face + 1]];
                    Vector3 c = vertices[indices[face + 2]];
                    if (Vector3.Cross(b - a, c - a).z >= 0)
                        throw new InvalidOperationException($"Reversed section at tick {frame.tick}.");
                }
            }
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
