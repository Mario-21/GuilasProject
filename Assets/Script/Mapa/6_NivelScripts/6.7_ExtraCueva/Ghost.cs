using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class Ghost : MonoBehaviour
{
    public int indexMod;
    [Header("Ghost Info")]
    public GameObject ghost;
    public float timeGhostLimit;
    public float timeGhost;
    public bool ghostOn;

    [Header("Ghost SFX")]
    [SerializeField] EventReference ghostSFX;
    int onceScary;
    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) this.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (!NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) Fantasma();
        else 
        {
            this.enabled = false;
        }
    }
    void Fantasma()
    {
        if (ghostOn)
        {
            if(onceScary < 1)
            {
                AudioManager.instancia.PlayOneShot(ghostSFX);
                onceScary++;
            }
            timeGhost += Time.deltaTime;
            if (timeGhost >= timeGhostLimit)
            {
                ghostOn = false;
                ghost.SetActive(false);
                NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            }
        }
    }
}
