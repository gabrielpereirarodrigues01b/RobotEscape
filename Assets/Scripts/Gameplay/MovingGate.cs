using UnityEngine;

/// <summary>
/// Portão simples que se move entre posição fechada e aberta.
/// Chamado pelos eventos da PressurePlate (Open / Close / Toggle).
/// </summary>
public class MovingGate : MonoBehaviour
{
    [SerializeField] private Vector3 openOffset = new Vector3(0f, 3f, 0f);
    [SerializeField] private float speed = 3f;
    [SerializeField] private bool startOpen = false;

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool isOpen;

    private void Awake()
    {
        closedPosition = transform.localPosition;
        openPosition = closedPosition + openOffset;
        isOpen = startOpen;
        if (startOpen) transform.localPosition = openPosition;
    }

    private void Update()
    {
        Vector3 target = isOpen ? openPosition : closedPosition;
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, target, speed * Time.deltaTime);
    }

    public void Open() { isOpen = true; }
    public void Close() { isOpen = false; }
    public void Toggle() { isOpen = !isOpen; }
}
