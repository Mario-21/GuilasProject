using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickItemNewObjective : MonoBehaviour
{
    
    public int indexMod;
    public int indexItem;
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

    // Update is called once per frame
    void Update()
    {
        PickItemsObjective();
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) 
        {
            ObjectivesLevels.instanceObjectivesLevel.TaskObjectiveComplete(taskWho);
            this.enabled = false;
        }
    }
    void PickItemsObjective()
    {
        //Copiar el TaskWhoIAm();
        if (NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[indexItem].objetoObtenido)
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
        }
    }

}
