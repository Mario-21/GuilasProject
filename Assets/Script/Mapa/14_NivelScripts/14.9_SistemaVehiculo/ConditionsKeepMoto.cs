using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConditionsKeepMoto : MonoBehaviour
{
    public int indexSleep;
    public int indexOcultacionMoto;

    public int indexBotonMoto;
    void Start()
    {
        //Si has dormido, pero no ocultaste la moto con la lona. Reinicia el boton de sacar la moto.
        if(NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexSleep].variableActivada 
           && !NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexOcultacionMoto].variableActivada)
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexBotonMoto].variableActivada = false;
        }
        //Si has escondido la moto entonces no hagas nada
        else if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexSleep].variableActivada
           && NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexOcultacionMoto].variableActivada)
        {
            this.enabled = false;
        }
    }
}
