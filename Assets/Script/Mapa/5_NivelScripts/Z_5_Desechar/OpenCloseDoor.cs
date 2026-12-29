using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenCloseDoor : MonoBehaviour
{
    ActivarModificador activador;
    public int indexMod;
    [SerializeField] SpriteRenderer doorClose;
    [SerializeField] Sprite doorOpen;

    private void Awake()
    {
        activador = GetComponent<ActivarModificador>();
    }
    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) OpenWithKey();
    }

    //NOTA ActivarModificador sirve para activar la accion una vez en escena
    
    void Update()
    {
        if (activador.modificacion) OpenWithKey();
    }
    void OpenWithKey()
    {
        doorClose.sprite = doorOpen;
        NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
        activador.enabled = false;
        doorClose.GetComponent<BoxCollider2D>().enabled = false;
        this.gameObject.SetActive(false);
        this.enabled = false;
        //Desactivar Collider y este objeto
    }
}
