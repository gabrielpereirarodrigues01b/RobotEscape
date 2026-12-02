using UnityEngine;

/// <summary>
/// Ajuda a reconhecer o jogador mesmo quando o collider está num objeto filho
/// (ex.: modelo do robô dentro do objeto "Player").
/// </summary>
public static class PlayerUtils
{
    public const string PlayerTag = "Player";

    public static bool IsPlayer(Component other)
    {
        if (other == null) return false;
        if (other.CompareTag(PlayerTag)) return true;

        Collider col = other as Collider;
        if (col != null && col.attachedRigidbody != null && col.attachedRigidbody.CompareTag(PlayerTag))
            return true;

        return other.transform.root.CompareTag(PlayerTag);
    }
}
