using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class PlanetGravityZone : MonoBehaviour
{
    [Header("Gravedad del planeta")]
    [SerializeField] private float gravityStrength = 25f;

    [Header("Prioridad")]
    [Tooltip("Una zona con mayor prioridad reemplaza a una zona con menor prioridad.")]
    [SerializeField] private int priority = 10;

    [Header("Gizmos")]
    [SerializeField] private bool showGizmos = true;
    [SerializeField]
    private Color gizmoColor =
        new Color(1f, 0f, 1f, 0.35f);

    private SphereCollider sphereZone;

    public float GravityStrength => gravityStrength;
    public int Priority => priority;

    private void Awake()
    {
        sphereZone = GetComponent<SphereCollider>();
        sphereZone.isTrigger = true;
    }

    private void Reset()
    {
        sphereZone = GetComponent<SphereCollider>();
        sphereZone.isTrigger = true;
    }

    public Vector3 GetGravityDirection(Vector3 bodyPosition)
    {
        Vector3 directionToCenter =
            transform.position - bodyPosition;

        if (directionToCenter.sqrMagnitude < 0.0001f)
        {
            return Vector3.down;
        }

        return directionToCenter.normalized;
    }

    private void OnTriggerEnter(Collider other)
    {
        GravityBody gravityBody =
            other.GetComponentInParent<GravityBody>();

        if (gravityBody != null)
        {
            gravityBody.EnterPlanetGravityZone(this);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        GravityBody gravityBody =
            other.GetComponentInParent<GravityBody>();

        if (gravityBody != null && gravityBody.enabled)
        {
            gravityBody.EnterPlanetGravityZone(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        GravityBody gravityBody =
            other.GetComponentInParent<GravityBody>();

        if (gravityBody != null)
        {
            gravityBody.ExitPlanetGravityZone(this);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!showGizmos)
            return;

        SphereCollider zone = GetComponent<SphereCollider>();

        if (zone == null)
            return;

        Vector3 center = transform.TransformPoint(zone.center);

        float largestScale = Mathf.Max(
            Mathf.Abs(transform.lossyScale.x),
            Mathf.Abs(transform.lossyScale.y),
            Mathf.Abs(transform.lossyScale.z)
        );

        float worldRadius = zone.radius * largestScale;

        Gizmos.color = gizmoColor;
        Gizmos.DrawWireSphere(center, worldRadius);

        Gizmos.color = Color.magenta;

        DrawDirection(center, Vector3.up, worldRadius);
        DrawDirection(center, Vector3.down, worldRadius);
        DrawDirection(center, Vector3.right, worldRadius);
        DrawDirection(center, Vector3.left, worldRadius);
        DrawDirection(center, Vector3.forward, worldRadius);
        DrawDirection(center, Vector3.back, worldRadius);
    }

    private void DrawDirection(
        Vector3 center,
        Vector3 direction,
        float radius
    )
    {
        Vector3 start = center + direction * radius;
        Vector3 end = Vector3.Lerp(start, center, 0.35f);

        Gizmos.DrawLine(start, end);
        Gizmos.DrawWireSphere(end, radius * 0.025f);
    }
}