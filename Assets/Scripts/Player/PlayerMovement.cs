using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 720f;

    private Rigidbody rb;
    private Vector3 movement;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
        rb.isKinematic = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.constraints |= RigidbodyConstraints.FreezeRotationX
                       | RigidbodyConstraints.FreezeRotationZ;
    }

    private void Update()
    {
        movement = Vector3.zero;

        if (GameManager.Instance != null &&
            !GameManager.Instance.IsPlaying)
            return;

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        float x = 0f;
        float z = 0f;

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            z += 1f;

        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
            z -= 1f;

        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            x += 1f;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            x -= 1f;

        movement = new Vector3(x, 0f, z).normalized;
    }

    private void FixedUpdate()
    {
        bool canMove = GameManager.Instance == null ||
                       GameManager.Instance.IsPlaying;

        Vector3 velocity = canMove
            ? movement * moveSpeed
            : Vector3.zero;

        rb.linearVelocity = new Vector3(
            velocity.x,
            rb.linearVelocity.y,
            velocity.z
        );

        if (canMove && movement.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(movement);

            rb.MoveRotation(
                Quaternion.RotateTowards(
                    rb.rotation,
                    targetRotation,
                    rotationSpeed * Time.fixedDeltaTime
                )
            );
        }
    }
}
