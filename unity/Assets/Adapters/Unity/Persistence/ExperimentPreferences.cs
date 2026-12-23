using System;
using Superorganism.Application;
using Superorganism.Domain;
using UnityEngine;

// A single local bookmark. Only initial conditions cross the adapter boundary.
internal static class ExperimentPreferences
{
    private const string Key = "superorganism.excavation.v1";

    [Serializable]
    private sealed class Entry
    {
        // Entries without a digging behaviour decode as the established one.
        public int stage, seed, climate, temperature, tick, workers, samples, digging;
        public bool predation;
    }

    public static string Encode(ExperimentBookmark mark) => JsonUtility.ToJson(new Entry
    {
        stage = (int)mark.Start, seed = mark.Seed, climate = (int)mark.Climate,
        temperature = (int)mark.Temperature, predation = mark.AphidPredation,
        tick = mark.Tick, workers = mark.Workers, samples = mark.OpenSamples,
        digging = (int)mark.Digging
    });

    public static ExperimentBookmark? Decode(string json)
    {
        if (string.IsNullOrEmpty(json)) return null;
        Entry data;
        try { data = JsonUtility.FromJson<Entry>(json); }
        catch (ArgumentException) { return null; }
        if (data == null || !Enum.IsDefined(typeof(ExperimentStart), data.stage) ||
            !Enum.IsDefined(typeof(Climate), data.climate) || !Enum.IsDefined(typeof(ThermalRegime), data.temperature) ||
            !Enum.IsDefined(typeof(DiggingBehavior), data.digging) ||
            data.tick < 0 || data.tick > 60000 || data.workers < 0 || data.samples < 0) return null;
        return new ExperimentBookmark((ExperimentStart)data.stage, data.seed, (Climate)data.climate,
            (ThermalRegime)data.temperature, data.predation, data.tick, data.workers, data.samples,
            (DiggingBehavior)data.digging);
    }

    public static ExperimentBookmark? Read() => Decode(PlayerPrefs.GetString(Key));

    public static bool Save(ExperimentBookmark mark)
    {
        try
        {
            PlayerPrefs.SetString(Key, Encode(mark));
            PlayerPrefs.Save();
            return true;
        }
        catch (PlayerPrefsException) { return false; }
    }
}
