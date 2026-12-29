using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DesacticarTrampas : MonoBehaviour
{
    public int indexModTrampasOn;
    public int indexModTrampasOff;

    [Header("What happen When off Trampas")]
    [SerializeField] GameObject baldosaStart;
    //[SerializeField] GameObject baldosaFinish;

    [Header("Item Off Trampas")]
    public int objetoAObtener;


    private void Update()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[objetoAObtener].objetoObtenido)
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModTrampasOn].variableActivada = false;
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModTrampasOff].variableActivada = true;

            baldosaStart.SetActive(false);
            this.enabled = false;
            //baldosaFinish.SetActive(true);
            
        }
        
    }

}
