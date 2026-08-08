using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildPlayer
{
    [MenuItem("Tools/Build/Build And Run (Windows)")]
    public static void BuildAndRunWindows()
    {
        string[] scenes = GetEnabledScenes();
        if (scenes.Length == 0)
        {
            Debug.LogError("No scenes in Build Settings and Assets/Scenes/Main.unity not found. Please add a scene first.");
            return;
        }

        string buildDir = "Builds/Windows";
        Directory.CreateDirectory(buildDir);
        string exePath = Path.Combine(buildDir, "FarmingGame.exe");

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = exePath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"Build succeeded: {report.summary.totalSize} bytes. Opening build folder.");
            EditorUtility.RevealInFinder(Path.GetFullPath(buildDir));
        }
        else
        {
            Debug.LogError($"Build failed: {report.summary.result}");
        }
    }

    [MenuItem("Tools/Build/Build And Run (WebGL)")]
    public static void BuildAndRunWebGL()
    {
        string[] scenes = GetEnabledScenes();
        if (scenes.Length == 0)
        {
            Debug.LogError("No scenes in Build Settings and Assets/Scenes/Main.unity not found. Please add a scene first.");
            return;
        }

        string buildDir = "Builds/WebGL";
        Directory.CreateDirectory(buildDir);
        string locationPath = Path.Combine(buildDir, "index.html");

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = locationPath,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"WebGL build succeeded: {report.summary.totalSize} bytes. Opening build folder.");
            EditorUtility.RevealInFinder(Path.GetFullPath(buildDir));
        }
        else
        {
            Debug.LogError($"WebGL build failed: {report.summary.result}");
        }
    }

    [MenuItem("Tools/Build/Add Open Scene To Build Settings")]
    public static void AddOpenSceneToBuildSettings()
    {
        var active = EditorSceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(active.path))
        {
            Debug.LogError("Please save the current scene before adding to Build Settings.");
            return;
        }

        var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool exists = false;
        foreach (var s in list) if (s.path == active.path) { exists = true; break; }
        if (!exists)
        {
            list.Add(new EditorBuildSettingsScene(active.path, true));
            EditorBuildSettings.scenes = list.ToArray();
            Debug.Log("Added scene to Build Settings: " + active.path);
        }
        else Debug.Log("Scene already in Build Settings: " + active.path);
    }

    private static string[] GetEnabledScenes()
    {
        var scenes = new List<string>();
        foreach (var s in EditorBuildSettings.scenes)
        {
            if (s.enabled) scenes.Add(s.path);
        }

        if (scenes.Count == 0)
        {
            var main = "Assets/Scenes/Main.unity";
            if (File.Exists(main)) scenes.Add(main);
        }

        return scenes.ToArray();
    }
}
