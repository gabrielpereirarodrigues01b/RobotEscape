using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Gera a versão para navegador (WebGL) que vai para o Unity Play.
///
/// O navegador aguenta menos que o PC, então a Web ganha um nível de qualidade próprio ("Web"):
/// cópia do PC_RPAsset com MSAA 2x e sem sombra das luzes extras (no WebGL essas sombras
/// já travaram o carregamento com Forward+). A build do Windows continua usando o "PC".
/// O resultado fica em Builds/RobotEscape_Web, fora do repositório.
/// </summary>
public static class WebBuildTools
{
    private const string PcAssetPath = "Assets/Settings/PC_RPAsset.asset";
    private const string WebAssetPath = "Assets/Settings/Web_RPAsset.asset";
    private const string QualityLevelName = "Web";
    private const string OutputFolder = "Builds/RobotEscape_Web";

    [MenuItem("Robot Escape/Gerar Build Web (Unity Play)")]
    public static void BuildWeb()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
        {
            EditorUtility.DisplayDialog("Robot Escape",
                "Falta o módulo Web Build Support. Instale pelo Unity Hub (Gerenciar > Adicionar módulos).", "OK");
            return;
        }

        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0)
        {
            EditorUtility.DisplayDialog("Robot Escape", "Nenhuma cena no Build Settings.", "OK");
            return;
        }

        PrepareWebSettings();

        // Mesmo passo do botão "Switch Platform" (reimporta as texturas para a Web na primeira vez)
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);

        string folder = Path.GetFullPath(OutputFolder);
        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = folder,
            target = BuildTarget.WebGL,
            targetGroup = BuildTargetGroup.WebGL,
            options = BuildOptions.None,
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;
        if (summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"[Robot Escape] A build Web falhou ({summary.result}, {summary.totalErrors} erro(s)). Veja o Console.");
            return;
        }

        // A janela Build Profiles passa a apontar para esta pasta (o "Publish to Play" usa a última build Web)
        EditorUserBuildSettings.SetBuildLocation(BuildTarget.WebGL, folder);
        ulong megabytes = summary.totalSize / (1024 * 1024);
        Debug.Log($"[Robot Escape] Build Web pronta em {folder} ({megabytes} MB, {summary.totalTime.TotalSeconds:0} s).");
    }

    // Configurações só da Web: qualidade própria, compressão e tamanho da tela
    private static void PrepareWebSettings()
    {
        var webAsset = EnsureWebPipelineAsset();
        if (webAsset != null) EnsureWebQualityLevel(webAsset);

        // Gzip com descompressão de reserva: funciona mesmo se o servidor não mandar os cabeçalhos certos
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.defaultWebScreenWidth = 1280;
        PlayerSettings.defaultWebScreenHeight = 720;
        AssetDatabase.SaveAssets();
    }

    // Cópia do PC_RPAsset com MSAA 2x e sem sombras nas luzes extras
    private static RenderPipelineAsset EnsureWebPipelineAsset()
    {
        if (AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(WebAssetPath) == null &&
            !AssetDatabase.CopyAsset(PcAssetPath, WebAssetPath))
        {
            Debug.LogError("[Robot Escape] Não consegui copiar " + PcAssetPath);
            return null;
        }

        var asset = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(WebAssetPath);
        var so = new SerializedObject(asset);
        so.FindProperty("m_MSAA").intValue = 2;
        so.FindProperty("m_AdditionalLightShadowsSupported").boolValue = false;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(asset);
        return asset;
    }

    // Nível de qualidade "Web" (cópia do "PC") e padrão da plataforma WebGL
    private static void EnsureWebQualityLevel(RenderPipelineAsset webAsset)
    {
        var settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset").FirstOrDefault();
        if (settings == null) return;

        var so = new SerializedObject(settings);
        SerializedProperty levels = so.FindProperty("m_QualitySettings");

        int pcIndex = -1, webIndex = -1;
        for (int i = 0; i < levels.arraySize; i++)
        {
            string name = levels.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue;
            if (name == "PC") pcIndex = i;
            if (name == QualityLevelName) webIndex = i;
        }
        if (pcIndex < 0) return;

        if (webIndex < 0)
        {
            levels.InsertArrayElementAtIndex(pcIndex);   // duplica o PC logo depois dele
            webIndex = pcIndex + 1;
        }

        SerializedProperty web = levels.GetArrayElementAtIndex(webIndex);
        web.FindPropertyRelative("name").stringValue = QualityLevelName;
        web.FindPropertyRelative("customRenderPipeline").objectReferenceValue = webAsset;
        web.FindPropertyRelative("antiAliasing").intValue = 2;

        // Padrão por plataforma: WebGL usa "Web"
        SerializedProperty defaults = so.FindProperty("m_PerPlatformDefaultQuality");
        for (int i = 0; i < defaults.arraySize; i++)
        {
            SerializedProperty pair = defaults.GetArrayElementAtIndex(i);
            if (pair.FindPropertyRelative("first").stringValue == "WebGL")
                pair.FindPropertyRelative("second").intValue = webIndex;
        }

        so.ApplyModifiedPropertiesWithoutUndo();
        Debug.Log($"[Robot Escape] Qualidade \"{QualityLevelName}\" (índice {webIndex}) é o padrão da Web.");
    }
}
