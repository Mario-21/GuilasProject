using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PasswordNotebook : MonoBehaviour
{
    PlayerHere player;
    ActivarModificador activar;
    public int indexMod;
    [Header("Reveal Password")]
    public GameObject notebook;
    public GameObject notebookRevealPass;
    bool seeNote;

    int contadorVariable;
    private void Awake()
    {
        activar = GetComponent<ActivarModificador>();
        player = GetComponent<PlayerHere>();
    }
    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            notebookRevealPass.SetActive(true);
            activar.enabled = false;
        }
    }
    void Update()
    {
        SeePapers();
        SeePassword();
    }
    void SeePapers()
    {
        if (player.playerImHere)
        {
            if (Input.GetButtonDown("Action"))
            {
                AudioManager.instancia.PlayOneShot(FMODEvent.instancia.seeNote);
                seeNote = !seeNote;
            }
            if (seeNote)
            {
                notebook.SetActive(true);
            }
            else
            {
                notebook.SetActive(false);
            }
            
        }
        else
        {
            notebook.SetActive(false);
            seeNote = false;
        }
    }
    void SeePassword()
    {
        //Mientras no hayas activado el modificador y tampoco hayas realizado la acción pues puedes ejecutarla
        if (activar.modificacion && !NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) 
        {
            notebookRevealPass.SetActive(true);
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            activar.enabled = false;
        }
    }
}
