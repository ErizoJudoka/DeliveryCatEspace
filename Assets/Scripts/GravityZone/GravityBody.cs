using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class GravityBody : MonoBehaviour
{
    [Header("Salto")]
    [SerializeField] private float jumpForce = 8f;

    [Header("Detección del suelo")]
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private float groundCheckDistance = 0.2f;
    [SerializeField] private float groundCheckRadius = 0.25f;

    [Header("Alineación planetaria")]
    [SerializeField] private bool alignWithPlanetGravity = true;
    [SerializeField] private float alignmentSpeed = 10f;

    private Rigidbody rb;
    private Collider bodyCollider;

    // Zona direccional que ya teníamos.
    private readonly List<GravityZone> directionalZones = new();

    // Nueva zona para planetas.
    private readonly List<PlanetGravityZone> planetZones = new();

    private GravityZone currentDirectionalZone;
    private PlanetGravityZone currentPlanetZone;

    private Vector3 gravityDirection = Vector3.down;
    private float currentGravityStrength;
    private bool isGrounded;

    public Vector3 GravityDirection => gravityDirection;
    public Vector3 UpDirection => -gravityDirection;
    public bool IsGrounded => isGrounded;
    public bool IsUsingPlanetGravity => currentPlanetZone != null;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        bodyCollider = GetComponent<Collider>();

        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }


    private void OnDisable()
    {
        ClearGravityZones();
    }

    public void ClearGravityZones()
    {
        directionalZones.Clear();
        planetZones.Clear();

        currentDirectionalZone = null;
        currentPlanetZone = null;

        currentGravityStrength = 0f;
        gravityDirection = Vector3.down;
        isGrounded = false;
    }
    private void FixedUpdate()
    {
        RemoveDestroyedZones();
        SelectActiveZones();
        UpdateGravity();
        ApplyGravity();
        CheckGround();

        if (currentPlanetZone != null && alignWithPlanetGravity)
        {
            AlignWithPlanet();
        }
    }

    private void UpdateGravity()
    {
        if (currentPlanetZone != null)
        {
            gravityDirection = currentPlanetZone
                .GetGravityDirection(rb.position);

            currentGravityStrength =
                currentPlanetZone.GravityStrength;

            return;
        }

        if (currentDirectionalZone != null)
        {
            gravityDirection =
                currentDirectionalZone.GravityDirection.normalized;

            currentGravityStrength =
                currentDirectionalZone.GravityStrength;

            return;
        }

        currentGravityStrength = 0f;
    }

    private void ApplyGravity()
    {
        if (currentGravityStrength <= 0f)
            return;

        rb.AddForce(
            gravityDirection * currentGravityStrength,
            ForceMode.Acceleration
        );
    }

    private void CheckGround()
    {
        Vector3 center = bodyCollider.bounds.center;

        Vector3 towardBottom =
            center + gravityDirection * 100f;

        Vector3 bottom =
            bodyCollider.ClosestPoint(towardBottom);

        float colliderExtent =
            Vector3.Distance(center, bottom);

        float castDistance =
            colliderExtent + groundCheckDistance;

        isGrounded = Physics.SphereCast(
            center,
            groundCheckRadius,
            gravityDirection,
            out RaycastHit hit,
            castDistance,
            groundLayers,
            QueryTriggerInteraction.Ignore
        );

        if (!isGrounded)
            return;

        float towardGroundVelocity =
            Vector3.Dot(rb.linearVelocity, gravityDirection);

        if (towardGroundVelocity > 0f)
        {
            rb.linearVelocity -=
                gravityDirection * towardGroundVelocity;
        }
    }

    private void AlignWithPlanet()
    {
        Vector3 desiredUp = UpDirection;

        Vector3 forwardOnSurface = Vector3.ProjectOnPlane(
            transform.forward,
            desiredUp
        );

        if (forwardOnSurface.sqrMagnitude < 0.001f)
        {
            forwardOnSurface = Vector3.ProjectOnPlane(
                transform.right,
                desiredUp
            );
        }

        if (forwardOnSurface.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(
            forwardOnSurface.normalized,
            desiredUp
        );

        rb.MoveRotation(
            Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                alignmentSpeed * Time.fixedDeltaTime
            )
        );
    }

    public void Jump()
    {
        if (!isGrounded || currentGravityStrength <= 0f)
            return;

        Vector3 currentVelocity = rb.linearVelocity;

        float verticalVelocity =
            Vector3.Dot(currentVelocity, UpDirection);

        currentVelocity -=
            UpDirection * verticalVelocity;

        rb.linearVelocity = currentVelocity;

        rb.AddForce(
            UpDirection * jumpForce,
            ForceMode.VelocityChange
        );

        isGrounded = false;
    }

    // Métodos para la zona direccional anterior.

    public void EnterGravityZone(GravityZone zone)
    {
        if (zone == null || directionalZones.Contains(zone))
            return;

        directionalZones.Add(zone);
    }

    public void ExitGravityZone(GravityZone zone)
    {
        if (zone == null)
            return;

        directionalZones.Remove(zone);
    }

    public void EnterPlanetGravityZone(PlanetGravityZone zone)
    {
        if (zone == null || planetZones.Contains(zone))
            return;

        planetZones.Add(zone);
    }

    public void ExitPlanetGravityZone(PlanetGravityZone zone)
    {
        if (zone == null)
            return;

        planetZones.Remove(zone);
    }

    private void SelectActiveZones()
    {
        currentDirectionalZone =
            directionalZones.Count > 0
                ? directionalZones[directionalZones.Count - 1]
                : null;

        currentPlanetZone = null;

        foreach (PlanetGravityZone zone in planetZones)
        {
            if (zone == null)
                continue;

            if (
                currentPlanetZone == null ||
                zone.Priority > currentPlanetZone.Priority
            )
            {
                currentPlanetZone = zone;
            }
        }
    }

    private void RemoveDestroyedZones()
    {
        directionalZones.RemoveAll(zone => zone == null);
        planetZones.RemoveAll(zone => zone == null);
    }

    private void OnDrawGizmosSelected()
    {
        Collider currentCollider = GetComponent<Collider>();

        if (currentCollider == null)
            return;

        Vector3 direction = Application.isPlaying
            ? gravityDirection
            : Vector3.down;

        Vector3 center = currentCollider.bounds.center;
        Vector3 towardBottom =
            center + direction * 100f;

        Vector3 bottom =
            currentCollider.ClosestPoint(towardBottom);

        float castDistance =
            Vector3.Distance(center, bottom)
            + groundCheckDistance;

        Vector3 end =
            center + direction * castDistance;

        Gizmos.color = isGrounded
            ? Color.green
            : Color.red;

        Gizmos.DrawLine(center, end);
        Gizmos.DrawWireSphere(end, groundCheckRadius);
    }
}