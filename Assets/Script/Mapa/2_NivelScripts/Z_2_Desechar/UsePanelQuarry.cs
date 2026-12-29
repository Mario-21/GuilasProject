using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UsePanelQuarry : MonoBehaviour
{
    public int indexMod;
    ActivarModificador activador;

    [SerializeField] UseQuarry ascensor;
    private void Awake()
    {
        activador = GetComponent<ActivarModificador>();
    }
    void Start()
    {
        if(NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            ascensor.enabled = true;
            this.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        OnPanel();
    }
    void OnPanel()
    {
        if (activador.modificacion || NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            ascensor.enabled = true;
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
        }
    }
}
