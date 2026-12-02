using System.Collections;
using UnityEngine;

/// <summary>
/// Porta de saída. Começa TRANCADA e abre sozinha quando o GameManager
/// avisa que as 3 baterias foram coletadas (interação que altera o estado do jogo).
///
/// Duas formas de abrir:
///  - Com Animator (feito pelo Gabriel Gama): dispara o trigger "Open".
///  - Sem Animator: desliza o painel da porta para cima via código.
/// </summary>
public class ExitDoor : MonoBehaviour
{
    [Header("Opção A: Animator (requisito de animação)")]
    [SerializeField] private Animator animator;
    [SerializeField] private string openTriggerName = "Open";

    [Header("Opção B: mover por código (se não houver Animator)")]
    [SerializeField] private Transform doorPanel;
    [SerializeField] private Vector3 openOffset = new Vector3(0f, 3f, 0f);
    [SerializeField] private float openDuration = 1.5f;

    [Header("Bloqueio")]
    [Tooltip("Collider sólido que impede a passagem enquanto a porta está fechada.")]
    [SerializeField] private Collider blockingCollider;

    [Header("Feedback")]
    [SerializeField] private AudioClip openSound;
    [Tooltip("Opcional: luz/lâmpada da porta (vermelha = trancada, verde = liberada).")]
    [SerializeField] private Renderer statusLight;
    [SerializeField] private Color lockedColor = Color.red;
    [SerializeField] private Color unlockedColor = Color.green;

    public bool IsOpen { get; private set; }

    private void Start()
    {
        SetLightColor(lockedColor);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.onAllBatteriesCollected.AddListener(Open);
            if (GameManager.Instance.HasAllBatteries) Open();
        }
        else
        {
            Debug.LogWarning("ExitDoor: não há GameManager na cena.");
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.onAllBatteriesCollected.RemoveListener(Open);
    }

    public void Open()
    {
        if (IsOpen) return;
        IsOpen = true;

        if (blockingCollider != null) blockingCollider.enabled = false;

        if (animator != null)
            animator.SetTrigger(openTriggerName);
        else if (doorPanel != null)
            StartCoroutine(SlideOpen());

        if (openSound != null)
            AudioSource.PlayClipAtPoint(openSound, transform.position);

        SetLightColor(unlockedColor);
    }

    private IEnumerator SlideOpen()
    {
        Vector3 start = doorPanel.localPosition;
        Vector3 end = start + openOffset;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, openDuration);
            doorPanel.localPosition = Vector3.Lerp(start, end, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
    }

    private void SetLightColor(Color color)
    {
        if (statusLight != null) statusLight.material.color = color;
    }
}
