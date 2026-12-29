using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FastTravelOnce : MonoBehaviour
{
    public int indexMod;
    public int indexNote;
    private void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) this.enabled = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (ListaItemsUI.listaItemsUI.listaAllItemUI[indexNote].itemUICatch)
            {
                NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            }
        }
    }

}
