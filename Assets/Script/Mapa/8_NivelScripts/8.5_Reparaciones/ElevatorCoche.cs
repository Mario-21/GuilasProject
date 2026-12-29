using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class ElevatorCoche : MonoBehaviour
{
    PlayerHere player;
    public int indexMod;

    [Header("Range Car")]
    [SerializeField] RangeCarTrigger car;
    [Header("Sfx Car Impact")]
    [SerializeField] EventReference sfxImpactCar;
    [Header("Cinematic")]
    [SerializeField] GameObject cutItemCin;
    public int cinematic;
    public string nombreSiguienteEscenaCin;
    [Header("Iconos")]
    IconItem icono;
    void Start()
    {
        icono = GetComponent<IconItem>();
        player = GetComponent<PlayerHere>();
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            icono.enabled = false;
            this.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        ElevatorVehicle();
    }
    void ElevatorVehicle()
    {
        if (player.playerImHere)
        {
            if (Input.GetButtonDown("Action"))
            {
                AudioManager.instancia.PlayOneShot(FMODEvent.instancia.botonGeneral);
                icono.enabled = false;
                CorteEscena();

            }
        }
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            AnimationHud.detectar_echar.SetTrigger("Detectar_Echar");
            EstructuraNiveles.nivel = cinematic;
            EstructuraNiveles.nombreNivel = nombreSiguienteEscenaCin;
        }
    }
    void CorteEscena()
    {
        if(car.RangeCar && !NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            cutItemCin.SetActive(true);
            AudioManager.instancia.PlayOneShot(sfxImpactCar);
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
        }
    }
}
