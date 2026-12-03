using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ZonaEntradaNave : MonoBehaviour
{
    [SerializeField] private NaveEspacial nave;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
        nave = GetComponentInParent<NaveEspacial>();
    }

    private void Awake()
    {
        if (nave == null)
        {
            nave = GetComponentInParent<NaveEspacial>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        EntradaNaveJugador1 jugador =other.GetComponentInParent<EntradaNaveJugador1>();

        if (jugador == null)
            return;

        jugador.EstablecerNaveCercana(nave);

        Debug.Log("Presiona E para entrar en la nave.");
    }

    private void OnTriggerExit(Collider other)
    {
        EntradaNaveJugador1 jugador =other.GetComponentInParent<EntradaNaveJugador1>();

        if (jugador == null)
            return;

        jugador.QuitarNaveCercana(nave);
    }
}