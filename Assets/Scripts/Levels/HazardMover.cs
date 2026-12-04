using UnityEngine;

/// <summary>
/// Faz um perigo (a cerca de laser da Fase 3) ir e voltar entre a posição inicial e
/// inicial + travel, desacelerando nas pontas como um carrinho em trilho.
/// Usa Rigidbody cinemático: é o jeito certo de mover um collider na física da Unity,
/// e garante que o trigger do HazardZone detecte o robô mesmo em movimento.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class HazardMover : MonoBehaviour
{
    [Tooltip("Deslocamento total no espaço do mundo (ex.: X = 39 varre 39 m para a direita).")]
    [SerializeField] private Vector3 travel = new Vector3(10f, 0f, 0f);
    [Tooltip("Tempo de ida e volta, em segundos.")]
    [SerializeField] private float period = 6f;
    [Tooltip("Ponto de partida no ciclo (0 a 1). 0.5 começa do outro lado.")]
    [SerializeField, Range(0f, 1f)] private float phase = 0f;

    private Rigidbody body;
    private Vector3 startPosition;
    private float timer;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        body.interpolation = RigidbodyInterpolation.Interpolate;

        startPosition = transform.position;
        timer = phase * period;
        transform.position = PositionAt(timer);
    }

    private void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;
        body.MovePosition(PositionAt(timer));
    }

    private Vector3 PositionAt(float time)
    {
        float angle = time / Mathf.Max(0.1f, period) * Mathf.PI * 2f;
        float progress = 0.5f - 0.5f * Mathf.Cos(angle);
        return startPosition + travel * progress;
    }

    // Mostra o trilho na Scene view quando o objeto está selecionado
    private void OnDrawGizmosSelected()
    {
        Vector3 from = Application.isPlaying ? startPosition : transform.position;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(from, from + travel);
    }
}
