using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class AspersorOn : MonoBehaviour
{
    public int indexMod;
    [Header("Aspersor")]
    [SerializeField] SpriteRenderer luzAspersor;

    [Header("Duracion Camara")]
    public float timeChangeCameraLimit;
    float timeChangeCamera;

    //[Header("Humo Cigarro")]
    //[SerializeField] GameObject humo;
    [Header("Chef")]
    public int indexChef;
    [SerializeField] SoldadoNormal chef;
    [Header("End Scene")]
    [Tooltip("Solo ocurrira si el soldado a muerto anteriormente")]
    [SerializeField] UseCin end;
    [Header("Aspersor Particles")]
    [SerializeField] List<ParticleSystem> aspersorParticle;
    [Header("SFX Aspersores")]
    [SerializeField] GameObject aspersorTriggerAmbience;


    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) this.enabled = false;
    }
    void Update()
    {
        ActivarAspersor();
    }
    void ActivarAspersor()
    {
        timeChangeCamera += Time.deltaTime;
        if(timeChangeCamera >= timeChangeCameraLimit)
        {
            //Enciende el aspersor
            luzAspersor.color = Color.green;
            aspersorTriggerAmbience.SetActive(true);
            foreach(ParticleSystem particle in aspersorParticle)
            {
                particle.Play();
            }

            //Si continua vivo la escena se ejecutara como normalmente lo hace
            if(SoldierActiveInScene.instancia.soldiersStatus[indexChef].statusVida > 0)
            {
                AnimationHud.detectar_echar.SetBool("Transicion", true);
                Debug.Log("Aspersor chef");
                chef.enabled = true;
            }
            // Si el enemigo ha muerto previamente solo aparecera esta escena
            else
            {
                Debug.Log("Aspersor end");
                end.UseCinematic();
                if (!NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada) NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
            }

            this.enabled = false;
            //Destroy(humo);
        }
    }

}
