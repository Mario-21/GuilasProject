using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlerBotonesPausa : MonoBehaviour
{
    public void Reanudar()
    {
        Time.timeScale = 1;
        SceneManager.UnloadSceneAsync("Pausa");
        //Poder Restablecer el menu
        PauseMenu.openTries = 0;
        PauseMenu.pause = false;
    }
    public void ReiniciarNivel()
    {
        //Fundido Negro
        NivelManager.instanciaNivel.ReiniciarDatosNivel();
    }
    public void CargarUltimoPuntoControl()
    {
        //Fundido Negro
        NivelManager.instanciaNivel.CargarPuntoGuardado();
    }
    public void AbandonarMision()
    {
        //Estatica
        //Destruye el nivel Manager y te lleva a la pantalla de seleccion de niveles
    }
    public void SalirJuego()
    {

    }
}
