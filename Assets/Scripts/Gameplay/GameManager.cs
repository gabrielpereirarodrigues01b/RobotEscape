using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

// Estados possíveis da partida.
public enum GameState
{
    Playing,
    Won,
    Lost
}

// Eventos serializáveis (aparecem no Inspector para ligar HUD, áudio etc.).
[System.Serializable] public class IntEvent : UnityEvent<int> { }
[System.Serializable] public class IntIntEvent : UnityEvent<int, int> { }
[System.Serializable] public class StringEvent : UnityEvent<string> { }

/// <summary>
/// Controla o ESTADO DO JOGO na fase RobotFactory:
/// - contador de baterias e pontuação;
/// - avisa quando as 3 baterias foram coletadas (a porta escuta esse evento);
/// - condições de vitória e derrota;
/// - reinício da fase e volta ao menu.
///
/// Existe um GameManager por cena (não usa DontDestroyOnLoad), então ao
/// recarregar a cena tudo volta ao estado inicial automaticamente.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Regras da fase")]
    [SerializeField] private int batteriesRequired = 3;
    [SerializeField] private int pointsPerBattery = 100;
    [SerializeField] private int winBonus = 500;

    [Header("Derrota por queda (segurança extra)")]
    [Tooltip("Se o jogador ficar abaixo desta altura (Y), perde. Funciona mesmo sem KillZone.")]
    [SerializeField] private float fallYLimit = -10f;

    [Header("Cenas")]
    [SerializeField] private string menuSceneName = "MainMenu";

    [Header("Fim de jogo")]
    [Tooltip("Pausa o jogo (Time.timeScale = 0) ao vencer ou perder.")]
    [SerializeField] private bool pauseOnGameEnd = true;

    [Header("Eventos (ligar no Inspector ou via código)")]
    public IntIntEvent onBatteriesChanged = new IntIntEvent();   // (coletadas, necessárias)
    public IntEvent onScoreChanged = new IntEvent();              // (pontuação)
    public UnityEvent onAllBatteriesCollected = new UnityEvent(); // porta libera
    public UnityEvent onWin = new UnityEvent();                   // tela de vitória
    public StringEvent onLose = new StringEvent();                // tela de derrota (motivo)
    public StringEvent onMessage = new StringEvent();             // mensagens curtas para o HUD

    public int BatteriesCollected { get; private set; }
    public int BatteriesRequired => batteriesRequired;
    public int Score { get; private set; }
    public GameState State { get; private set; } = GameState.Playing;
    public bool IsPlaying => State == GameState.Playing;
    public bool HasAllBatteries => BatteriesCollected >= batteriesRequired;

    private Transform player;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Garante que o tempo volta ao normal depois de um reinício.
        Time.timeScale = 1f;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
        else Debug.LogWarning("GameManager: nenhum objeto com a tag 'Player' foi encontrado.");

        // Envia os valores iniciais para o HUD.
        onBatteriesChanged.Invoke(BatteriesCollected, batteriesRequired);
        onScoreChanged.Invoke(Score);
    }

    private void Update()
    {
        if (IsPlaying && player != null && player.position.y < fallYLimit)
        {
            Lose("Você caiu da fábrica!");
        }

        // Atalho: R reinicia depois de vencer/perder.
        if (!IsPlaying && RestartKeyPressed())
        {
            RestartLevel();
        }
    }

    private static bool RestartKeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        // Projeto usa o Input System novo (Active Input Handling = Input System Package).
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null && keyboard.rKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.R);
#else
        return false;
#endif
    }

    // ------------------------------------------------------------------
    // Testes rápidos pelo Inspector (Play Mode): clique na engrenagem do
    // componente GameManager > escolha a opção. Útil para demonstrar as
    // mecânicas mesmo antes da fase estar completa.
    // ------------------------------------------------------------------

    [ContextMenu("Teste: coletar 1 bateria")]
    private void DebugCollectBattery() => CollectBattery();

    [ContextMenu("Teste: vencer")]
    private void DebugWin()
    {
        if (!HasAllBatteries) Debug.Log("[Teste] Vitória forçada (normalmente exige as 3 baterias).");
        Win();
    }

    [ContextMenu("Teste: perder")]
    private void DebugLose() => Lose("Teste de derrota pelo Inspector.");

    [ContextMenu("Teste: reiniciar fase")]
    private void DebugRestart() => RestartLevel();

    // ------------------------------------------------------------------
    // Baterias e pontuação
    // ------------------------------------------------------------------

    /// <summary>Chamado por Battery.cs quando o jogador pega uma bateria.</summary>
    public void CollectBattery()
    {
        if (!IsPlaying) return;

        BatteriesCollected = Mathf.Min(BatteriesCollected + 1, batteriesRequired);
        AddScore(pointsPerBattery);
        onBatteriesChanged.Invoke(BatteriesCollected, batteriesRequired);

        if (HasAllBatteries)
        {
            ShowMessage("Todas as baterias coletadas! A saída foi liberada.");
            onAllBatteriesCollected.Invoke();
        }
        else
        {
            ShowMessage($"Bateria coletada! ({BatteriesCollected}/{batteriesRequired})");
        }
    }

    public void AddScore(int amount)
    {
        if (!IsPlaying) return;
        Score += amount;
        onScoreChanged.Invoke(Score);
    }

    public void ShowMessage(string message)
    {
        onMessage.Invoke(message);
        Debug.Log("[Jogo] " + message);
    }

    // ------------------------------------------------------------------
    // Vitória e derrota
    // ------------------------------------------------------------------

    public void Win()
    {
        if (!IsPlaying) return;

        Score += winBonus;
        onScoreChanged.Invoke(Score);

        State = GameState.Won;
        Debug.Log("[Jogo] VITÓRIA! Pontuação final: " + Score);
        onWin.Invoke();
        EndGame();
    }

    public void Lose(string reason)
    {
        if (!IsPlaying) return;

        State = GameState.Lost;
        Debug.Log("[Jogo] DERROTA: " + reason);
        onLose.Invoke(reason);
        EndGame();
    }

    private void EndGame()
    {
        if (pauseOnGameEnd) Time.timeScale = 0f;

        // Libera o cursor para clicar nos botões das telas de fim.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // ------------------------------------------------------------------
    // Reinício / navegação (ligar nos botões das telas de vitória/derrota)
    // ------------------------------------------------------------------

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}
