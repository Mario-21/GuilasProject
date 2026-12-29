using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Salida : MonoBehaviour
{
    public int indexMod;
    [SerializeField] BoxCollider2D puertaCollider;
    private void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            puertaCollider.enabled = false;
            this.enabled = false;
        }
    }
    private void Update()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            puertaCollider.enabled = false;
        }
    }
}
