using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(GravityBody))]
public class Movimiento_Player : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Rotación")]
    [SerializeField] private float rotationSpeed = 12f;
    [SerializeField] private bool rotateWithCamera = true;

    [Header("Referencia de cámara")]
    [SerializeField] private Transform cameraTransform;

    private Rigidbody rb;
    private GravityBody gravityBody;

    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        gravityBody = GetComponent<GravityBody>();

        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            gravityBody.Jump();
        }
    }

    private void FixedUpdate()
    {
        MovePlayer();

        if (rotateWithCamera)
        {
            RotatePlayerWithCamera();
        }
    }

    private void MovePlayer()
    {
        Vector3 upDirection = gravityBody.UpDirection;

        Vector3 forward;
        Vector3 right;

        if (cameraTransform != null)
        {
            forward = Vector3.ProjectOnPlane(cameraTransform.forward,upDirection).normalized;

            right = Vector3.ProjectOnPlane(cameraTransform.right,upDirection).normalized;
        }
        else
        {
            forward = Vector3.ProjectOnPlane(transform.forward,upDirection).normalized;

            right = Vector3.ProjectOnPlane(transform.right, upDirection).normalized;
        }

        Vector3 movement =
            forward * moveInput.y +right * moveInput.x;

        if (movement.sqrMagnitude > 1f)
        {
            movement.Normalize();
        }

        Vector3 currentVelocity = rb.linearVelocity;
        Vector3 verticalVelocity =Vector3.Project(currentVelocity, upDirection);

        Vector3 horizontalVelocity =movement * moveSpeed;

        rb.linearVelocity =horizontalVelocity + verticalVelocity;
    }

    private void RotatePlayerWithCamera()
    {
        if (cameraTransform == null)
            return;

        Vector3 upDirection = gravityBody.UpDirection;
        Vector3 cameraForward = Vector3.ProjectOnPlane(cameraTransform.forward,upDirection);
        if (cameraForward.sqrMagnitude < 0.001f)
            return;

        cameraForward.Normalize();

        Quaternion targetRotation = Quaternion.LookRotation(cameraForward,upDirection);

        Quaternion smoothRotation = Quaternion.Slerp(rb.rotation,targetRotation,rotationSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(smoothRotation);
    }
}