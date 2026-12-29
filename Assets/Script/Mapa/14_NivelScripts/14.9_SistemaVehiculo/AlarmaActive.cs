using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlarmaActive : MonoBehaviour
{
    public int indexMod;
    [SerializeField] Animator alarma;
    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            alarma.SetBool("Alarm", true);
        }
    }
}
