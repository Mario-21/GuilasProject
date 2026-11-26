using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using FMOD.Studio;
public class SonidosEventosMenu : MonoBehaviour
{
    EventInstance sonidoEstaticaLarga;
    private void Start()
    {
        sonidoEstaticaLarga = AudioManager.instancia.CreateEventInstance(FMODEvent.instancia.estaticaLarga_UI);
    }

    public void ReproducirSonidoParpadeo()
    {
        AudioManager.instancia.PlayOneShot(FMODEvent.instancia.parpadeo_UI);
    }
    public void ReproducirSonidoMoverse()
    {
        AudioManager.instancia.PlayOneShot(FMODEvent.instancia.moverse_UI);
    }
    public void ReproducirSonidoLevantarse()
    {
        AudioManager.instancia.PlayOneShot(FMODEvent.instancia.levantarseCama_UI);
    }
    [ContextMenu("Reproduce Estatica")]
    public void ReproducirEstatica()
    {
        AudioManager.instancia.PlayOneShot(FMODEvent.instancia.estatica_UI);
    }
    public void ReproducirEstaticaLarga()
    {
        //sonidoEstaticaLarga.start();
        Debug.Log("Estatica Activa");
    }
    public void ReproducirEstaticaLargaEntrada()
    {
        AudioManager.instancia.PlayOneShot(FMODEvent.instancia.estaticaLarga_Entrada_UI);
    }
    public void ReproducirEstaticaCortaEntrada()
    {
        AudioManager.instancia.PlayOneShot(FMODEvent.instancia.estaticaCorta_Entrada_UI);
    }
    public void ReproducirEstaticaLargaSalida()
    {
        AudioManager.instancia.PlayOneShot(FMODEvent.instancia.estaticaLarga_Salida_UI);
    }
    public void ReproducirEstaticaCortaSalida()
    {
        AudioManager.instancia.PlayOneShot(FMODEvent.instancia.estaticaCorta_Salida_UI);
    }
    public void DetenerEstaticaLarga()
    {
        sonidoEstaticaLarga.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
    }
    public void SonidoApagarPantallaCargar()
    {
        AudioManager.instancia.PlayOneShot(FMODEvent.instancia.visionModeOff);
    }
    public void SonidoEncenderPantallaCargar()
    {
        AudioManager.instancia.PlayOneShot(FMODEvent.instancia.visionModeOn);
    }
    public void SonidoBajarPc()
    {
        AudioManager.instancia.PlayOneShot(FMODEvent.instancia.bajarPc_UI);
    }
    public void SonidoSubirPc()
    {
        AudioManager.instancia.PlayOneShot(FMODEvent.instancia.subirPc_UI);
    }
    public void EncenderPc()
    {
        AudioManager.instancia.PlayOneShot(FMODEvent.instancia.botonPc_UI);
    }
}
