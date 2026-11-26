using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMOD.Studio;

public class AdministradorAnimacionesPantallaDeCarga : MonoBehaviour
{
    [Header("Controlador Escritura Pantalla Carga")]
    [SerializeField] GameObject jefa;


    Animator animPantallasCarga;
    EventInstance llamadaTransmision;
    int transimionCount;
    private void Start()
    {
        llamadaTransmision = AudioManager.instancia.CreateEventInstance(FMODEvent.instancia.llamadaTransmision_UI);
        animPantallasCarga = GetComponent<Animator>();
    }
    public void SonidoLlamada()
    {
        if (transimionCount < 1) { llamadaTransmision.start(); transimionCount++; }
    }
    public void DetenerLlamada()
    {
        llamadaTransmision.stop(STOP_MODE.ALLOWFADEOUT);
    }
    public void LlamarAparecerTexto()
    {
        animPantallasCarga.SetTrigger("TextoLlamada");
    }
    public void SonidoLetrasPantallaDeCarga()
    {
        llamadaTransmision.start();
    }
    public void LlamarTextoJefa()
    {
        jefa.SetActive(true);
    }
}
