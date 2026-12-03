using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class EntradaNaveJugador1 : MonoBehaviour
{
    [Header("Componentes del jugador")]
    [SerializeField] private Movimiento_Player movimiento;
    [SerializeField] private GravityBody gravedad;
    [SerializeField] private ThirdPersonCamera controlCamara;
    [SerializeField] private Collider colliderJugador;

    [Header("Objeto visual")]
    [Tooltip("Asigna solamente el modelo hijo. No asignes el objeto raíz del jugador.")]
    [SerializeField] private GameObject modeloJugador;

    private Rigidbody rb;

    private NaveEspacial naveCercana;
    private NaveEspacial naveActual;

    private Transform padreOriginal;
    private bool dentroDeNave;

    public bool DentroDeNave => dentroDeNave;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (movimiento == null)
        {
            movimiento = GetComponent<Movimiento_Player>();
        }

        if (gravedad == null)
        {
            gravedad = GetComponent<GravityBody>();
        }

        if (controlCamara == null)
        {
            controlCamara = GetComponent<ThirdPersonCamera>();
        }

        if (colliderJugador == null)
        {
            colliderJugador = GetComponent<Collider>();
        }

        padreOriginal = transform.parent;
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }

        Debug.Log(
            "Interact recibido. Dentro de nave: " + dentroDeNave
        );

        if (dentroDeNave)
        {
            if (naveActual != null)
            {
                naveActual.Salir();
            }
            else
            {
                Debug.LogError(
                    "El jugador está dentro, pero NaveActual es null."
                );
            }

            return;
        }

        if (naveCercana != null)
        {
            naveCercana.Entrar(this);
        }
        else
        {
            Debug.Log(
                "No hay una nave cercana para interactuar."
            );
        }
    }

    public void EntrarEnNave(NaveEspacial nave,Transform puntoJugador)
    {
        if (dentroDeNave || nave == null || puntoJugador == null)
        {
            return;
        }

        dentroDeNave = true;
        naveActual = nave;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        if (movimiento != null)
        {
            movimiento.enabled = false;
        }

        if (gravedad != null)
        {
            gravedad.enabled = false;
        }

        if (controlCamara != null)
        {
            controlCamara.enabled = false;
        }

        if (colliderJugador != null)
        {
            colliderJugador.enabled = false;
        }

        transform.SetParent(puntoJugador);

        transform.SetPositionAndRotation(
            puntoJugador.position,
            puntoJugador.rotation
        );

        if (modeloJugador != null)
        {
            modeloJugador.SetActive(false);
        }
    }

    public void SalirDeNave(Transform puntoSalida)
    {
        if (!dentroDeNave || puntoSalida == null)
            return;

        transform.SetParent(padreOriginal);

        // Primero coloca al jugador en el nuevo planeta o zona.
        transform.SetPositionAndRotation(
            puntoSalida.position,
            puntoSalida.rotation
        );

        // Obliga a Unity a actualizar posiciones físicas antes
        // de reactivar el collider y la gravedad.
        Physics.SyncTransforms();

        if (modeloJugador != null)
            modeloJugador.SetActive(true);

        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        if (colliderJugador != null)
            colliderJugador.enabled = true;

        if (movimiento != null)
            movimiento.enabled = true;

        if (controlCamara != null)
            controlCamara.enabled = true;

        // Reactiva la gravedad al final.
        if (gravedad != null)
        {
            gravedad.ClearGravityZones();
            gravedad.enabled = true;
        }

        dentroDeNave = false;
        naveActual = null;
    }

    public void EstablecerNaveCercana(NaveEspacial nave)
    {
        naveCercana = nave;
    }

    public void QuitarNaveCercana(NaveEspacial nave)
    {
        if (naveCercana == nave)
        {
            naveCercana = null;
        }
    }
}