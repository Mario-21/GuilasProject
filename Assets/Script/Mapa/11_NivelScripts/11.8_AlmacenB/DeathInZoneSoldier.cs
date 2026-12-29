using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathInZoneSoldier : MonoBehaviour
{
    //Cuando un soldado muere en una zona en concreto una variable se Activara
    public int indexMod;

    [SerializeField] SoldierLife soldadoVida;

    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada || soldadoVida.vida <= 0)
        {
            this.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(soldadoVida.vida <= 0)
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            this.enabled = false;
        }
    }
}
