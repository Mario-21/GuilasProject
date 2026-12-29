using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelpEnfermeria : MonoBehaviour
{
    public int indexModVenenoGlass; // Equivale al 5
    public int indexMod; // Index propio del script
    [Header("Soldados Ayuda Veneno")]
    public GameObject ap_des_HelpPoison;
    public int indexSoldado1;
    public int indexSoldado2;
    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            ap_des_HelpPoison.SetActive(true);
            this.enabled = false;
            Debug.Log("Katana Fuera");
        }

        if(NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModVenenoGlass].variableActivada && !NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            if(SoldierActiveInScene.instancia.soldiersStatus[indexSoldado1].statusVida > 0 && SoldierActiveInScene.instancia.soldiersStatus[indexSoldado2].statusVida > 0)
            {
                SoldierActiveInScene.instancia.soldiersStatus[indexSoldado1].berserkerStatus = false;
                SoldierActiveInScene.instancia.soldiersStatus[indexSoldado2].berserkerStatus = false;
                NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
                ap_des_HelpPoison.SetActive(true);
                Debug.Log("Katana 0");
            }
            else if (SoldierActiveInScene.instancia.soldiersStatus[indexSoldado1].statusVida <= 0 && SoldierActiveInScene.instancia.soldiersStatus[indexSoldado2].statusVida <= 0)
            {
                ap_des_HelpPoison.SetActive(false);
                Debug.Log("Katana No Existe");
            }
        }
    }


}
