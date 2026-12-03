using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(200)]
[RequireComponent(typeof(SphereCollider))]
public class ColisionCamaraTrigger : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform cameraTarget;
    [SerializeField] private GravityBody gravityBody;

    [Header("Posición de la cámara")]
    [SerializeField] private float distanciaNormal = 4f;
    [SerializeField] private float altura = 0f;
    [SerializeField] private float desplazamientoLateral = 0f;
    [SerializeField] private float distanciaMinima = 0.35f;

    [Header("Detección")]
    [SerializeField] private LayerMask capasSolidas;
    [SerializeField] private float radioDeteccion = 0.25f;
    [SerializeField] private float separacionPared = 0.12f;

    [Header("Suavizado")]
    [SerializeField] private float velocidadAcercamiento = 20f;
    [SerializeField] private float velocidadRegreso = 7f;

    private SphereCollider sphereTrigger;

    private readonly HashSet<Collider> obstaculosDentro =
        new HashSet<Collider>();

    private float distanciaActual;
    private bool estaTocandoSolido;

    private void Awake()
    {
        sphereTrigger = GetComponent<SphereCollider>();

        sphereTrigger.isTrigger = true;
        sphereTrigger.radius = radioDeteccion;

        distanciaActual = distanciaNormal;
    }

    private void OnValidate()
    {
        SphereCollider sphere = GetComponent<SphereCollider>();

        if (sphere != null)
        {
            sphere.isTrigger = true;
            sphere.radius = Mathf.Max(0.01f, radioDeteccion);
        }

        distanciaNormal = Mathf.Max(0.1f, distanciaNormal);

        distanciaMinima = Mathf.Clamp(
            distanciaMinima,
            0.05f,
            distanciaNormal
        );
    }

    private void LateUpdate()
    {
        if (cameraTarget == null)
            return;

        LimpiarObstaculosDestruidos();

        estaTocandoSolido = obstaculosDentro.Count > 0;

        Vector3 arriba = gravityBody != null
            ? gravityBody.UpDirection
            : cameraTarget.up;

        if (arriba.sqrMagnitude < 0.001f)
            arriba = Vector3.up;

        arriba.Normalize();

        /*
         * IMPORTANTE:
         * Usamos cameraTarget.forward directamente.
         *
         * No usamos ProjectOnPlane porque eso elimina
         * la inclinación vertical del mouse.
         */
        Vector3 direccionVista = cameraTarget.forward.normalized;

        Vector3 derecha = cameraTarget.right.normalized;

        /*
         * El origen del SphereCast sigue la orientación completa
         * del CameraTarget, incluida la inclinación vertical.
         */
        Vector3 origen =
            cameraTarget.position +
            arriba * altura +
            derecha * desplazamientoLateral;

        /*
         * La cámara se coloca detrás de la dirección completa,
         * no solamente detrás de la dirección horizontal.
         */
        Vector3 direccionHaciaCamara = -direccionVista;

        float distanciaObjetivo = distanciaNormal;

        bool encontroSolido = Physics.SphereCast(
            origen,
            radioDeteccion,
            direccionHaciaCamara,
            out RaycastHit hit,
            distanciaNormal,
            capasSolidas,
            QueryTriggerInteraction.Ignore
        );

        if (encontroSolido)
        {
            distanciaObjetivo = Mathf.Clamp(
                hit.distance - separacionPared,
                distanciaMinima,
                distanciaNormal
            );
        }
        else if (estaTocandoSolido)
        {
            /*
             * Protección cuando la cámara ya comenzó
             * dentro de una superficie.
             */
            distanciaObjetivo = distanciaMinima;
        }

        float velocidad =
            distanciaObjetivo < distanciaActual
                ? velocidadAcercamiento
                : velocidadRegreso;

        distanciaActual = Mathf.MoveTowards(
            distanciaActual,
            distanciaObjetivo,
            velocidad * Time.deltaTime
        );

        Vector3 posicionFinal =
            origen +
            direccionHaciaCamara * distanciaActual;

        transform.position = posicionFinal;

        /*
         * La cámara mira al origen orbital.
         * Conserva como arriba la superficie del planeta.
         */
        Vector3 haciaObjetivo =
            origen - posicionFinal;

        if (haciaObjetivo.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(
                haciaObjetivo.normalized,
                arriba
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!EsObstaculo(other))
            return;

        obstaculosDentro.Add(other);
    }

    private void OnTriggerStay(Collider other)
    {
        if (!EsObstaculo(other))
            return;

        obstaculosDentro.Add(other);
    }

    private void OnTriggerExit(Collider other)
    {
        obstaculosDentro.Remove(other);
    }

    private bool EsObstaculo(Collider other)
    {
        if (other == null || other.isTrigger)
            return false;

        int capa = 1 << other.gameObject.layer;

        return (capasSolidas.value & capa) != 0;
    }

    private void LimpiarObstaculosDestruidos()
    {
        obstaculosDentro.RemoveWhere(
            obstaculo =>
                obstaculo == null ||
                !obstaculo.enabled ||
                !obstaculo.gameObject.activeInHierarchy
        );
    }

    private void OnDisable()
    {
        obstaculosDentro.Clear();
        estaTocandoSolido = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (cameraTarget == null)
            return;

        Vector3 arriba = gravityBody != null
            ? gravityBody.UpDirection
            : cameraTarget.up;

        if (arriba.sqrMagnitude < 0.001f)
            arriba = Vector3.up;

        arriba.Normalize();

        Vector3 direccionVista =
            cameraTarget.forward.normalized;

        Vector3 derecha =
            cameraTarget.right.normalized;

        Vector3 origen =
            cameraTarget.position +
            arriba * altura +
            derecha * desplazamientoLateral;

        Vector3 posicionIdeal =
            origen -
            direccionVista * distanciaNormal;

        Gizmos.color = estaTocandoSolido
            ? Color.red
            : Color.cyan;

        Gizmos.DrawLine(
            origen,
            posicionIdeal
        );

        Gizmos.DrawWireSphere(
            posicionIdeal,
            radioDeteccion
        );
    }
}