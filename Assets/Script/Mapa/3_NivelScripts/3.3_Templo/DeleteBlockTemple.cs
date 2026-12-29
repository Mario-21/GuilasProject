using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeleteBlockTemple : MonoBehaviour
{
    public int indexTrampasTemplo;
    [SerializeField] CogerObjeto itemTemplo;
    [SerializeField] GameObject bloqueosEstatua;
    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexTrampasTemplo].variableActivada)
        {
            bloqueosEstatua.SetActive(false);
            itemTemplo.enabled = true;
            this.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexTrampasTemplo].variableActivada)
        {
            bloqueosEstatua.SetActive(false);
            itemTemplo.enabled = true;
            this.enabled = false;
        }
    }
}
