using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OutVariable : MonoBehaviour
{
    public int indexMod;
    PlayerHere player;

    private void Awake()
    {
        player = GetComponent<PlayerHere>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            Out_Variable();
        }
    }
    void Out_Variable()
    {
        if (player.playerImHere)
        {
            if (Input.GetKeyDown("Action"))
            {
                NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = false;
                this.enabled = false;
            }
        }
    }
       
    
}
