using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoBoneCin : MonoBehaviour
{
    [Header("Cinematic Info")]
    public int indexMod;
    public int cinematicLevel;
    public string nombreSiguienteEscenaCin;
    [SerializeField] BloquearMovimientoPlayer bloqPlayer;
    [Header ("Conditions Play Cinematic")]
    [SerializeField] SoldierLife boneSoldier;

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
        ActivateCine();
        OffModificador();
    }
    void ActivateCine()
    {
        if (activador.modificacion && boneSoldier.vida >= 1)
        {
            bloqPlayer.BloquearMovPlayer();
            EstructuraNiveles.nivel = cinematicLevel;
            EstructuraNiveles.nombreNivel = nombreSiguienteEscenaCin;
            AnimationHud.detectar_echar.SetTrigger("Detectar_Echar");
            if(!NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
        }
    }
    void OffModificador()
    {
        if(boneSoldier.vida <= 0)
        {
            activador.enabled = false;
        }
    }
}
