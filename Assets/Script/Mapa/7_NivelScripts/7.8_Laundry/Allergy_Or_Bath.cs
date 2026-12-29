using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Allergy_Or_Bath : MonoBehaviour
{
    [Header("Allergy")]
    public int indexModAllergy;
    [SerializeField] UseAllergyButton allergyLimit;
    [Header("Bath")]
    public int indexModBath;
    [SerializeField] ParticleSystem beberEffect;
    [Header("Change Vaso")]
    public SaveButton buttonJarraLlena;
    public int vasoLleno;
    public SaveButton buttonJarraVacia;
    public int vasoVacio;
    [Header("Liquid")]
    ActivarModificador activador;
    int once;
    void Start()
    {
        activador = GetComponent<ActivarModificador>();
        if(NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModBath].variableActivada || NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModAllergy].variableActivada)
        {
            activador.enabled = false;
            this.enabled = false;
        }
    }
    void Update()
    {
        Drink();
    }
    void Drink()
    {
        if (activador.modificacion && once < 1)
        {
            if (LiquidColor.liquid.selectedDrink == 1 || LiquidColor.liquid.selectedDrink == 2)
            {
                LiquidColor.liquid.consumption++;
                beberEffect.Play();
                once++;
                ChangeGlass();
                Bath();
            }
            if(LiquidColor.liquid.selectedDrink == 0)
            {
                AllergyDrink();
                beberEffect.Play();
                allergyLimit.LimitUse();
                buttonJarraLlena.LimitarUsos();
                once++;
                this.enabled = false;
            }
        }
        
    }
    void BeberBebida()
    {
        if (activador.modificacion)
        {
            beberEffect.Play();
            //Quita el liquido del vaso en la UI
            ChangeGlass();
            //primero revisa la bebida
            switch (NivelManager.instanciaNivel.informacionDelNivel.liquidoDelNivel.contenidoLiquido)
            {
                case ContenidoLiquido.Naranja: 
                case ContenidoLiquido.Pera:
                    NivelManager.instanciaNivel.informacionDelNivel.liquidoDelNivel.numConsumicion++;
                    //En caso de cumplir el limite de bebida, el enemigo ira al baño
                    Bath();
                    break;
                case ContenidoLiquido.Manzana:
                    //Alergia
                    AllergyDrink();
                    break;
            }
            activador.modificacion = false;
        }
    }
    void Bath()
    {
        if(LiquidColor.liquid.consumption >= 3) 
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModBath].variableActivada = true;
            activador.enabled = false;
            this.enabled = false;
        }
    }
    void AllergyDrink()
    {
        NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModAllergy].variableActivada = true;
        activador.enabled = false;
        this.enabled = false;
    }
    void ChangeGlass()
    {
        //Usas el vaso lleno y por tanto se vacia
        NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[vasoVacio].objetoObtenido = true;
        buttonJarraVacia.gameObject.SetActive(true);
        buttonJarraVacia.CallButtonAppear();

        NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[vasoLleno].objetoObtenido = false;
        buttonJarraLlena.gameObject.SetActive(false);
    }
}
