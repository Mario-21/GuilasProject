using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasketPickUp : MonoBehaviour
{
    [SerializeField] CogerObjeto basketItem;
    [Header("Conditions Pick Basket")]
    [SerializeField] SoldierLife soldadoLaundry;
    public int indexAllergy;
    public int indexBath;
    //3 Condiciones
    //Si el soldado esta Muerto
    //Con Alergia o en el baño
    void Start()
    {
        CanPickBasket();
    }
    void CanPickBasket()
    {
        //Si el soldado esta Muerto
        //Con Alergia 
        //En el Baño
        if (soldadoLaundry.vida <= 0 
            || NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexAllergy].variableActivada 
            || NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexBath].variableActivada)
        {
            //Puedes coger el item
            basketItem.enabled = true;
        }
    }
}
