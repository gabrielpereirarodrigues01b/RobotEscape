using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Tela de carregamento do menu (Gabriel Pereira).
/// Carrega a fase de verdade em segundo plano (LoadSceneAsync). A tela fica no mínimo
/// minimumTime segundos (dá tempo de ler o objetivo) e a barra enche aos poucos nesse tempo,
/// sem nunca passar do progresso real do carregamento.
/// </summary>
public class LoadingController : MonoBehaviour
{
    public static LoadingController Instance { get; private set; }

    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Slider progressBar;
    [Tooltip("Tempo mínimo na tela, em segundos (tempo para ler o objetivo da fase).")]
    [SerializeField, Min(0f)] private float minimumTime = 8f;
    [Tooltip("Se marcado, espera uma tecla ou clique depois de carregar (dá tempo de ler o objetivo).")]
    [SerializeField] private bool waitForKey = false;

    private bool isLoading;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void LoadGame(string sceneName)
    {
        if (isLoading) return;   // evita clique duplo
        StartCoroutine(LoadRoutine(sceneName));
    }

    private IEnumerator LoadRoutine(string sceneName)
    {
        isLoading = true;
        if (loadingPanel != null) loadingPanel.SetActive(true);
        if (progressBar == null && loadingPanel != null)
            progressBar = loadingPanel.GetComponentInChildren<Slider>(true);
        SetProgress(0f);

        // Desenha a tela de carregamento antes de começar
        yield return null;

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        if (operation == null)
        {
            Debug.LogError($"LoadingController: a cena '{sceneName}' não está no Build Settings.");
            if (loadingPanel != null) loadingPanel.SetActive(false);
            isLoading = false;
            yield break;
        }
        operation.allowSceneActivation = false;

        // A Unity para o progress em 0.9 até a cena ser ativada
        float elapsed = 0f;
        float shown = 0f;
        while (true)
        {
            elapsed += Time.unscaledDeltaTime;
            float real = Mathf.Clamp01(operation.progress / 0.9f);

            // A barra acompanha o tempo mínimo, mas nunca mostra mais do que já carregou
            float byTime = minimumTime > 0f ? Mathf.Clamp01(elapsed / minimumTime) : 1f;
            float target = Mathf.Min(real, byTime);
            shown = Mathf.MoveTowards(shown, target, Time.unscaledDeltaTime * 1.5f);
            SetProgress(shown);

            if (real >= 1f && shown >= 1f && elapsed >= minimumTime) break;
            yield return null;
        }

        if (waitForKey)
        {
            SetStatus("PRESSIONE QUALQUER TECLA");
            while (!AnyKeyPressed()) yield return null;
        }
        else
        {
            SetStatus("INICIANDO...");
        }

        // Mostra o texto final antes de ativar: a ativação da cena segura a tela por um instante
        yield return null;
        operation.allowSceneActivation = true;
    }

    private void SetProgress(float value)
    {
        if (progressBar != null) progressBar.value = value;
    }

    // Para a animação dos pontinhos e escreve o texto final no mesmo campo
    private void SetStatus(string text)
    {
        if (loadingPanel == null) return;

        LoadingDots dots = loadingPanel.GetComponentInChildren<LoadingDots>(true);
        if (dots == null) return;

        dots.enabled = false;
        TMP_Text label = dots.GetComponent<TMP_Text>();
        if (label != null) label.text = text;
    }

    private static bool AnyKeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        var mouse = UnityEngine.InputSystem.Mouse.current;
        return (keyboard != null && keyboard.anyKey.wasPressedThisFrame) ||
               (mouse != null && mouse.leftButton.wasPressedThisFrame);
#else
        return Input.anyKeyDown;
#endif
    }
}
