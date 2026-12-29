using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FastTravelPozo : MonoBehaviour
{
    public int indexMod;
    public int indexItem;
    private void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) this.enabled = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[indexItem].objetoObtenido)
            {
                NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            }
        }
    }
}
