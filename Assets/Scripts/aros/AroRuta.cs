using UnityEngine;

public class AroRuta : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        NaveEspacial nave = other.GetComponentInParent<NaveEspacial>();
        if (nave != null)
        {
            // Solo visual, desaparece cuando pasas
            gameObject.SetActive(false);
            Debug.Log("Pasaste por el aro!");
        }
    }
}