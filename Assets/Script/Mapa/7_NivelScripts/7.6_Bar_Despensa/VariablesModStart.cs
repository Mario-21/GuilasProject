using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VariablesModStart : MonoBehaviour
{
    public int indexMod;
    void Start()
    {
        NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
    }
}
