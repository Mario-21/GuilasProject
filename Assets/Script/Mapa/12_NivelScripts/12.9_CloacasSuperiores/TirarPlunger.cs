using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TirarPlunger : MonoBehaviour
{
    public int indexDrenaje;
    public int indexMod;


    void Update()
    {
        //Si has activado el drenaje, el objeto que se ha quedado en la tubería cae
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexDrenaje].variableActivada)
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            //Desactiva por el revivir
            this.enabled = false;
        }
    }
}
