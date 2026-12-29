using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutoInPlayer : MonoBehaviour
{
    public int indexMod;
    [SerializeField] PutGasMask mask;
    public GameObject tutorial;
    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            this.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada && mask.putMask)
        {
            Instantiate(tutorial);
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            this.enabled = false;
        }
    }
}
