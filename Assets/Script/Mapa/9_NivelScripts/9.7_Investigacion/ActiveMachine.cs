using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveMachine : MonoBehaviour
{
    public int indexMod;
    [Header("Machine")]
    [SerializeField] BoxCollider2D colliderMachine;
    [Header("Confirm")]
    [SerializeField] SpriteRenderer[] condirmMachine;

    ActivarModificador activador;
    int e;
    void Start()
    {
        activador = GetComponent<ActivarModificador>();
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            OnMachine();
            this.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (activador.modificacion) 
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            OnMachine();
            this.enabled = false;
        }
    }
    void OnMachine()
    {
        colliderMachine.enabled = true;

        while (e < condirmMachine.Length)
        {
            condirmMachine[e].color = Color.green;
            Debug.Log("Estenuar" + " " + e);
            e++;
        }
    }
}
