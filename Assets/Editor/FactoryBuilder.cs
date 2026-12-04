using System.Collections.Generic;
using System.Globalization;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Monta o cenário da fábrica na SampleScene (parte do Heraldo: cenário, física e visual).
/// Constrói em volta das mecânicas do Gabriel Nogueira SEM movê-las:
/// placa/portão (-6, 0..3), área perigosa (6, 0), baterias, porta de saída (z = 18).
///
/// Tudo fica dentro do objeto "Cenario (Fabrica - Heraldo)". Rodar de novo apaga e
/// reconstrói só esse objeto, então dá para ajustar os números e reconstruir.
/// </summary>
public static class FactoryBuilder
{
    internal const string RootName = "Cenario (Fabrica - Heraldo)";
    internal const string ArtFolder = "Assets/Art/Fabrica";
    internal const string TexFolder = ArtFolder + "/Textures";
    internal const string MatFolder = ArtFolder + "/Materials";
    internal const string MeshFolder = ArtFolder + "/Meshes";
    internal const string VolumePath = ArtFolder + "/FactoryVolumeProfile.asset";
    internal const string CratePrefabPath = "Assets/Prefabs/Crate.prefab";
    internal const string RobotVisualName = "RobotVisual";
    internal const string BatteryGlowName = "Brilho";

    // Ajuste rápido do brilho de todas as luzes do cenário (ex.: 0.7 mais escuro, 1.3 mais claro)
    internal const float LightScale = 1f;

    internal static readonly Color Orange = new Color32(0xDB, 0x8B, 0x00, 0xFF);
    internal static readonly Color WarmWhite = new Color(1f, 0.93f, 0.82f);

    internal static readonly Dictionary<string, Mesh> MeshCache = new Dictionary<string, Mesh>();

    // Materiais (criados/atualizados em CreateMaterials)
    internal static Material floorMat, wallMat, hazardMat, grateMat, crateMat, cratePushMat, steelMat, paintedMat,
        yellowPaintMat, bluePaintMat, pitMat, emOrange, emWarm, emGreen, emRed, emExit,
        robotBody, robotAccent, robotDark, robotVisor, robotBulb;

    internal static TMP_FontAsset font;

    [MenuItem("Robot Escape/Montar Cenário da Fábrica (Heraldo)")]
    public static void Build()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (scene.name != "SampleScene")
        {
            Debug.LogWarning("FactoryBuilder: abra a SampleScene primeiro.");
            return;
        }

        PrepareAssets();

        // Reconstrução limpa: apaga só o cenário antigo
        var old = GameObject.Find(RootName);
        if (old != null) Undo.DestroyObjectImmediate(old);

        var root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Montar fábrica");

        BuildFloorAndPit(root.transform);
        BuildWalls(root.transform);
        BuildVault(root.transform);
        BuildDangerCorridor(root.transform);
        BuildExitRoom(root.transform);
        BuildDecor(root.transform);
        BuildCrates(root.transform);
        BuildSigns(root.transform);
        BuildLights(root.transform);

        TuneMechanicsVisuals();
        SetupEnvironment();
        SetupRobotVisual();
        SetupBatteryGlow();

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = root;
        Debug.Log("FactoryBuilder: fábrica montada. Salve a cena (Ctrl+S) e teste pelo MainMenu.");
    }

    /// <summary>
    /// Texturas, materiais e fonte da fábrica. O LevelBuilder (Fases 2 e 3) usa o mesmo
    /// kit, por isso os métodos desta classe são internal em vez de private.
    /// </summary>
    internal static void PrepareAssets()
    {
        MeshCache.Clear();
        EnsureFolder(TexFolder);
        EnsureFolder(MatFolder);
        EnsureFolder(MeshFolder);
        ConfigureTextures();
        CreateMaterials();
        font = FindFont("Montserrat-Black");
    }

    // ------------------------------------------------------------------
    // Piso, ponte e fosso (derrota por queda)
    // ------------------------------------------------------------------

    internal static void BuildFloorAndPit(Transform root)
    {
        var floor = Group("Piso", root);
        BoxMM("Piso Principal", floor, new Vector3(-12f, -0.5f, -9f), new Vector3(12f, 0f, 13f), floorMat);
        BoxMM("Patamar da Porta", floor, new Vector3(-12f, -0.5f, 15.5f), new Vector3(12f, 0f, 18.45f), floorMat);
        BoxMM("Piso da Saida", floor, new Vector3(-4f, -0.5f, 18.45f), new Vector3(4f, 0f, 26.6f), floorMat);

        // Ponte de grade sobre o fosso (4 m de largura)
        BoxMM("Ponte (grade)", floor, new Vector3(-2f, -0.3f, 13f), new Vector3(2f, 0f, 15.5f), grateMat);
        BoxMM("Viga da Ponte E", floor, new Vector3(-2f, -0.9f, 12.6f), new Vector3(-1.7f, -0.3f, 15.9f), steelMat, false);
        BoxMM("Viga da Ponte D", floor, new Vector3(1.7f, -0.9f, 12.6f), new Vector3(2f, -0.3f, 15.9f), steelMat, false);
        Decal("Borda da Ponte E", floor, -2f, -1.75f, 13f, 15.5f, hazardMat);
        Decal("Borda da Ponte D", floor, 1.75f, 2f, 13f, 15.5f, hazardMat);

        var pit = Group("Fosso", root);
        BoxMM("Parede Sul do Fosso", pit, new Vector3(-12f, -9f, 12.5f), new Vector3(12f, -0.5f, 13f), wallMat);
        BoxMM("Parede Norte do Fosso", pit, new Vector3(-12f, -9f, 15.5f), new Vector3(12f, -0.5f, 16f), wallMat);
        BoxMM("Fundo do Fosso", pit, new Vector3(-12f, -9.5f, 12.5f), new Vector3(12f, -9f, 16f), pitMat);
        BoxMM("Brilho do Fosso", pit, new Vector3(-11.5f, -8.95f, 13.9f), new Vector3(11.5f, -8.85f, 14.1f), emRed, false, true, false);

        // Faixas de perigo nas bordas do fosso
        Decal("Borda Sul E", pit, -12f, -2f, 12.55f, 13f, hazardMat);
        Decal("Borda Sul D", pit, 2f, 12f, 12.55f, 13f, hazardMat);
        Decal("Borda Norte E", pit, -12f, -2f, 15.5f, 15.95f, hazardMat);
        Decal("Borda Norte D", pit, 2f, 12f, 15.5f, 15.95f, hazardMat);
    }

    // ------------------------------------------------------------------
    // Paredes do galpão e da porta de saída
    // ------------------------------------------------------------------

    internal static void BuildWalls(Transform root)
    {
        var walls = Group("Paredes", root);
        BoxMM("Parede Oeste", walls, new Vector3(-13f, -9f, -9.6f), new Vector3(-12f, 9f, 18.45f), wallMat);
        BoxMM("Parede Leste", walls, new Vector3(12f, -9f, -9.6f), new Vector3(13f, 9f, 18.45f), wallMat);

        // Mureta baixa ao sul: a câmera fica atrás do robô e enxerga por cima
        BoxMM("Mureta Sul", walls, new Vector3(-13f, -0.5f, -9.6f), new Vector3(13f, 1.2f, -9f), wallMat);
        BoxMM("Faixa da Mureta", walls, new Vector3(-13f, 1.2f, -9.6f), new Vector3(13f, 1.26f, -9f), hazardMat, false);

        // Parede da porta (face em z = 17.85, vão de 3 m alinhado com o DoorPanel)
        BoxMM("Parede Norte Oeste", walls, new Vector3(-12f, 0f, 17.85f), new Vector3(-1.5f, 9f, 18.45f), wallMat);
        BoxMM("Parede Norte Leste", walls, new Vector3(1.5f, 0f, 17.85f), new Vector3(12f, 9f, 18.45f), wallMat);
        BoxMM("Verga da Porta", walls, new Vector3(-1.5f, 4f, 17.85f), new Vector3(1.5f, 9f, 18.45f), wallMat);

        // Moldura de perigo em volta da porta
        BoxMM("Batente E", walls, new Vector3(-1.8f, 0f, 17.78f), new Vector3(-1.5f, 4.3f, 17.85f), hazardMat, false);
        BoxMM("Batente D", walls, new Vector3(1.5f, 0f, 17.78f), new Vector3(1.8f, 4.3f, 17.85f), hazardMat, false);
        BoxMM("Batente Topo", walls, new Vector3(-1.8f, 4f, 17.78f), new Vector3(1.8f, 4.3f, 17.85f), hazardMat, false);

        // Rodapé listrado e faixas de luz laranja nas paredes
        BoxMM("Rodape Oeste", walls, new Vector3(-12f, 0f, -9f), new Vector3(-11.95f, 0.8f, 17.85f), hazardMat, false);
        BoxMM("Rodape Leste", walls, new Vector3(11.95f, 0f, -9f), new Vector3(12f, 0.8f, 17.85f), hazardMat, false);
        BoxMM("Rodape Norte E", walls, new Vector3(-12f, 0f, 17.8f), new Vector3(-1.8f, 0.8f, 17.85f), hazardMat, false);
        BoxMM("Rodape Norte D", walls, new Vector3(1.8f, 0f, 17.8f), new Vector3(12f, 0.8f, 17.85f), hazardMat, false);
        BoxMM("Luz Linear Oeste", walls, new Vector3(-12f, 2.6f, -9f), new Vector3(-11.92f, 2.72f, 17.85f), emOrange, false, true, false);
        BoxMM("Luz Linear Leste", walls, new Vector3(11.92f, 2.6f, -9f), new Vector3(12f, 2.72f, 17.85f), emOrange, false, true, false);
        BoxMM("Luz Linear Norte E", walls, new Vector3(-12f, 6.2f, 17.77f), new Vector3(-1.8f, 6.32f, 17.85f), emOrange, false, true, false);
        BoxMM("Luz Linear Norte D", walls, new Vector3(1.8f, 6.2f, 17.77f), new Vector3(12f, 6.32f, 17.85f), emOrange, false, true, false);
    }

    // ------------------------------------------------------------------
    // Desafio 1: depósito fechado pelo portão (caixa na placa)
    // ------------------------------------------------------------------

    internal static void BuildVault(Transform root)
    {
        var vault = Group("Deposito (Portao)", root);
        BoxMM("Deposito Parede E", vault, new Vector3(-8.5f, 0f, 3f), new Vector3(-8f, 3f, 9.5f), wallMat);
        BoxMM("Deposito Parede D", vault, new Vector3(-4f, 0f, 3f), new Vector3(-3.5f, 3f, 9.5f), wallMat);
        BoxMM("Deposito Fundo", vault, new Vector3(-8.5f, 0f, 9f), new Vector3(-3.5f, 3f, 9.5f), wallMat);
        BoxMM("Topo E", vault, new Vector3(-8.5f, 3f, 3f), new Vector3(-8f, 3.06f, 9.5f), hazardMat, false);
        BoxMM("Topo D", vault, new Vector3(-4f, 3f, 3f), new Vector3(-3.5f, 3.06f, 9.5f), hazardMat, false);
        BoxMM("Topo Fundo", vault, new Vector3(-8.5f, 3f, 9f), new Vector3(-3.5f, 3.06f, 9.5f), hazardMat, false);
        BoxMM("Luminaria do Deposito", vault, new Vector3(-6.6f, 2.3f, 8.93f), new Vector3(-5.4f, 2.5f, 9f), emWarm, false, true, false);

        // Soleira do portão e moldura da placa de pressão
        Decal("Soleira do Portao", vault, -8f, -4f, 2.5f, 2.72f, hazardMat);
        Decal("Moldura Placa S", vault, -6.95f, -5.05f, -0.95f, -0.75f, hazardMat);
        Decal("Moldura Placa N", vault, -6.95f, -5.05f, 0.75f, 0.95f, hazardMat);
        Decal("Moldura Placa O", vault, -6.95f, -6.75f, -0.75f, 0.75f, hazardMat);
        Decal("Moldura Placa L", vault, -5.25f, -5.05f, -0.75f, 0.75f, hazardMat);
    }

    // ------------------------------------------------------------------
    // Desafio 2: corredor estreito com a área perigosa (passar pela beirada)
    // ------------------------------------------------------------------

    internal static void BuildDangerCorridor(Transform root)
    {
        var corridor = Group("Corredor de Perigo", root);
        BoxMM("Corredor Parede O", corridor, new Vector3(4f, 0f, -1.5f), new Vector3(4.5f, 3f, 9f), wallMat);
        BoxMM("Corredor Parede L", corridor, new Vector3(9f, 0f, -1.5f), new Vector3(9.5f, 3f, 9f), wallMat);
        BoxMM("Corredor Fundo", corridor, new Vector3(4f, 0f, 8.5f), new Vector3(9.5f, 3f, 9f), wallMat);
        BoxMM("Topo O", corridor, new Vector3(4f, 3f, -1.5f), new Vector3(4.5f, 3.06f, 9f), hazardMat, false);
        BoxMM("Topo L", corridor, new Vector3(9f, 3f, -1.5f), new Vector3(9.5f, 3.06f, 9f), hazardMat, false);
        BoxMM("Topo Fundo", corridor, new Vector3(4f, 3f, 8.5f), new Vector3(9.5f, 3.06f, 9f), hazardMat, false);

        // Limite da área perigosa e trilha tracejada pela beirada segura (x 7.5 a 9)
        BoxMM("Limite do Perigo", corridor, new Vector3(7.5f, 0.002f, -1.5f), new Vector3(7.58f, 0.03f, 1.5f), emRed, false, true, false);
        for (int i = 0; i < 6; i++)
        {
            float z = -2.8f + i;
            BoxMM("Trilha Segura " + (i + 1), corridor, new Vector3(8.15f, 0.002f, z), new Vector3(8.35f, 0.022f, z + 0.6f),
                emOrange, false, true, false);
        }
    }

    // ------------------------------------------------------------------
    // Sala de saída iluminada (atrás da porta do Nogueira/Gama)
    // ------------------------------------------------------------------

    internal static void BuildExitRoom(Transform root)
    {
        var exit = Group("Sala de Saida", root);
        BoxMM("Saida Parede O", exit, new Vector3(-5f, 0f, 18.45f), new Vector3(-4f, 6f, 26.6f), wallMat);
        BoxMM("Saida Parede L", exit, new Vector3(4f, 0f, 18.45f), new Vector3(5f, 6f, 26.6f), wallMat);
        BoxMM("Saida Fundo", exit, new Vector3(-5f, 0f, 26.6f), new Vector3(5f, 6f, 27.2f), wallMat);
        BoxMM("Luz Externa", exit, new Vector3(-3.5f, 0.3f, 26.5f), new Vector3(3.5f, 5.2f, 26.6f), emExit, false, true, false);
    }

    // ------------------------------------------------------------------
    // Decoração: canos, luminárias, barris e faixas de pedestre
    // ------------------------------------------------------------------

    internal static void BuildDecor(Transform root)
    {
        var decor = Group("Decoracao", root);

        // Canos horizontais nas paredes laterais (eixo ao longo de Z)
        Cylinder("Cano Oeste Grosso", decor, new Vector3(-11.55f, 4.3f, 4.4f), 0.22f, 26.8f, new Vector3(90f, 0f, 0f), steelMat, false);
        Cylinder("Cano Oeste Fino", decor, new Vector3(-11.65f, 5.1f, 4.4f), 0.14f, 26.8f, new Vector3(90f, 0f, 0f), paintedMat, false);
        Cylinder("Cano Leste Grosso", decor, new Vector3(11.5f, 4.7f, 4.4f), 0.35f, 26.8f, new Vector3(90f, 0f, 0f), steelMat, false);
        Cylinder("Cano Leste Fino", decor, new Vector3(11.65f, 3.7f, 4.4f), 0.16f, 26.8f, new Vector3(90f, 0f, 0f), paintedMat, false);

        // Canos verticais na parede da porta
        foreach (float x in new[] { -9.5f, -4f, 4f, 9.5f })
            Cylinder("Cano Vertical " + x.ToString(CultureInfo.InvariantCulture), decor, new Vector3(x, 4.5f, 17.55f), 0.18f, 9f,
                Vector3.zero, steelMat, true);

        // Luminárias de parede (a luz é criada em BuildLights)
        foreach (float z in new[] { -4f, 4f, 11f })
        {
            BoxMM("Luminaria Oeste " + z, decor, new Vector3(-12f, 5.95f, z - 0.35f), new Vector3(-11.6f, 6.45f, z + 0.35f), steelMat, false);
            BoxMM("Lente Oeste " + z, decor, new Vector3(-11.61f, 6f, z - 0.3f), new Vector3(-11.55f, 6.4f, z + 0.3f), emWarm, false, true, false);
            BoxMM("Luminaria Leste " + z, decor, new Vector3(11.6f, 5.95f, z - 0.35f), new Vector3(12f, 6.45f, z + 0.35f), steelMat, false);
            BoxMM("Lente Leste " + z, decor, new Vector3(11.55f, 6f, z - 0.3f), new Vector3(11.61f, 6.4f, z + 0.3f), emWarm, false, true, false);
        }

        // Barris (estáticos, com colisor)
        Cylinder("Barril 1", decor, new Vector3(-11.1f, 0.6f, 7.6f), 0.45f, 1.2f, Vector3.zero, paintedMat, true);
        Cylinder("Barril 2", decor, new Vector3(-11.1f, 0.6f, 8.6f), 0.45f, 1.2f, Vector3.zero, bluePaintMat, true);
        Cylinder("Barril 3", decor, new Vector3(-11.15f, 0.6f, -2f), 0.45f, 1.2f, Vector3.zero, bluePaintMat, true);
        Cylinder("Barril 4", decor, new Vector3(11.1f, 0.6f, 4.6f), 0.45f, 1.2f, Vector3.zero, paintedMat, true);
        Cylinder("Barril 5", decor, new Vector3(11.1f, 0.6f, 5.7f), 0.45f, 1.2f, Vector3.zero, paintedMat, true);

        // Faixas de pedestre marcando o caminho central
        Decal("Faixa Pedestre E", decor, -3.3f, -3.15f, -8.5f, 12.5f, yellowPaintMat);
        Decal("Faixa Pedestre D", decor, 3.65f, 3.8f, -8.5f, 12.5f, yellowPaintMat);
    }

    // ------------------------------------------------------------------
    // Caixotes do Heraldo: prefab com Rigidbody e várias instâncias
    // ------------------------------------------------------------------

    internal static void BuildCrates(Transform root)
    {
        var prefab = GetOrCreateCratePrefab();
        var crates = Group("Caixas (Heraldo)", root);

        // (x, y, z, giro em Y). y = 0.8 no chão, 2.4 empilhado
        float[,] spots =
        {
            { -10.2f, 0.8f, -7.2f, 0f }, { -8.4f, 0.8f, -7.2f, 8f }, { -10.2f, 2.4f, -7.2f, -6f },
            { 10.2f, 0.8f, -7.2f, 4f }, { 10.2f, 0.8f, -5.4f, 92f },
            { -10.6f, 0.8f, 1.6f, 0f }, { -10.6f, 0.8f, 3.4f, 3f }, { -10.6f, 2.4f, 2.5f, 45f },
            { -10.6f, 0.8f, 11.6f, 10f },
            { 10.9f, 0.8f, 1.2f, 0f }, { 10.9f, 0.8f, 8.9f, -4f }, { 10.9f, 0.8f, 10.6f, -7f }, { 10.9f, 2.4f, 9.75f, 15f },
            { -10.6f, 0.8f, 16.7f, 0f }, { 10.6f, 0.8f, 16.7f, 6f },
            { 2.6f, 0.8f, 7.4f, 20f },
        };

        for (int i = 0; i < spots.GetLength(0); i++)
        {
            var crate = (GameObject)PrefabUtility.InstantiatePrefab(prefab, crates);
            crate.name = "Caixote " + (i + 1);
            crate.transform.localPosition = new Vector3(spots[i, 0], spots[i, 1], spots[i, 2]);
            crate.transform.localEulerAngles = new Vector3(0f, spots[i, 3], 0f);
        }
    }

    internal static GameObject GetOrCreateCratePrefab()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CratePrefabPath);
        if (prefab != null) return prefab;

        EnsureFolder("Assets/Prefabs");
        var temp = Box("Crate", null, Vector3.zero, Vector3.one * 1.6f, crateMat, true, false, true);
        var body = temp.AddComponent<Rigidbody>();
        body.mass = 6f;
        body.linearDamping = 0.5f;
        body.angularDamping = 0.5f;
        body.interpolation = RigidbodyInterpolation.Interpolate;

        prefab = PrefabUtility.SaveAsPrefabAsset(temp, CratePrefabPath);
        Object.DestroyImmediate(temp);
        return prefab;
    }

    // ------------------------------------------------------------------
    // Sinalização (textos 3D em Montserrat-Black)
    // ------------------------------------------------------------------

    internal static void BuildSigns(Transform root)
    {
        var signs = Group("Placas e Sinalizacao", root);
        var floorText = new Vector3(90f, 0f, 0f);

        BoxMM("Placa SAIDA", signs, new Vector3(-1.5f, 4.55f, 17.7f), new Vector3(1.5f, 5.35f, 17.85f), emGreen, false, true, false);
        Text3D("Texto SAIDA", signs, "SAÍDA", new Vector3(0f, 4.95f, 17.68f), Vector3.zero, new Vector2(2.8f, 0.7f),
            new Color(0.04f, 0.12f, 0.06f));

        Text3D("Chao ROBOT ESCAPE", signs, "ROBOT ESCAPE", new Vector3(0f, 0.015f, -3.4f), floorText, new Vector2(6.2f, 1.1f),
            new Color(Orange.r, Orange.g, Orange.b, 0.9f));
        Text3D("Chao DEPOSITO", signs, "DEPÓSITO", new Vector3(-6f, 0.015f, 1.95f), floorText, new Vector2(3.6f, 0.6f),
            new Color(0.95f, 0.75f, 0.15f, 0.9f));
        Text3D("Chao CAIXA NA PLACA", signs, "CAIXA NA PLACA", new Vector3(-6f, 0.015f, -1.55f), floorText, new Vector2(3.4f, 0.42f),
            new Color(1f, 1f, 1f, 0.8f));
        Text3D("Chao PERIGO", signs, "PERIGO", new Vector3(6.25f, 0.015f, -2.55f), floorText, new Vector2(3.2f, 0.7f),
            new Color(1f, 0.25f, 0.2f, 0.95f));
        Text3D("Chao BEIRADA", signs, "PASSE PELA BEIRADA", new Vector3(8.25f, 0.015f, -3.35f), floorText, new Vector2(2.4f, 0.32f),
            new Color(1f, 1f, 1f, 0.8f));
        Text3D("Chao SAIDA", signs, "SAÍDA", new Vector3(0f, 0.015f, 21.5f), floorText, new Vector2(3f, 0.8f),
            new Color(0.3f, 1f, 0.5f, 0.95f));
    }

    // ------------------------------------------------------------------
    // Iluminação
    // ------------------------------------------------------------------

    internal static void BuildLights(Transform root)
    {
        var lights = Group("Iluminacao", root);

        // Spots no alto apontando para baixo (sem geometria, para não atrapalhar a câmera)
        foreach (float z in new[] { -4f, 4f, 11.5f })
        {
            foreach (float x in new[] { -7f, 0f, 7f })
            {
                AddLight("Spot Teto " + x + "," + z, lights, LightType.Spot, new Vector3(x, 9.5f, z), new Vector3(90f, 0f, 0f),
                    WarmWhite, 70f, 16f, 85f, x == 0f);
            }
        }
        AddLight("Spot Teto Patamar", lights, LightType.Spot, new Vector3(0f, 9.5f, 16.5f), new Vector3(90f, 0f, 0f),
            WarmWhite, 60f, 14f, 80f, false);

        // Refletores das luminárias de parede, inclinados para o centro
        var flood = new Color(1f, 0.8f, 0.55f);
        foreach (float z in new[] { -4f, 4f, 11f })
        {
            AddLight("Refletor Oeste " + z, lights, LightType.Spot, new Vector3(-11.4f, 6.2f, z), new Vector3(55f, 90f, 0f), flood, 40f, 18f, 70f, false);
            AddLight("Refletor Leste " + z, lights, LightType.Spot, new Vector3(11.4f, 6.2f, z), new Vector3(55f, -90f, 0f), flood, 40f, 18f, 70f, false);
        }

        // Brilho vermelho vindo de dentro do fosso
        var red = new Color(1f, 0.22f, 0.1f);
        // Luzes estáveis: a que piscava fazia a ponte parecer apagar
        foreach (float x in new[] { -7f, 0f, 7f })
            AddLight("Fosso " + x, lights, LightType.Point, new Vector3(x, -5f, 14.25f), Vector3.zero, red, 30f, 9f);

        // Alerta pulsante na área perigosa
        Pulse(AddLight("Alerta Perigo", lights, LightType.Point, new Vector3(6.25f, 2.6f, 0f), Vector3.zero, red, 8f, 6f), 1.2f, 0.7f, false);

        // Luz do depósito (ajuda a ver a bateria atrás do portão)
        AddLight("Luz Deposito", lights, LightType.Point, new Vector3(-6f, 2.4f, 7.2f), Vector3.zero, new Color(1f, 0.75f, 0.45f), 6f, 6f);

        // Sala de saída: luz interna e um facho que atravessa a porta quando ela abre (com sombra)
        AddLight("Luz Sala Saida", lights, LightType.Point, new Vector3(0f, 4f, 23.5f), Vector3.zero, new Color(0.8f, 1f, 0.85f), 25f, 6.5f);
        AddLight("Facho da Saida", lights, LightType.Spot, new Vector3(0f, 3.6f, 26.2f), new Vector3(12f, 180f, 0f),
            new Color(0.85f, 0.95f, 1f), 80f, 24f, 45f, true);

        // Sonda de reflexo em tempo real: metais refletem o galpão, não o céu
        var probeGo = new GameObject("Reflexos (Reflection Probe)");
        probeGo.transform.SetParent(lights, false);
        probeGo.transform.localPosition = new Vector3(0f, 4f, 6f);
        var probe = probeGo.AddComponent<ReflectionProbe>();
        probe.mode = ReflectionProbeMode.Realtime;
        probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
        probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.AllFacesAtOnce;
        probe.size = new Vector3(26f, 14f, 38f);
        probe.resolution = 128;
    }

    // ------------------------------------------------------------------
    // Ajustes visuais nas mecânicas (sem mudar regras)
    // ------------------------------------------------------------------

    internal static void TuneMechanicsVisuals()
    {
        // O portão desce para dentro do piso em vez de subir: aberto, ele não tapa a visão
        // da câmera quando o robô entra no depósito
        foreach (var gate in Object.FindObjectsByType<MovingGate>(FindObjectsSortMode.None))
        {
            var so = new SerializedObject(gate);
            so.FindProperty("openOffset").vector3Value = new Vector3(0f, -3.1f, 0f);
            so.ApplyModifiedProperties();
        }

        // A caixa do desafio vira um caixote laranja (mesmo colisor e Rigidbody)
        foreach (var body in Object.FindObjectsByType<Rigidbody>(FindObjectsSortMode.None))
        {
            if (!body.name.StartsWith("Caixa")) continue;
            var renderer = body.GetComponent<MeshRenderer>();
            if (renderer == null) continue;
            Undo.RecordObject(renderer, "Caixa do desafio");
            renderer.sharedMaterial = cratePushMat;
        }
    }

    internal static void SetupEnvironment()
    {
        // Luz direcional fraca e fria: quem ilumina são as lâmpadas
        foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (light.type != LightType.Directional) continue;
            Undo.RecordObject(light, "Luz direcional");
            light.intensity = 0.35f;
            light.color = new Color(0.62f, 0.72f, 0.9f);
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.85f;
        }

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.16f, 0.17f, 0.2f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.022f;
        RenderSettings.fogColor = new Color(0.07f, 0.08f, 0.1f);
        RenderSettings.reflectionIntensity = 0.8f;

        var cam = Camera.main;
        if (cam != null)
        {
            Undo.RecordObject(cam, "Câmera");
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.05f, 0.055f, 0.07f);
            var data = cam.GetUniversalAdditionalCameraData();
            Undo.RecordObject(data, "Câmera");
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        }

        var profile = GetOrCreateProfile();
        var volume = Object.FindFirstObjectByType<Volume>();
        if (volume == null)
        {
            var go = new GameObject("Global Volume");
            Undo.RegisterCreatedObjectUndo(go, "Volume");
            volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
        }
        Undo.RecordObject(volume, "Volume");
        volume.sharedProfile = profile;
        volume.weight = 1f;
    }

    internal static VolumeProfile GetOrCreateProfile()
    {
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumePath);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, VolumePath);
        }

        var tonemapping = GetOrAdd<Tonemapping>(profile);
        tonemapping.mode.Override(TonemappingMode.ACES);

        var bloom = GetOrAdd<Bloom>(profile);
        bloom.threshold.Override(0.9f);
        bloom.intensity.Override(1.1f);
        bloom.scatter.Override(0.7f);

        var vignette = GetOrAdd<Vignette>(profile);
        vignette.intensity.Override(0.33f);
        vignette.smoothness.Override(0.45f);

        var color = GetOrAdd<ColorAdjustments>(profile);
        color.postExposure.Override(0.35f);
        color.contrast.Override(14f);
        color.saturation.Override(-5f);

        EditorUtility.SetDirty(profile);
        return profile;
    }

    internal static T GetOrAdd<T>(VolumeProfile profile) where T : VolumeComponent
    {
        if (profile.TryGet(out T component)) return component;
        component = profile.Add<T>(false);
        component.name = typeof(T).Name;
        AssetDatabase.AddObjectToAsset(component, profile);
        return component;
    }

    // ------------------------------------------------------------------
    // Visual do robô (só malhas filhas, sem colisores: a física do Lucas não muda)
    // ------------------------------------------------------------------

    internal static void SetupRobotVisual()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("FactoryBuilder: nenhum objeto com a tag Player; visual do robô não criado.");
            return;
        }

        var old = player.transform.Find(RobotVisualName);
        if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

        var bodyRenderer = player.GetComponent<MeshRenderer>();
        if (bodyRenderer != null)
        {
            Undo.RecordObject(bodyRenderer, "Robô");
            bodyRenderer.sharedMaterial = robotBody;
        }

        var visual = new GameObject(RobotVisualName);
        Undo.RegisterCreatedObjectUndo(visual, "Robô");
        visual.transform.SetParent(player.transform, false);

        Part(visual, "Faixa", PrimitiveType.Cylinder, new Vector3(0f, 0.15f, 0f), new Vector3(1.04f, 0.06f, 1.04f), robotAccent);
        Part(visual, "Cabeca", PrimitiveType.Cube, new Vector3(0f, 1.12f, 0f), new Vector3(0.78f, 0.5f, 0.66f), robotBody);
        Part(visual, "Visor", PrimitiveType.Cube, new Vector3(0f, 1.16f, 0.33f), new Vector3(0.6f, 0.16f, 0.04f), robotVisor);
        Part(visual, "Antena", PrimitiveType.Cylinder, new Vector3(0.18f, 1.55f, 0f), new Vector3(0.05f, 0.2f, 0.05f), robotDark);
        Part(visual, "Lampada", PrimitiveType.Sphere, new Vector3(0.18f, 1.8f, 0f), Vector3.one * 0.14f, robotBulb);
        Part(visual, "Esteira E", PrimitiveType.Cube, new Vector3(-0.42f, -0.78f, 0f), new Vector3(0.26f, 0.36f, 0.95f), robotDark);
        Part(visual, "Esteira D", PrimitiveType.Cube, new Vector3(0.42f, -0.78f, 0f), new Vector3(0.26f, 0.36f, 0.95f), robotDark);
        Part(visual, "Mochila", PrimitiveType.Cube, new Vector3(0f, 0.35f, -0.48f), new Vector3(0.6f, 0.7f, 0.25f), robotAccent);
        Part(visual, "Braco E", PrimitiveType.Cylinder, new Vector3(-0.56f, 0.25f, 0f), new Vector3(0.16f, 0.32f, 0.16f), robotDark);
        Part(visual, "Braco D", PrimitiveType.Cylinder, new Vector3(0.56f, 0.25f, 0f), new Vector3(0.16f, 0.32f, 0.16f), robotDark);

        AddLight("Luz do Visor", visual.transform, LightType.Point, new Vector3(0f, 1.16f, 0.7f), Vector3.zero,
            new Color(0.3f, 0.95f, 1f), 1.5f, 3f);
    }

    internal static void Part(GameObject parent, string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent.transform, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        go.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    // Brilho verde nas baterias (some junto quando a bateria é coletada)
    internal static void SetupBatteryGlow()
    {
        foreach (var battery in Object.FindObjectsByType<Battery>(FindObjectsSortMode.None))
        {
            if (battery.transform.Find(BatteryGlowName) != null) continue;
            var glow = AddLight(BatteryGlowName, battery.transform, LightType.Point, Vector3.zero, Vector3.zero,
                new Color(0.35f, 1f, 0.55f), 3f, 4f);
            Undo.RegisterCreatedObjectUndo(glow.gameObject, "Brilho da bateria");
        }
    }

    // ------------------------------------------------------------------
    // Texturas e materiais
    // ------------------------------------------------------------------

    internal static void ConfigureTextures()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { TexFolder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) continue;

            var type = path.EndsWith("_Normal.png") ? TextureImporterType.NormalMap : TextureImporterType.Default;
            // Trilinear + anisotrópico 16: a grade e o piso vistos de lado não formam faixas que "piscam"
            if (importer.textureType == type && importer.wrapMode == TextureWrapMode.Repeat && importer.anisoLevel >= 16 &&
                importer.filterMode == FilterMode.Trilinear && importer.mipmapEnabled) continue;

            importer.textureType = type;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Trilinear;
            importer.anisoLevel = 16;
            importer.mipmapEnabled = true;
            importer.SaveAndReimport();
        }
    }

    internal static void CreateMaterials()
    {
        floorMat = Mat("Fab_PisoHex", Color.white, 0.65f, 0.45f, "FloorHex_Albedo", "FloorHex_Normal", 3f);
        wallMat = Mat("Fab_ParedeChapa", Color.white, 0.55f, 0.35f, "WallPanel_Albedo", "WallPanel_Normal", 4f);
        hazardMat = Mat("Fab_ListraPerigo", Color.white, 0.2f, 0.35f, "Hazard_Albedo", null, 1f);
        // Grade menos lisa e com desenho maior: brilho metálico fino demais cintilava nas pontes
        grateMat = Mat("Fab_Grade", Color.white, 0.55f, 0.28f, "Grate_Albedo", "Grate_Normal", 1.5f, null, 0.6f);
        crateMat = Mat("Fab_Caixote", Color.white, 0f, 0.25f, "Crate_Albedo", "Crate_Normal", 1.6f, null, 0.8f);
        cratePushMat = Mat("Fab_CaixoteDesafio", new Color(1f, 0.78f, 0.5f), 0f, 0.3f, "Crate_Albedo", "Crate_Normal", 1f, null, 0.8f);
        steelMat = Mat("Fab_Aco", new Color(0.32f, 0.34f, 0.37f), 0.85f, 0.55f);
        paintedMat = Mat("Fab_PinturaLaranja", Orange, 0.4f, 0.45f);
        yellowPaintMat = Mat("Fab_PinturaAmarela", new Color(0.95f, 0.72f, 0.12f), 0f, 0.3f);
        bluePaintMat = Mat("Fab_PinturaAzul", new Color(0.12f, 0.25f, 0.45f), 0.4f, 0.4f);
        pitMat = Mat("Fab_FundoFosso", new Color(0.03f, 0.03f, 0.035f), 0f, 0.2f, null, null, 1f, new Color(0.25f, 0.03f, 0.02f));
        emOrange = Mat("Fab_LuzLaranja", Orange, 0f, 0.5f, null, null, 1f, Orange * 4f);
        emWarm = Mat("Fab_LuzQuente", new Color(1f, 0.9f, 0.75f), 0f, 0.5f, null, null, 1f, new Color(1f, 0.85f, 0.6f) * 5f);
        emGreen = Mat("Fab_LuzVerde", new Color(0.2f, 0.9f, 0.4f), 0f, 0.5f, null, null, 1f, new Color(0.15f, 1f, 0.4f) * 3f);
        emRed = Mat("Fab_LuzVermelha", new Color(1f, 0.2f, 0.1f), 0f, 0.5f, null, null, 1f, new Color(1f, 0.12f, 0.06f) * 4f);
        emExit = Mat("Fab_LuzExterna", Color.white, 0f, 0.5f, null, null, 1f, new Color(0.8f, 0.95f, 1f) * 3f);

        robotBody = Mat("Robo_Corpo", new Color(0.82f, 0.84f, 0.86f), 0.7f, 0.55f);
        robotAccent = Mat("Robo_Detalhe", Orange, 0.5f, 0.5f);
        robotDark = Mat("Robo_Escuro", new Color(0.12f, 0.12f, 0.13f), 0.3f, 0.3f);
        robotVisor = Mat("Robo_Visor", Color.black, 0f, 0.9f, null, null, 1f, new Color(0.2f, 0.9f, 1f) * 4f);
        robotBulb = Mat("Robo_Lampada", new Color(1f, 0.2f, 0.15f), 0f, 0.6f, null, null, 1f, new Color(1f, 0.2f, 0.15f) * 5f);
        AssetDatabase.SaveAssets();
    }

    internal static Material Mat(string name, Color color, float metallic, float smoothness,
        string albedo = null, string normal = null, float tileMeters = 1f, Color? emission = null, float normalScale = 1f)
    {
        string path = $"{MatFolder}/{name}.mat";
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        else
        {
            mat.shader = shader;
        }

        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Metallic", metallic);
        mat.SetFloat("_Smoothness", smoothness);

        // As malhas têm UV em metros: a escala define quantos metros cobre uma repetição
        mat.SetTexture("_BaseMap", albedo != null ? LoadTexture(albedo) : null);
        mat.SetTextureScale("_BaseMap", Vector2.one / tileMeters);

        var bump = normal != null ? LoadTexture(normal) : null;
        mat.SetTexture("_BumpMap", bump);
        mat.SetFloat("_BumpScale", normalScale);
        if (bump != null) mat.EnableKeyword("_NORMALMAP");
        else mat.DisableKeyword("_NORMALMAP");

        if (emission.HasValue)
        {
            mat.SetColor("_EmissionColor", emission.Value);
            mat.EnableKeyword("_EMISSION");
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        else
        {
            mat.SetColor("_EmissionColor", Color.black);
            mat.DisableKeyword("_EMISSION");
        }

        EditorUtility.SetDirty(mat);
        return mat;
    }

    internal static Texture2D LoadTexture(string fileName)
    {
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexFolder}/{fileName}.png");
        if (tex == null) Debug.LogWarning($"FactoryBuilder: textura '{fileName}' não encontrada em {TexFolder}.");
        return tex;
    }

    // ------------------------------------------------------------------
    // Geometria
    // ------------------------------------------------------------------

    internal static Transform Group(string name, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go.transform;
    }

    // Caixa definida pelos cantos mínimo e máximo (mais fácil de alinhar com o layout)
    internal static GameObject BoxMM(string name, Transform parent, Vector3 min, Vector3 max, Material mat,
        bool collider = true, bool isStatic = true, bool castShadows = true)
    {
        return Box(name, parent, (min + max) * 0.5f, max - min, mat, collider, isStatic, castShadows);
    }

    // Faixa fina pintada no chão (sem colisor, não atrapalha a caixa nem o robô)
    internal static void Decal(string name, Transform parent, float x0, float x1, float z0, float z1, Material mat)
    {
        BoxMM(name, parent, new Vector3(x0, 0.002f, z0), new Vector3(x1, 0.022f, z1), mat, false, true, false);
    }

    internal static GameObject Box(string name, Transform parent, Vector3 center, Vector3 size, Material mat,
        bool collider, bool isStatic, bool castShadows)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = center;
        go.AddComponent<MeshFilter>().sharedMesh = BoxMesh(size);

        var renderer = go.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = mat;
        renderer.shadowCastingMode = castShadows ? ShadowCastingMode.On : ShadowCastingMode.Off;

        if (collider) go.AddComponent<BoxCollider>().size = size;
        if (isStatic) GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
        return go;
    }

    internal static void Cylinder(string name, Transform parent, Vector3 center, float radius, float length, Vector3 euler,
        Material mat, bool collider)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = center;
        go.transform.localEulerAngles = euler;
        go.transform.localScale = new Vector3(radius * 2f, length * 0.5f, radius * 2f);
        go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
    }

    // Malha de caixa com UV em metros em todas as faces (textura não estica)
    internal static Mesh BoxMesh(Vector3 size)
    {
        string key = string.Format(CultureInfo.InvariantCulture, "Box_{0:0.###}x{1:0.###}x{2:0.###}", size.x, size.y, size.z);
        if (MeshCache.TryGetValue(key, out var cached) && cached != null) return cached;

        string path = $"{MeshFolder}/{key}.asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh == null)
        {
            mesh = CreateBoxMesh(size);
            mesh.name = key;
            AssetDatabase.CreateAsset(mesh, path);
        }

        MeshCache[key] = mesh;
        return mesh;
    }

    internal static Mesh CreateBoxMesh(Vector3 size)
    {
        var verts = new List<Vector3>();
        var normals = new List<Vector3>();
        var uvs = new List<Vector2>();
        var tris = new List<int>();

        // Cada face: normal n, eixos u (direita) e v (cima) da textura; cross(u, v) = -n
        void Face(Vector3 n, Vector3 u, Vector3 v, float su, float sv, float distance)
        {
            int i = verts.Count;
            Vector3 c = n * distance;
            Vector3 hu = u * (su * 0.5f);
            Vector3 hv = v * (sv * 0.5f);
            verts.Add(c - hu - hv);
            verts.Add(c + hu - hv);
            verts.Add(c + hu + hv);
            verts.Add(c - hu + hv);
            for (int k = 0; k < 4; k++) normals.Add(n);
            uvs.Add(new Vector2(0f, 0f));
            uvs.Add(new Vector2(su, 0f));
            uvs.Add(new Vector2(su, sv));
            uvs.Add(new Vector2(0f, sv));
            tris.Add(i); tris.Add(i + 2); tris.Add(i + 1);
            tris.Add(i); tris.Add(i + 3); tris.Add(i + 2);
        }

        Vector3 h = size * 0.5f;
        Face(Vector3.back, Vector3.right, Vector3.up, size.x, size.y, h.z);
        Face(Vector3.forward, Vector3.left, Vector3.up, size.x, size.y, h.z);
        Face(Vector3.right, Vector3.forward, Vector3.up, size.z, size.y, h.x);
        Face(Vector3.left, Vector3.back, Vector3.up, size.z, size.y, h.x);
        Face(Vector3.up, Vector3.right, Vector3.forward, size.x, size.z, h.y);
        Face(Vector3.down, Vector3.right, Vector3.back, size.x, size.z, h.y);

        var mesh = new Mesh();
        mesh.SetVertices(verts);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        return mesh;
    }

    internal static Light AddLight(string name, Transform parent, LightType type, Vector3 position, Vector3 euler, Color color,
        float intensity, float range, float spotAngle = 60f, bool shadows = false)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localEulerAngles = euler;

        var light = go.AddComponent<Light>();
        light.type = type;
        light.color = color;
        light.intensity = intensity * LightScale;
        light.range = range;
        if (type == LightType.Spot)
        {
            light.spotAngle = spotAngle;
            light.innerSpotAngle = spotAngle * 0.6f;
        }
        light.shadows = shadows ? LightShadows.Soft : LightShadows.None;
        return light;
    }

    internal static void Pulse(Light light, float speed, float depth, bool flicker)
    {
        var pulse = light.gameObject.AddComponent<IndustrialLightPulse>();
        var so = new SerializedObject(pulse);
        so.FindProperty("speed").floatValue = speed;
        so.FindProperty("depth").floatValue = depth;
        so.FindProperty("flicker").boolValue = flicker;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    internal static void Text3D(string name, Transform parent, string text, Vector3 position, Vector3 euler, Vector2 box, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rect = (RectTransform)go.transform;
        rect.localPosition = position;
        rect.localEulerAngles = euler;
        rect.sizeDelta = box;

        var label = go.AddComponent<TextMeshPro>();
        if (font != null) label.font = font;
        label.text = text;
        label.color = color;
        label.enableAutoSizing = true;
        label.fontSizeMin = 0.5f;
        label.fontSizeMax = 40f;
        label.horizontalAlignment = HorizontalAlignmentOptions.Center;
        label.verticalAlignment = VerticalAlignmentOptions.Middle;
        label.textWrappingMode = TextWrappingModes.NoWrap;
    }

    // ------------------------------------------------------------------
    // Utilidades
    // ------------------------------------------------------------------

    internal static TMP_FontAsset FindFont(string assetName)
    {
        foreach (var guid in AssetDatabase.FindAssets(assetName + " t:TMP_FontAsset"))
        {
            var asset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guid));
            if (asset != null && asset.name == assetName) return asset;
        }
        return TMP_Settings.defaultFontAsset;
    }

    internal static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
