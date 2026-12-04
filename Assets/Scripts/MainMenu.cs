using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Painéis")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject howToPlayPanel; // CommandsPanel importado do ApexGP

    [Header("Volume")]
    [SerializeField] private Slider volumeSlider;

    [Header("Cena do jogo")]
    [SerializeField] private string gameSceneName = "SampleScene";

    // Chave usada para salvar o volume entre execuções
    private const string VolumeKey = "MasterVolume";

    private void Start()
    {
        // Garante que o jogo não fique pausado ao voltar de uma partida
        Time.timeScale = 1f;

        // Carrega o volume salvo (padrão: 1 = máximo)
        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        AudioListener.volume = savedVolume;

        if (volumeSlider != null)
        {
            // Define o valor sem disparar o evento e depois registra o listener
            volumeSlider.SetValueWithoutNotify(savedVolume);
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        }

        ShowMain();

#if UNITY_WEBGL && !UNITY_EDITOR
        // No navegador o Application.Quit não fecha nada: esconde o botão SAIR
        HideExitButton();
#endif
    }

    // Procura o botão pelo nome do objeto ("Exit") dentro do painel principal
    private void HideExitButton()
    {
        if (mainPanel == null) return;

        foreach (Transform child in mainPanel.GetComponentsInChildren<Transform>(true))
        {
            if (child.name != "Exit") continue;
            child.gameObject.SetActive(false);
            return;
        }
    }

    private void OnDestroy()
    {
        // Remove o listener para evitar chamadas em objeto destruído
        if (volumeSlider != null)
            volumeSlider.onValueChanged.RemoveListener(OnVolumeChanged);
    }

    // Botão Jogar: usa a tela de loading se ela existir; senão, carrega direto
    public void OnPlayClicked()
    {
        if (LoadingController.Instance != null)
            LoadingController.Instance.LoadGame(gameSceneName);
        else
            SceneManager.LoadScene(gameSceneName);
    }

    // Navegação entre os painéis
    public void OnOptionsClicked() => ShowOnly(optionsPanel);
    public void OnHowToPlayClicked() => ShowOnly(howToPlayPanel);
    public void OnBackToOptionsClicked() => ShowOnly(optionsPanel);
    public void OnBackClicked() => ShowMain();

    // Botão Sair
    public void OnExitClicked()
    {
        Application.Quit();

#if UNITY_EDITOR
        // Dentro do editor, Application.Quit não faz nada, então paramos o Play
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // Chamado quando o slider muda: aplica e salva o volume
    private void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VolumeKey, value);
    }

    private void ShowMain() => ShowOnly(mainPanel);

    // Mostra só o painel indicado e esconde os outros
    private void ShowOnly(GameObject panelToShow)
    {
        SetActiveSafe(mainPanel, panelToShow == mainPanel);
        SetActiveSafe(optionsPanel, panelToShow == optionsPanel);
        SetActiveSafe(howToPlayPanel, panelToShow == howToPlayPanel);
    }

    // Ignora campos vazios no Inspector, evitando NullReferenceException
    private static void SetActiveSafe(GameObject panel, bool active)
    {
        if (panel != null) panel.SetActive(active);
    }
}