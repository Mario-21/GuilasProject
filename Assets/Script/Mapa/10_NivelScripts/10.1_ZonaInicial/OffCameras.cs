using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OffCameras : MonoBehaviour
{
    public int indexMod;

    PlayerHere player;
    [Header("Cameras")]
    [SerializeField] List<GameObject> camaras;
    [Header("Boton Change Color")]
    [SerializeField] SpriteRenderer botonCameras;
    void Start()
    {
        player = GetComponent<PlayerHere>();
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            //Apaga las Camaras
            ApagarCamaras();
            //Cambia Color del boton para identificar que las camaras estan apagadas
            ChangeStatusBoton();
            //Desactiva el script
            this.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        UsarBotonCamaras();
    }
    void UsarBotonCamaras()
    {
        if (player.playerImHere)
        {
            if (Input.GetButtonDown("Action"))
            {
                AudioManager.instancia.PlayOneShot(FMODEvent.instancia.botonGeneral);
                ApagarCamaras();
                ChangeStatusBoton();
                NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            }
        }
    }
    void ApagarCamaras()
    {
        foreach (GameObject luzCamera in camaras)
        {
            luzCamera.SetActive(false);
        }
    }
    void ChangeStatusBoton()
    {
        botonCameras.color = Color.red;
    }
}
