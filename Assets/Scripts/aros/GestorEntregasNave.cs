using System.Collections.Generic;
using UnityEngine;

public class GestorEntregasNave : MonoBehaviour
{
    [Header("Entregas")]
    [SerializeField] private List<PaqueteEntrega> paquetesPorEntregar = new();
    [SerializeField] private PuntajeNave puntaje;

    [Header("Aros de ruta")]
    [SerializeField] private GameObject prefabAro;
    [SerializeField] private Transform puntoActualDestino;

    private PaqueteEntrega paqueteActual;
    private List<GameObject> arosActivos = new();

    private void Start()
    {
        if (paquetesPorEntregar.Count > 0)
        {
            paqueteActual = paquetesPorEntregar[0];
            MostrarDestinoRecogida();
        }
    }

    public void PaqueteRecogido(PaqueteEntrega paquete)
    {
        // Ahora el destino es entregar
        MostrarDestinoEntrega(paquete);
    }

    public void PaqueteEntregado(PaqueteEntrega paquete)
    {
        if (puntaje != null) puntaje.SumarPuntos(100);

        paquetesPorEntregar.Remove(paquete);
        LimpiarAros();

        if (paquetesPorEntregar.Count > 0)
        {
            paqueteActual = paquetesPorEntregar[0];
            MostrarDestinoRecogida();
            Debug.Log("Nueva entrega disponible!");
        }
        else
        {
            Debug.Log("¡Todas las entregas completadas!");
        }
    }

    public bool EsEntregaCorrecta(PaqueteEntrega paquete)
    {
        // Si solo hay un destino activo, es correcto si es el paquete actual
        return paquete == paqueteActual;
    }

    private void MostrarDestinoRecogida()
    {
        if (paqueteActual == null) return;
        // Aquí puedes poner el aro en la posición del paquete
        GenerarAro(paqueteActual.transform.position);
    }

    private void MostrarDestinoEntrega(PaqueteEntrega paquete)
    {
        LimpiarAros();
        if (paquete.PuntoEntrega != null)
            GenerarAro(paquete.PuntoEntrega.position);
    }

    private void GenerarAro(Vector3 posicion)
    {
        if (prefabAro == null) return;
        GameObject aro = Instantiate(prefabAro, posicion, Quaternion.identity);
        arosActivos.Add(aro);
    }

    private void LimpiarAros()
    {
        foreach (var aro in arosActivos)
            if (aro != null) Destroy(aro);
        arosActivos.Clear();
    }
}