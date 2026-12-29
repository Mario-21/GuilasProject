using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PostRumbling : MonoBehaviour
{
    public int indexModRumbling;
    public int sceneChange;

    [SerializeField] Camino_CambiarZona restRoom;
    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModRumbling].variableActivada) restRoom.siguienteEscena = sceneChange;
    }
}
