using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveDuct : MonoBehaviour
{
    public int indexScrewDriver;
    [SerializeField] Duct duct;
    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexScrewDriver].variableActivada)
        {
            duct.enabled = true;
            this.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexScrewDriver].variableActivada)
        {
            duct.enabled = true;
        }
    }
}
