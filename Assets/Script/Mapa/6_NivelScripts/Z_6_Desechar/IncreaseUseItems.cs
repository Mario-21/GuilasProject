using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IncreaseUseItems : MonoBehaviour
{
    public int indexMod;
    [Header("Pala Info")]
    [SerializeField] SaveButton itemIncrease;
    public int numIncrease;
    void Update()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            itemIncrease.usosLimitados = numIncrease;
        }
    }
}
