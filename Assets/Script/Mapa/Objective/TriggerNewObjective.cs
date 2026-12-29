using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerNewObjective : MonoBehaviour
{
    public int indexMod;

    [Header("What's Task")]
    public int taskWho;
    private void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            ObjectivesLevels.instanceObjectivesLevel.TaskObjectiveComplete(taskWho);//TaskWhoIAmTrigger();
            this.enabled = false;
        }
    }
    private void Update()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            ObjectivesLevels.instanceObjectivesLevel.TaskObjectiveComplete(taskWho);//TaskWhoIAmTrigger();
            this.enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //Colocar la variable para que no me vaya incrementando constantemente el index
            if (!NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
            {
                //Salta la animacion de la nueva nota.
                NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            }
        }
    }
}
