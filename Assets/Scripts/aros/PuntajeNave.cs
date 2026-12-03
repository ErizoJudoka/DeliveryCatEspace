using UnityEngine;
using TMPro;

public class PuntajeNave : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textoPuntaje;
    private int puntaje = 0;

    public void SumarPuntos(int cantidad)
    {
        puntaje += cantidad;
        ActualizarUI();
    }

    private void ActualizarUI()
    {
        if (textoPuntaje != null)
            textoPuntaje.text = "Puntaje: " + puntaje;
    }
}
