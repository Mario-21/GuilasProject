using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VariableTutorial : MonoBehaviour
{
    public int indexModTuto;
    void Start()
    {
        NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModTuto].variableActivada = true;
    }
}
