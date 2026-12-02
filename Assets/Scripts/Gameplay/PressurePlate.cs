using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Placa de pressão (interação com objeto do cenário).
/// Fica "pressionada" enquanto houver uma caixa (objeto com Rigidbody)
/// ou o jogador em cima dela. Ideal para o Desafio 1: empurrar a caixa
/// até a placa para abrir um portão (MovingGate) que leva até uma bateria.
///
/// Montagem: cubo achatado no chão + BoxCollider marcado como Is Trigger,
/// um pouco mais alto que o cubo para detectar a caixa em cima.
/// </summary>
[RequireComponent(typeof(Collider))]
public class PressurePlate : MonoBehaviour
{
    [SerializeField] private bool playerCanPress = false;
    [Tooltip("Se marcado, depois de pressionada nunca mais solta.")]
    [SerializeField] private bool stayPressed = false;

    [Header("Visual")]
    [SerializeField] private Transform plateVisual;
    [SerializeField] private float pressedDepth = 0.05f;
    [SerializeField] private AudioClip pressSound;

    [Header("Eventos (ex.: ligar MovingGate.Open / MovingGate.Close)")]
    public UnityEvent onPressed = new UnityEvent();
    public UnityEvent onReleased = new UnityEvent();

    public bool IsPressed { get; private set; }

    private readonly HashSet<Collider> objectsOnPlate = new HashSet<Collider>();
    private Vector3 visualStartPos;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void Start()
    {
        if (plateVisual != null) visualStartPos = plateVisual.localPosition;
    }

    private bool CanPress(Collider other)
    {
        if (PlayerUtils.IsPlayer(other)) return playerCanPress;
        return other.attachedRigidbody != null && !other.attachedRigidbody.isKinematic;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!CanPress(other)) return;
        objectsOnPlate.Add(other);
        UpdateState();
    }

    private void OnTriggerExit(Collider other)
    {
        if (objectsOnPlate.Remove(other)) UpdateState();
    }

    private void UpdateState()
    {
        objectsOnPlate.RemoveWhere(c => c == null); // objetos destruídos
        bool shouldBePressed = objectsOnPlate.Count > 0 || (stayPressed && IsPressed);

        if (shouldBePressed == IsPressed) return;
        IsPressed = shouldBePressed;

        if (plateVisual != null)
            plateVisual.localPosition = visualStartPos + (IsPressed ? Vector3.down * pressedDepth : Vector3.zero);

        if (IsPressed)
        {
            if (pressSound != null) AudioSource.PlayClipAtPoint(pressSound, transform.position);
            onPressed.Invoke();
        }
        else
        {
            onReleased.Invoke();
        }
    }
}
