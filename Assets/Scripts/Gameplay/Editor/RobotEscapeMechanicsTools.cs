using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Ferramentas de editor das mecânicas (Gabriel Nogueira).
///
/// Menu "Robot Escape":
///  - Montar mecânicas na cena aberta: cria GameManager, prefab Battery (+3 instâncias),
///    porta de saída com ExitZone, área perigosa, KillZone abaixo da fase e o
///    conjunto placa de pressão + portão. Tudo fica dentro de "Mecanicas (Gabriel Nogueira)"
///    para o Heraldo reposicionar no cenário. Não duplica o que já existe.
///  - Verificar vínculos das mecânicas: confere a cena e lista o que está OK / faltando.
/// </summary>
public static class RobotEscapeMechanicsTools
{
    private const string RootName = "Mecanicas (Gabriel Nogueira)";
    private const string PrefabFolder = "Assets/Prefabs";
    private const string MaterialFolder = "Assets/Materials";
    private const string BatteryPrefabPath = PrefabFolder + "/Battery.prefab";

    // ==================================================================
    // MONTAGEM
    // ==================================================================

    [MenuItem("Robot Escape/Montar mecânicas na cena aberta")]
    public static void BuildMechanics()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Robot Escape", "Saia do Play Mode antes de montar as mecânicas.", "OK");
            return;
        }

        EnsureFolder("Assets", "Prefabs");
        EnsureFolder("Assets", "Materials");

        Material batteryMat = GetOrCreateMaterial("Battery_Mat", new Color(1f, 0.85f, 0.1f));
        Material hazardMat = GetOrCreateMaterial("Hazard_Mat", new Color(0.9f, 0.1f, 0.1f));
        Material doorMat = GetOrCreateMaterial("ExitDoor_Mat", new Color(0.35f, 0.38f, 0.42f));
        Material lightMat = GetOrCreateMaterial("DoorLight_Mat", Color.red);
        Material plateMat = GetOrCreateMaterial("PressurePlate_Mat", new Color(0.15f, 0.45f, 0.95f));
        Material gateMat = GetOrCreateMaterial("Gate_Mat", new Color(0.55f, 0.4f, 0.2f));

        GameObject batteryPrefab = GetOrCreateBatteryPrefab(batteryMat);

        var created = new List<string>();
        var root = GameObject.Find(RootName);
        if (root == null)
        {
            root = new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(root, "Montar mecânicas");
        }

        // --- GameManager ---
        if (Object.FindObjectsByType<GameManager>(FindObjectsSortMode.None).Length == 0)
        {
            var gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();
            Undo.RegisterCreatedObjectUndo(gm, "GameManager");
            created.Add("GameManager");
        }

        // --- Baterias (prefab com 3 instâncias) ---
        int existingBatteries = Object.FindObjectsByType<Battery>(FindObjectsSortMode.None).Length;
        Vector3[] batteryPositions =
        {
            new Vector3(-6f, 1f, 6f),  // Desafio 1: atrás do portão/caixa
            new Vector3(6f, 1f, 6f),   // Desafio 2: depois da área perigosa
            new Vector3(0f, 1f, 12f),  // Desafio 2
        };
        for (int i = existingBatteries; i < 3; i++)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(batteryPrefab);
            instance.name = "Battery " + (i + 1);
            instance.transform.SetParent(root.transform, false);
            instance.transform.localPosition = batteryPositions[i];
            Undo.RegisterCreatedObjectUndo(instance, "Bateria");
            created.Add(instance.name);
        }

        // --- Porta de saída + ExitZone ---
        if (Object.FindObjectsByType<ExitDoor>(FindObjectsSortMode.None).Length == 0)
        {
            CreateExitDoor(root.transform, doorMat, lightMat);
            created.Add("ExitDoor (DoorPanel, StatusLight, ExitZone)");
        }

        // --- Perigos ---
        HazardZone[] hazards = Object.FindObjectsByType<HazardZone>(FindObjectsSortMode.None);
        if (!hazards.Any(h => GetEnumIndex(h, "type") == (int)HazardZone.HazardType.DangerArea))
        {
            CreateDangerArea(root.transform, hazardMat);
            created.Add("DangerArea");
        }
        if (!hazards.Any(h => GetEnumIndex(h, "type") == (int)HazardZone.HazardType.Pit))
        {
            CreateKillZone(root.transform);
            created.Add("KillZone (buraco/queda)");
        }

        // --- Placa de pressão + portão (Desafio 1) ---
        if (Object.FindObjectsByType<PressurePlate>(FindObjectsSortMode.None).Length == 0)
        {
            CreatePlateAndGate(root.transform, plateMat, gateMat);
            created.Add("PressurePlate + Gate");
        }

        EditorSceneManager.MarkSceneDirty(root.scene);
        Selection.activeGameObject = root;

        string msg = created.Count == 0
            ? "Nada novo para criar: as mecânicas já estavam na cena."
            : "Criado:\n- " + string.Join("\n- ", created) +
              "\n\nPosições são provisórias: mova o objeto \"" + RootName + "\" (ou cada item) para o lugar certo no cenário." +
              "\n\nSalve a cena (Ctrl+S) e rode \"Robot Escape > Verificar vínculos das mecânicas\".";
        Debug.Log("[Robot Escape] " + msg);
        EditorUtility.DisplayDialog("Robot Escape - Montagem", msg, "OK");
    }

    private static void CreateExitDoor(Transform parent, Material doorMat, Material lightMat)
    {
        var doorRoot = new GameObject("ExitDoor");
        doorRoot.transform.SetParent(parent, false);
        doorRoot.transform.localPosition = new Vector3(0f, 0f, 18f);
        Undo.RegisterCreatedObjectUndo(doorRoot, "ExitDoor");

        var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        panel.name = "DoorPanel";
        panel.transform.SetParent(doorRoot.transform, false);
        panel.transform.localPosition = new Vector3(0f, 2f, 0f);
        panel.transform.localScale = new Vector3(3f, 4f, 0.3f);
        panel.GetComponent<Renderer>().sharedMaterial = doorMat;

        var statusLight = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        statusLight.name = "StatusLight";
        statusLight.transform.SetParent(doorRoot.transform, false);
        statusLight.transform.localPosition = new Vector3(2f, 3.5f, -0.3f);
        statusLight.transform.localScale = Vector3.one * 0.4f;
        Object.DestroyImmediate(statusLight.GetComponent<Collider>());
        statusLight.GetComponent<Renderer>().sharedMaterial = lightMat;

        var exitZone = GameObject.CreatePrimitive(PrimitiveType.Cube);
        exitZone.name = "ExitZone";
        exitZone.transform.SetParent(doorRoot.transform, false);
        exitZone.transform.localPosition = new Vector3(0f, 1.5f, 1.5f); // atrás da porta
        exitZone.transform.localScale = new Vector3(3f, 3f, 2f);
        Object.DestroyImmediate(exitZone.GetComponent<MeshRenderer>());
        exitZone.GetComponent<BoxCollider>().isTrigger = true;
        exitZone.AddComponent<ExitZone>();

        var door = doorRoot.AddComponent<ExitDoor>();
        var so = new SerializedObject(door);
        so.FindProperty("doorPanel").objectReferenceValue = panel.transform;
        so.FindProperty("blockingCollider").objectReferenceValue = panel.GetComponent<BoxCollider>();
        so.FindProperty("statusLight").objectReferenceValue = statusLight.GetComponent<Renderer>();
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CreateDangerArea(Transform parent, Material hazardMat)
    {
        var area = GameObject.CreatePrimitive(PrimitiveType.Cube);
        area.name = "DangerArea";
        area.transform.SetParent(parent, false);
        area.transform.localPosition = new Vector3(6f, 0.05f, 0f);
        area.transform.localScale = new Vector3(3f, 0.1f, 3f);
        area.GetComponent<Renderer>().sharedMaterial = hazardMat;

        // Trigger mais alto que o piso visual (1 m), para detectar o robô em cima.
        var box = area.GetComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(1f, 10f, 1f);
        box.center = new Vector3(0f, 5f, 0f);

        var hz = area.AddComponent<HazardZone>();
        SetEnumIndex(hz, "type", (int)HazardZone.HazardType.DangerArea);
        Undo.RegisterCreatedObjectUndo(area, "DangerArea");
    }

    private static void CreateKillZone(Transform parent)
    {
        var kill = new GameObject("KillZone (abaixo da fase)");
        kill.transform.SetParent(parent, false);
        kill.transform.localPosition = new Vector3(0f, -5f, 0f);
        var box = kill.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(300f, 2f, 300f);

        var hz = kill.AddComponent<HazardZone>();
        SetEnumIndex(hz, "type", (int)HazardZone.HazardType.Pit);
        Undo.RegisterCreatedObjectUndo(kill, "KillZone");
    }

    private static void CreatePlateAndGate(Transform parent, Material plateMat, Material gateMat)
    {
        var plate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        plate.name = "PressurePlate";
        plate.transform.SetParent(parent, false);
        plate.transform.localPosition = new Vector3(-6f, 0.05f, 0f);
        plate.transform.localScale = new Vector3(1.5f, 0.1f, 1.5f);
        plate.GetComponent<Renderer>().sharedMaterial = plateMat;
        var box = plate.GetComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(1f, 10f, 1f);
        box.center = new Vector3(0f, 5f, 0f);
        var pressurePlate = plate.AddComponent<PressurePlate>();

        var gateObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        gateObj.name = "Gate (abre com a placa)";
        gateObj.transform.SetParent(parent, false);
        gateObj.transform.localPosition = new Vector3(-6f, 1.5f, 3f);
        gateObj.transform.localScale = new Vector3(4f, 3f, 0.5f);
        gateObj.GetComponent<Renderer>().sharedMaterial = gateMat;
        var gate = gateObj.AddComponent<MovingGate>();

        UnityEventTools.AddPersistentListener(pressurePlate.onPressed, new UnityAction(gate.Open));
        UnityEventTools.AddPersistentListener(pressurePlate.onReleased, new UnityAction(gate.Close));

        Undo.RegisterCreatedObjectUndo(plate, "PressurePlate");
        Undo.RegisterCreatedObjectUndo(gateObj, "Gate");

        // Caixa de teste só se ainda não houver nenhuma caixa física na cena (Heraldo cria as definitivas).
        bool hasPushable = Object.FindObjectsByType<Rigidbody>(FindObjectsSortMode.None)
            .Any(rb => !rb.isKinematic && !rb.CompareTag(PlayerUtils.PlayerTag));
        if (!hasPushable)
        {
            var crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crate.name = "Caixa (teste - empurre até a placa)";
            crate.transform.SetParent(parent, false);
            crate.transform.localPosition = new Vector3(-3.5f, 0.5f, 0f);
            var rb = crate.AddComponent<Rigidbody>();
            rb.mass = 5f;
            Undo.RegisterCreatedObjectUndo(crate, "Caixa");
        }
    }

    private static GameObject GetOrCreateBatteryPrefab(Material batteryMat)
    {
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(BatteryPrefabPath);
        if (existing != null) return existing;

        var temp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        temp.name = "Battery";
        temp.transform.localScale = new Vector3(0.4f, 0.3f, 0.4f);
        temp.GetComponent<Renderer>().sharedMaterial = batteryMat;
        temp.GetComponent<Collider>().isTrigger = true;
        temp.AddComponent<Battery>();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temp, BatteryPrefabPath);
        Object.DestroyImmediate(temp);
        return prefab;
    }

    private static Material GetOrCreateMaterial(string name, Color color)
    {
        string path = MaterialFolder + "/" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat != null) return mat;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        mat = new Material(shader) { color = color };
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    private static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            AssetDatabase.CreateFolder(parent, name);
    }

    private static int GetEnumIndex(Object target, string property)
    {
        var p = new SerializedObject(target).FindProperty(property);
        return p != null ? p.enumValueIndex : -1;
    }

    private static void SetEnumIndex(Object target, string property, int index)
    {
        var so = new SerializedObject(target);
        so.FindProperty(property).enumValueIndex = index;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ==================================================================
    // VERIFICAÇÃO
    // ==================================================================

    [MenuItem("Robot Escape/Verificar vínculos das mecânicas")]
    public static void ValidateMechanics()
    {
        var ok = new List<string>();
        var problems = new List<string>();
        var warnings = new List<string>();

        void Check(bool condition, string okText, string failText, bool isWarning = false)
        {
            if (condition) ok.Add(okText);
            else if (isWarning) warnings.Add(failText);
            else problems.Add(failText);
        }

        // GameManager
        var managers = Object.FindObjectsByType<GameManager>(FindObjectsSortMode.None);
        Check(managers.Length == 1, "1 GameManager na cena",
            managers.Length == 0 ? "Nenhum GameManager na cena" : $"{managers.Length} GameManagers na cena (deve haver 1)");
        int required = 3;
        string menuScene = "MainMenu";
        if (managers.Length > 0)
        {
            var so = new SerializedObject(managers[0]);
            required = so.FindProperty("batteriesRequired").intValue;
            menuScene = so.FindProperty("menuSceneName").stringValue;
        }

        // Jogador
        GameObject player = null;
        try { player = GameObject.FindGameObjectWithTag(PlayerUtils.PlayerTag); }
        catch (UnityException) { /* tag inexistente */ }
        Check(player != null, $"Jogador com tag Player: \"{(player != null ? player.name : "")}\"",
            "Nenhum objeto com a tag Player (Lucas Lozano)");
        if (player != null)
        {
            bool canTrigger = player.GetComponentInChildren<CharacterController>() != null ||
                              player.GetComponentInChildren<Rigidbody>() != null;
            Check(canTrigger, "Jogador tem CharacterController ou Rigidbody (dispara triggers)",
                "Jogador sem CharacterController/Rigidbody: baterias, saída e perigos não vão disparar");
        }

        // Baterias
        var batteries = Object.FindObjectsByType<Battery>(FindObjectsSortMode.None);
        Check(batteries.Length == required, $"{batteries.Length} baterias na cena (necessárias: {required})",
            $"{batteries.Length} baterias na cena, mas o GameManager exige {required}");
        Check(batteries.All(b => b.GetComponent<Collider>() != null && b.GetComponent<Collider>().isTrigger),
            "Todas as baterias têm collider Is Trigger", "Alguma bateria está sem collider Is Trigger");
        int prefabInstances = batteries.Count(b => PrefabUtility.IsPartOfPrefabInstance(b.gameObject));
        Check(prefabInstances >= 2, $"{prefabInstances} baterias são instâncias de prefab (requisito 7)",
            "Menos de 2 baterias são instâncias de prefab (requisito 7)");
        Check(batteries.All(b => new SerializedObject(b).FindProperty("collectSound").objectReferenceValue != null),
            "Som de coleta configurado nas baterias",
            "Bateria sem Collect Sound (Gabriel Gama: requisito 9)", isWarning: true);

        // Porta / saída
        var doors = Object.FindObjectsByType<ExitDoor>(FindObjectsSortMode.None);
        Check(doors.Length >= 1, "Porta de saída (ExitDoor) presente", "Nenhuma ExitDoor na cena");
        foreach (var door in doors)
        {
            var so = new SerializedObject(door);
            bool hasAnimator = so.FindProperty("animator").objectReferenceValue != null;
            bool hasPanel = so.FindProperty("doorPanel").objectReferenceValue != null;
            Check(so.FindProperty("blockingCollider").objectReferenceValue != null,
                $"{door.name}: Blocking Collider ligado", $"{door.name}: Blocking Collider vazio (a porta não bloqueia)");
            Check(hasAnimator || hasPanel, $"{door.name}: abre por {(hasAnimator ? "Animator" : "código (Door Panel)")}",
                $"{door.name}: sem Animator e sem Door Panel (não vai abrir visualmente)");
            Check(hasAnimator, $"{door.name}: Animator ligado (requisito 8)",
                $"{door.name}: sem Animator; a porta abre por código. Animação do requisito 8 precisa estar em outro objeto (Gabriel Gama)",
                isWarning: true);
        }
        var exits = Object.FindObjectsByType<ExitZone>(FindObjectsSortMode.None);
        Check(exits.Length >= 1 && exits.All(e => e.GetComponent<Collider>().isTrigger),
            "ExitZone com trigger presente", "Falta ExitZone com collider Is Trigger (sem ela não há vitória)");

        // Perigos
        var hazards = Object.FindObjectsByType<HazardZone>(FindObjectsSortMode.None);
        Check(hazards.Length >= 1, $"{hazards.Length} HazardZone(s) na cena", "Nenhuma HazardZone (sem derrota)");
        Check(hazards.All(h => h.GetComponent<Collider>().isTrigger),
            "Todas as HazardZones usam trigger",
            "Há HazardZone sem Is Trigger: com CharacterController a derrota pode não disparar", isWarning: true);

        // Placa de pressão
        foreach (var plate in Object.FindObjectsByType<PressurePlate>(FindObjectsSortMode.None))
        {
            Check(plate.onPressed.GetPersistentEventCount() > 0,
                $"{plate.name}: On Pressed ligado", $"{plate.name}: On Pressed vazio (placa não faz nada)");
        }

        // Física (caixas)
        bool hasPushable = Object.FindObjectsByType<Rigidbody>(FindObjectsSortMode.None)
            .Any(rb => !rb.isKinematic && !rb.CompareTag(PlayerUtils.PlayerTag));
        Check(hasPushable, "Há caixa(s) com Rigidbody para empurrar", "Nenhuma caixa com Rigidbody (Heraldo: requisito 6)", isWarning: true);

        // UI
        Check(Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsSortMode.None).Length > 0,
            "EventSystem presente (botões funcionam)", "Sem EventSystem: botões de reiniciar não respondem (Gabriel Pereira)", isWarning: true);
        if (managers.Length > 0)
        {
            int listeners = managers[0].onWin.GetPersistentEventCount() + managers[0].onLose.GetPersistentEventCount();
            Check(listeners > 0, "Eventos de vitória/derrota ligados no Inspector",
                "onWin/onLose sem nada ligado no Inspector (ok se o HUD assina por código)", isWarning: true);
        }

        // Build Settings
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path)).ToList();
        Check(scenes.Contains(menuScene), $"Cena de menu \"{menuScene}\" está no Build Settings",
            $"Cena de menu \"{menuScene}\" não está no Build Settings (GoToMenu vai falhar)");
        string active = EditorSceneManager.GetActiveScene().name;
        Check(scenes.Contains(active), $"Cena atual \"{active}\" está no Build Settings",
            $"Cena atual \"{active}\" não está no Build Settings (RestartLevel vai falhar)");

        var sb = new StringBuilder();
        sb.AppendLine(problems.Count == 0 ? "Mecânicas OK para testar." : $"{problems.Count} problema(s) a corrigir.");
        if (problems.Count > 0) sb.AppendLine("\nPROBLEMAS:\n- " + string.Join("\n- ", problems));
        if (warnings.Count > 0) sb.AppendLine("\nAVISOS:\n- " + string.Join("\n- ", warnings));
        sb.AppendLine("\nOK:\n- " + string.Join("\n- ", ok));

        string report = sb.ToString();
        if (problems.Count > 0) Debug.LogWarning("[Robot Escape] " + report);
        else Debug.Log("[Robot Escape] " + report);
        EditorUtility.DisplayDialog("Robot Escape - Verificação", report, "OK");
    }
}
