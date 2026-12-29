using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using System;

[RequireComponent(typeof(PlayerHere))]
public class DispositivoElectrico : MonoBehaviour
{

    //Hacer un enum para especificar el tipo de dispositivo
    //Quiza incluso integrarle la resta en TipoDispositivo
    public int indexMod;
    [Header("Tipo Aparato")]
    public AparatoElectrico aparato;

    [Header("Consumo Electrico")]
    public int gastoElectrico;
    [Tooltip("Representa el maximo de energia que necesitas para activar el evento")]
    public int energiaMaxima;
    public bool gastarElectricidad;

    [Header("Componentes Aparato")]
    public GameObject efectoAparato;
    public float velocidad;
    public GameObject particles;

    Animator animAparato;

    [Header("Boton Color")]
    [SerializeField] SpriteRenderer colorButton;

    [HideInInspector] public bool aparatoEncendido;
    PlayerHere player;

    public StudioEventEmitter emitterDispositive;
    private void Awake()
    {
        //Establece si la opcion que se establecio en aparato tiene animador ono
        AnimatorAparatoElectrico defineAnimAparato = new AnimatorAparatoElectrico();
        animAparato = defineAnimAparato.animAparato(gameObject, aparato);

        //Establece el playerHere
        player = GetComponent<PlayerHere>();
    }
    void Start()
    {
        aparatoEncendido = NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada;
        InitializedDispositivo();
    }

    // Update is called once per frame
    void Update()
    {
        if (!PauseMenu.pause) 
        {
            ImDispositivo(); //---------> No entiendo esta puta condicion
        }
        ColorButton();
        ActivarGastoElectrico();
        if (player.playerImHere)
        {
            BotonAparato();

        }
    }
    void BotonAparato()
    {
        if (Input.GetButtonDown("Action")) 
        {
            aparatoEncendido = !aparatoEncendido;
            //Dispositivo(); ---------> Comprobar
            gastarElectricidad = true;
            SwitchLuz();
            SoundDispositivo();

            //Deberia hacerlo cuando la luz es encendida
            //TipoDispositivo dispositivo = new TipoDispositivo();
            //dispositivo.GastoElectrico(ref TurnosWorked.extras.valorGenerador, gastoElectrico,  ref luzOn);
        }
    }
    void ActivarGastoElectrico()
    {
        if (gastarElectricidad)
        {
            TipoDispositivo dispositivo = new TipoDispositivo();
            dispositivo.GastoElectrico(ref TurnosWorked.extras.valorGenerador, gastoElectrico, ref aparatoEncendido);
            gastarElectricidad = false;
        }
    }
    void ImDispositivo()
    {
        switch (aparato)
        {
            case AparatoElectrico.Taladro:
                Taladro taladro = new Taladro();
                Animator animTaladro = new Animator(); 
                animTaladro = efectoAparato.GetComponent<Animator>();
                taladro.UseTaladro(ref aparatoEncendido, animTaladro, particles);
                break;
            case AparatoElectrico.Ventilador:
                Ventilador ventilador = new Ventilador();
                ventilador.UseVentilador(ref aparatoEncendido, efectoAparato, velocidad);
                break;
            case AparatoElectrico.Foco:
                Foco foco = new Foco();
                foco.UseFoco(ref aparatoEncendido, efectoAparato);
                break;
        }
    }
    void SoundDispositivo()
    {
        AudioManager.instancia.PlayOneShot(FMODEvent.instancia.botonGeneral);
        switch (aparato)
        {
            case AparatoElectrico.Taladro:
                ApagarAudio();
                break;
            case AparatoElectrico.Ventilador:
                ApagarAudio();
                break;
            case AparatoElectrico.Foco:
                break;
        }
    }
    void ApagarAudio()
    {
        if (aparatoEncendido)
        {
            emitterDispositive.Play();
        }
        else
        {
            emitterDispositive.Stop();
        }
    }
    void InitializedDispositivo()
    {
        switch (aparato)
        {
            case AparatoElectrico.Taladro:
                emitterDispositive = AudioManager.instancia.InitializeEventEmitter(FMODEvent.instancia.drill, efectoAparato);
                if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) emitterDispositive.Play();
                break;
            case AparatoElectrico.Ventilador:
                //emitterDispositive = AudioManager.instancia.InitializeEventEmitter(FMODEvent.instancia.ventilador, efectoAparato);
                //if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) emitterDispositive.Play();
                break;
            case AparatoElectrico.Foco:
                break;
        }
    }
    void SwitchLuz()
    {
        if (aparatoEncendido)
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
        }
        else 
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = false;
        }
    }
    void ColorButton()
    {
        if (aparatoEncendido)
        {
            colorButton.color = Color.green;
        }
        else
        {
            colorButton.color = Color.red;
        }
    }
    public void Dispositivo()
    {
        switch (aparato)
        {
            case AparatoElectrico.Taladro:
                FuncionamientoAparato(TaladroEncendido, TaladroApagado);
                break;
            case AparatoElectrico.Ventilador:
                break;
            case AparatoElectrico.Foco:
                FuncionamientoAparato(FocoEncendido, FocoApagado);
                break;
        }
    }
    void TaladroEncendido()
    {
        //Taladro Activar la animacion
        animAparato.enabled = true;
        particles.SetActive(true);
        emitterDispositive.Play();
    }
    void TaladroApagado()
    {
        animAparato.enabled = false;
        particles.SetActive(false);
        emitterDispositive.Stop();
    }
    void FocoEncendido()
    {
        efectoAparato.SetActive(true);
    }
    void FocoApagado()
    {
        efectoAparato.SetActive(false);
    }
    public void FuncionamientoAparato(Action actionEncendido, Action actionApagado)
    {
        //Reproduce el sonido inicial de presionar el boton
        AudioManager.instancia.PlayOneShot(FMODEvent.instancia.botonGeneral);

        if (aparatoEncendido)
        {

            //Sumo el gasto electrico
            NivelManager.instanciaNivel.informacionDelNivel.turnosTrabajoDelNivel.energiaConsumida += gastoElectrico;

            //Activo la variable para que me la conserve al salir o entrar
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;

            //Cambias el color del boton para saber que puedes interactuar con el aparato
            colorButton.color = Color.green;

            //Ejecutas su accion respectiva dependiendo del aparato escogido
            actionEncendido();
        }
        else
        {
            //Resto el gasto electrico
            NivelManager.instanciaNivel.informacionDelNivel.turnosTrabajoDelNivel.energiaConsumida -= gastoElectrico;

            //Desactivo la variable para que me la conserve al salir o entrar
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = false;

            //Cambias el color del boton para saber que puedes interactuar con el aparato
            colorButton.color = Color.red;

            //Apagas el aparato en base al que hayas escogido
            actionApagado();
        }
    }
}
public enum AparatoElectrico
{
    Taladro,
    Ventilador,
    Foco
}
public class AnimatorAparatoElectrico
{
    public Animator animAparato(GameObject objeto, AparatoElectrico aparato)
    {
        switch (aparato)
        {
            case AparatoElectrico.Taladro:
                return objeto.GetComponent<Animator>();
            case AparatoElectrico.Ventilador:
            case AparatoElectrico.Foco:
            default:
                return null;

        }
    }
}