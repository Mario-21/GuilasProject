using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndLevel1 : MonoBehaviour
{
    public GameObject completarNivel;
    [Header("Terminales Conditions")]
    [SerializeField] TotalTerminales terminales;
    public int numeroTotalesTerminal;
    [Header("Vehiculo Conditions")]
    public int indexVehiculo;

    private void Start()
    {
        terminales = FindObjectOfType<TotalTerminales>();
    }
    void Update()
    {
        RuleLevel();
    }
    void RuleLevel()
    {
        if(terminales.terminalesActivados >= numeroTotalesTerminal && NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexVehiculo].variableActivada)
        {
            completarNivel.SetActive(true);
        }
    }
}
