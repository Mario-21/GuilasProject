using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SalidaRapida : MonoBehaviour
{
    public int indexNote; 
    public int indexMod;
    [SerializeField] GameObject viajeRapido;
    public enum ModeExit
    {
        itemUI,
        itemNormal
    }
    public ModeExit mode;
    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) this.enabled = false;
    }
    void Update()
    {
        switch (mode)
        {
            case ModeExit.itemUI:
                TakeNote();
                break;
            case ModeExit.itemNormal:
                TakeItem();
                break;
        }
    }
    void TakeNote()
    {
        if (ListaItemsUI.listaItemsUI.listaAllItemUI[indexNote].itemUICatch && !NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            viajeRapido.SetActive(true);
        }
    }
    void TakeItem()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[indexNote].objetoObtenido && !NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            viajeRapido.SetActive(true);
        }
    }
}
