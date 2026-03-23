using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Vida : MonoBehaviour
{
    private int vida;
    public TMP_Text textoVidaValor;
    public TimerEnemigo timerEnemigo;
    public Jugador jugador;
    public GameObject puntoInicial;
    public GeneracionEnemigos generadorEnemigos;


    void Start()
    {
        vida = 2;
        textoVidaValor.text = vida.ToString();
    }

    void Update()
    {
        
    }

    public void RestarVida()
    {
        vida--;
        textoVidaValor.text = vida.ToString();

        if (vida <= 0)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            SceneManager.LoadScene(4);
        }
        jugador.characterController.enabled = false;
        jugador.transform.position = puntoInicial.transform.position;
        jugador.characterController.enabled = true;

        DestruirEnemigos();
        timerEnemigo.ReiniciarTimer();
    }

    void DestruirEnemigos()
    {
        if(generadorEnemigos != null)
        {
            generadorEnemigos.DestruirTodosLosEnemigos();
        }
    }

    public void AnadirVida()
    {
        vida++;
        textoVidaValor.text = vida.ToString();
    }

}