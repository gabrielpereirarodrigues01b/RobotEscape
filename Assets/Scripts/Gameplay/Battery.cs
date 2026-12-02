using UnityEngine;

/// <summary>
/// Bateria coletável. Usar como PREFAB e colocar 3 instâncias na fase
/// (atende ao requisito "prefab com pelo menos duas instâncias").
///
/// Quando o jogador entra no trigger:
///  1. avisa o GameManager (conta bateria + pontos -> HUD atualiza);
///  2. toca o som de coleta (efeito sonoro acionado por evento);
///  3. some da cena.
/// </summary>
[RequireComponent(typeof(Collider))]
public class Battery : MonoBehaviour
{
    [Header("Áudio / efeito")]
    [SerializeField] private AudioClip collectSound;
    [SerializeField, Range(0f, 1f)] private float collectVolume = 1f;
    [Tooltip("Opcional: partícula/objeto criado no momento da coleta.")]
    [SerializeField] private GameObject collectEffect;

    [Header("Animação simples (girar e flutuar)")]
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float bobHeight = 0.15f;
    [SerializeField] private float bobSpeed = 2f;

    private Vector3 startPosition;
    private bool collected;

    // Chamado ao adicionar o componente no Inspector: já deixa o collider como trigger.
    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        float offsetY = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = startPosition + Vector3.up * offsetY;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected || !PlayerUtils.IsPlayer(other)) return;
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;

        collected = true;
        GameManager.Instance.CollectBattery();

        if (collectSound != null)
            AudioSource.PlayClipAtPoint(collectSound, transform.position, collectVolume);

        if (collectEffect != null)
            Instantiate(collectEffect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
