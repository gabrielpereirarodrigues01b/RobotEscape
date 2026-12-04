using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

/// <summary>
/// Ajustes de áudio, menu e porta (Gabriel Pereira, com os assets do Gabriel Gama):
/// - a música toca só no MainMenu, então o slider de volume dá retorno na hora;
/// - nas fases fica um ambiente de máquinas baixo e o robô (RobotAudio) soa mais alto que ele;
/// - o painel de comandos mostra todas as teclas e o loading do menu dura 8 s;
/// - a porta de saída começa fechada (o trigger "Open" estava ligado por padrão);
/// - as luzes que piscavam de forma irregular ficam estáveis.
///
/// O LevelBuilder chama estes passos ao criar as fases. O menu abaixo aplica tudo
/// nas cenas que já existem, sem reconstruir as fases.
/// </summary>
public static class AudioAndMenuSetup
{
    private const string ScenesFolder = "Assets/Scenes";
    private const string MenuScenePath = ScenesFolder + "/MainMenu.unity";
    private const string MusicGuid = "1d10bbd2ec0535e4793dac9ce5b2b0fa";
    private const string DoorControllerGuid = "35e6a88b3d0dd764885fbd37dfd1c0d0";
    private const string AmbiencePath = "Assets/Audio/Ambiente/Fabrica_Ambiente.wav";
    private const string MotorPath = "Assets/Audio/SFX/Robo_Motor.wav";
    private const string BeepPath = "Assets/Audio/SFX/Robo_Bip.wav";

    private const string AmbienceName = "AmbienteFabrica";
    private const string MenuMusicName = "MenuMusic";
    private const float AmbienceVolume = 0.45f;   // bem abaixo do motor do robô (0.6) e do bipe (0.7)
    private const float MenuMusicVolume = 0.5f;
    private const float LoadingSeconds = 8f;

    // Painel de comandos: duas colunas alinhadas linha a linha (teclas e descrição)
    private const float CommandsFontSize = 44f;
    private static readonly string[,] Commands =
    {
        { "W", "andar para frente" },
        { "A", "andar para a esquerda" },
        { "S", "andar para trás" },
        { "D", "andar para a direita" },
        { "SETAS", "também movem o robô" },
        { "P / ESC", "pausar / continuar" },
        { "ENTER", "próxima fase (ao vencer)" },
        { "R", "reiniciar a fase" },
    };

    [MenuItem("Robot Escape/Ajustar Áudio, Menu e Porta - Gabriel Pereira")]
    public static void ApplyToExistingScenes()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Robot Escape", "Saia do Play Mode antes de aplicar os ajustes.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        string previousScene = SceneManager.GetActiveScene().path;
        FixDoorController();

        foreach (string name in new[] { "SampleScene", "Fase2", "Fase3" })
        {
            string path = $"{ScenesFolder}/{name}.unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null) continue;
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            SetupLevelAudio();
            RemoveFlickerLights();
            EditorSceneManager.SaveScene(scene);
        }
        SetupMainMenu();

        if (!string.IsNullOrEmpty(previousScene)) EditorSceneManager.OpenScene(previousScene);
        EditorUtility.DisplayDialog("Robot Escape", "Áudio, menu e porta ajustados.", "OK");
    }

    // ------------------------------------------------------------------
    // Porta: o trigger "Open" não pode começar ligado
    // ------------------------------------------------------------------

    internal static void FixDoorController()
    {
        string path = AssetDatabase.GUIDToAssetPath(DoorControllerGuid);
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (controller == null) return;

        // Um trigger com valor padrão ligado dispara sozinho no primeiro frame e a porta já abre
        AnimatorControllerParameter[] parameters = controller.parameters;
        bool changed = false;
        for (int i = 0; i < parameters.Length; i++)
        {
            if (parameters[i].type != AnimatorControllerParameterType.Trigger || !parameters[i].defaultBool) continue;
            parameters[i].defaultBool = false;
            changed = true;
        }
        if (!changed) return;

        controller.parameters = parameters;
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("[Robot Escape] DoorPanel.controller: trigger Open começa desligado (a porta abre só com as baterias).");
    }

    // ------------------------------------------------------------------
    // Fases: sem música, ambiente de máquinas baixo e sons do robô
    // ------------------------------------------------------------------

    internal static void SetupLevelAudio()
    {
        AudioClip music = LoadByGuid<AudioClip>(MusicGuid);

        // Tira a música de fundo da fase (ela fica só no menu)
        foreach (var source in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            bool isMusic = (music != null && source.clip == music) || source.gameObject.name == "BackgroundMusic";
            if (!isMusic) continue;

            GameObject owner = source.gameObject;
            if (owner.GetComponents<Component>().Length <= 2) Object.DestroyImmediate(owner);   // só Transform + AudioSource
            else Object.DestroyImmediate(source);
        }

        // Ambiente da fábrica: baixo, 2D e em loop
        GameObject ambience = FindInScene(AmbienceName);
        if (ambience == null) ambience = new GameObject(AmbienceName);
        var ambienceSource = ambience.GetComponent<AudioSource>();
        if (ambienceSource == null) ambienceSource = ambience.AddComponent<AudioSource>();
        ambienceSource.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(AmbiencePath);
        ambienceSource.volume = AmbienceVolume;
        ambienceSource.loop = true;
        ambienceSource.playOnAwake = true;
        ambienceSource.spatialBlend = 0f;
        ambienceSource.priority = 200;   // menos importante que os sons do robô e dos eventos
        if (ambienceSource.clip == null) Debug.LogWarning("[Robot Escape] Som ambiente não encontrado em " + AmbiencePath);

        // Sons do robô no Player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("[Robot Escape] Player não encontrado: RobotAudio não foi adicionado.");
            return;
        }
        var robotAudio = player.GetComponent<RobotAudio>();
        if (robotAudio == null) robotAudio = player.AddComponent<RobotAudio>();
        var so = new SerializedObject(robotAudio);
        so.FindProperty("motorClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(MotorPath);
        so.FindProperty("beepClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(BeepPath);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Luz "lâmpada falhando" (ruído) vira luz fixa; os alertas que pulsam suave continuam
    internal static void RemoveFlickerLights()
    {
        int removed = 0;
        foreach (var pulse in Object.FindObjectsByType<IndustrialLightPulse>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!new SerializedObject(pulse).FindProperty("flicker").boolValue) continue;
            Object.DestroyImmediate(pulse);
            removed++;
        }
        if (removed > 0) Debug.Log($"[Robot Escape] {SceneManager.GetActiveScene().name}: {removed} luz(es) que piscavam ficaram estáveis.");
    }

    // ------------------------------------------------------------------
    // Menu: música, loading de 8 s e painel de comandos completo
    // ------------------------------------------------------------------

    internal static void SetupMainMenu()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuScenePath) == null) return;
        var scene = EditorSceneManager.OpenScene(MenuScenePath, OpenSceneMode.Single);

        // Tela de carregamento: no mínimo 8 s (dá tempo de ler o objetivo)
        foreach (var loading in Object.FindObjectsByType<LoadingController>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var so = new SerializedObject(loading);
            so.FindProperty("minimumTime").floatValue = LoadingSeconds;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // Música só no menu: mexer no slider de volume já muda o som na hora
        GameObject musicObject = FindInScene(MenuMusicName);
        if (musicObject == null) musicObject = new GameObject(MenuMusicName);
        var musicSource = musicObject.GetComponent<AudioSource>();
        if (musicSource == null) musicSource = musicObject.AddComponent<AudioSource>();
        musicSource.clip = LoadByGuid<AudioClip>(MusicGuid);
        musicSource.volume = MenuMusicVolume;
        musicSource.loop = true;
        musicSource.playOnAwake = true;
        musicSource.spatialBlend = 0f;
        if (musicSource.clip == null) Debug.LogWarning("[Robot Escape] Música do menu não encontrada.");

        UpdateCommandsPanel();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[Robot Escape] MainMenu: música, loading de 8 s e painel de comandos atualizados.");
    }

    // CommandsPanel: duas colunas (tecla | ação) medidas pelo próprio TMP e centralizadas na tela.
    // A placa de vidro ("plate", prefab com 9-slice) é redimensionada para envolver o texto com a
    // mesma margem dos dois lados, logo acima do botão VOLTAR
    private const float CommandsColumnGap = 26f;
    private static readonly Vector2 PlatePadding = new Vector2(100f, 95f);   // moldura e parafusos: margem igual dentro da borda
    private const float PlateBottom = -215f;   // o VOLTAR fica em y -300 com 90 de altura (topo em -255)

    private static void UpdateCommandsPanel()
    {
        TMP_Text keys = null, descriptions = null;
        foreach (var text in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (text.gameObject.name == "Commands2Text") keys = text;
            else if (text.gameObject.name == "CommandsText") descriptions = text;
        }
        if (keys == null || descriptions == null)
        {
            Debug.LogWarning("[Robot Escape] CommandsText/Commands2Text não encontrados no MainMenu.");
            return;
        }

        var keyLines = new string[Commands.GetLength(0)];
        var descriptionLines = new string[Commands.GetLength(0)];
        for (int i = 0; i < keyLines.Length; i++)
        {
            keyLines[i] = $"<color=#DB8B00>{Commands[i, 0]}</color> -";
            descriptionLines[i] = Commands[i, 1];
        }
        string keyText = string.Join("\n", keyLines);
        string descriptionText = string.Join("\n", descriptionLines);

        StyleColumn(keys, keyText, HorizontalAlignmentOptions.Right);
        StyleColumn(descriptions, descriptionText, HorizontalAlignmentOptions.Left);

        // Tamanho real do texto (largura de cada coluna e altura das 8 linhas)
        Vector2 keySize = keys.GetPreferredValues(keyText);
        Vector2 descriptionSize = descriptions.GetPreferredValues(descriptionText);
        float width = keySize.x + CommandsColumnGap + descriptionSize.x;
        float height = Mathf.Max(keySize.y, descriptionSize.y);

        Vector2 plateSize = new Vector2(width, height) + PlatePadding * 2f;
        float centerY = PlateBottom + plateSize.y * 0.5f;
        float left = -width * 0.5f;

        // O bloco inteiro (teclas + espaço + ações) fica centralizado em x = 0, igual à placa
        PlaceRect(keys.rectTransform, new Vector2(left + keySize.x * 0.5f, centerY), new Vector2(keySize.x + 2f, height));
        PlaceRect(descriptions.rectTransform,
            new Vector2(left + keySize.x + CommandsColumnGap + descriptionSize.x * 0.5f, centerY),
            new Vector2(descriptionSize.x + 2f, height));

        Transform plate = keys.transform.parent != null ? keys.transform.parent.Find("plate") : null;
        if (plate is RectTransform plateRect) PlaceRect(plateRect, new Vector2(0f, centerY), plateSize);
        else Debug.LogWarning("[Robot Escape] Placa (plate) do CommandsPanel não encontrada.");
    }

    private static void StyleColumn(TMP_Text text, string content, HorizontalAlignmentOptions alignment)
    {
        text.text = content;
        text.enableAutoSizing = false;
        text.fontSize = CommandsFontSize;
        text.lineSpacing = 0f;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Overflow;
        text.horizontalAlignment = alignment;
        text.verticalAlignment = VerticalAlignmentOptions.Middle;
        text.ForceMeshUpdate();
        EditorUtility.SetDirty(text);
    }

    // Âncora e pivô no centro da tela: a posição é a distância até o centro
    private static void PlaceRect(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        EditorUtility.SetDirty(rect);
    }

    // ------------------------------------------------------------------

    private static T LoadByGuid<T>(string guid) where T : Object
    {
        string path = AssetDatabase.GUIDToAssetPath(guid);
        return string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<T>(path);
    }

    // GameObject.Find ignora objetos desativados; este procura em toda a cena aberta
    private static GameObject FindInScene(string name)
    {
        foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (root.name == name) return root;
            foreach (var child in root.GetComponentsInChildren<Transform>(true))
                if (child.name == name) return child.gameObject;
        }
        return null;
    }
}
