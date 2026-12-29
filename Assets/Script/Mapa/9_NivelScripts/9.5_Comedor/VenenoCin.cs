using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VenenoCin : MonoBehaviour
{
    public int indexMod;
    ActivarModificador activador;
    void Start()
    {
        activador = GetComponent<ActivarModificador>();
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) 
        {
            activador.enabled = false;
            this.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (activador.modificacion)
        {
            DataCinematic.dataCin.comedorScene = DataCinematic.CinematicComedor96.Veneno;
            activador.enabled = false;
            //ExtraVariable.extras.comedorScene = ExtraVariable.CinematicComedor105.Veneno;
        }
        
    }
    
}
