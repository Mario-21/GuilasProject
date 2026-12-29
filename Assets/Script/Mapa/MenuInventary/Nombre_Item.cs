using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Nombre_Item : MonoBehaviour
{
    public int idObjetoListaNivel;
    public string nombre_Item;
    public Text nombre_Item_Text;

    string idiomaGuardado;
    public GameObject contornoItems;
    public void Escribir_Nombre()
    {
        Debug.Log("Supuesto Nombre del Objeto UI " + NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[idObjetoListaNivel].nombreSpanish);
        IdiomaGlobalManager.instanciaIdioma.SelectorTextoIdiomaConstante(nombre_Item_Text, 
            NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[idObjetoListaNivel].nombreSpanish, 
            NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[idObjetoListaNivel].nombreEnglish);
        MostrarContornoObjeto();
    }
    public void MostrarContornoObjeto()
    {
        contornoItems.SetActive(true);
    }
    public void QuitarContornoObjeto()
    {
        contornoItems.SetActive(false);
    }
    private void OnDisable()
    {
        contornoItems.SetActive(false);
    }


}

