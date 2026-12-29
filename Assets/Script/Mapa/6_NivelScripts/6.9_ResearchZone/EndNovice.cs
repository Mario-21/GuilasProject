using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class EndNovice : MonoBehaviour
{
    public int indexTimeMinus;
    public int indexFinishCinematic;
    [SerializeField] Aparecer_DesAp_Obj ap_des;

    void Start()
    {
        if(NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexTimeMinus].variableActivada &&
           NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexFinishCinematic].variableActivada)
        {
            ap_des.enabled = true;
        }
    }

}
