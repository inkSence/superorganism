using System;
using UnityEngine;
using Superorganism.Application;
using Superorganism.Domain;

internal sealed class SurfaceEcologyView : IDisposable
{
    private readonly Transform root;
    private readonly Material leaf, petal, aphid, nectar, honeydew, insect;
    private readonly PlantView[] plants;
    private readonly Material soil, section;
    private SurfaceExperiment experiment = new();
    public Vector3 Focus { get; }

    public SurfaceEcologyView(Transform parent, Vector3 surface, Material template, Material soil, Material section)
    {
        Focus = surface + Vector3.up * 0.19f;
        this.soil = soil;
        this.section = section;
        root = new GameObject("Surface ecosystem").transform;
        root.SetParent(parent, false);
        root.position = surface;
        leaf = Tint(template, new Color(0.13f, 0.32f, 0.083f));
        petal = Tint(template, new Color(0.84f, 0.75f, 0.53f));
        aphid = Tint(template, new Color(0.48f, 0.59f, 0.18f));
        nectar = Tint(template, new Color(0.95f, 0.59f, 0.16f));
        honeydew = Tint(template, new Color(0.55f, 0.73f, 0.71f));
        insect = Tint(template, new Color(0.20f, 0.12f, 0.085f));
        plants = new PlantView[experiment.PatchCount];
        for (int i = 0; i < plants.Length; i++)
        {
            var position = SurfaceExperiment.PatchPosition(i);
            Vector3 offset = new(position.X, position.Y, position.Z);
            plants[i] = new PlantView(root, offset, leaf, petal, aphid, nectar, honeydew, insect);
        }
        Refresh();
    }

    public void Observe(SurfaceExperiment current)
    {
        experiment = current;
        Refresh();
    }

    private static Material Tint(Material template, Color color)
    {
        var material = new Material(template);
        material.SetColor("_BaseColor", color);
        return material;
    }

    public void Reset()
    {
        experiment = new SurfaceExperiment();
        Refresh();
    }

    public void Advance(Weather weather)
    {
        experiment.AdvanceDay(weather);
        Refresh();
    }

    private void Refresh()
    {
        var centres = Vector4.zero;
        var moisture = Vector4.zero;
        for (int i = 0; i < plants.Length; i++)
        {
            SurfaceExperiment.PatchView patch = experiment.Observe(i);
            plants[i].Present(patch);
            centres[i] = plants[i].Position.x;
            moisture[i] = (float)patch.Moisture;
        }
        centres.w = plants.Length;
        soil.SetVector("_WetCentres", centres);
        soil.SetVector("_Moisture", moisture);
        section.SetVector("_WetCentres", centres);
        section.SetVector("_Moisture", moisture);
    }

    public void DrawControls()
    {
        float x = 8, y = 81;
        GUI.Box(new Rect(x, y, 392, 87), $"Oberfläche · Tag {experiment.Day}");
        if (GUI.Button(new Rect(x + 8, y + 22, 111, 24), "Trockener Tag")) Advance(Weather.Dry);
        if (GUI.Button(new Rect(x + 123, y + 22, 111, 24), "Regentag")) Advance(Weather.Rain);
        if (GUI.Button(new Rect(x + 238, y + 22, 145, 24), "Versuch zurücksetzen")) Reset();
        var patch = experiment.Observe(1);
        GUI.Label(new Rect(x + 8, y + 47, 378, 20),
            $"Mittlere Pflanze · Bodenfeuchte {patch.Moisture:P0} · Größe {patch.PlantSize:P0}");
        GUI.Label(new Rect(x + 8, y + 65, 384, 20),
            $"Nektar {patch.Nectar:0.0} · Honigtau {patch.Honeydew:0.0} · Insekt {patch.Insect:0.0}");
    }

    public void Dispose()
    {
        if (root) UnityEngine.Object.Destroy(root.gameObject);
        foreach (Material material in new[] { leaf, petal, aphid, nectar, honeydew, insect })
            UnityEngine.Object.Destroy(material);
    }

    private sealed class PlantView
    {
        private readonly Transform origin, plant, flower, nectar, honeydew, insect;
        private readonly Transform[] aphids = new Transform[7];
        public Vector3 Position => origin.position;

        public PlantView(Transform parent, Vector3 offset, Material leaf, Material petal,
            Material aphid, Material nectarMaterial, Material honeydewMaterial, Material insectMaterial)
        {
            origin = new GameObject("Surface patch").transform;
            origin.SetParent(parent, false);
            origin.localPosition = offset;
            plant = new GameObject("Plant").transform;
            plant.SetParent(origin, false);
            Part(plant, "Stem", leaf, new Vector3(0, 0.36f, 0), new Vector3(0.045f, 0.78f, 0.054f), -7);
            for (int i = 0; i < 5; i++)
            {
                float side = i % 2 == 0 ? -1 : 1;
                Part(plant, "Leaf", leaf, new Vector3(side * 0.10f, 0.15f + i * 0.104f, 0),
                    new Vector3(0.25f, 0.063f, 0.10f), side * 31);
            }
            flower = new GameObject("Flower").transform;
            flower.SetParent(plant, false);
            flower.localPosition = new Vector3(0.048f, 0.71f, 0f);
            for (int i = 0; i < 5; i++)
            {
                float angle = i * Mathf.PI * 0.4f;
                Part(flower, "Petal", petal, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * 0.09f,
                    new Vector3(0.13f, 0.065f, 0.04f), angle * Mathf.Rad2Deg);
            }
            nectar = Part(flower, "Nectar", nectarMaterial, new Vector3(0, 0, -0.035f), Vector3.zero);
            honeydew = Part(plant, "Honeydew", honeydewMaterial, new Vector3(0.147f, 0.51f, -0.063f), Vector3.zero);
            for (int i = 0; i < aphids.Length; i++)
            {
                float side = i % 2 == 0 ? 1 : -1;
                aphids[i] = Part(plant, "Aphid", aphid, new Vector3(side * (0.084f + (i % 3) * 0.021f),
                    0.26f + 0.04f * i, -0.063f), new Vector3(0.039f, 0.059f, 0.032f), side * 57);
            }
            insect = Part(origin, "Insect remains", insectMaterial, new Vector3(0.29f, 0.043f, -0.04f), Vector3.zero, 19);
        }

        public void Present(SurfaceExperiment.PatchView patch)
        {
            plant.localScale = Vector3.one * SurfaceExperiment.PlantScale(patch.PlantSize);
            flower.gameObject.SetActive(patch.PlantSize > 0.31);
            int visibleAphids = Mathf.CeilToInt((float)patch.Aphids * 14);
            for (int i = 0; i < aphids.Length; i++) aphids[i].gameObject.SetActive(i < visibleAphids);
            UpdatePortion(nectar, patch.Nectar, new Vector3(0.087f, 0.082f, 0.06f));
            UpdatePortion(honeydew, patch.Honeydew, new Vector3(0.064f, 0.081f, 0.065f));
            UpdatePortion(insect, patch.Insect, new Vector3(0.12f, 0.052f, 0.066f));
        }

        private static void UpdatePortion(Transform item, double amount, Vector3 fullSize)
        {
            item.gameObject.SetActive(amount >= 0.015);
            item.localScale = fullSize * Mathf.Pow((float)amount, 1f / 3);
        }

        private static Transform Part(Transform parent, string name, Material material,
            Vector3 point, Vector3 size, float angle = 0)
        {
            Transform part = ReplayAnt.Part(parent, name, material);
            part.localPosition = point;
            part.localScale = size;
            part.localRotation = Quaternion.Euler(0, 0, angle);
            return part;
        }
    }

    public static void VerifyModel()
    {
        var dry = new SurfaceExperiment();
        var wet = new SurfaceExperiment();
        var duplicate = new SurfaceExperiment();
        for (int day = 0; day < 14; day++)
        {
            Weather weather = day % 2 == 0 ? Weather.Rain : Weather.Dry;
            dry.AdvanceDay(Weather.Dry);
            wet.AdvanceDay(weather);
            duplicate.AdvanceDay(weather);
        }
        var a = dry.Observe(1);
        var b = wet.Observe(1);
        if (b.Moisture <= a.Moisture || b.PlantSize <= a.PlantSize || b.Aphids <= a.Aphids ||
            b.Nectar <= a.Nectar || b.Honeydew <= a.Honeydew || b.Insect <= 0 ||
            b.Honeydew != duplicate.Observe(1).Honeydew)
            throw new InvalidOperationException("The repeatable surface experiment did not distinguish rain from drought.");
        double removed = wet.Take(1, SurfaceFood.Honeydew, 100);
        if (removed != b.Honeydew || wet.Observe(1).Honeydew != 0 ||
            wet.Take(1, SurfaceFood.Honeydew, -10) != 0)
            throw new InvalidOperationException("Surface food was not depleted exactly.");
        Debug.Log($"Verified surface experiment day {wet.Day}, moisture {b.Moisture:F2} vs {a.Moisture:F2}.");
    }
}
