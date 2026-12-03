using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Painéis")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject optionsPanel;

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
    }

    private void OnDestroy()
    {
        // Remove o listener para evitar chamadas em objeto destruído
        if (volumeSlider != null)
            volumeSlider.onValueChanged.RemoveListener(OnVolumeChanged);
    }

    // Botão Jogar: carrega direto a fase
    public void OnPlayClicked()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    // Botão Opções: abre o painel de volume e como jogar
    public void OnOptionsClicked()
    {
        mainPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    // Botão Voltar: volta ao menu principal
    public void OnBackClicked()
    {
        ShowMain();
    }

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

    private void ShowMain()
    {
        mainPanel.SetActive(true);
        optionsPanel.SetActive(false);
    }
}
