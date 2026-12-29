using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUIItemObjective : MonoBehaviour
{
    public int indexMod;
    [Header("Index Item UI")]
    public int indexItemUI;
    [Header("What's Task")]
    public int taskWho;
    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            ObjectivesLevels.instanceObjectivesLevel.TaskObjectiveComplete(taskWho);
            this.enabled = false;
        }
    }
    void Update()
    {
        PickItemsUIObjective();
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) 
        {
            ObjectivesLevels.instanceObjectivesLevel.TaskObjectiveComplete(taskWho);
            this.enabled = false;
        }
    }
    void PickItemsUIObjective()
    {
        //Copiar el TaskWhoIAm();
        if (ListaItemsUI.listaItemsUI.listaAllItemUI[indexItemUI].itemUICatch)
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
        }
    }
}
