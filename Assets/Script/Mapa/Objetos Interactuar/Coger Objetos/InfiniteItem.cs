using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class InfiniteItem : MonoBehaviour
{
    [SerializeField] SaveButton itemButton;
    public int indexButton;
    SpawnItemIcon iconItemSpawn;
    [SerializeField] EventReference takeSFX;

    PlayerHere player;
    void Start()
    {
        iconItemSpawn = GetComponent<SpawnItemIcon>();
        player = GetComponent<PlayerHere>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player.playerImHere)
        {
            TakeItemAgain();
        }
    }
    void TakeItemAgain()
    {
        if (Input.GetButtonDown("Take"))
        {
            AudioManager.instancia.PlayOneShot(takeSFX);
            NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[indexButton].vecesUsadoObjeto = 0;
            itemButton.HabilitarUsos();
            if(NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[indexButton].vecesUsadoObjeto >= 1)
            {
                iconItemSpawn.SpawnIcon();
            }
        }
    }
}
