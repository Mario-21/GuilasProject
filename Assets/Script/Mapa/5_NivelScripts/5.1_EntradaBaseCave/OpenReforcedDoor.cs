using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class OpenReforcedDoor : MonoBehaviour
{
    public int indexMod;
    [Header("Door Private")]
    [SerializeField] Camino_CambiarZona doorClose;
    [Header("Keys Requirement")]
    public int keys;
    public int totalKeys;
    [Header("Sonido Desbloquear")]
    [SerializeField] SpriteRenderer puertaEstado;
    [SerializeField] EventReference unlockDoor;
    int unlockCheck;
    

    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) 
        {
            puertaEstado.color = Color.green;
            doorClose.enabled = true;
            Debug.Log("Puerta abierta " + this.gameObject.name);
        }
    }

    // Update is called once per frame
    private void Update()
    {
        ConfirmedOpenDoor();
    }

    void ConfirmedOpenDoor()
    {

        if(keys == totalKeys)
        {
            //Cambia el color de la puerta para dar feedback
            puertaEstado.color = Color.green;
            //Activa el script que te permitira cambiar de zona
            doorClose.enabled = true;
            //Establece la variable
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            //Desactiva este script para que ya no haya ningun problema
            this.enabled = false;
        }

    }
}
