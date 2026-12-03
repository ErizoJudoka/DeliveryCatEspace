using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class ControlNaveEspacial : MonoBehaviour
{
    private enum EstadoNave
    {
        Estacionada,
        Despegando,
        Volando,
        Aterrizando
    }

    [Header("Movimiento")]
    [SerializeField] private float velocidadVuelo = 12f;
    [SerializeField] private float velocidadLateral = 8f;
    [SerializeField] private float velocidadVertical = 6f;
    [SerializeField] private float velocidadRotacion = 5f;

    [Header("Control con mouse")]
    [SerializeField] private float sensibilidadMouse = 0.12f;

    [Header("Despegue")]
    [SerializeField] private float alturaDespegue = 4f;
    [SerializeField] private float velocidadDespegue = 4f;

    [Header("Detección de superficie")]
    [SerializeField] private LayerMask capasSuperficie;
    [SerializeField] private Transform puntoDetectorSuelo;
    [SerializeField] private float distanciaDeteccionSuelo = 20f;
    [SerializeField] private float radioDeteccion = 0.5f;

    [Header("Aterrizaje")]
    [SerializeField] private float alturaSobreSuelo = 1f;
    [SerializeField] private float velocidadAterrizaje = 3f;
    [SerializeField] private float distanciaParaAterrizar = 8f;

    [Header("Inclinacion lateral")]

    [SerializeField] private float velocidadPitch = 1f;
    [SerializeField] private float velocidadYaw = 1f;
    [SerializeField] private float velocidadRoll = 80f;
    [SerializeField] private float suavizadoRotacion = 12f;
    private Quaternion rotacionObjetivo;

    [Header("Entrega")]
    [SerializeField] private NaveEspacial naveEspacial;

    private Rigidbody rb;
    private EstadoNave estado = EstadoNave.Estacionada;

    private Vector3 posicionInicioDespegue;
    private bool tienePiloto;

    private RaycastHit ultimoSuelo;
    private bool superficieDetectada;

    public bool TienePiloto => tienePiloto;
    public bool EstaEstacionada => estado == EstadoNave.Estacionada;
    public bool PuedeSalir => estado == EstadoNave.Estacionada;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        rotacionObjetivo = transform.rotation;

        if (naveEspacial == null)
        {
            naveEspacial = GetComponent<NaveEspacial>();
        }
    }

    private void FixedUpdate()
    {
        DetectarSuperficie();

        if (!tienePiloto)
            return;

        switch (estado)
        {
            case EstadoNave.Despegando:
                Despegar();
                break;

            case EstadoNave.Volando:
                Volar();
                break;

            case EstadoNave.Aterrizando:
                Aterrizar();
                break;
        }
    }

    public void ActivarNave()
    {
        if (tienePiloto)
            return;

        tienePiloto = true;
        estado = EstadoNave.Despegando;

        posicionInicioDespegue = rb.position;

        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rotacionObjetivo = rb.rotation;
    }

    public void DesactivarNave()
    {
        tienePiloto = false;
        estado = EstadoNave.Estacionada;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
    }

    private void Despegar()
    {
        Vector3 arriba = transform.up;

        rb.linearVelocity = arriba * velocidadDespegue;

        float alturaActual = Vector3.Distance(
            posicionInicioDespegue,
            rb.position
        );

        if (alturaActual >= alturaDespegue)
        {
            rb.linearVelocity = Vector3.zero;
            estado = EstadoNave.Volando;
        }
    }

    private void Volar()
    {
        LeerRotacionMouse();

        float movimientoAdelante = 0f;
        float movimientoVertical = 0f;
        float rollInput = 0f;

        Keyboard teclado = Keyboard.current;

        if (teclado != null)
        {
            if (teclado.wKey.isPressed)
                movimientoAdelante += 1f;

            if (teclado.sKey.isPressed)
                movimientoAdelante -= 1f;

            // A y D hacen roll libre.
            if (teclado.aKey.isPressed)
                rollInput += 1f;

            if (teclado.dKey.isPressed)
                rollInput -= 1f;

            if (teclado.spaceKey.isPressed)
                movimientoVertical += 1f;

            if (teclado.leftCtrlKey.isPressed)
                movimientoVertical -= 1f;

            if (teclado.shiftKey.wasPressedThisFrame)
                IntentarAterrizar();

            if (teclado.fKey.wasPressedThisFrame)
            {
                if (naveEspacial != null)
                    naveEspacial.IntentarRecogerOEntregar();
            }
        }

        float rollDelta =
            rollInput *
            velocidadRoll *
            Time.fixedDeltaTime;

        Quaternion giroRoll = Quaternion.AngleAxis(
            rollDelta,
            Vector3.forward
        );

        rotacionObjetivo =
            rotacionObjetivo * giroRoll;

        rotacionObjetivo.Normalize();

        Quaternion rotacionSuave = Quaternion.Slerp(
            rb.rotation,
            rotacionObjetivo,
            suavizadoRotacion * Time.fixedDeltaTime
        );

        rb.MoveRotation(rotacionSuave);

        Vector3 velocidadAdelante =
            transform.forward *
            movimientoAdelante *
            velocidadVuelo;

        // Sube respecto a la orientación actual de la nave.
        Vector3 velocidadAscenso =
            transform.up *
            movimientoVertical *
            velocidadVertical;

        rb.linearVelocity =
            velocidadAdelante +
            velocidadAscenso;
    }
    private void LeerRotacionMouse()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null)
            return;

        Vector2 deltaMouse = mouse.delta.ReadValue();

        float pitchDelta =
            -deltaMouse.y *
            sensibilidadMouse *
            velocidadPitch;

        float yawDelta =
            deltaMouse.x *
            sensibilidadMouse *
            velocidadYaw;

        Quaternion giroMouse = Quaternion.Euler(
            pitchDelta,
            yawDelta,
            0f
        );

        // Multiplicar a la derecha aplica el giro en los ejes locales.
        rotacionObjetivo =
            rotacionObjetivo * giroMouse;

        rotacionObjetivo.Normalize();
    }

    private void IntentarAterrizar()
    {
        if (!superficieDetectada)
        {
            Debug.Log("No hay una superficie debajo de la nave.");
            return;
        }

        if (ultimoSuelo.distance > distanciaParaAterrizar)
        {
            Debug.Log("La superficie está demasiado lejos para aterrizar.");
            return;
        }

        estado = EstadoNave.Aterrizando;
        rb.linearVelocity = Vector3.zero;
    }

    private void Aterrizar()
    {
        if (!superficieDetectada)
        {
            estado = EstadoNave.Volando;
            return;
        }

        Vector3 posicionObjetivo =
            ultimoSuelo.point + ultimoSuelo.normal * alturaSobreSuelo;

        Vector3 nuevaPosicion = Vector3.MoveTowards(rb.position, posicionObjetivo, velocidadAterrizaje * Time.fixedDeltaTime);

        rb.MovePosition(nuevaPosicion);

        Vector3 frenteProyectado = Vector3.ProjectOnPlane(transform.forward, ultimoSuelo.normal).normalized;

        if (frenteProyectado.sqrMagnitude > 0.001f)
        {
            Quaternion rotacionObjetivo = Quaternion.LookRotation(frenteProyectado, ultimoSuelo.normal);

            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    rotacionObjetivo,
                    velocidadRotacion * Time.fixedDeltaTime
                )
            );
        }

        float distanciaRestante = Vector3.Distance(rb.position, posicionObjetivo);

        if (distanciaRestante <= 0.08f)
        {
            rb.position = posicionObjetivo;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;

            estado = EstadoNave.Estacionada;

            Debug.Log("La nave ha aterrizado.");
        }
    }

    private void DetectarSuperficie()
    {
        Vector3 origen = puntoDetectorSuelo != null
            ? puntoDetectorSuelo.position
            : transform.position;

        Vector3 direccionAbajo = -transform.up;

        superficieDetectada = Physics.SphereCast(origen, radioDeteccion, direccionAbajo, out ultimoSuelo, distanciaDeteccionSuelo, capasSuperficie, QueryTriggerInteraction.Ignore);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origen = puntoDetectorSuelo != null
            ? puntoDetectorSuelo.position
            : transform.position;

        Vector3 direccionAbajo = -transform.up;
        Vector3 final = origen + direccionAbajo * distanciaDeteccionSuelo;

        Gizmos.color = superficieDetectada
            ? Color.green
            : Color.red;
        Gizmos.DrawLine(origen, final);
        Gizmos.DrawWireSphere(origen, radioDeteccion);
        if (superficieDetectada)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(ultimoSuelo.point, radioDeteccion);

            Gizmos.DrawLine(ultimoSuelo.point, ultimoSuelo.point + ultimoSuelo.normal * 2f);
        }
        else
        {
            Gizmos.DrawWireSphere(final, radioDeteccion);
        }
    }
}