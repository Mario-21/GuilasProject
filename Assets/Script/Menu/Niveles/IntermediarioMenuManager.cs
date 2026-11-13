using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;
using UnityEngine.SceneManagement;
public class IntermediarioMenuManager : MonoBehaviour
{
    public NivelMenuManager menuManager;
    public EventReference estaticaSound;
    bool menuBool;
    public void LlamarEstatica()
    {
        menuManager.animadorMenu.SetBool("Estatica", true);
        RuntimeManager.PlayOneShot(estaticaSound);
    }
    public void ApagarEstatica()
    {
        menuManager.animadorMenu.SetBool("Estatica",false);
    }
    public void EncenderMenuBool()
    {
        menuBool = true;
    }
    public void ApagarMenuBool()
    {
        menuBool = false;
    }
    public void AdministradorMenus()
    {
        //Si entras al juego
        if (menuBool)
        {
            menuManager.CambiarCanvasJugarMenuNiveles();
            menuManager.BotonJugar();
        }
        //Si sales del juego
        else
        {
            menuManager.CambiarCanvasMenuNivelesJugar();
        }
    }
    public void EstaticaCambiarZona() 
    {
        menuManager.animadorMenu.SetTrigger("EstaticaSalir");
        RuntimeManager.PlayOneShot(estaticaSound);
    }
    public void EstablecerDatosNivel()
    {
        menuManager.PresionarBotonNivel();
    }
    [ContextMenu("CargaMenu")]
    public void RegresarMenuHabitacion()
    {
        EstructuraNiveles.nombreNivel = menuManager.menuPrincipal;
        menuManager.animadorMenu.SetTrigger("SalirPantalla");
    }
}
