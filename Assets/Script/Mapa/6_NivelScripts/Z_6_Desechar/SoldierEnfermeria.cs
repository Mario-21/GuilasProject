using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoldierEnfermeria : MonoBehaviour
{
    [Header("Condicions Recovery Room")]
    public int indexModOther;
    [Header("Variable Revive")]
    public int indexMod;
    [Header("Doctor Main")]
    public int indexDoctorMain;
    void Start()
    {
        //Si todavia no ha revivido, entonces aun tengo la oportunidad de revivir
        if (!NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            WakeUpDoctorSwitchSoldier();
        }
    }
    void WakeUpDoctorSwitchSoldier()
    {
        //Si se electrocuta el soldado y has muerto previamente puedes revivir
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModOther].variableActivada)
        {
            //Seguidamene activara la segunda variable en la que revivir solo se ejecutara una vezç
            SoldierActiveInScene.instancia.soldiersStatus[indexDoctorMain].statusVida = 1;
            SoldierActiveInScene.instancia.soldiersStatus[indexDoctorMain].berserkerStatus = false;
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
        }
    }
}
