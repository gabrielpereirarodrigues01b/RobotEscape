using UnityEngine;

/// <summary>
/// Área perigosa / buraco. Se o jogador tocar, PERDE.
///
/// Usos:
///  - Buraco: cubo invisível (sem MeshRenderer) com collider trigger dentro do buraco.
///  - Área perigosa (piso elétrico, ácido): cubo vermelho com collider trigger.
///  - Obstáculo sólido mortal: collider normal (não-trigger) -> usa OnCollisionEnter.
///
/// Caixas e outros objetos que caem aqui são ignorados (só o Player perde).
/// </summary>
[RequireComponent(typeof(Collider))]
public class HazardZone : MonoBehaviour
{
    public enum HazardType { Pit, DangerArea }

    [SerializeField] private HazardType type = HazardType.DangerArea;
    [Tooltip("Mensagem mostrada na tela de derrota. Se vazio, usa uma padrão.")]
    [SerializeField] private string customReason = "";
    [SerializeField] private AudioClip hazardSound;

    private void OnTriggerEnter(Collider other)
    {
        TryKill(other);
    }

    private void OnCollisionEnter(Collision collision)
    {
        TryKill(collision.collider);
    }

    private void TryKill(Collider other)
    {
        if (!PlayerUtils.IsPlayer(other)) return;
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;

        if (hazardSound != null)
            AudioSource.PlayClipAtPoint(hazardSound, other.transform.position);

        GameManager.Instance.Lose(GetReason());
    }

    private string GetReason()
    {
        if (!string.IsNullOrEmpty(customReason)) return customReason;
        return type == HazardType.Pit
            ? "O robô caiu em um buraco!"
            : "O robô entrou em uma área perigosa!";
    }
}
