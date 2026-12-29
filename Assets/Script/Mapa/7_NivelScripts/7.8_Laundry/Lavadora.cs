using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lavadora : MonoBehaviour
{
    [Header("Su GameObject Variable")]
    public int indexMod;
    [SerializeField] 
    [Header("Variable Ropa")]
    public int indexAllClothes;
    [Header("Lavadora On")]
    [SerializeField] GameObject basket;
    ActivarModificador activador;
    [Header("Informacion botones Lavadora")]
    [SerializeField] SpriteRenderer botonRojo;
    [SerializeField] SpriteRenderer botonVerde;
    [SerializeField] Color colorLuzVerde;
    [SerializeField] Color colorLuzRojo;

    int audioRepro;
    void Start()
    {
        activador = GetComponent<ActivarModificador>();
        //Activar el modificador si tienes el cesto de ropa completo y no lo has puesto todavia en la lavadora
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexAllClothes].variableActivada && !NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            activador.enabled = true;
        }
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            basket.SetActive(false);
            botonRojo.color = colorLuzRojo;
            botonVerde.color = colorLuzVerde;
            activador.emissorAction.Play();
            this.enabled = false;
        }
        //Si la lavadora se ha activado
    }
    void Update()
    {
        LavadoraOn();
    }
    void LavadoraOn()
    {
        if (activador.modificacion || NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            basket.SetActive(false);
            botonRojo.color = colorLuzRojo;
            botonVerde.color = colorLuzVerde;
            if (audioRepro < 1)
            {
                activador.emissorAction.Play();
                audioRepro++;
                this.enabled = false;
            }
            activador.enabled = false;
        }
    }
}
