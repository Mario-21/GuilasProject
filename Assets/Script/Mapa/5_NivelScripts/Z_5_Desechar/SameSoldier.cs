using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SameSoldier : MonoBehaviour
{
    public int indexSoldadoDescarga;
    [SerializeField] GameObject descargaSoldier;
    public int indexBell;
    void Start()
    {
        if (SoldierActiveInScene.instancia.soldiersStatus[indexSoldadoDescarga].statusVida > 0 && NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexBell].variableActivada) 
        {
            descargaSoldier.gameObject.SetActive(true);
        } 
    }
}
