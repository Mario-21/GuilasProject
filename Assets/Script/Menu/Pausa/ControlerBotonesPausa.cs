using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ControlerBotonesPausa : MonoBehaviour
{
    [Header("Animador Pausa")]
    [SerializeField] Animator animatorPausa;
    [Header("Menus Adicionales")]
    [SerializeField] GameObject pausaPrincipal;
    [SerializeField] GameObject preguntaSalida;
    [Header("Texto Pregunta")]
    [SerializeField] TextMeshProUGUI textMeshProUGUI;
    [Header("Id Textos Preguntas")]
    [SerializeField] string idPreguntaAbandonar;
    [SerializeField] string idPreguntaSalida;
    [SerializeField] string idPreguntaReiniciar;
    [SerializeField] string idPreguntaPuntoControl;

    OpcionesSalida opcionesSalida;

    public void Reanudar()
    {
        Time.timeScale = 1;
        SceneManager.UnloadSceneAsync("Pausa");
        //Poder Restablecer el menu
        PauseMenu.pause = false;
    }
    void ReiniciarNivel()
    {
        //Fundido Negro
        animatorPausa.SetTrigger("Reiniciar");

        //Reinicia los datos del nivel
        NivelManager.instanciaNivel.ReiniciarDatosNivel();
    }
    public void Guardar()
    {
        NivelManager.instanciaNivel.PuntoGuardadoDelNivel();
        Debug.Log("Se ha guardado manualmente");
    }
    void CargarUltimoPuntoControl()
    {
        //Fundido Negro
        animatorPausa.SetTrigger("CargarPuntoControl");

        //Establece el último punto guardado
        NivelManager.instanciaNivel.CargarPuntoGuardado();
    }
    public void ConfirmarSalidaJuego()
    {
        switch (opcionesSalida)
        {
            case OpcionesSalida.PuntoControl:
                CargarUltimoPuntoControl();
                break;
            case OpcionesSalida.Reiniciar:
                ReiniciarNivel();
                break;
            case OpcionesSalida.Abandonar:
                ConfirmarAbandonarMision();
                break;
            case OpcionesSalida.Salir:
                SalirJuego();
                break;
        }
    }

    //-----------------------------------------------------------------

    //Opcion Abandonar Mision
    public void OpcionSalidaMision()
    {
        //Establece que opcion quieres que se ejecute al presionar Si en las opciones de Abandonar o Salir
        opcionesSalida = OpcionesSalida.Abandonar;

    }
    public void EstablecerPreguntaAbandonar()
    {
        //Estableces el texto de Abandonar 
        IdiomaGlobalManager.instanciaIdioma.EstablecerTextosProMenuFlechas(DataPersistenceManager.instance.interfaceDataText.interfaceText,idPreguntaAbandonar, textMeshProUGUI);
    }

    //Opcion Salida Juego
    public void OpcionSalidaJuego()
    {
        //Establece que opcion quieres que se ejecute al presionar Si en las opciones de Abandonar o Salir
        opcionesSalida = OpcionesSalida.Salir;
    }
    public void EstablecerPreguntaSalida()
    {
        //Estableces el texto de Salir
        IdiomaGlobalManager.instanciaIdioma.EstablecerTextosProMenuFlechas(DataPersistenceManager.instance.interfaceDataText.interfaceText, idPreguntaSalida, textMeshProUGUI);
    }

    //Opcion Reinicio
    public void OpcionSalidaReinicio()
    {
        //Establece que opcion quieres que se ejecute al presionar "Si".
        opcionesSalida = OpcionesSalida.Reiniciar;
    }
    public void EstablecerPreguntaReiniciar()
    {
        //Estableces el texto de Reinicio
        IdiomaGlobalManager.instanciaIdioma.EstablecerTextosProMenuFlechas(DataPersistenceManager.instance.interfaceDataText.interfaceText, idPreguntaReiniciar, textMeshProUGUI);
    }

    //Opcion Punto Control
    public void OpcionSalidaPuntoControl()
    {
        //Establece que opcion quieres que se ejecute al presionar "Si".
        opcionesSalida = OpcionesSalida.PuntoControl;
    }

    public void EstablecerPreguntaPuntoControl()
    {
        //Estableces el texto de Punto Control
        IdiomaGlobalManager.instanciaIdioma.EstablecerTextosProMenuFlechas(DataPersistenceManager.instance.interfaceDataText.interfaceText, idPreguntaPuntoControl, textMeshProUGUI);
    }
    //-----------------------------------------------------------------
    public void QuitarMenuPreguntaSalida()
    {
        preguntaSalida.SetActive(false);
        pausaPrincipal.SetActive(true);
    }
    public void AparecerMenuPreguntaSalida()
    {
        preguntaSalida.SetActive(true);
        pausaPrincipal.SetActive(false);
    }
    //-----------------------------------------------------------------

    public void DescargarEscenaNivel()
    {
        //Descargar el nivel para que al eliminar el NivelManager no genere errores.
        SceneManager.UnloadSceneAsync(NivelManager.instanciaNivel.informacionDelNivel.nombreEscena);
    }
    public void EliminarNivelManager()
    {
        //Una vez descargar el nivel, destruyes el nivel Manager para que no haya conflictos con ningun script
        Destroy(NivelManager.instanciaNivel.gameObject);
    }
    public void CargarMenuNiveles()
    {
        Reanudar();
    }
    //-----------------------------------------------------------------
    void ConfirmarAbandonarMision()
    {
        //Limpia los audios para que no se mantenga la reproduccion en la pantalla de niveles
        AudioManager.instancia.CleanUp();
        MusicAmbienceManager.instance.CleanAmbienceMusic();

        //Llamo a la animacion que oscurece la pantalla
        animatorPausa.SetTrigger("Abandonar");

        //Obtengo el nombre de la escena en la que se encuentra el jugador.
        NivelManager.instanciaNivel.AbandonarNivel();

        //Establecer Escena del MenuPc
        EstructuraNiveles.nombreNivel = "MenuNiveles";
        CheckPointController.numeroCheckPoint = 0;
    }
        void SalirJuego()
    {
        Application.Quit();

        //Esto es para poder salir estando en el editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    public enum OpcionesSalida
    {
        Reiniciar,
        PuntoControl,
        Abandonar,
        Salir,
        Default
    }
}
