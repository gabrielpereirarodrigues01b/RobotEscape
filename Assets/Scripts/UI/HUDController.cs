using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// HUD da fase, telas de vitória e derrota, pausa e transição entre fases (parte do Gabriel Pereira).
/// Só ESCUTA os eventos do GameManager: não muda nenhuma regra do jogo.
/// A pontuação total entre as fases fica no LevelFlow.
/// Montado pelo menu Robot Escape > Criar HUD e Telas de Fim (prefab Assets/UI/HUDCanvas.prefab).
/// </summary>
public class HUDController : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private TMP_Text batteryText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private GameObject messagePanel;
    [SerializeField] private TMP_Text messageText;

    [Header("Vitória")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TMP_Text winTitleText;
    [SerializeField] private TMP_Text winSubtitleText;
    [SerializeField] private TMP_Text winScoreText;
    [SerializeField] private TMP_Text winHintText;
    [SerializeField] private GameObject nextButton;
    [SerializeField] private RectTransform winButtonsRow;

    [Header("Derrota")]
    [SerializeField] private GameObject losePanel;
    [SerializeField] private TMP_Text loseReasonText;
    [SerializeField] private TMP_Text loseScoreText;

    [Header("Pausa (ESC)")]
    [SerializeField] private GameObject pausePanel;

    [Header("Transição para a próxima fase")]
    [SerializeField] private GameObject transitionPanel;
    [SerializeField] private TMP_Text transitionLevelText;
    [SerializeField] private TMP_Text transitionTitleText;
    [SerializeField] private TMP_Text transitionObjectiveText;
    [SerializeField] private RectTransform transitionBarFill;
    [SerializeField] private TMP_Text transitionStatusText;
    [SerializeField, Min(0f)] private float minimumTransitionTime = 8f;

    [Header("Mensagens")]
    [SerializeField] private float messageDuration = 3f;
    [SerializeField] private float introDuration = 5f;
    [SerializeField] private string menuSceneName = "MainMenu";

    // Altura da linha REINICIAR/MENU com e sem o botão PRÓXIMA FASE acima dela
    private const float ButtonsRowWithNext = -205f;
    private const float ButtonsRowAlone = -110f;

    private GameManager gameManager;
    private Coroutine messageRoutine;
    private string currentScene;
    private bool hasNextLevel;
    private LevelFlow.LevelInfo nextLevel;
    private bool isPaused;
    private bool isTransitioning;

    private void Start()
    {
        // Telas começam escondidas
        SetActiveSafe(winPanel, false);
        SetActiveSafe(losePanel, false);
        SetActiveSafe(messagePanel, false);
        SetActiveSafe(pausePanel, false);
        SetActiveSafe(transitionPanel, false);

        // Fase atual e próxima (a fase 1 zera a pontuação acumulada)
        currentScene = SceneManager.GetActiveScene().name;
        LevelFlow.NotifyLevelStarted(currentScene);
        hasNextLevel = LevelFlow.TryGetNext(currentScene, out nextLevel);
        bool knownLevel = LevelFlow.TryGetLevel(currentScene, out LevelFlow.LevelInfo level);

        if (levelText != null)
            levelText.text = knownLevel ? $"FASE {level.Number}/{LevelFlow.Count} · {level.Title}" : "";

        gameManager = GameManager.Instance;
        if (gameManager == null)
        {
            Debug.LogError("HUDController: não há GameManager na cena.");
            return;
        }

        // Métodos nomeados (e não lambdas) para poder remover os ouvintes no OnDestroy
        gameManager.onBatteriesChanged.AddListener(UpdateBatteries);
        gameManager.onScoreChanged.AddListener(UpdateScore);
        gameManager.onMessage.AddListener(ShowMessage);
        gameManager.onWin.AddListener(ShowWin);
        gameManager.onLose.AddListener(ShowLose);

        // Valores iniciais, caso o Start do GameManager tenha rodado antes deste
        UpdateBatteries(gameManager.BatteriesCollected, gameManager.BatteriesRequired);
        UpdateScore(gameManager.Score);

        string intro = knownLevel
            ? level.Objective
            : $"Colete as {gameManager.BatteriesRequired} baterias para abrir a saída!";
        ShowTimedMessage(intro, introDuration);
    }

    private void OnDestroy()
    {
        if (gameManager == null) return;
        gameManager.onBatteriesChanged.RemoveListener(UpdateBatteries);
        gameManager.onScoreChanged.RemoveListener(UpdateScore);
        gameManager.onMessage.RemoveListener(ShowMessage);
        gameManager.onWin.RemoveListener(ShowWin);
        gameManager.onLose.RemoveListener(ShowLose);
    }

    private void Update()
    {
        if (gameManager == null || isTransitioning) return;

        if (gameManager.IsPlaying)
        {
            if (PausePressed()) SetPaused(!isPaused);
            // R reinicia a fase a qualquer momento (útil se uma caixa ficar presa).
            // Depois de vencer/perder, quem cuida do R é o GameManager
            else if (RestartPressed()) OnRestartClicked();
        }
        else if (gameManager.State == GameState.Won && hasNextLevel && ConfirmPressed())
        {
            OnNextLevelClicked();
        }
    }

    // ------------------------------------------------------------------
    // HUD
    // ------------------------------------------------------------------

    private void UpdateBatteries(int collected, int required)
    {
        if (batteryText != null) batteryText.text = $"BATERIAS: {collected}/{required}";
    }

    // Mostra o total da partida: fases anteriores + fase atual
    private void UpdateScore(int score)
    {
        if (scoreText != null) scoreText.text = $"PONTOS: {LevelFlow.BankedScore + score}";
    }

    private void ShowMessage(string message)
    {
        ShowTimedMessage(message, messageDuration);
    }

    private void ShowTimedMessage(string message, float duration)
    {
        if (messageText == null) return;

        messageText.text = message;
        SetActiveSafe(messagePanel, true);

        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = StartCoroutine(HideMessageAfterDelay(duration));
    }

    // Tempo "real": o jogo pausa (timeScale = 0) ao terminar a fase
    private IEnumerator HideMessageAfterDelay(float duration)
    {
        yield return new WaitForSecondsRealtime(duration);
        SetActiveSafe(messagePanel, false);
        messageRoutine = null;
    }

    private void HideMessage()
    {
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = null;
        SetActiveSafe(messagePanel, false);
    }

    // ------------------------------------------------------------------
    // Fim da fase
    // ------------------------------------------------------------------

    private void ShowWin()
    {
        HideMessage();

        int levelScore = gameManager.Score;
        int total = LevelFlow.BankedScore + levelScore;

        if (winTitleText != null)
            winTitleText.text = hasNextLevel ? "FASE CONCLUÍDA!" : "VOCÊ ESCAPOU!";
        if (winSubtitleText != null)
            winSubtitleText.text = hasNextLevel
                ? $"Próxima fase: {nextLevel.Title}"
                : "Você fugiu da fábrica inteira!";
        if (winScoreText != null)
            winScoreText.text = hasNextLevel
                ? $"PONTOS DA FASE: {levelScore}\nTOTAL: {total}"
                : $"PONTUAÇÃO FINAL: {total}";
        if (winHintText != null)
            winHintText.text = hasNextLevel
                ? "ENTER: próxima fase  ·  R: jogar esta fase de novo"
                : "R: jogar esta fase de novo";

        SetActiveSafe(nextButton, hasNextLevel);
        if (winButtonsRow != null)
            winButtonsRow.anchoredPosition = new Vector2(0f, hasNextLevel ? ButtonsRowWithNext : ButtonsRowAlone);

        SetActiveSafe(winPanel, true);
    }

    private void ShowLose(string reason)
    {
        HideMessage();
        if (loseReasonText != null) loseReasonText.text = reason;
        if (loseScoreText != null) loseScoreText.text = $"PONTUAÇÃO: {LevelFlow.BankedScore + gameManager.Score}";
        SetActiveSafe(losePanel, true);
    }

    // ------------------------------------------------------------------
    // Pausa
    // ------------------------------------------------------------------

    private void SetPaused(bool paused)
    {
        isPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        SetActiveSafe(pausePanel, paused);

        if (paused)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // ------------------------------------------------------------------
    // Botões (ligados no OnClick pela ferramenta de montagem)
    // ------------------------------------------------------------------

    public void OnResumeClicked()
    {
        SetPaused(false);
    }

    public void OnRestartClicked()
    {
        isPaused = false;
        if (gameManager != null)
        {
            gameManager.RestartLevel();
            return;
        }

        // Segurança: recarrega a fase mesmo sem GameManager
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnMenuClicked()
    {
        isPaused = false;
        if (gameManager != null)
        {
            gameManager.GoToMenu();
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    public void OnNextLevelClicked()
    {
        if (isTransitioning || !hasNextLevel) return;
        if (gameManager != null && gameManager.State != GameState.Won) return;

        isTransitioning = true;
        StartCoroutine(LoadNextLevel());
    }

    // ------------------------------------------------------------------
    // Transição: carrega a próxima fase de verdade, com a barra seguindo o progresso real
    // ------------------------------------------------------------------

    private IEnumerator LoadNextLevel()
    {
        SetActiveSafe(winPanel, false);
        HideMessage();

        if (transitionLevelText != null) transitionLevelText.text = $"FASE {nextLevel.Number}/{LevelFlow.Count}";
        if (transitionTitleText != null) transitionTitleText.text = nextLevel.Title;
        if (transitionObjectiveText != null) transitionObjectiveText.text = nextLevel.Objective;
        if (transitionStatusText != null) transitionStatusText.text = "CARREGANDO...";
        SetBar(0f);
        SetActiveSafe(transitionPanel, true);

        // Desenha a tela antes de começar a carregar
        yield return null;

        AsyncOperation operation = SceneManager.LoadSceneAsync(nextLevel.SceneName);
        if (operation == null)
        {
            Debug.LogError($"HUDController: a cena '{nextLevel.SceneName}' não está no Build Settings.");
            SetActiveSafe(transitionPanel, false);
            SetActiveSafe(winPanel, true);
            isTransitioning = false;
            yield break;
        }

        // Só agora guarda os pontos (se a cena não existisse, não somaria duas vezes)
        LevelFlow.BankScore(gameManager != null ? gameManager.Score : 0);
        operation.allowSceneActivation = false;

        // A Unity para o progress em 0.9 até a cena ser ativada
        float elapsed = 0f;
        float shown = 0f;
        while (true)
        {
            elapsed += Time.unscaledDeltaTime;
            float real = Mathf.Clamp01(operation.progress / 0.9f);

            // Enche junto com o tempo mínimo (dá para ler o objetivo), sem passar do progresso real
            float byTime = minimumTransitionTime > 0f ? Mathf.Clamp01(elapsed / minimumTransitionTime) : 1f;
            shown = Mathf.MoveTowards(shown, Mathf.Min(real, byTime), Time.unscaledDeltaTime * 1.5f);
            SetBar(shown);

            if (real >= 1f && shown >= 1f && elapsed >= minimumTransitionTime) break;
            yield return null;
        }

        // Mostra 100% antes de ativar (a ativação segura a tela por um instante)
        if (transitionStatusText != null) transitionStatusText.text = "INICIANDO...";
        yield return null;
        operation.allowSceneActivation = true;
    }

    private void SetBar(float progress)
    {
        if (transitionBarFill != null)
            transitionBarFill.anchorMax = new Vector2(Mathf.Clamp01(progress), 1f);
    }

    // ------------------------------------------------------------------
    // Teclado (Input System, como o resto do projeto)
    // ------------------------------------------------------------------

    private static bool PausePressed()
    {
#if ENABLE_INPUT_SYSTEM
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null && (keyboard.escapeKey.wasPressedThisFrame || keyboard.pKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
#endif
    }

    private static bool RestartPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null && keyboard.rKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.R);
#endif
    }

    private static bool ConfirmPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        return keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
#endif
    }

    private static void SetActiveSafe(GameObject target, bool active)
    {
        if (target != null) target.SetActive(active);
    }
}
