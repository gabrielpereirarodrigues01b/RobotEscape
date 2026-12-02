using UnityEngine;

/// <summary>
/// Área de saída (trigger atrás da porta). Se o jogador chegar aqui com as
/// 3 baterias, VENCE. Se chegar sem elas, recebe um aviso.
/// </summary>
[RequireComponent(typeof(Collider))]
public class ExitZone : MonoBehaviour
{
    [SerializeField] private string lockedMessage = "A porta está trancada. Colete as 3 baterias!";

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!PlayerUtils.IsPlayer(other)) return;

        GameManager gm = GameManager.Instance;
        if (gm == null || !gm.IsPlaying) return;

        if (gm.HasAllBatteries)
            gm.Win();
        else
            gm.ShowMessage(lockedMessage);
    }
}
