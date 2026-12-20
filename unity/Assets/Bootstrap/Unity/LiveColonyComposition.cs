using Superorganism.Application;
using Superorganism.Presentation;
using UnityEngine;

internal static class LiveColonyComposition
{
    public static LiveColonyView Create(Transform parent, Camera camera, Vector3 origin,
        Material shell, Material joints, Material load, Material soilMaterial, Material sectionMaterial)
    {
        var root = new GameObject("Live colony").transform;
        root.SetParent(parent, false);
        root.position = origin;
        var soil = new LiveNestMesh(root, sectionMaterial);
        int lanes = 1;
#if UNITY_STANDALONE_LINUX
        lanes = SystemInfo.processorCount;
#endif
        var sections = new SectionUpdateService(new IndexedSectionProjection(lanes), soil, lanes);
        return new LiveColonyView(root, camera, shell, joints, load, soilMaterial, sectionMaterial,
            soil, sections, new ExcavationExperiment(), new SimulationPlaybackService(),
            new SectionViewModel(), new PresentationClock());
    }
}
