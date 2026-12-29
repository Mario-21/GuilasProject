using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OutWithWrench : MonoBehaviour
{
    public int indexMod;
    [Header("Escena y Spawn")]
    public int siguienteEscena;
    public string nombreSiguienteEscena;
    public int checkpointSpanwScene;
    [Header("Player")]
    [SerializeField] GameObject playerCuerpo;
    [SerializeField] BloquearMovimientoPlayer bloqPlayer;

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
        OutRejilla();
    }
    void OutRejilla()
    {
        if (activador.modificacion)
        {
            activador.enabled = false;
            //Para que no que los enemigos si te ven, no te ataquen al cambiar de zona
            playerCuerpo.layer = 0;
            //Parar el Movimiento del Player
            bloqPlayer.BloquearMovPlayer();
            //Cambiar Zona
            CheckPointController.numeroCheckPoint = checkpointSpanwScene;
            EstructuraNiveles.nivel = siguienteEscena;
            EstructuraNiveles.nombreNivel = nombreSiguienteEscena;
            AnimationHud.detectar_echar.SetTrigger("Detectar_Echar");
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
        }
    }
}
