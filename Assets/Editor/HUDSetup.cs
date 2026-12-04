using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Monta o HUD, as telas de vitória/derrota, a pausa e a transição entre fases (Gabriel Pereira).
/// Usa o visual do menu: fundo metálico, placa com parafusos, laranja #DB8B00,
/// fonte Montserrat-Black e o botão importado do ApexGP.
/// Sempre reconstrói o prefab Assets/UI/HUDCanvas.prefab e troca o HUD da cena aberta.
/// </summary>
public static class HUDSetup
{
    private const string PrefabPath = "Assets/UI/HUDCanvas.prefab";
    private const string RootName = "HUDCanvas";

    private static readonly Color Orange = new Color32(0xDB, 0x8B, 0x00, 0xFF);
    private static readonly Color Dark = new Color32(0x1B, 0x1F, 0x24, 0xFF);
    private static readonly Color DarkTranslucent = new Color32(0x1B, 0x1F, 0x24, 0xD9);
    private static readonly Color Dim = new Color32(0x0B, 0x0D, 0x10, 0xC0);
    private static readonly Color ButtonTextColor = new Color32(0x2B, 0x2B, 0x2B, 0xFF);
    private static readonly Color HintGrey = new Color32(0xB4, 0xB4, 0xB4, 0xFF);
    private static readonly Color PressedGrey = new Color32(0xC8, 0xC8, 0xC8, 0xFF);

    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    private static readonly Vector2 TopLeft = new Vector2(0f, 1f);

    [MenuItem("Robot Escape/Criar HUD e Telas de Fim - Gabriel Pereira")]
    public static void Setup()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Robot Escape", "Saia do Play Mode antes de montar o HUD.", "OK");
            return;
        }

        RebuildPrefab();
        GameObject hud = InstallInActiveScene();
        Selection.activeGameObject = hud;
        Debug.Log("HUDSetup: HUD atualizado na cena aberta. Salve a cena (Ctrl+S).");
    }

    /// <summary>Monta o HUD do zero e grava por cima do prefab (as cenas que usam o prefab atualizam juntas).</summary>
    internal static void RebuildPrefab()
    {
        EnsureFolder("Assets/UI");
        GameObject root = BuildHud();
        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);
    }

    /// <summary>Troca o HUD da cena aberta por uma instância nova do prefab.</summary>
    internal static GameObject InstallInActiveScene()
    {
        var scene = EditorSceneManager.GetActiveScene();

        foreach (GameObject rootObject in scene.GetRootGameObjects())
        {
            if (rootObject.name == RootName) Undo.DestroyObjectImmediate(rootObject);
        }

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        var hud = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        Undo.RegisterCreatedObjectUndo(hud, "Criar HUD");

        EnsureEventSystem();
        EditorSceneManager.MarkSceneDirty(scene);
        return hud;
    }

    // ------------------------------------------------------------------
    // Montagem
    // ------------------------------------------------------------------

    private static GameObject BuildHud()
    {
        Sprite background = FindSprite("metal_background");
        Sprite plate = FindSprite("metal_plate_9slice");
        Sprite buttonSprite = FindSprite("Button");
        TMP_FontAsset font = FindFont("Montserrat-Black");

        // Canvas raiz
        var root = new GameObject(RootName, typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.layer = LayerMask.NameToLayer("UI");

        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        var hud = root.AddComponent<HUDController>();
        var so = new SerializedObject(hud);

        // HUD: placa no canto superior esquerdo com baterias, pontos e fase
        var hudPanel = CreateRect("HUDPanel", root.transform);
        Place(hudPanel, TopLeft, new Vector2(40f, -40f), new Vector2(620f, 260f));
        AddImage(hudPanel, plate, plate != null ? Color.white : DarkTranslucent, false);

        Link(so, "batteryText", AddText(hudPanel, "BatteryText", "BATERIAS: 0/3", font, 50, Orange,
            TopLeft, new Vector2(64f, -50f), new Vector2(500f, 62f), HorizontalAlignmentOptions.Left));
        Link(so, "scoreText", AddText(hudPanel, "ScoreText", "PONTOS: 0", font, 42, Color.white,
            TopLeft, new Vector2(64f, -112f), new Vector2(500f, 54f), HorizontalAlignmentOptions.Left));
        Link(so, "levelText", AddText(hudPanel, "LevelText", "FASE 1/3", font, 24, HintGrey,
            TopLeft, new Vector2(64f, -172f), new Vector2(510f, 36f), HorizontalAlignmentOptions.Left));

        // Lembrete da pausa no canto superior direito
        AddText(root.GetComponent<RectTransform>(), "PauseHint", "ESC: PAUSA", font, 26, HintGrey,
            Vector2.one, new Vector2(-40f, -40f), new Vector2(300f, 40f), HorizontalAlignmentOptions.Right);

        // Mensagens curtas (bateria coletada, saída liberada...) na parte de baixo
        var messagePanel = CreateRect("MessagePanel", root.transform);
        Place(messagePanel, new Vector2(0.5f, 0f), new Vector2(0f, 110f), new Vector2(1300f, 110f));
        AddImage(messagePanel, null, DarkTranslucent, false);
        Link(so, "messagePanel", messagePanel.gameObject);
        Link(so, "messageText", AddText(messagePanel, "MessageText", "", font, 38, Color.white,
            Center, Vector2.zero, new Vector2(1240f, 100f), HorizontalAlignmentOptions.Center));

        BuildWinPanel(root.transform, so, background, plate, buttonSprite, font, hud);
        BuildLosePanel(root.transform, so, background, plate, buttonSprite, font, hud);
        BuildPausePanel(root.transform, so, plate, buttonSprite, font, hud);
        BuildTransitionPanel(root.transform, so, background, plate, font);

        so.ApplyModifiedPropertiesWithoutUndo();
        messagePanel.gameObject.SetActive(false);
        return root;
    }

    private static void BuildWinPanel(Transform parent, SerializedObject so, Sprite background, Sprite plate,
        Sprite buttonSprite, TMP_FontAsset font, HUDController hud)
    {
        var panel = FullScreen("WinPanel", parent, background, Dark);
        var box = PlateBox(panel, plate, new Vector2(1100f, 800f));

        Link(so, "winTitleText", AddText(box, "TitleText", "FASE CONCLUÍDA!", font, 84, Orange,
            Center, new Vector2(0f, 265f), new Vector2(1000f, 130f), HorizontalAlignmentOptions.Center));
        Link(so, "winSubtitleText", AddText(box, "SubtitleText", "Próxima fase", font, 40, Color.white,
            Center, new Vector2(0f, 160f), new Vector2(980f, 80f), HorizontalAlignmentOptions.Center));
        Link(so, "winScoreText", AddText(box, "ScoreText", "PONTOS DA FASE: 0\nTOTAL: 0", font, 44, Orange,
            Center, new Vector2(0f, 55f), new Vector2(980f, 130f), HorizontalAlignmentOptions.Center));

        // Botão grande para seguir para a próxima fase (some na última fase)
        var next = AddButton(box, "NextButton", "PRÓXIMA FASE", buttonSprite, font,
            new Vector2(0f, -75f), new Vector2(560f, 110f), 46);
        UnityEventTools.AddPersistentListener(next.onClick, hud.OnNextLevelClicked);
        Link(so, "nextButton", next.gameObject);

        // Linha com REINICIAR e MENU (o HUDController sobe a linha quando não há próxima fase)
        var row = CreateRect("ButtonsRow", box);
        Place(row, Center, new Vector2(0f, -205f), new Vector2(800f, 100f));
        Link(so, "winButtonsRow", row);
        AddRestartAndMenu(row, buttonSprite, font, hud, 0f);

        Link(so, "winHintText", AddText(box, "HintText", "ENTER: próxima fase", font, 28, HintGrey,
            Center, new Vector2(0f, -305f), new Vector2(980f, 50f), HorizontalAlignmentOptions.Center));

        Link(so, "winPanel", panel.gameObject);
        panel.gameObject.SetActive(false);
    }

    private static void BuildLosePanel(Transform parent, SerializedObject so, Sprite background, Sprite plate,
        Sprite buttonSprite, TMP_FontAsset font, HUDController hud)
    {
        var panel = FullScreen("LosePanel", parent, background, Dark);
        var box = PlateBox(panel, plate, new Vector2(1100f, 720f));

        AddText(box, "TitleText", "DERROTA", font, 120, Orange,
            Center, new Vector2(0f, 215f), new Vector2(960f, 150f), HorizontalAlignmentOptions.Center);
        Link(so, "loseReasonText", AddText(box, "SubtitleText", "Você foi derrotado!", font, 44, Color.white,
            Center, new Vector2(0f, 88f), new Vector2(960f, 110f), HorizontalAlignmentOptions.Center));
        Link(so, "loseScoreText", AddText(box, "ScoreText", "PONTUAÇÃO: 0", font, 50, Orange,
            Center, new Vector2(0f, -10f), new Vector2(960f, 80f), HorizontalAlignmentOptions.Center));

        var row = CreateRect("ButtonsRow", box);
        Place(row, Center, new Vector2(0f, -160f), new Vector2(800f, 100f));
        AddRestartAndMenu(row, buttonSprite, font, hud, 0f);

        AddText(box, "HintText", "ou pressione R para reiniciar", font, 28, HintGrey,
            Center, new Vector2(0f, -262f), new Vector2(960f, 50f), HorizontalAlignmentOptions.Center);

        Link(so, "losePanel", panel.gameObject);
        panel.gameObject.SetActive(false);
    }

    private static void BuildPausePanel(Transform parent, SerializedObject so, Sprite plate,
        Sprite buttonSprite, TMP_FontAsset font, HUDController hud)
    {
        // Fundo escurecido: o jogo continua visível atrás, parado
        var panel = CreateRect("PausePanel", parent);
        Stretch(panel);
        AddImage(panel, null, Dim, true);
        var box = PlateBox(panel, plate, new Vector2(860f, 680f));

        AddText(box, "TitleText", "PAUSADO", font, 100, Orange,
            Center, new Vector2(0f, 225f), new Vector2(780f, 130f), HorizontalAlignmentOptions.Center);

        var resume = AddButton(box, "ResumeButton", "CONTINUAR", buttonSprite, font,
            new Vector2(0f, 80f), new Vector2(440f, 100f), 40);
        var restart = AddButton(box, "RestartButton", "REINICIAR", buttonSprite, font,
            new Vector2(0f, -40f), new Vector2(440f, 100f), 40);
        var menu = AddButton(box, "MenuButton", "MENU", buttonSprite, font,
            new Vector2(0f, -160f), new Vector2(440f, 100f), 40);
        UnityEventTools.AddPersistentListener(resume.onClick, hud.OnResumeClicked);
        UnityEventTools.AddPersistentListener(restart.onClick, hud.OnRestartClicked);
        UnityEventTools.AddPersistentListener(menu.onClick, hud.OnMenuClicked);

        AddText(box, "HintText", "ESC para continuar", font, 28, HintGrey,
            Center, new Vector2(0f, -255f), new Vector2(780f, 50f), HorizontalAlignmentOptions.Center);

        Link(so, "pausePanel", panel.gameObject);
        panel.gameObject.SetActive(false);
    }

    private static void BuildTransitionPanel(Transform parent, SerializedObject so, Sprite background,
        Sprite plate, TMP_FontAsset font)
    {
        var panel = FullScreen("TransitionPanel", parent, background, Dark);
        var box = PlateBox(panel, plate, new Vector2(1300f, 640f));

        Link(so, "transitionLevelText", AddText(box, "LevelText", "FASE 2/3", font, 54, Orange,
            Center, new Vector2(0f, 215f), new Vector2(1150f, 80f), HorizontalAlignmentOptions.Center));
        Link(so, "transitionTitleText", AddText(box, "TitleText", "LINHA DE MONTAGEM", font, 92, Color.white,
            Center, new Vector2(0f, 115f), new Vector2(1180f, 130f), HorizontalAlignmentOptions.Center));
        Link(so, "transitionObjectiveText", AddText(box, "ObjectiveText", "", font, 36, Color.white,
            Center, new Vector2(0f, -15f), new Vector2(1100f, 120f), HorizontalAlignmentOptions.Center));

        // Barra de progresso: o preenchimento estica pela âncora (não precisa de sprite)
        var barBack = CreateRect("ProgressBar", box);
        Place(barBack, Center, new Vector2(0f, -150f), new Vector2(1000f, 30f));
        AddImage(barBack, null, Dark, false);
        var fill = CreateRect("Fill", barBack);
        fill.anchorMin = Vector2.zero;
        fill.anchorMax = new Vector2(0f, 1f);
        fill.pivot = new Vector2(0f, 0.5f);
        fill.offsetMin = Vector2.zero;
        fill.offsetMax = Vector2.zero;
        AddImage(fill, null, Orange, false);
        Link(so, "transitionBarFill", fill);

        Link(so, "transitionStatusText", AddText(box, "StatusText", "CARREGANDO...", font, 30, HintGrey,
            Center, new Vector2(0f, -205f), new Vector2(1000f, 50f), HorizontalAlignmentOptions.Center));

        Link(so, "transitionPanel", panel.gameObject);
        panel.gameObject.SetActive(false);
    }

    private static void AddRestartAndMenu(RectTransform row, Sprite buttonSprite, TMP_FontAsset font,
        HUDController hud, float y)
    {
        var restart = AddButton(row, "RestartButton", "REINICIAR", buttonSprite, font,
            new Vector2(-210f, y), new Vector2(380f, 100f), 40);
        var menu = AddButton(row, "MenuButton", "MENU", buttonSprite, font,
            new Vector2(210f, y), new Vector2(380f, 100f), 40);
        UnityEventTools.AddPersistentListener(restart.onClick, hud.OnRestartClicked);
        UnityEventTools.AddPersistentListener(menu.onClick, hud.OnMenuClicked);
    }

    // ------------------------------------------------------------------
    // Auxiliares de UI
    // ------------------------------------------------------------------

    private static void Link(SerializedObject so, string property, Object value)
    {
        var prop = so.FindProperty(property);
        if (prop == null)
        {
            Debug.LogWarning($"HUDSetup: campo '{property}' não existe no HUDController.");
            return;
        }
        prop.objectReferenceValue = value;
    }

    // Fundo metálico em tela cheia (bloqueia cliques no jogo por trás)
    private static RectTransform FullScreen(string name, Transform parent, Sprite background, Color fallback)
    {
        var panel = CreateRect(name, parent);
        Stretch(panel);
        AddImage(panel, background, background != null ? Color.white : fallback, true);
        return panel;
    }

    private static RectTransform PlateBox(RectTransform panel, Sprite plate, Vector2 size)
    {
        var box = CreateRect("Plate", panel);
        Place(box, Center, Vector2.zero, size);
        AddImage(box, plate, plate != null ? Color.white : DarkTranslucent, false);
        return box;
    }

    private static RectTransform CreateRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    // Âncora e pivô no mesmo ponto: a posição fica relativa a esse canto/centro
    private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = Center;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static Image AddImage(RectTransform rect, Sprite sprite, Color color, bool raycastTarget)
    {
        var image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = raycastTarget;
        // Sliced só quando o sprite tem bordas 9-slice (a placa); o resto fica Simple
        image.type = sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
        return image;
    }

    private static TextMeshProUGUI AddText(RectTransform parent, string name, string text, TMP_FontAsset font,
        float size, Color color, Vector2 anchor, Vector2 position, Vector2 boxSize, HorizontalAlignmentOptions align)
    {
        var rect = CreateRect(name, parent);
        Place(rect, anchor, position, boxSize);

        var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        if (font != null) label.font = font;
        label.text = text;
        label.fontSize = size;
        label.color = color;
        label.horizontalAlignment = align;
        label.verticalAlignment = VerticalAlignmentOptions.Middle;
        label.textWrappingMode = TextWrappingModes.Normal;
        label.raycastTarget = false;
        return label;
    }

    private static Button AddButton(RectTransform parent, string name, string text, Sprite sprite,
        TMP_FontAsset font, Vector2 position, Vector2 size, float fontSize)
    {
        var rect = CreateRect(name, parent);
        Place(rect, Center, position, size);
        var image = AddImage(rect, sprite, Color.white, true);

        // Mesmas cores do menu: branco normal, laranja ao passar o mouse
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = Orange;
        colors.pressedColor = PressedGrey;
        colors.selectedColor = Color.white;
        colors.fadeDuration = 0.1f;
        button.colors = colors;

        var label = AddText(rect, "Text (TMP)", text, font, fontSize, ButtonTextColor,
            Center, Vector2.zero, size, HorizontalAlignmentOptions.Center);
        Stretch(label.rectTransform);
        return button;
    }

    // ------------------------------------------------------------------
    // Assets e cena
    // ------------------------------------------------------------------

    // Procura a textura pelo nome exato e devolve o primeiro sprite dela
    // (funciona com Sprite Mode Single ou Multiple, ex.: "metal_plate_9slice_0")
    private static Sprite FindSprite(string fileName)
    {
        foreach (var guid in AssetDatabase.FindAssets(fileName + " t:Texture2D"))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(path) != fileName) continue;

            var sprite = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
            if (sprite != null) return sprite;
        }

        Debug.LogWarning($"HUDSetup: sprite '{fileName}' não encontrado; usando cor sólida.");
        return null;
    }

    private static TMP_FontAsset FindFont(string assetName)
    {
        foreach (var guid in AssetDatabase.FindAssets(assetName + " t:TMP_FontAsset"))
        {
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guid));
            if (font != null && font.name == assetName) return font;
        }

        Debug.LogWarning($"HUDSetup: fonte '{assetName}' não encontrada; usando a fonte padrão do TMP.");
        return TMP_Settings.defaultFontAsset;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        var parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    // Sem EventSystem os botões não respondem ao clique
    private static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null) return;

        var eventSystem = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
        eventSystem.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
        eventSystem.AddComponent<StandaloneInputModule>();
#endif
        Undo.RegisterCreatedObjectUndo(eventSystem, "Criar EventSystem");
    }
}
