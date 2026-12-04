using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using static FactoryBuilder;
using Object = UnityEngine.Object;

/// <summary>
/// Cria as cenas Fase2 e Fase3 do zero, juntando as partes de todo o grupo:
/// cenário e física (Heraldo, via FactoryBuilder), mecânicas (Gabriel Nogueira),
/// robô e câmera (Lucas Lozano), animação e sons (Gabriel Gama), HUD e pontuação (Gabriel Pereira).
///
/// Cada fase é descrita por uma lista de chamadas simples (Floor, Wall, Pit, BatteryAt...)
/// em BuildFase2 e BuildFase3, com coordenadas em metros: X para os lados, Z para o norte
/// (o robô começa no sul e a saída fica no norte). Rodar o menu de novo recria as cenas,
/// então dá para ajustar os números e reconstruir.
/// </summary>
public static class LevelBuilder
{
    private const string ScenesFolder = "Assets/Scenes";
    private const string Fase1Path = ScenesFolder + "/SampleScene.unity";
    private const string BatteryPrefabPath = "Assets/Prefabs/Battery.prefab";
    private const string MechanicsMaterials = "Assets/Materials";

    // GUIDs dos assets do Gabriel Gama (continuam valendo se alguém renomear os arquivos)
    private const string MusicGuid = "1d10bbd2ec0535e4793dac9ce5b2b0fa";
    private const string DoorControllerGuid = "35e6a88b3d0dd764885fbd37dfd1c0d0";
    private const string DoorSoundGuid = "68acfecc72fe13047ae007ef0f925258";

    private static readonly Color Red = new Color(1f, 0.22f, 0.1f);
    private static readonly Color Teal = new Color(0.2f, 0.95f, 1f);

    // Materiais das mecânicas: os mesmos da Fase 1
    private static Material gateMat, plateMat, doorMat, doorLightMat;

    // Materiais novos das Fases 2 e 3
    private static Material shockOnMat, shockWarnMat, shockOffMat, laserMat, beltMat, reactorMat, emTeal, fixedCrateMat;

    private static GameObject batteryPrefab, cratePrefab;
    private static RuntimeAnimatorController doorController;
    private static AudioClip doorSound;

    // Grupos da cena que está sendo montada
    private static Transform floors, walls, pits, decor, lights, signs, crates, mechanics, hazards;
    private static Vector3 hallMin, hallMax;
    private static int batteryCount, plateCount, crateCount, laserCount;

    // ==================================================================
    // MENU
    // ==================================================================

    [MenuItem("Robot Escape/Criar Fases 2 e 3 - Gabriel Pereira")]
    public static void BuildAll()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Robot Escape", "Saia do Play Mode antes de criar as fases.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        string previousScene = SceneManager.GetActiveScene().path;

        PrepareAssets();          // texturas, materiais e fonte da fábrica (FactoryBuilder)
        PrepareLevelAssets();     // mecânicas, prefabs, sons e materiais novos
        OptimizeMusicImport();    // música do menu em streaming: carrega sem travar
        AudioAndMenuSetup.FixDoorController();  // porta começa fechada
        ConfigureAntiAliasing();  // MSAA 4x: bordas finas (pontes, faixas, lasers) param de cintilar
        HUDSetup.RebuildPrefab(); // HUD com fase atual, pausa e botão PRÓXIMA FASE

        BuildLevel("Fase2", 4, 750, BuildFase2,
            new Color(0.1f, 0.08f, 0.06f), new Color(0.18f, 0.16f, 0.15f));
        BuildLevel("Fase3", 5, 1000, BuildFase3,
            new Color(0.04f, 0.07f, 0.085f), new Color(0.13f, 0.17f, 0.19f));

        AddScenesToBuildSettings();
        RefreshFase1();                    // HUD novo, áudio novo e luzes estáveis na Fase 1
        AudioAndMenuSetup.SetupMainMenu(); // música, painel de comandos e loading de 8 s

        if (!string.IsNullOrEmpty(previousScene))
            EditorSceneManager.OpenScene(previousScene);

        const string done = "Fases 2 e 3 criadas em Assets/Scenes e colocadas no Build Settings.\n\n" +
                            "A Fase 1 (SampleScene) também recebeu o HUD e o áudio novos,\n" +
                            "e o MainMenu ganhou a música, os comandos e o loading de 8 s.\n" +
                            "Teste pelo MainMenu: JOGAR > vencer > PRÓXIMA FASE.";
        Debug.Log("[Robot Escape] " + done);
        EditorUtility.DisplayDialog("Robot Escape", done, "OK");
    }

    // ==================================================================
    // FASE 2: LINHA DE MONTAGEM (30 x 56 m, 4 baterias)
    // Novidades: labirinto elétrico, piso que pisca, duas caixas, pontes mais estreitas
    // ==================================================================

    private static void BuildFase2()
    {
        // LAYOUT Fase2 BEGIN
        Hall(-15f, -10f, 15f, 46f);
        Spawn(0f, -7f);

        // Pisos (os fossos ficam nos vãos entre eles)
        Floor(-15f, -10f, 15f, 14.5f);
        Pit(-15f, 14.5f, 15f, 18.5f);
        Bridge(7.25f, 14.5f, 10.25f, 18.5f);
        Floor(-15f, 18.5f, 15f, 33f);
        Pit(-15f, 33f, 15f, 37f);
        Bridge(-1.25f, 33f, 1.25f, 37f);
        Floor(-15f, 37f, 15f, 46f);

        // Zona A: entrada
        FloorText("LINHA DE MONTAGEM", 0f, -3.5f, 9f, 1.2f, "laranja");
        FloorText("FASE 2", 0f, -5.4f, 3f, 0.7f, "branco");
        Conveyor(11.5f, -9f, 14f, 0f);
        Conveyor(-14f, -9f, -11.5f, -2f);
        Crate(-9.5f, -8.5f, 5f);
        CrateStack(9.5f, -8.5f, -8f);

        // Zona B: campo elétrico (labirinto). X = piso elétrico, . = livre. Linha de cima = norte
        DangerGrid(-15f, 14.5f, 2.5f,
            "XXXXXXXXX.XX",
            "X...X...X..X",
            "X.X...X...XX",
            "X.XXXXXXX.XX",
            "X.XXXXXXXXXX");
        FloorText("CAMPO ELÉTRICO", -11.25f, 0.8f, 4.6f, 0.6f, "vermelho");
        RedGlow(-11.25f, 8.25f);
        RedGlow(-1.25f, 5.75f);
        RedGlow(8.75f, 10.75f);
        BatteryAt(8.75f, 5.75f);

        // Zona D: corredor com piso que pisca (oeste). Ritmo fixo de 2 s:
        // as duas faixas das pontas ligam juntas e a do meio liga quando elas apagam.
        // Ande uma faixa por vez e espere nos vãos de 2,5 m entre elas
        Wall(-11.5f, 20f, -11f, 32.5f, 3f);
        LowWall(-15f, 32.5f, -11f, 33f);
        Blinker(-15f, 20.5f, -11.5f, 22.5f, 2f, 2f, 0f);
        Blinker(-15f, 25f, -11.5f, 27f, 2f, 2f, 2f);
        Blinker(-15f, 29.5f, -11.5f, 31f, 2f, 2f, 0f);
        BatteryAt(-13.25f, 31.75f);
        FloorText("PASSE NO CINZA", -13.25f, 19.95f, 3.2f, 0.45f, "amarelo");
        FloorText("PARE NOS VÃOS", -13.25f, 19.25f, 2.6f, 0.36f, "branco");

        // Zona D: bancada no meio, caixa laranja e cofre com portão (leste)
        Machine(-7f, 24f, 2.5f, 26.5f, 1.2f);
        PushCrate(-4f, 21f);
        Wall(9f, 25f, 9.5f, 32.5f, 1.5f);
        Wall(9f, 32.5f, 15f, 33f, 1.5f);
        PlateGate(5.5f, 30f, 9.5f, 24.5f, 15f, 25f);
        BatteryAt(12.25f, 29f);
        FloorText("CAIXA NA PLACA", 5.5f, 28.2f, 3.4f, 0.42f, "branco");
        Crate(-9.6f, 31.6f, -6f);   // fixo, longe do caminho do cofre

        // Zona E: ponte estreita com um trecho que pisca
        Blinker(-1.25f, 34.25f, 1.25f, 35.75f, 1.2f, 2.0f, 0.5f);

        // Zona F: corredor de alta tensão com a segunda caixa (faixa livre de 4,5 m)
        Wall(-9.5f, 39.5f, -9f, 46f, 1.5f);
        PlateGate(-5.5f, 43f, -15f, 39f, -9.5f, 39.5f);
        BatteryAt(-12.25f, 43f);
        Danger(-9f, 39.5f, -4f, 40.75f);
        Danger(-1.5f, 39.5f, 12f, 40.75f);
        Danger(-9f, 45.25f, -2f, 46f);
        Danger(2f, 45.25f, 12f, 46f);
        PushCrate(12.75f, 43f);
        FloorText("EMPURRE PELO CORREDOR", 3.5f, 38.2f, 5.5f, 0.5f, "branco");
        // LAYOUT Fase2 END
    }

    // ==================================================================
    // FASE 3: NÚCLEO DO REATOR (40 x 72 m, 5 baterias)
    // Novidades: lasers que varrem a sala, reator cercado de piso elétrico,
    // caixas em sequência (uma placa libera a outra caixa) e onda de pulsos
    // ==================================================================

    private static void BuildFase3()
    {
        // LAYOUT Fase3 BEGIN
        Hall(-20f, -10f, 20f, 62f);
        Spawn(0f, -7f);

        Floor(-20f, -10f, 20f, 16f);
        Pit(-20f, 16f, 20f, 20f);
        Bridge(-14f, 16f, -12f, 20f);
        Bridge(12f, 16f, 14f, 20f);
        Floor(-20f, 20f, 20f, 40f);
        Pit(-20f, 40f, 20f, 44f);
        Bridge(-1f, 40f, 1f, 44f);
        Floor(-20f, 44f, 20f, 62f);

        // Zona A: entrada
        FloorText("NÚCLEO DO REATOR", 0f, -3.5f, 9f, 1.2f, "laranja");
        FloorText("FASE 3", 0f, -5.4f, 3f, 0.7f, "branco");
        Crate(-17.5f, -8.3f, 0f);
        CrateStack(-15.7f, -8.3f, 7f);
        Crate(17.5f, -8.3f, -5f);
        Conveyor(14.5f, -6f, 17f, -1f);

        // Zona B: sala dos lasers (cercas que varrem de parede a parede)
        Laser(-19.5f, 2f, 6f, 39f, 9f, 0f);
        Laser(19.5f, 9f, 13f, -39f, 7f, 0.3f);
        BatteryAt(-9f, 11f);
        FloorText("CUIDADO: LASER", 0f, 0.8f, 4.5f, 0.6f, "vermelho");

        // Zona C: ponte oeste com trecho elétrico, ponte leste estreita
        Blinker(-14f, 17.25f, -12f, 18.75f, 1.0f, 1.6f, 0f);

        // Zona D: o reator no centro guarda uma bateria. Um anel elétrico gira em volta dele
        // (sul, leste, norte, oeste): espere o lado da sua frente apagar, entre, pegue e saia
        Reactor(0f, 30f);
        Blinker(-6.5f, 24.5f, 6.5f, 27f, 1.6f, 2.4f, 0f);    // sul
        Blinker(4f, 27f, 6.5f, 33f, 1.6f, 2.4f, -1f);        // leste
        Blinker(-6.5f, 33f, 6.5f, 35.5f, 1.6f, 2.4f, -2f);   // norte
        Blinker(-6.5f, 27f, -4f, 33f, 1.6f, 2.4f, -3f);      // oeste
        BatteryAt(-2.75f, 30f);

        // Zona D oeste: caixa A na placa A abre a jaula (caixa B + bateria)
        PushCrate(-11f, 22.5f);
        LowWall(-11.5f, 26.5f, -7f, 27f);
        Wall(-15.5f, 29.5f, -15f, 32.5f, 1.5f);
        Wall(-15.5f, 36.5f, -15f, 38.5f, 1.5f);
        Wall(-20f, 29.5f, -15.5f, 30f, 1.5f);
        Wall(-20f, 38f, -15.5f, 38.5f, 1.5f);
        PlateGate(-8.5f, 30.5f, -15.5f, 32.5f, -15f, 36.5f);
        PushCrate(-17.5f, 34.5f);
        BatteryAt(-18.75f, 31.5f);
        FloorText("JAULA", -17.75f, 37.2f, 2.4f, 0.5f, "amarelo");

        // Zona D leste: caixa B na placa B abre o cofre
        Wall(14.5f, 22f, 15f, 24f, 1.5f);
        Wall(14.5f, 28f, 15f, 30.5f, 1.5f);
        Wall(15f, 21.5f, 20f, 22f, 1.5f);
        Wall(15f, 30f, 20f, 30.5f, 1.5f);
        PlateGate(2.5f, 37.5f, 14.5f, 24f, 15f, 28f);
        BatteryAt(17.5f, 26f);
        Machine(8f, 22f, 11f, 24f, 1.4f);

        // Zona E: ponte com laser passando por cima
        Laser(-7f, 40f, 44f, 14f, 4.5f, 0f);

        // Zona F: campo de pulsos. Quatro faixas coladas: a onda vai para o norte, volta para o sul
        // e para por alguns segundos. Atravesse (ou volte) durante a pausa
        PulseWave(-20f, 20f, 46f, 2f, 4, 0.55f, 0.9f, 3.2f);
        BatteryAt(4f, 51f);
        FloorText("A ONDA VAI E VOLTA", 0f, 45.35f, 4.2f, 0.5f, "amarelo");
        FloorText("ATRAVESSE QUANDO ELA PARAR", 0f, 44.62f, 4.6f, 0.36f, "branco");

        // Zona G: último laser na frente da saída
        Laser(19.5f, 57f, 60f, -39f, 8f, 0.5f);
        // LAYOUT Fase3 END
    }

    // ==================================================================
    // MONTAGEM DE UMA CENA
    // ==================================================================

    private static void BuildLevel(string sceneName, int batteries, int winBonus, Action layout,
        Color fogColor, Color ambient)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        batteryCount = plateCount = crateCount = laserCount = 0;

        // Câmera e luz do sol (o SetupEnvironment ajusta as duas depois)
        CreateCamera();
        var sun = new GameObject("Directional Light").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        CreateGameManager(batteries, winBonus);

        // Grupos (mesma organização da Fase 1)
        var scenery = new GameObject($"Cenario ({sceneName})").transform;
        floors = Group("Pisos", scenery);
        pits = Group("Fossos", scenery);
        walls = Group("Paredes", scenery);
        decor = Group("Decoracao", scenery);
        crates = Group("Caixas", scenery);
        signs = Group("Placas e Sinalizacao", scenery);
        lights = Group("Iluminacao", scenery);
        mechanics = new GameObject($"Mecanicas ({sceneName})").transform;
        hazards = Group("Perigos", mechanics);

        layout();
        AudioAndMenuSetup.SetupLevelAudio();   // ambiente de máquinas baixo + sons do robô

        KillZone();
        AutoLights();
        SetupEnvironment();   // FactoryBuilder: neblina, luz ambiente, câmera e pós-processamento
        RenderSettings.fogColor = fogColor;
        RenderSettings.ambientLight = ambient;
        SetupRobotVisual();   // FactoryBuilder: visual do robô no Player
        SetupBatteryGlow();   // FactoryBuilder: brilho verde nas baterias
        HUDSetup.InstallInActiveScene();

        if (batteryCount != batteries)
            Debug.LogWarning($"[Robot Escape] {sceneName}: {batteryCount} baterias na cena, mas o GameManager pede {batteries}.");

        EditorSceneManager.SaveScene(scene, $"{ScenesFolder}/{sceneName}.unity");
        Debug.Log($"[Robot Escape] {sceneName} criada: {batteryCount} baterias, {plateCount} placas, {laserCount} lasers.");
    }

    private static void CreateCamera()
    {
        var go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        var cam = go.AddComponent<Camera>();
        cam.fieldOfView = 60f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 200f;
        go.AddComponent<AudioListener>();
        cam.GetUniversalAdditionalCameraData();
        go.AddComponent<CameraFollow>(); // Lucas Lozano: segue o robô com offset (0, 6, -8)
    }

    private static void CreateGameManager(int batteries, int winBonus)
    {
        var gm = new GameObject("GameManager").AddComponent<GameManager>();
        var so = new SerializedObject(gm);
        so.FindProperty("batteriesRequired").intValue = batteries;
        so.FindProperty("winBonus").intValue = winBonus;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Robô igual ao da Fase 1 (mesmos valores do PlayerSetup do Lucas Lozano)
    private static void Spawn(float x, float z)
    {
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(x, 1.1f, z);

        var body = player.AddComponent<Rigidbody>();
        body.mass = 2f;
        body.useGravity = true;
        body.isKinematic = false;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        player.AddComponent<PlayerMovement>();

        var cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = player.transform.position + new Vector3(0f, 6f, -8f);
            cam.transform.LookAt(player.transform.position);
        }
    }

    // Buraco: abaixo da fase inteira (igual à KillZone do Gabriel Nogueira)
    private static void KillZone()
    {
        var kill = new GameObject("KillZone (abaixo da fase)");
        kill.transform.SetParent(mechanics, false);
        kill.transform.localPosition = new Vector3(0f, -5f, (hallMin.z + hallMax.z) * 0.5f);
        var box = kill.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(300f, 2f, 300f);
        SetHazard(kill.AddComponent<HazardZone>(), HazardZone.HazardType.Pit, "");
    }

    // ==================================================================
    // PEÇAS DO CENÁRIO
    // ==================================================================

    // Galpão: paredes externas, parede norte com a porta de saída e a sala de saída atrás dela
    private static void Hall(float x0, float z0, float x1, float zn)
    {
        hallMin = new Vector3(x0, 0f, z0);
        hallMax = new Vector3(x1, 9f, zn);

        BoxMM("Parede Oeste", walls, new Vector3(x0 - 1f, -9.5f, z0 - 0.6f), new Vector3(x0, 9f, zn + 0.6f), wallMat);
        BoxMM("Parede Leste", walls, new Vector3(x1, -9.5f, z0 - 0.6f), new Vector3(x1 + 1f, 9f, zn + 0.6f), wallMat);

        // Mureta baixa ao sul: a câmera fica atrás do robô e enxerga por cima
        BoxMM("Mureta Sul", walls, new Vector3(x0 - 1f, -0.5f, z0 - 0.6f), new Vector3(x1 + 1f, 1.2f, z0), wallMat);
        BoxMM("Faixa da Mureta", walls, new Vector3(x0 - 1f, 1.2f, z0 - 0.6f), new Vector3(x1 + 1f, 1.26f, z0), hazardMat, false);

        // Parede norte com vão de 3 m em x = 0 (onde fica a porta)
        BoxMM("Parede Norte Oeste", walls, new Vector3(x0, 0f, zn), new Vector3(-1.5f, 9f, zn + 0.6f), wallMat);
        BoxMM("Parede Norte Leste", walls, new Vector3(1.5f, 0f, zn), new Vector3(x1, 9f, zn + 0.6f), wallMat);
        BoxMM("Verga da Porta", walls, new Vector3(-1.5f, 4f, zn), new Vector3(1.5f, 9f, zn + 0.6f), wallMat);
        BoxMM("Batente E", walls, new Vector3(-1.8f, 0f, zn - 0.07f), new Vector3(-1.5f, 4.3f, zn), hazardMat, false);
        BoxMM("Batente D", walls, new Vector3(1.5f, 0f, zn - 0.07f), new Vector3(1.8f, 4.3f, zn), hazardMat, false);
        BoxMM("Batente Topo", walls, new Vector3(-1.8f, 4f, zn - 0.07f), new Vector3(1.8f, 4.3f, zn), hazardMat, false);

        // Rodapé listrado e faixas de luz laranja
        BoxMM("Rodape Oeste", walls, new Vector3(x0, 0f, z0), new Vector3(x0 + 0.05f, 0.8f, zn), hazardMat, false);
        BoxMM("Rodape Leste", walls, new Vector3(x1 - 0.05f, 0f, z0), new Vector3(x1, 0.8f, zn), hazardMat, false);
        BoxMM("Luz Linear Oeste", walls, new Vector3(x0, 2.6f, z0), new Vector3(x0 + 0.08f, 2.72f, zn), emOrange, false, true, false);
        BoxMM("Luz Linear Leste", walls, new Vector3(x1 - 0.08f, 2.6f, z0), new Vector3(x1, 2.72f, zn), emOrange, false, true, false);
        BoxMM("Luz Linear Norte E", walls, new Vector3(x0, 6.2f, zn - 0.08f), new Vector3(-1.8f, 6.32f, zn), emOrange, false, true, false);
        BoxMM("Luz Linear Norte D", walls, new Vector3(1.8f, 6.2f, zn - 0.08f), new Vector3(x1, 6.32f, zn), emOrange, false, true, false);

        // Canos ao longo das paredes laterais
        float length = zn - z0;
        float midZ = (z0 + zn) * 0.5f;
        Cylinder("Cano Oeste", decor, new Vector3(x0 + 0.45f, 4.3f, midZ), 0.22f, length, new Vector3(90f, 0f, 0f), steelMat, false);
        Cylinder("Cano Oeste Fino", decor, new Vector3(x0 + 0.35f, 5.1f, midZ), 0.14f, length, new Vector3(90f, 0f, 0f), paintedMat, false);
        Cylinder("Cano Leste", decor, new Vector3(x1 - 0.5f, 4.7f, midZ), 0.35f, length, new Vector3(90f, 0f, 0f), steelMat, false);
        Cylinder("Cano Leste Fino", decor, new Vector3(x1 - 0.35f, 3.7f, midZ), 0.16f, length, new Vector3(90f, 0f, 0f), paintedMat, false);

        // Placa SAÍDA sobre a porta
        BoxMM("Placa SAIDA", signs, new Vector3(-1.5f, 4.55f, zn - 0.15f), new Vector3(1.5f, 5.35f, zn), emGreen, false, true, false);
        Text3D("Texto SAIDA", signs, "SAÍDA", new Vector3(0f, 4.95f, zn - 0.17f), Vector3.zero, new Vector2(2.8f, 0.7f),
            new Color(0.04f, 0.12f, 0.06f));

        // Sala de saída iluminada (o piso começa embaixo da parede para o vão da porta ter chão)
        BoxMM("Piso da Saida", floors, new Vector3(-4f, -0.5f, zn), new Vector3(4f, 0f, zn + 8.75f), floorMat);
        BoxMM("Saida Parede O", walls, new Vector3(-5f, 0f, zn + 0.6f), new Vector3(-4f, 6f, zn + 8.75f), wallMat);
        BoxMM("Saida Parede L", walls, new Vector3(4f, 0f, zn + 0.6f), new Vector3(5f, 6f, zn + 8.75f), wallMat);
        BoxMM("Saida Fundo", walls, new Vector3(-5f, 0f, zn + 8.75f), new Vector3(5f, 6f, zn + 9.35f), wallMat);
        BoxMM("Luz Externa", walls, new Vector3(-3.5f, 0.3f, zn + 8.65f), new Vector3(3.5f, 5.2f, zn + 8.75f), emExit, false, true, false);
        Text3D("Chao SAIDA", signs, "SAÍDA", new Vector3(0f, 0.015f, zn + 3.65f), new Vector3(90f, 0f, 0f),
            new Vector2(3f, 0.8f), new Color(0.3f, 1f, 0.5f, 0.95f));
        AddLight("Luz Sala Saida", lights, LightType.Point, new Vector3(0f, 4f, zn + 5.65f), Vector3.zero,
            new Color(0.8f, 1f, 0.85f), 25f, 6.5f);
        AddLight("Facho da Saida", lights, LightType.Spot, new Vector3(0f, 3.6f, zn + 8.35f), new Vector3(12f, 180f, 0f),
            new Color(0.85f, 0.95f, 1f), 80f, 24f, 45f, true);

        ExitDoorAt(0f, zn + 0.15f);
    }

    private static void Floor(float x0, float z0, float x1, float z1)
    {
        BoxMM("Piso", floors, new Vector3(x0, -0.5f, z0), new Vector3(x1, 0f, z1), floorMat);
    }

    // Fosso de parede a parede: paredes internas, fundo escuro com brilho vermelho e bordas listradas
    private static void Pit(float x0, float z0, float x1, float z1)
    {
        float midZ = (z0 + z1) * 0.5f;
        BoxMM("Parede Sul do Fosso", pits, new Vector3(x0, -9f, z0 - 0.5f), new Vector3(x1, -0.5f, z0), wallMat);
        BoxMM("Parede Norte do Fosso", pits, new Vector3(x0, -9f, z1), new Vector3(x1, -0.5f, z1 + 0.5f), wallMat);
        BoxMM("Fundo do Fosso", pits, new Vector3(x0, -9.5f, z0 - 0.5f), new Vector3(x1, -9f, z1 + 0.5f), pitMat);
        BoxMM("Brilho do Fosso", pits, new Vector3(x0 + 0.5f, -8.95f, midZ - 0.1f), new Vector3(x1 - 0.5f, -8.85f, midZ + 0.1f),
            emRed, false, true, false);
        Decal("Borda Sul", pits, x0, x1, z0 - 0.45f, z0, hazardMat);
        Decal("Borda Norte", pits, x0, x1, z1, z1 + 0.45f, hazardMat);

        // Luzes estáveis (a que piscava fazia as pontes parecerem apagar)
        int count = Mathf.Max(2, Mathf.RoundToInt((x1 - x0) / 10f));
        for (int i = 0; i < count; i++)
        {
            float x = Mathf.Lerp(x0 + 4f, x1 - 4f, i / (float)(count - 1));
            AddLight("Luz do Fosso", lights, LightType.Point, new Vector3(x, -5f, midZ), Vector3.zero, Red, 30f, 9f);
        }
    }

    // Ponte de grade sobre o fosso (a largura define a dificuldade)
    private static void Bridge(float x0, float z0, float x1, float z1)
    {
        BoxMM("Ponte (grade)", floors, new Vector3(x0, -0.3f, z0), new Vector3(x1, 0f, z1), grateMat);
        BoxMM("Viga da Ponte E", floors, new Vector3(x0, -0.9f, z0 - 0.4f), new Vector3(x0 + 0.3f, -0.3f, z1 + 0.4f), steelMat, false);
        BoxMM("Viga da Ponte D", floors, new Vector3(x1 - 0.3f, -0.9f, z0 - 0.4f), new Vector3(x1, -0.3f, z1 + 0.4f), steelMat, false);
        Decal("Borda da Ponte E", floors, x0, x0 + 0.25f, z0, z1, hazardMat);
        Decal("Borda da Ponte D", floors, x1 - 0.25f, x1, z0, z1, hazardMat);

        // Luz fixa sobre a ponte: a travessia fica sempre bem iluminada
        AddLight("Luz da Ponte", lights, LightType.Point, new Vector3((x0 + x1) * 0.5f, 3.2f, (z0 + z1) * 0.5f), Vector3.zero,
            WarmWhite, 7f, 6.5f);
    }

    private static void Wall(float x0, float z0, float x1, float z1, float height)
    {
        BoxMM("Parede", walls, new Vector3(x0, 0f, z0), new Vector3(x1, height, z1), wallMat);
        BoxMM("Topo Listrado", walls, new Vector3(x0, height, z0), new Vector3(x1, height + 0.06f, z1), hazardMat, false);
    }

    // Mureta de 1.2 m: segura o robô e as caixas, mas não tapa a câmera
    private static void LowWall(float x0, float z0, float x1, float z1)
    {
        Wall(x0, z0, x1, z1, 1.2f);
    }

    // Máquina/bancada sólida com faixa laranja e painel aceso
    private static void Machine(float x0, float z0, float x1, float z1, float height)
    {
        float midX = (x0 + x1) * 0.5f;
        BoxMM("Maquina", decor, new Vector3(x0, 0f, z0), new Vector3(x1, height, z1), steelMat);
        BoxMM("Faixa da Maquina", decor, new Vector3(x0, height, z0), new Vector3(x1, height + 0.08f, z1), paintedMat, false);
        BoxMM("Painel", decor, new Vector3(midX - 0.6f, height * 0.45f, z0 - 0.03f), new Vector3(midX + 0.6f, height * 0.45f + 0.25f, z0),
            emGreen, false, true, false);
    }

    // Esteira transportadora (sólida) com carga em cima
    private static void Conveyor(float x0, float z0, float x1, float z1)
    {
        bool alongZ = (z1 - z0) >= (x1 - x0);
        BoxMM("Esteira", decor, new Vector3(x0, 0f, z0), new Vector3(x1, 0.75f, z1), steelMat);
        BoxMM("Lona da Esteira", decor, new Vector3(x0 + 0.1f, 0.75f, z0 + 0.1f), new Vector3(x1 - 0.1f, 0.85f, z1 - 0.1f), beltMat, false);

        float length = alongZ ? z1 - z0 : x1 - x0;
        int boxes = Mathf.Max(1, Mathf.FloorToInt(length / 2.6f));
        for (int i = 0; i < boxes; i++)
        {
            float t = (i + 0.5f) / boxes;
            var center = alongZ
                ? new Vector3((x0 + x1) * 0.5f, 1.2f, Mathf.Lerp(z0, z1, t))
                : new Vector3(Mathf.Lerp(x0, x1, t), 1.2f, (z0 + z1) * 0.5f);
            Box("Carga", decor, center, Vector3.one * 0.7f, crateMat, true, true, true);
        }
    }

    // Núcleo do reator: cilindro brilhante ciano (sólido) com base de aço, no meio do anel elétrico
    private static void Reactor(float x, float z)
    {
        Cylinder("Base do Reator", decor, new Vector3(x, 0.15f, z), 1.8f, 0.3f, Vector3.zero, steelMat, false);
        Cylinder("Nucleo do Reator", decor, new Vector3(x, 1.6f, z), 1.4f, 3.2f, Vector3.zero, reactorMat, true);
        Cylinder("Anel Inferior", decor, new Vector3(x, 0.9f, z), 1.55f, 0.14f, Vector3.zero, steelMat, false);
        Cylinder("Anel Superior", decor, new Vector3(x, 2.5f, z), 1.55f, 0.14f, Vector3.zero, steelMat, false);
        var core = AddLight("Luz do Reator", lights, LightType.Point, new Vector3(x, 3.8f, z), Vector3.zero, Teal, 18f, 12f);
        Pulse(core, 0.5f, 0.3f, false);
        FloorText("NÚCLEO DO REATOR", x, z - 6.6f, 4.2f, 0.5f, "ciano");
        FloorText("O ANEL GIRA: ENTRE PELO LADO APAGADO", x, z - 7.4f, 6.2f, 0.36f, "branco");
    }

    private static void FloorText(string text, float x, float z, float width, float height, string color)
    {
        Color c = color switch
        {
            "laranja" => new Color(Orange.r, Orange.g, Orange.b, 0.9f),
            "vermelho" => new Color(1f, 0.25f, 0.2f, 0.95f),
            "amarelo" => new Color(0.95f, 0.75f, 0.15f, 0.9f),
            "ciano" => new Color(0.4f, 0.95f, 1f, 0.9f),
            _ => new Color(1f, 1f, 1f, 0.8f),
        };
        Text3D("Chao " + text, signs, text, new Vector3(x, 0.015f, z), new Vector3(90f, 0f, 0f), new Vector2(width, height), c);
    }

    // Caixote de decoração: FIXO (sem Rigidbody), azul com cintas de aço e topo listrado como as
    // paredes, para o jogador não confundir com as caixas que se movem (madeira e laranja)
    private static void Crate(float x, float z, float rotationY)
    {
        FixedCrate(new Vector3(x, 0.8f, z), rotationY);
    }

    private static void CrateStack(float x, float z, float rotationY)
    {
        FixedCrate(new Vector3(x, 0.8f, z), rotationY);
        FixedCrate(new Vector3(x, 2.4f, z), rotationY + 12f);
    }

    private static void FixedCrate(Vector3 position, float rotationY)
    {
        var root = Box($"Caixa Fixa (cenario) {++crateCount}", crates, position, Vector3.one * 1.6f, fixedCrateMat, true, true, true);
        root.transform.localEulerAngles = new Vector3(0f, rotationY, 0f);
        // Duas cintas de aço em volta e o topo listrado (só visual)
        foreach (float offset in new[] { -0.45f, 0.45f })
        {
            var strap = Box("Cinta", root.transform, Vector3.zero, new Vector3(1.64f, 1.64f, 0.14f), steelMat, false, true, false);
            strap.transform.localPosition = new Vector3(0f, 0f, offset);
        }
        var top = Box("Topo Listrado", root.transform, Vector3.zero, new Vector3(1.6f, 0.04f, 1.6f), hazardMat, false, true, false);
        top.transform.localPosition = new Vector3(0f, 0.82f, 0f);
    }

    // Caixa laranja do desafio: a mesma do prefab, com o material de destaque da Fase 1
    private static void PushCrate(float x, float z)
    {
        var crate = PlaceCrate("Caixa (empurre até a placa)", new Vector3(x, 0.8f, z), 0f);
        crate.transform.SetParent(mechanics, true);
        var renderer = crate.GetComponent<MeshRenderer>();
        if (renderer != null) renderer.sharedMaterial = cratePushMat;

        // Não gira nem tomba e para logo depois do empurrão: fica fácil levar em linha reta
        var body = crate.GetComponent<Rigidbody>();
        if (body != null)
        {
            body.constraints = RigidbodyConstraints.FreezeRotation;
            body.linearDamping = 3f;
        }
    }

    private static GameObject PlaceCrate(string name, Vector3 position, float rotationY)
    {
        var crate = (GameObject)PrefabUtility.InstantiatePrefab(cratePrefab, crates);
        crate.name = $"{name} {++crateCount}";
        crate.transform.localPosition = position;
        crate.transform.localEulerAngles = new Vector3(0f, rotationY, 0f);
        return crate;
    }

    private static void RedGlow(float x, float z)
    {
        var glow = AddLight("Brilho do Perigo", lights, LightType.Point, new Vector3(x, 2.2f, z), Vector3.zero, Red, 10f, 7f);
        Pulse(glow, 1.1f, 0.6f, false);
    }

    // ==================================================================
    // MECÂNICAS (componentes do Gabriel Nogueira, montados como na Fase 1)
    // ==================================================================

    private static void BatteryAt(float x, float z)
    {
        var battery = (GameObject)PrefabUtility.InstantiatePrefab(batteryPrefab, mechanics);
        battery.name = $"Battery {++batteryCount}";
        battery.transform.localPosition = new Vector3(x, 1f, z);
    }

    // Placa de pressão + portão que afunda no chão. A placa trava apertada (stayPressed):
    // depois de ativada, o portão não fecha mais, então o robô nunca fica preso no cofre
    private static void PlateGate(float plateX, float plateZ, float gateX0, float gateZ0, float gateX1, float gateZ1)
    {
        int id = ++plateCount;

        var plate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        plate.name = $"PressurePlate {id}";
        plate.transform.SetParent(mechanics, false);
        plate.transform.localPosition = new Vector3(plateX, 0.05f, plateZ);
        plate.transform.localScale = new Vector3(1.5f, 0.1f, 1.5f);
        plate.GetComponent<MeshRenderer>().sharedMaterial = plateMat;
        var trigger = plate.GetComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(1f, 10f, 1f);   // 1 m de altura no mundo: detecta a caixa em cima
        trigger.center = new Vector3(0f, 5f, 0f);
        var pressurePlate = plate.AddComponent<PressurePlate>();
        var plateSo = new SerializedObject(pressurePlate);
        plateSo.FindProperty("stayPressed").boolValue = true;
        plateSo.ApplyModifiedPropertiesWithoutUndo();

        // Moldura listrada em volta da placa
        Decal("Moldura Placa S", signs, plateX - 0.95f, plateX + 0.95f, plateZ - 0.95f, plateZ - 0.78f, hazardMat);
        Decal("Moldura Placa N", signs, plateX - 0.95f, plateX + 0.95f, plateZ + 0.78f, plateZ + 0.95f, hazardMat);
        Decal("Moldura Placa O", signs, plateX - 0.95f, plateX - 0.78f, plateZ - 0.78f, plateZ + 0.78f, hazardMat);
        Decal("Moldura Placa L", signs, plateX + 0.78f, plateX + 0.95f, plateZ - 0.78f, plateZ + 0.78f, hazardMat);

        var gateObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        gateObj.name = $"Gate {id} (abre com a placa)";
        gateObj.transform.SetParent(mechanics, false);
        gateObj.transform.localPosition = new Vector3((gateX0 + gateX1) * 0.5f, 0.8f, (gateZ0 + gateZ1) * 0.5f);
        gateObj.transform.localScale = new Vector3(Mathf.Abs(gateX1 - gateX0), 1.6f, Mathf.Abs(gateZ1 - gateZ0));
        gateObj.GetComponent<MeshRenderer>().sharedMaterial = gateMat;
        var gate = gateObj.AddComponent<MovingGate>();
        var gateSo = new SerializedObject(gate);
        gateSo.FindProperty("openOffset").vector3Value = new Vector3(0f, -1.75f, 0f);
        gateSo.FindProperty("speed").floatValue = 2f;
        gateSo.ApplyModifiedPropertiesWithoutUndo();

        UnityEventTools.AddPersistentListener(pressurePlate.onPressed, new UnityAction(gate.Open));
        UnityEventTools.AddPersistentListener(pressurePlate.onReleased, new UnityAction(gate.Close));
    }

    // Piso elétrico fixo (mesma ideia da DangerArea da Fase 1)
    private static void Danger(float x0, float z0, float x1, float z1)
    {
        var tile = HazardTile("Piso Eletrico", x0, z0, x1, z1, shockOnMat, true);
        SetHazard(tile.AddComponent<HazardZone>(), HazardZone.HazardType.DangerArea, "O robô pisou no piso eletrificado!");
    }

    // Grade de pisos elétricos desenhada com texto: cada linha é uma faixa de 'cell' metros,
    // a primeira linha é a mais ao norte. Blocos 'X' vizinhos na mesma linha viram uma peça só
    private static void DangerGrid(float x0, float zTop, float cell, params string[] rows)
    {
        for (int r = 0; r < rows.Length; r++)
        {
            float z1 = zTop - r * cell;
            float z0 = z1 - cell;
            string row = rows[r];
            int c = 0;
            while (c < row.Length)
            {
                if (row[c] != 'X') { c++; continue; }
                int start = c;
                while (c < row.Length && row[c] == 'X') c++;
                Danger(x0 + start * cell, z0, x0 + c * cell, z1);
            }
        }
    }

    // Piso que liga e desliga (HazardZone + HazardBlinker). Luzes vermelhas acendem junto
    // Onda de pisos que vai e volta: 'rows' faixas coladas a partir de z0 (sul para norte).
    // A faixa i liga em i*step (indo) e de novo em (2*(rows-1)-i)*step (voltando);
    // depois todas ficam apagadas por 'rest' segundos, a janela para atravessar
    private static void PulseWave(float x0, float x1, float z0, float rowDepth, int rows, float step, float onTime, float rest)
    {
        float cycle = 2f * (rows - 1) * step + onTime + rest;
        for (int i = 0; i < rows; i++)
        {
            float back = 2f * (rows - 1 - i) * step;   // a volta, contada a partir da ida
            float z = z0 + i * rowDepth;
            if (back > 0f) Blinker(x0, z, x1, z + rowDepth, onTime, cycle - onTime, -i * step, back);
            else Blinker(x0, z, x1, z + rowDepth, onTime, cycle - onTime, -i * step);
        }
    }

    private static void Blinker(float x0, float z0, float x1, float z1, float onTime, float offTime, float phase,
        params float[] extraPulses)
    {
        var tile = HazardTile("Piso Eletrico (pisca)", x0, z0, x1, z1, shockOffMat, false);
        SetHazard(tile.AddComponent<HazardZone>(), HazardZone.HazardType.DangerArea, "O piso eletrificado ligou embaixo do robô!");

        // Uma luz a cada ~9 m ao longo do lado maior
        bool alongX = (x1 - x0) >= (z1 - z0);
        float length = alongX ? x1 - x0 : z1 - z0;
        int count = Mathf.Clamp(Mathf.RoundToInt(length / 9f), 1, 5);
        var glows = new List<Light>();
        for (int i = 0; i < count; i++)
        {
            float t = (i + 0.5f) / count;
            var position = alongX
                ? new Vector3(Mathf.Lerp(x0, x1, t), 1.4f, (z0 + z1) * 0.5f)
                : new Vector3((x0 + x1) * 0.5f, 1.4f, Mathf.Lerp(z0, z1, t));
            glows.Add(AddLight("Brilho", tile.transform, LightType.Point, tile.transform.InverseTransformPoint(position),
                Vector3.zero, Red, 7f, 5f));
        }

        var blinker = tile.AddComponent<HazardBlinker>();
        var so = new SerializedObject(blinker);
        so.FindProperty("onTime").floatValue = onTime;
        so.FindProperty("offTime").floatValue = offTime;
        so.FindProperty("phaseOffset").floatValue = phase;
        var extra = so.FindProperty("extraPulses");
        extra.arraySize = extraPulses.Length;
        for (int i = 0; i < extraPulses.Length; i++) extra.GetArrayElementAtIndex(i).floatValue = extraPulses[i];
        so.FindProperty("onMaterial").objectReferenceValue = shockOnMat;
        so.FindProperty("warningMaterial").objectReferenceValue = shockWarnMat;
        so.FindProperty("offMaterial").objectReferenceValue = shockOffMat;
        var renderers = so.FindProperty("renderers");
        renderers.arraySize = 1;
        renderers.GetArrayElementAtIndex(0).objectReferenceValue = tile.GetComponent<MeshRenderer>();
        var glowProp = so.FindProperty("glows");
        glowProp.arraySize = glows.Count;
        for (int i = 0; i < glows.Count; i++) glowProp.GetArrayElementAtIndex(i).objectReferenceValue = glows[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Piso fino com trigger um pouco menor que o desenho (perdoa encostar na beirada)
    private static GameObject HazardTile(string name, float x0, float z0, float x1, float z1, Material material, bool isStatic)
    {
        var size = new Vector3(Mathf.Abs(x1 - x0), 0.06f, Mathf.Abs(z1 - z0));
        var center = new Vector3((x0 + x1) * 0.5f, 0.03f, (z0 + z1) * 0.5f);
        var tile = Box(name, hazards, center, size, material, false, isStatic, false);

        var trigger = tile.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(Mathf.Max(0.2f, size.x - 0.3f), 1.2f, Mathf.Max(0.2f, size.z - 0.3f));
        trigger.center = new Vector3(0f, 0.6f, 0f);
        return tile;
    }

    // Cerca de laser comprida no eixo Z que varre a sala no eixo X (HazardZone + HazardMover)
    private static void Laser(float x, float z0, float z1, float travelX, float period, float phase)
    {
        float length = z1 - z0;
        var root = new GameObject($"Laser {++laserCount}");
        root.transform.SetParent(hazards, false);
        root.transform.localPosition = new Vector3(x, 0f, (z0 + z1) * 0.5f);

        var body = root.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        var trigger = root.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(0.5f, 2f, length);
        trigger.center = new Vector3(0f, 1f, 0f);
        SetHazard(root.AddComponent<HazardZone>(), HazardZone.HazardType.DangerArea, "O robô foi atingido pelo laser!");

        var mover = root.AddComponent<HazardMover>();
        var so = new SerializedObject(mover);
        so.FindProperty("travel").vector3Value = new Vector3(travelX, 0f, 0f);
        so.FindProperty("period").floatValue = period;
        so.FindProperty("phase").floatValue = phase;
        so.ApplyModifiedPropertiesWithoutUndo();

        // Visual (sem colisores e sem "static": tudo se move junto)
        float half = length * 0.5f;
        MovingPart("Poste Sul", root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.8f, -half), new Vector3(0.36f, 0.8f, 0.36f), steelMat);
        MovingPart("Poste Norte", root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.8f, half), new Vector3(0.36f, 0.8f, 0.36f), steelMat);
        MovingPart("Emissor Sul", root.transform, PrimitiveType.Cube, new Vector3(0f, 1.7f, -half), new Vector3(0.45f, 0.2f, 0.45f), laserMat);
        MovingPart("Emissor Norte", root.transform, PrimitiveType.Cube, new Vector3(0f, 1.7f, half), new Vector3(0.45f, 0.2f, 0.45f), laserMat);
        foreach (float height in new[] { 0.35f, 0.8f, 1.25f })
            MovingPart("Feixe", root.transform, PrimitiveType.Cube, new Vector3(0f, height, 0f), new Vector3(0.07f, 0.07f, length), laserMat);
        AddLight("Luz do Laser", root.transform, LightType.Point, new Vector3(0f, 1.2f, 0f), Vector3.zero, Red, 9f, Mathf.Max(5f, half + 2f));

        // Trilhos no chão mostram por onde a cerca passa
        float xa = Mathf.Min(x, x + travelX);
        float xb = Mathf.Max(x, x + travelX);
        BoxMM("Trilho do Laser", signs, new Vector3(xa, 0.002f, z0 - 0.08f), new Vector3(xb, 0.03f, z0 + 0.08f), emRed, false, true, false);
        BoxMM("Trilho do Laser", signs, new Vector3(xa, 0.002f, z1 - 0.08f), new Vector3(xb, 0.03f, z1 + 0.08f), emRed, false, true, false);
    }

    private static void MovingPart(string name, Transform parent, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
    {
        var part = GameObject.CreatePrimitive(type);
        part.name = name;
        Object.DestroyImmediate(part.GetComponent<Collider>());
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        var renderer = part.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
    }

    // Porta de saída igual à da Fase 1: painel com o Animator do Gabriel Gama, lâmpada e ExitZone
    private static void ExitDoorAt(float x, float z)
    {
        var root = new GameObject("ExitDoor");
        root.transform.SetParent(mechanics, false);
        root.transform.localPosition = new Vector3(x, 0f, z);

        var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        panel.name = "DoorPanel";
        panel.transform.SetParent(root.transform, false);
        panel.transform.localPosition = new Vector3(0f, 2f, 0f);
        panel.transform.localScale = new Vector3(3f, 4f, 0.3f);
        panel.GetComponent<MeshRenderer>().sharedMaterial = doorMat;
        var animator = panel.AddComponent<Animator>();
        animator.runtimeAnimatorController = doorController;

        var statusLight = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        statusLight.name = "StatusLight";
        Object.DestroyImmediate(statusLight.GetComponent<Collider>());
        statusLight.transform.SetParent(root.transform, false);
        statusLight.transform.localPosition = new Vector3(2f, 3.5f, -0.3f);
        statusLight.transform.localScale = Vector3.one * 0.4f;
        statusLight.GetComponent<MeshRenderer>().sharedMaterial = doorLightMat;

        var zone = GameObject.CreatePrimitive(PrimitiveType.Cube);
        zone.name = "ExitZone";
        Object.DestroyImmediate(zone.GetComponent<MeshRenderer>());
        zone.transform.SetParent(root.transform, false);
        zone.transform.localPosition = new Vector3(0f, 1.5f, 1.5f);
        zone.transform.localScale = new Vector3(3f, 3f, 2f);
        zone.GetComponent<BoxCollider>().isTrigger = true;
        var exitZone = zone.AddComponent<ExitZone>();
        var zoneSo = new SerializedObject(exitZone);
        zoneSo.FindProperty("lockedMessage").stringValue = "A porta está trancada. Colete todas as baterias!";
        zoneSo.ApplyModifiedPropertiesWithoutUndo();

        var door = root.AddComponent<ExitDoor>();
        var so = new SerializedObject(door);
        so.FindProperty("animator").objectReferenceValue = animator;
        so.FindProperty("doorPanel").objectReferenceValue = panel.transform;
        so.FindProperty("blockingCollider").objectReferenceValue = panel.GetComponent<BoxCollider>();
        so.FindProperty("openSound").objectReferenceValue = doorSound;
        so.FindProperty("statusLight").objectReferenceValue = statusLight.GetComponent<MeshRenderer>();
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetHazard(HazardZone hazard, HazardZone.HazardType type, string reason)
    {
        var so = new SerializedObject(hazard);
        so.FindProperty("type").enumValueIndex = (int)type;
        so.FindProperty("customReason").stringValue = reason;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ==================================================================
    // ILUMINAÇÃO AUTOMÁTICA DO GALPÃO
    // ==================================================================

    private static void AutoLights()
    {
        float width = hallMax.x - hallMin.x;
        const int columns = 3;
        float columnStep = width / columns;
        int row = 0;

        // Spots no alto apontando para baixo, a cada ~9 m
        for (float z = hallMin.z + 4f; z < hallMax.z - 2f; z += 9f, row++)
        {
            for (int c = 0; c < columns; c++)
            {
                float x = hallMin.x + columnStep * (c + 0.5f);
                bool shadows = c == columns / 2 && row % 2 == 0;
                AddLight("Spot Teto", lights, LightType.Spot, new Vector3(x, 9.5f, z), new Vector3(90f, 0f, 0f),
                    WarmWhite, 70f, 16f, 85f, shadows);
            }
        }

        // Refletores nas paredes laterais, inclinados para o centro
        var flood = new Color(1f, 0.8f, 0.55f);
        for (float z = hallMin.z + 6f; z < hallMax.z - 3f; z += 11f)
        {
            AddLight("Refletor Oeste", lights, LightType.Spot, new Vector3(hallMin.x + 0.6f, 6.2f, z), new Vector3(55f, 90f, 0f),
                flood, 40f, 18f, 70f, false);
            AddLight("Refletor Leste", lights, LightType.Spot, new Vector3(hallMax.x - 0.6f, 6.2f, z), new Vector3(55f, -90f, 0f),
                flood, 40f, 18f, 70f, false);
            BoxMM("Luminaria Oeste", decor, new Vector3(hallMin.x, 5.95f, z - 0.35f), new Vector3(hallMin.x + 0.4f, 6.45f, z + 0.35f), steelMat, false);
            BoxMM("Lente Oeste", decor, new Vector3(hallMin.x + 0.39f, 6f, z - 0.3f), new Vector3(hallMin.x + 0.45f, 6.4f, z + 0.3f), emWarm, false, true, false);
            BoxMM("Luminaria Leste", decor, new Vector3(hallMax.x - 0.4f, 5.95f, z - 0.35f), new Vector3(hallMax.x, 6.45f, z + 0.35f), steelMat, false);
            BoxMM("Lente Leste", decor, new Vector3(hallMax.x - 0.45f, 6f, z - 0.3f), new Vector3(hallMax.x - 0.39f, 6.4f, z + 0.3f), emWarm, false, true, false);
        }

        // Sonda de reflexo em tempo real: os metais refletem o galpão, não o céu
        var probeGo = new GameObject("Reflexos (Reflection Probe)");
        probeGo.transform.SetParent(lights, false);
        probeGo.transform.localPosition = new Vector3((hallMin.x + hallMax.x) * 0.5f, 4f, (hallMin.z + hallMax.z) * 0.5f);
        var probe = probeGo.AddComponent<ReflectionProbe>();
        probe.mode = ReflectionProbeMode.Realtime;
        probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
        probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.AllFacesAtOnce;
        probe.size = new Vector3(width + 2f, 14f, hallMax.z - hallMin.z + 12f);
        probe.resolution = 128;
    }

    // ==================================================================
    // ASSETS, MÚSICA E BUILD SETTINGS
    // ==================================================================

    private static void PrepareLevelAssets()
    {
        gateMat = LoadMechanicsMaterial("Gate_Mat");
        plateMat = LoadMechanicsMaterial("PressurePlate_Mat");
        doorMat = LoadMechanicsMaterial("ExitDoor_Mat");
        doorLightMat = LoadMechanicsMaterial("DoorLight_Mat");

        batteryPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(BatteryPrefabPath);
        cratePrefab = GetOrCreateCratePrefab();
        doorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(AssetDatabase.GUIDToAssetPath(DoorControllerGuid));
        doorSound = AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(DoorSoundGuid));

        if (batteryPrefab == null) Debug.LogError("[Robot Escape] Prefab da bateria não encontrado em " + BatteryPrefabPath);
        if (doorController == null) Debug.LogWarning("[Robot Escape] DoorPanel.controller não encontrado: a porta vai abrir por código.");

        // Piso elétrico: grade apagada, aviso amarelo e ligado vermelho
        shockOnMat = Mat("Fab_EletricoLigado", new Color(0.85f, 0.1f, 0.06f), 0.3f, 0.5f, "Grate_Albedo", "Grate_Normal", 1f,
            new Color(1f, 0.08f, 0.03f) * 1.6f);
        shockWarnMat = Mat("Fab_EletricoAviso", new Color(1f, 0.75f, 0.2f), 0.3f, 0.5f, "Grate_Albedo", "Grate_Normal", 1f,
            new Color(1f, 0.55f, 0.04f) * 1.5f);
        shockOffMat = Mat("Fab_EletricoDesligado", new Color(0.62f, 0.65f, 0.7f), 0.35f, 0.4f, "Grate_Albedo", "Grate_Normal", 1f);
        laserMat = Mat("Fab_Laser", new Color(1f, 0.15f, 0.1f), 0f, 0.5f, null, null, 1f, new Color(1f, 0.06f, 0.04f) * 9f);
        beltMat = Mat("Fab_Esteira", new Color(0.22f, 0.22f, 0.24f), 0.2f, 0.3f, "Grate_Albedo", "Grate_Normal", 0.5f);
        reactorMat = Mat("Fab_Reator", new Color(0.1f, 0.55f, 0.6f), 0.2f, 0.9f, null, null, 1f, new Color(0.1f, 0.85f, 1f) * 3f);
        emTeal = Mat("Fab_LuzCiano", Teal, 0f, 0.5f, null, null, 1f, Teal * 4f);
        // Caixa fixa: metal pintado de azul (sem a textura de madeira das caixas que se movem)
        fixedCrateMat = Mat("Fab_CaixaFixa", new Color(0.22f, 0.45f, 0.82f), 0.3f, 0.35f, null, "WallPanel_Normal", 1.6f, null, 0.5f);
        AssetDatabase.SaveAssets();
    }

    private static Material LoadMechanicsMaterial(string name)
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>($"{MechanicsMaterials}/{name}.mat");
        if (material == null) Debug.LogWarning($"[Robot Escape] Material {name} não encontrado em {MechanicsMaterials}.");
        return material;
    }

    // Música (agora só no menu) em Streaming: toca direto do disco em vez de descompactar tudo ao carregar
    private static void OptimizeMusicImport()
    {
        string path = AssetDatabase.GUIDToAssetPath(MusicGuid);
        if (string.IsNullOrEmpty(path) || !(AssetImporter.GetAtPath(path) is AudioImporter importer)) return;

        AudioImporterSampleSettings settings = importer.defaultSampleSettings;
        if (settings.loadType == AudioClipLoadType.Streaming) return;

        settings.loadType = AudioClipLoadType.Streaming;
        importer.defaultSampleSettings = settings;
        importer.SaveAndReimport();
        Debug.Log("[Robot Escape] Música de fundo configurada como Streaming.");
    }

    private static void ConfigureAntiAliasing()
    {
        if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp) || urp.msaaSampleCount >= 4) return;
        urp.msaaSampleCount = 4;
        EditorUtility.SetDirty(urp);
        AssetDatabase.SaveAssets();
        Debug.Log($"[Robot Escape] MSAA 4x ligado em {urp.name}.");
    }

    private static void AddScenesToBuildSettings()
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        foreach (string name in new[] { "Fase2", "Fase3" })
        {
            string path = $"{ScenesFolder}/{name}.unity";
            if (!scenes.Exists(s => s.path == path)) scenes.Add(new EditorBuildSettingsScene(path, true));
        }
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    // A Fase 1 passa a usar o HUD novo (fase atual, pausa e PRÓXIMA FASE), o áudio novo
    // (ambiente + sons do robô, sem música) e luzes sem a piscada irregular
    private static void RefreshFase1()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Fase1Path) == null) return;

        var scene = EditorSceneManager.OpenScene(Fase1Path, OpenSceneMode.Single);
        HUDSetup.InstallInActiveScene();
        AudioAndMenuSetup.SetupLevelAudio();
        AudioAndMenuSetup.RemoveFlickerLights();
        EditorSceneManager.SaveScene(scene);
    }
}
