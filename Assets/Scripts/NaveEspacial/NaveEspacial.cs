using UnityEngine;

public class NaveEspacial : MonoBehaviour
{
    [Header("Puntos de la nave")]
    [SerializeField] private Transform puntoJugador;
    [SerializeField] private Transform puntoSalida;

    [Header("Cámaras de Cinemachine")]
    [SerializeField] private GameObject camaraJugador;
    [SerializeField] private GameObject camaraNave;

    [Header("Control de la nave")]
    [SerializeField] private ControlNaveEspacial controlNave;

    // === NUEVO: SISTEMA DE CARGA (del dron) ===
    [Header("Carga / Paquete")]
    [SerializeField] private Transform puntoCarga;
    [SerializeField] private PaqueteEntrega paqueteActual;
    [SerializeField] private PaqueteEntrega paqueteCercano;

    private EntradaNaveJugador1 jugadorDentro;

    public bool TieneJugador => jugadorDentro != null;
    public bool TienePaquete => paqueteActual != null;
    public PaqueteEntrega PaqueteActual => paqueteActual;

    private void Awake()
    {
        if (controlNave == null)
        {
            controlNave = GetComponent<ControlNaveEspacial>();
        }
    }

    private void Start()
    {
        if (camaraNave != null)
        {
            camaraNave.SetActive(false);
        }
    }

    public void Entrar(EntradaNaveJugador1 jugador)
    {
        if (jugador == null || TieneJugador)
            return;

        if (puntoJugador == null)
        {
            Debug.LogError(
                "No se asignó PuntoJugador en NaveEspacial."
            );
            return;
        }

        jugadorDentro = jugador;
        jugador.EntrarEnNave(this, puntoJugador);

        if (camaraJugador != null)
            camaraJugador.SetActive(false);

        if (camaraNave != null)
            camaraNave.SetActive(true);

        if (controlNave != null)
            controlNave.ActivarNave();

        Debug.Log("Jugador dentro de la nave.");
    }

    public void Salir()
    {
        Debug.Log(
            "NaveEspacial recibió la solicitud para salir."
        );

        if (!TieneJugador)
        {
            Debug.LogWarning(
                "La nave no tiene un jugador registrado."
            );
            return;
        }

        if (controlNave != null && !controlNave.PuedeSalir)
        {
            Debug.LogWarning(
                "La nave todavía no está completamente estacionada."
            );
            return;
        }

        if (puntoSalida == null)
        {
            Debug.LogError(
                "No se asignó PuntoSalida en NaveEspacial."
            );
            return;
        }

        EntradaNaveJugador1 jugador = jugadorDentro;
        jugadorDentro = null;

        if (controlNave != null)
            controlNave.DesactivarNave();

        jugador.SalirDeNave(puntoSalida);

        if (camaraNave != null)
            camaraNave.SetActive(false);

        if (camaraJugador != null)
            camaraJugador.SetActive(true);

        Debug.Log("Jugador salió correctamente de la nave.");
    }
    public void IntentarRecogerOEntregar()
    {
        // Si ya lleva paquete, intenta entregar
        if (TienePaquete)
        {
            if (paqueteActual.IntentarEntregar())
            {
                paqueteActual = null;
            }
            return;
        }

        // Si no lleva, intenta recoger el cercano
        if (paqueteCercano != null)
        {
            if (paqueteCercano.IntentarRecoger(this, puntoCarga))
            {
                paqueteActual = paqueteCercano;
                paqueteCercano = null;
            }
        }
        else
        {
            Debug.Log("No hay paquete cercano para recoger.");
        }
    }

    public void EstablecerPaqueteCercano(PaqueteEntrega paquete)
    {
        paqueteCercano = paquete;
    }

    public void QuitarPaqueteCercano(PaqueteEntrega paquete)
    {
        if (paqueteCercano == paquete)
            paqueteCercano = null;
    }

    public void LiberarPaquete()
    {
        paqueteActual = null;
    }
}