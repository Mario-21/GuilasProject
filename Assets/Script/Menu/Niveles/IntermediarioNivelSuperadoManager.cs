using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntermediarioNivelSuperadoManager : MonoBehaviour
{
    [SerializeField] NivelSuperadoManager nivelSuperadoManager;
    Animator animNivelSuperado;

    private void Start()
    {
        animNivelSuperado = GetComponent<Animator>();
    }
    public void RegresarPantallaPcNiveles()
    {
        animNivelSuperado.SetTrigger("SalirPcNiveles");
    }
    public void InformacionAtrasNivel()
    {
        nivelSuperadoManager.Atras();
    }
    public void LlamarReliquia()
    {
        animNivelSuperado.SetBool("EstaticaReliquia", true);
    }
    public void ColgarReliquia()
    {
        animNivelSuperado.SetBool("EstaticaReliquia", false);
    }
    public void LLamarSiguienteNivel()
    {
        animNivelSuperado.SetTrigger("EstaticaSiguienteNivel");
    }

    public void InformacionReliquiaDesplegar()
    {
        nivelSuperadoManager.InfoReliquia();
    }
    public void InformacionReliquiaQuitar()
    {
        nivelSuperadoManager.AtrasReliquia();
    }
    public void InformacionSiguienteNivel()
    {
        nivelSuperadoManager.SiguienteNivel();
    }
}
