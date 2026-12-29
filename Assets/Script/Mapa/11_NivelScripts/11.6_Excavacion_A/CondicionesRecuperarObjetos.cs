using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CondicionesRecuperarObjetos : MonoBehaviour
{
    [Header("Informacion Objeto")]
    public int indexObjeto;
    public int variableObjeto;
    public GameObject objetoReaparecer;
    void Start()
    {
        if(NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[indexObjeto].vecesUsadoObjeto > 0 && !NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[variableObjeto].variableActivada)
        {
            objetoReaparecer.SetActive(true);
        }
    }
}
