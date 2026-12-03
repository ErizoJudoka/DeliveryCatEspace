using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class EntradaNave : MonoBehaviour
{
    [Header("Referencia de la nave")]
    [SerializeField] private NaveEspacial nave;

    private BoxCollider zonaEntrada;

    private void Awake()
    {
        zonaEntrada = GetComponent<BoxCollider>();

        if (!zonaEntrada.isTrigger)
        {
            Debug.LogWarning(
                "El Box Collider de Entrada debe tener Is Trigger activado.",
                this
            );
        }

        if (nave == null)
        {
            nave = GetComponentInParent<NaveEspacial>();
        }

        if (nave == null)
        {
            Debug.LogError(
                "EntradaNave no encontró NaveEspacial en el objeto padre.",
                this
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        EntradaNaveJugador1 jugador =
            other.GetComponentInParent<EntradaNaveJugador1>();

        if (jugador == null || nave == null)
            return;

        jugador.EstablecerNaveCercana(nave);

        Debug.Log("Presiona E para entrar en la nave.");
    }

    private void OnTriggerStay(Collider other)
    {
        EntradaNaveJugador1 jugador =
            other.GetComponentInParent<EntradaNaveJugador1>();

        if (jugador == null || nave == null)
            return;

        jugador.EstablecerNaveCercana(nave);
    }

    private void OnTriggerExit(Collider other)
    {
        EntradaNaveJugador1 jugador =
            other.GetComponentInParent<EntradaNaveJugador1>();

        if (jugador == null || nave == null)
            return;

        jugador.QuitarNaveCercana(nave);
    }
}
