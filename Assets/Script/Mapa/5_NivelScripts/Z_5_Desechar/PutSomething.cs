using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PutSomething : MonoBehaviour
{
    ActivarModificador activador;
    public int indexMod;
    [Header("Accion Script")]
    [SerializeField] Aparecer_DesAp_Obj desAp_Obj;
    [SerializeField] List<GameObject> wantAppear;
    [SerializeField] List<GameObject> wantDisappear;

    int once;
    private void Awake()
    {
        activador = GetComponent<ActivarModificador>();
    }
    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) PutItem();
    }

    // Update is called once per frame
    void Update()
    {
        if (activador.modificacion && once < 1)
        {
            PutItem();
            once++;
        }
    }
    void PutItem()
    {
        desAp_Obj.AparecerObjetos(wantAppear);
        desAp_Obj.DesaparacerObjetos(wantDisappear);

        NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
        activador.enabled = false;
        this.enabled = false;
    }
}
