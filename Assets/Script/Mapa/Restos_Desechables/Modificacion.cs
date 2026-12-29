using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Modificacion : MonoBehaviour
{

    public static void SaveEstado(int index, bool modificacion)
    {
        NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[index].variableActivada = modificacion;
    }
    
}

