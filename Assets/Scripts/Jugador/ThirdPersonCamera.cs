using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform cameraTarget;
    [SerializeField] private GravityBody gravityBody;

    [Header("Control del mouse")]
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private bool invertVertical;

    [Header("Límites verticales")]
    [SerializeField] private float minimumPitch = -35f;
    [SerializeField] private float maximumPitch = 70f;

    [Header("Suavizado de la vertical")]
    [SerializeField] private float gravityAlignmentSpeed = 12f;

    private Vector2 lookInput;
    private float pitch;

    private Vector3 currentUp = Vector3.up;
    private Vector3 flatForward;

    private void Awake()
    {
        if (gravityBody == null)
        {
            gravityBody = GetComponent<GravityBody>();
        }
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentUp = gravityBody != null
            ? gravityBody.UpDirection
            : transform.up;

        if (cameraTarget != null)
        {
            flatForward = Vector3.ProjectOnPlane(
                cameraTarget.forward,
                currentUp
            );
        }

        if (flatForward.sqrMagnitude < 0.001f)
        {
            flatForward = Vector3.ProjectOnPlane(
                transform.forward,
                currentUp
            );
        }

        if (flatForward.sqrMagnitude < 0.001f)
        {
            flatForward = Vector3.forward;
        }

        flatForward.Normalize();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }

    private void LateUpdate()
    {
        if (cameraTarget == null)
        {
            return;
        }

        Vector3 targetUp = gravityBody != null
            ? gravityBody.UpDirection
            : transform.up;

        if (targetUp.sqrMagnitude < 0.001f)
        {
            targetUp = Vector3.up;
        }

        targetUp.Normalize();

        // Suaviza el cambio de vertical al caminar por el planeta.
        currentUp = Vector3.Slerp(
            currentUp,
            targetUp,
            gravityAlignmentSpeed * Time.deltaTime
        ).normalized;

        // Transporta el frente anterior al nuevo plano del planeta.
        flatForward = Vector3.ProjectOnPlane(
            flatForward,
            currentUp
        );

        if (flatForward.sqrMagnitude < 0.001f)
        {
            flatForward = Vector3.ProjectOnPlane(
                transform.forward,
                currentUp
            );
        }

        if (flatForward.sqrMagnitude < 0.001f)
        {
            return;
        }

        flatForward.Normalize();

        // Rotación horizontal alrededor de la vertical del planeta.
        float yawDelta =
            lookInput.x * mouseSensitivity;

        flatForward = Quaternion.AngleAxis(
            yawDelta,
            currentUp
        ) * flatForward;

        flatForward = Vector3.ProjectOnPlane(
            flatForward,
            currentUp
        ).normalized;

        // Rotación vertical.
        float verticalMultiplier = invertVertical ? 1f : -1f;

        pitch += lookInput.y
            * mouseSensitivity
            * verticalMultiplier;

        pitch = Mathf.Clamp(
            pitch,
            minimumPitch,
            maximumPitch
        );

        Vector3 cameraRight = Vector3.Cross(
            currentUp,
            flatForward
        ).normalized;

        Vector3 pitchedForward = Quaternion.AngleAxis(
            pitch,
            cameraRight
        ) * flatForward;

        // La cámara siempre conserva la vertical del planeta.
        cameraTarget.rotation = Quaternion.LookRotation(
            pitchedForward,
            currentUp
        );
    }

    private void OnDisable()
    {
        lookInput = Vector2.zero;
    }
}