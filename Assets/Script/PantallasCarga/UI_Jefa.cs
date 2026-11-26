using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using FMOD.Studio;
public class UI_Jefa : MonoBehaviour
{
    public static UI_Jefa instanciaJefa;

    [Header("Informacion Principal Texto de Carga")]
    public EscribirPantallaCargaNiveles textPantalla;
    public TextMeshProUGUI textoUICargaPro;
    public Animator textoUIContinuarPro;
    [SerializeField] Animator animPantallaDeCarga;
    public float velocidadLetra;
    public bool letraInvisible;
    [HideInInspector] public string nombreArchivoCarga;
    public float tiempoEsperaLimite = 1;
    public float tiempoEspera;
    EventInstance letrasSound;
    void Start()
    {
        letrasSound = AudioManager.instancia.CreateEventInstance(FMODEvent.instancia.letrasCarga_UI);
        //textPantalla.EscribirTexto(nameArchivo, textoUICarga, velocidadLetra, letraInvisible);
        //EscribirPantallaCarga();
        Invoke("EscribirPantallaCarga", 0.5f);

    }
    private void Update()
    {
        if(textPantalla.escribirPantallaSolo.Count <= 0)
        {
            letrasSound.stop(STOP_MODE.ALLOWFADEOUT);
            tiempoEspera += Time.deltaTime;
            //Deberia hacer algo para que en cuanto detecto
            if(tiempoEspera >= tiempoEsperaLimite)
            {
                textoUIContinuarPro.enabled = true;
                //Debug.Log("Ya puedes pulsar el boton para cambiar de escena");
                if (Input.GetButtonDown("Jump"))
                {
                    animPantallaDeCarga.SetTrigger("EstaticaCambiarNivel");
                }
            }
        }
    }
    void EscribirPantallaCarga()
    {
        letrasSound.start();
        switch (IdiomaGlobalManager.instanciaIdioma.idiomaActual)
        {
            case "Español":
                EscribirPantallaCargaNiveles.EscribirTextoStatic(IdiomaGlobalManager.rutaPantallaCargaSpanish, nombreArchivoCarga, textoUICargaPro, velocidadLetra, letraInvisible);
                break;
            case "English":
                EscribirPantallaCargaNiveles.EscribirTextoStatic(IdiomaGlobalManager.rutaLoadScreenEnglish, nombreArchivoCarga, textoUICargaPro, velocidadLetra, letraInvisible);
                break;
        }
    }
}
