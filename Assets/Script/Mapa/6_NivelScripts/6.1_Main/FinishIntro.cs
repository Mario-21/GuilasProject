using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class FinishIntro : MonoBehaviour
{
    public int indexMod;
    [Header("Player Data Scene")]
    [SerializeField] BloquearMovimientoPlayer playerBloq;
    [SerializeField] Transform player;
    [Header("Camera")]
    public CinemachineVirtualCamera mainCamera;
    [Header("Novato Data Scene")]
    [SerializeField] SoldadoNormal novice;
    [Header("First Part Intro")]
    [SerializeField] IntroCinematic introCinematic;

    bool end;
    float timeToFinish;

    int contadorVariable;
    void Start()
    {
        if(NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            novice.gameObject.SetActive(false);
            this.gameObject.SetActive(false);
        }
    }
    void Update()
    {
        EndIntro();
    }
    void EndIntro()
    {
        if (end) 
        {
            if (timeToFinish >= 3)
            {
                mainCamera.Follow = player;
                AnimationHud.detectar_echar.SetBool("Transicion", false);
                playerBloq.HabilitarMovPlayer();
                novice.gameObject.SetActive(false);
                this.gameObject.SetActive(false);
                if (contadorVariable < 1) { NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true; contadorVariable++; }
                //introCinematic.enabled = false;
            }
            else timeToFinish += Time.deltaTime;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy")) 
        {
            AnimationHud.detectar_echar.SetBool("Transicion", true);
            end = true;
        }
        
    }
}
