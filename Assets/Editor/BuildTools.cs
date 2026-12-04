using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Gera o executável do jogo para Windows com as cenas do Build Settings
/// (MainMenu, Fase 1, Fase 2 e Fase 3). O resultado fica em Builds/RobotEscape,
/// pasta que o .gitignore já deixa fora do repositório.
/// </summary>
public static class BuildTools
{
    private const string OutputFolder = "Builds/RobotEscape";
    private const string ExeName = "RobotEscape.exe";

    [MenuItem("Robot Escape/Gerar Build do Jogo (Windows)")]
    public static void BuildWindows()
    {
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0)
        {
            EditorUtility.DisplayDialog("Robot Escape", "Nenhuma cena no Build Settings.", "OK");
            return;
        }

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = Path.Combine(OutputFolder, ExeName),
            target = BuildTarget.StandaloneWindows64,
            targetGroup = BuildTargetGroup.Standalone,
            options = BuildOptions.None,
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            string folder = Path.GetFullPath(OutputFolder);
            ulong megabytes = summary.totalSize / (1024 * 1024);
            Debug.Log($"[Robot Escape] Build pronta em {folder} ({megabytes} MB, {summary.totalTime.TotalSeconds:0} s).");
            EditorUtility.RevealInFinder(Path.Combine(folder, ExeName));
        }
        else
        {
            Debug.LogError($"[Robot Escape] A build falhou ({summary.result}, {summary.totalErrors} erro(s)). Veja o Console.");
        }
    }
}
