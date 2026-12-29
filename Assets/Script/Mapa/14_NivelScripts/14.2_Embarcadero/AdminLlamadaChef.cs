using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdminLlamadaChef : MonoBehaviour
{
    public int indexLlamada;

    [Header("Condiciones_Generales")]
    public int indexSoldadoChef;
    public int indexDormir;
    [Header("Condicion_1:Chef Dia")]
    public int indexModDia;
    public GameObject cambioAreaCin;
    //Soldado vivo
    //Dia
    [Header("Condicion_1:Chef Muerto")]
    public int indexModChefMuerto;
    public GameObject emisorComunicando;
    //Soldado muerto
    [Header("Condicion_1:Chef Noche")]
    public int indexModNoche;
    public GameObject emisorEructo;
    //Sodado vivo
    //Noche
    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModDia].variableActivada ||
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModChefMuerto].variableActivada ||
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModNoche].variableActivada) 
        {
            this.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexLlamada].variableActivada)
        {
            // Si el chef esta vivo
            if (SoldierActiveInScene.instancia.soldiersStatus[indexSoldadoChef].statusVida >= 1) 
            {
                //Si es de dia
                if (!NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexDormir].variableActivada)
                {
                    //NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModDia].variableActivada = true;
                    cambioAreaCin.SetActive(true);
                    this.enabled = false;
                }
                //Si es de Noche
                else
                {
                    NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModNoche].variableActivada = true;
                    emisorEructo.SetActive(true);
                    this.enabled = false;
                }


            }
            //Si el soldado ha muerto
            else if (SoldierActiveInScene.instancia.soldiersStatus[indexSoldadoChef].statusVida < 1)
            {
                NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModChefMuerto].variableActivada = true;
                emisorComunicando.SetActive(true);
                this.enabled = false;
            }
        }
    }
}
