using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class GeneradorEscavacion_B : MonoBehaviour
{
    public int indexMod;

    public int valorElectricoMaximo;

    [Tooltip("Se necesita una barra para poder ver a cuanto progeso tiene el generador")]
    public Image barraGenerador;

    public static float barraGenNumber;

    float valorGenerador;
    int contadorElectricidad;
    private void Start()
    {
        valorGenerador = NivelManager.instanciaNivel.informacionDelNivel.turnosTrabajoDelNivel.energiaConsumida;
    }
    void Update()
    {
        barraGenerador.fillAmount = barraGenNumber;
        Debug.Log("El fill Amount es " + barraGenNumber);   

        ColorGenerador();

        if (TurnosWorked.extras.valorGenerador >= valorElectricoMaximo && contadorElectricidad < 1) 
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            contadorElectricidad++;
        }
        else if (TurnosWorked.extras.valorGenerador < valorElectricoMaximo)
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = false;
            contadorElectricidad = 0;
        }
        //No puede llegar a ser menor que cero
        if(TurnosWorked.extras.valorGenerador <= 0)
        {
            TurnosWorked.extras.valorGenerador = 0;
        }
    }
    void ColorGenerador()
    {
        if(barraGenerador.fillAmount <= 0.5)
        {
            barraGenerador.color = Color.green;
        }
        else if(barraGenerador.fillAmount > 0.5 && barraGenerador.fillAmount <= 0.8)
        {
            barraGenerador.color = Color.yellow;
        }
        else
        {
            barraGenerador.color = Color.red;
        }
    }
    void ActualizarBarraGenerador()
    {
        if(valorGenerador != NivelManager.instanciaNivel.informacionDelNivel.turnosTrabajoDelNivel.energiaConsumida)
        {
            //Calcula el estado de la barra
            barraGenerador.fillAmount = NivelManager.instanciaNivel.informacionDelNivel.turnosTrabajoDelNivel.energiaConsumida / 100;

            //Cambia el color de la barra en base a la energia
            ColorGenerador();

            //Revisa si has sobrepasado el límite de energía
            LimiteEnergía();

            //Actualiza el valor del generador para que no repita la ejecucion hasta cambiar algo.
            valorGenerador = NivelManager.instanciaNivel.informacionDelNivel.turnosTrabajoDelNivel.energiaConsumida;
        }
    }
    void LimiteEnergía()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.turnosTrabajoDelNivel.energiaConsumida >= valorElectricoMaximo)
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
        }
        else
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = false;
        }
    }
    public static void IncrementoGenerador(float incremento)
    {
        barraGenNumber += incremento;
    }
    public static void DecrementoGenerador(float decremento)
    {
        barraGenNumber -= decremento;
    }
}
