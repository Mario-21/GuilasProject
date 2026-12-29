using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoviceSoldier : MonoBehaviour
{
    public static NoviceSoldier noviceDeathLife;

    public int indexStop;
    [Header("Time Limit Novice Survive")]
    public float limitTimeDeathNovice;
    public float timeNoviceDeath;
    [Header("Time Options")]
    public int indexExceedTime;
    public int indexMinusTime;
    private void Awake()
    {
        if (NoviceSoldier.noviceDeathLife == null)
        {
            NoviceSoldier.noviceDeathLife = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        //Colocar que si activarCronometro es falso que lo coloque en verdadero, esto se aplicará a cualquier script que tenga en cuenta la mecanica del cronometro.
    }
    void Update()
    {
        StopTime();
        OptionsTime();
    }

    void StopTime()
    {
        if (!NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexStop].variableActivada)
        {
            timeNoviceDeath += Time.deltaTime;
        }
    }
    void OptionsTime()
    {

        if (timeNoviceDeath >= limitTimeDeathNovice)
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexExceedTime].variableActivada = true;
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMinusTime].variableActivada = false;
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexStop].variableActivada = true;
        }
        else
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMinusTime].variableActivada = true;
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexExceedTime].variableActivada = false;
        }
    }
    public void ResetearTimeSoldier()
    {
        timeNoviceDeath = 0;
    }
}
