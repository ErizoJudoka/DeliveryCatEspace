using UnityEngine;

[RequireComponent(typeof(Collider))]
public class GravityZone : MonoBehaviour
{
    [Header("Configuración de gravedad")]
    [SerializeField] private float gravityStrength = 25f;
    [SerializeField] private bool showDirection = true;

    public float GravityStrength => gravityStrength;
    public Vector3 GravityDirection => -transform.up;

    private void Reset()
    {
        Collider zoneCollider = GetComponent<Collider>();
        zoneCollider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        GravityBody gravityBody = other.GetComponentInParent<GravityBody>();

        if (gravityBody != null)
        {
            gravityBody.EnterGravityZone(this);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        GravityBody gravityBody =
            other.GetComponentInParent<GravityBody>();

        if (gravityBody != null && gravityBody.enabled)
        {
            gravityBody.EnterGravityZone(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        GravityBody gravityBody = other.GetComponentInParent<GravityBody>();

        if (gravityBody != null)
        {
            gravityBody.ExitGravityZone(this);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!showDirection)
            return;

        Gizmos.color = Color.cyan;

        Vector3 start = transform.position;
        Vector3 end = start + GravityDirection * 2f;

        Gizmos.DrawLine(start, end);
        Gizmos.DrawSphere(end, 0.1f);
    }
}