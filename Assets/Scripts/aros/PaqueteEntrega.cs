using UnityEngine;

public class PaqueteEntrega : MonoBehaviour
{
    [Header("Puntos")]
    [SerializeField] private Transform puntoEntrega;
    [SerializeField] private Transform puntoRecogida;

    private bool recogido = false;
    private NaveEspacial naveQueLleva;
    private Transform padreOriginal;

    public bool Recogido => recogido;
    public Transform PuntoEntrega => puntoEntrega;

    private void Awake()
    {
        padreOriginal = transform.parent;
    }

    public bool IntentarRecoger(NaveEspacial nave, Transform puntoCarga)
    {
        if (recogido || nave == null || puntoCarga == null) return false;

        recogido = true;
        naveQueLleva = nave;

        transform.SetParent(puntoCarga);
        transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

        // Avisar al gestor que ya lo recogió
        GestorEntregasNave gestor = FindFirstObjectByType<GestorEntregasNave>();
        if (gestor != null) gestor.PaqueteRecogido(this);

        Debug.Log("Paquete recogido. Llévalo a su punto de entrega.");
        return true;
    }

    public bool IntentarEntregar()
    {
        if (!recogido || naveQueLleva == null) return false;

        GestorEntregasNave gestor = FindFirstObjectByType<GestorEntregasNave>();
        if (gestor != null && !gestor.EsEntregaCorrecta(this))
        {
            Debug.Log("Este no es el punto de entrega correcto.");
            return false;
        }

        // Soltar
        transform.SetParent(padreOriginal);
        if (puntoEntrega != null)
        {
            transform.position = puntoEntrega.position;
            transform.rotation = puntoEntrega.rotation;
        }

        recogido = false;
        naveQueLleva.LiberarPaquete();
        naveQueLleva = null;

        if (gestor != null) gestor.PaqueteEntregado(this);

        Debug.Log("Paquete entregado!");
        gameObject.SetActive(false); // o Destroy(gameObject) si quieres que desaparezca
        return true;
    }

    // Detecta si la nave está cerca para recoger
    private void OnTriggerEnter(Collider other)
    {
        NaveEspacial nave = other.GetComponentInParent<NaveEspacial>();
        if (nave != null && !recogido)
        {
            nave.EstablecerPaqueteCercano(this);
            Debug.Log("Presiona F para recoger el paquete.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        NaveEspacial nave = other.GetComponentInParent<NaveEspacial>();
        if (nave != null)
        {
            nave.QuitarPaqueteCercano(this);
        }
    }
}