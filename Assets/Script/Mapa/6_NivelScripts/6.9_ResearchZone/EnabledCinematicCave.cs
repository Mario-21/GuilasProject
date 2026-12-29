using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnabledCinematicCave : MonoBehaviour
{
    [Header("Conditions CinematicCave")]
    public int indexActiveCinCave;
    [SerializeField] SoldadoNormal scientific_1;
    [SerializeField] SoldierLife scientific_1Life;
    [SerializeField] SoldadoNormal scientific_2;
    [SerializeField] SoldierLife scientific_2Life;
    [Header("Finish Cave")]
    public int indexFinishCave;
    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexFinishCave].variableActivada) this.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        //Si uno esta  vivo 
        if(scientific_1Life.vida > 0  && scientific_2Life.vida > 0 && !scientific_1.berserker && !scientific_2.berserker ||
            scientific_1Life.vida <= 0 && scientific_2Life.vida > 0 && !scientific_2.berserker ||
            scientific_1Life.vida > 0 && !scientific_1.berserker && scientific_2Life.vida <= 0) 
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexActiveCinCave].variableActivada = true;
        }
        else if(scientific_1Life.vida <= 0 && scientific_2Life.vida <= 0 ||
            scientific_1.berserker || scientific_2.berserker)
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexActiveCinCave].variableActivada = false;
        }
    }
}
