using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerHere))]
[RequireComponent(typeof(PressActionSounds))]
public class CorrienteGen : MonoBehaviour
{
    public int indexMod;
    [SerializeField] EncenderTaladro drill;
    [SerializeField] SpriteRenderer boton;

    PlayerHere player;
    PressActionSounds actionSound;
    bool corriente;

    private void Awake()
    {
        player = GetComponent<PlayerHere>();
        actionSound = GetComponent<PressActionSounds>();
    }
    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            corriente = true;
            actionSound.action = true;
        }
        else
        {
            corriente = false;
            actionSound.action = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        DarCorriente();
        if (player.playerImHere)
        {
            if (Input.GetButtonDown("Action"))
            {
                corriente = !corriente;
            }
        }
    }
    void DarCorriente()
    {
        if (corriente)
        {
            drill.enabled = true;
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            boton.color = Color.green;
        }
        else
        {
            drill.enabled = false;
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            boton.color = Color.red;
        }
    }
}
