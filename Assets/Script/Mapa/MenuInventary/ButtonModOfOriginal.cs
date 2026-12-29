using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonModOfOriginal : MonoBehaviour
{
    SaveButton myInfoButton;
    public SaveButton originalButton;

    void Start()
    {
        //Una vez aparece el boton modificado, traspasara los datos originales a los suyos dado que es "El mismo boton"
        myInfoButton = GetComponent<SaveButton>();
        NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[myInfoButton.indexButton].indexPosInventario = NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[originalButton.indexButton].indexPosInventario;
        myInfoButton.GetComponent<RectTransform>().localPosition = InventoryManager.instanciaInventory.inventoryPosition[NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[originalButton.indexButton].indexPosInventario];

    }

}
