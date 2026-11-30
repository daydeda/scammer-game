using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Command-line builds: Unity -batchmode -executeMethod BuildScript.Windows / BuildScript.WebGL
public static class BuildScript
{
    public static void Windows() => Build(BuildTarget.StandaloneWindows64, "Builds/Windows/SafeQuest.exe");
    public static void WebGL()
    {
        // GitHub Pages cannot send Content-Encoding headers, so ship uncompressed files.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = false;
        Build(BuildTarget.WebGL, "Builds/WebGL");
    }

    static void Build(BuildTarget target, string path)
    {
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var report = BuildPipeline.BuildPlayer(scenes, path, target, BuildOptions.None);
        Debug.Log("Build " + target + ": " + report.summary.result + " " + report.summary.totalSize / 1048576 + " MB");
        EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}
