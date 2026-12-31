using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class SquadProjectDiagnostics
{
    [MenuItem("NDR/SquadRTS/Project Readiness")]
    public static void Check()
    {
        const string scenePath = "Assets/NDRSquadSystem/Scenes/SampleScene.unity";
        var sample = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
        var enabled = System.Array.FindAll(EditorBuildSettings.scenes, s => s.enabled);
        Debug.Log("SquadRTS readiness: sample exists=" + (sample != null)
            + "; enabled build scenes=" + enabled.Length
            + "; current scene objects=" + SceneManager.GetActiveScene().rootCount
            + "; manifest exists=" + File.Exists("Packages/manifest.json"));
        if (enabled.Length == 0)
            Debug.LogWarning("No build scenes configured. This is a framework snapshot, not a verified playable game.");
    }
}
