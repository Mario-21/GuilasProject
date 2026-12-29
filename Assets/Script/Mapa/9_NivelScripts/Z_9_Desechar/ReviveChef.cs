using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReviveChef : MonoBehaviour
{
    public int indexDeathComedor;
    public int indexChef;
    void Start()
    {
        if (!NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexDeathComedor].variableActivada)
        {
            SoldierActiveInScene.instancia.soldiersStatus[indexChef].statusVida = 1;
            SoldierActiveInScene.instancia.soldiersStatus[indexChef].berserkerStatus = false;
            Debug.Log("Revive");
        }
        else
        {
            SoldierActiveInScene.instancia.soldiersStatus[indexChef].statusVida = 0;
        }
    }
}
