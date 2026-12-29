using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OnP3 : MonoBehaviour
{
    public int indexMod;
    [SerializeField] Image button;

    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            button.color = Color.green;
        }   
    }
    public void ActiveP3()
    {
        AudioManager.instancia.PlayOneShot(FMODEvent.instancia.botonGeneral);
        NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
        button.color = Color.green;
    }
}
