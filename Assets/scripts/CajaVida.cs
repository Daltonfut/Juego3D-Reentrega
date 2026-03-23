using UnityEngine;

public class CajaVida : MonoBehaviour
{
    private GeneracionCajaVida generador;
    private Vida vidaManager;

    void Start()
    {
        generador = FindAnyObjectByType<GeneracionCajaVida>();
        vidaManager = FindAnyObjectByType<Vida>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Jugador"))
        {
            vidaManager.AnadirVida();
            generador.CajaRecogida();
            Destroy(gameObject);
        }
    }
}
