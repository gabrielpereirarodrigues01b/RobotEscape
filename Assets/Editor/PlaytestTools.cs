using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Atalhos para testar as fases no Play Mode (só existem no Editor, não vão para o jogo final).
/// Menu Robot Escape > Testes (Play Mode): pular para pontos de cada fase, coletar baterias e vencer.
/// Útil para conferir um desafio específico sem jogar a fase inteira, e como plano B na apresentação.
/// </summary>
public static class PlaytestTools
{
    private const string Menu = "Robot Escape/Testes (Play Mode)/";

    // Pontos de teste (x, z) de cada fase, na ordem do caminho
    private static readonly Dictionary<string, Vector2[]> Checkpoints = new Dictionary<string, Vector2[]>
    {
        ["SampleScene"] = new[]
        {
            new Vector2(-3.5f, -2f), new Vector2(6f, -3f), new Vector2(0f, 11f), new Vector2(0f, 16.5f),
        },
        ["Fase2"] = new[]
        {
            new Vector2(-11.25f, 0.5f),  // entrada do labirinto elétrico
            new Vector2(8.75f, 13.4f),   // saída do labirinto, antes da ponte 1
            new Vector2(-6.2f, 21f),     // a oeste da caixa 1 (empurrar para o leste)
            new Vector2(-13.25f, 19.6f), // entrada do corredor que pisca
            new Vector2(0f, 32.2f),      // antes da ponte 2
            new Vector2(14.2f, 43f),     // a leste da caixa 2 (empurrar pelo corredor)
            new Vector2(0f, 43f),        // em frente à saída
        },
        ["Fase3"] = new[]
        {
            new Vector2(0f, 0.5f),       // antes da sala dos lasers
            new Vector2(13f, 15.3f),     // antes da ponte leste
            new Vector2(0f, 22.6f),      // em frente ao anel do reator
            new Vector2(-9.4f, 22.5f),   // ao lado da caixa A
            new Vector2(-12.8f, 34.5f),  // na frente do portão da jaula
            new Vector2(2.5f, 39.2f),    // perto da placa B
            new Vector2(0f, 39.3f),      // antes da ponte com laser
            new Vector2(0f, 44.8f),      // antes da onda de pulsos
            new Vector2(0f, 56f),        // depois dos pulsos, antes do último laser
            new Vector2(0f, 61f),        // em frente à saída
        },
    };

    private static int nextCheckpoint;
    private static string checkpointScene;

    [MenuItem(Menu + "Ir para o próximo ponto da fase")]
    private static void NextCheckpoint()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (!Checkpoints.TryGetValue(sceneName, out Vector2[] points)) return;

        // Trocou de fase: recomeça do primeiro ponto
        if (checkpointScene != sceneName)
        {
            checkpointScene = sceneName;
            nextCheckpoint = 0;
        }

        nextCheckpoint %= points.Length;
        Vector2 point = points[nextCheckpoint];
        Teleport(new Vector3(point.x, 1.1f, point.y));
        Debug.Log($"[Teste] Robô no ponto {nextCheckpoint + 1}/{points.Length}: ({point.x}, {point.y})");
        nextCheckpoint++;
    }

    [MenuItem(Menu + "Voltar para o primeiro ponto")]
    private static void ResetCheckpoints()
    {
        nextCheckpoint = 0;
        NextCheckpoint();
    }

    [MenuItem(Menu + "Coletar 1 bateria")]
    private static void CollectOne()
    {
        GameManager.Instance.CollectBattery();
    }

    [MenuItem(Menu + "Vencer a fase")]
    private static void WinLevel()
    {
        GameManager gm = GameManager.Instance;
        while (gm.IsPlaying && !gm.HasAllBatteries) gm.CollectBattery();
        gm.Win();
    }

    [MenuItem(Menu + "Mostrar posição do robô")]
    private static void LogPosition()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) Debug.Log($"[Teste] Robô em {player.transform.position}");
    }

    // Os atalhos só ficam habilitados durante o Play Mode, com uma fase aberta
    [MenuItem(Menu + "Ir para o próximo ponto da fase", true)]
    [MenuItem(Menu + "Voltar para o primeiro ponto", true)]
    [MenuItem(Menu + "Coletar 1 bateria", true)]
    [MenuItem(Menu + "Vencer a fase", true)]
    [MenuItem(Menu + "Mostrar posição do robô", true)]
    private static bool IsPlayingLevel()
    {
        return EditorApplication.isPlaying && GameManager.Instance != null && GameManager.Instance.IsPlaying;
    }

    private static void Teleport(Vector3 position)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        // Move o Rigidbody junto com o Transform e zera a velocidade para não "escorregar"
        Rigidbody body = player.GetComponent<Rigidbody>();
        if (body != null)
        {
            body.linearVelocity = Vector3.zero;
            body.position = position;
        }
        player.transform.position = position;
        Physics.SyncTransforms();
    }
}
