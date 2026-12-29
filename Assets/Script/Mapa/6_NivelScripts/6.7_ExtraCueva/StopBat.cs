using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopBat : MonoBehaviour
{
    public int indexMod;
    [SerializeField] GameObject bats;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Antorcha")) 
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            bats.SetActive(false);
        }
    }
}
