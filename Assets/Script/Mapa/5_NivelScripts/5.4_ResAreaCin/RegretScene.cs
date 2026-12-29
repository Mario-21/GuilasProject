using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class RegretScene : MonoBehaviour
{
    public int indexMod;
    public int spawn;
    public int nextScene;
    public string nombreSiguienteEscena;
    bool regret;

    [Header("Sound Effect Action")]
    [SerializeField] EventReference soundAction;

    int contadorVariable;
    void Update()
    {
        GetBack();
    }
    void GetBack()
    {
        
        if (regret)
        {
            CheckPointController.numeroCheckPoint = spawn;
            EstructuraNiveles.nivel = nextScene;
            EstructuraNiveles.nombreNivel = nombreSiguienteEscena;
            AnimationHud.detectar_echar.SetTrigger("Detectar_Echar");
            if (contadorVariable < 1) { NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true; contadorVariable++; }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy")) 
        {
            regret = true;
            AudioManager.instancia.PlayOneShot(soundAction);
        }
    }
}
