using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManagerMenuInicio : MonoBehaviour
{
    [SerializeField] Animator animadorPrincipal;

    public void LlamarEscena (string nombreEscena)
    {
        EstructuraNiveles.nombreNivel = nombreEscena;
    }
    public void LlamarAnimTrigger(string nombreAnim)
    {
        animadorPrincipal.SetTrigger(nombreAnim);
    }
    public void SalirJuego()
    {
        Application.Quit();

        //Esto es para poder salir estando en el editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

}
