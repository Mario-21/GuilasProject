using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CameraBlur : MonoBehaviour
{
    [SerializeField] Volume volumeBlur;
    [SerializeField] float valorBajadaBlur;
    [SerializeField] Animator animMenu;
    Animator animCamara;
    DepthOfField dof;
    bool blurBajar;

    static bool blurEntrada;

    private void Awake()
    {
        animCamara = GetComponent<Animator>();
    }
    private void Start()
    {
        if (!blurEntrada)
        {
            animMenu.SetTrigger("EntradaInicial");
            animCamara.SetTrigger("EntradaCamara");
        }
        else
        {
            volumeBlur.gameObject.SetActive(false);
            this.enabled = false;

        }
        if (volumeBlur.profile.TryGet(out dof)) { }
    }
    private void Update()
    {
        if (blurBajar)
        {
            volumeBlur.weight -= valorBajadaBlur * Time.deltaTime;
            dof.gaussianMaxRadius.value -= valorBajadaBlur * Time.deltaTime;

            if (volumeBlur.weight <= 0 && dof.gaussianMaxRadius.value <= 0.5)
            {
                blurBajar = false;
                blurEntrada = true;
                this.enabled = false;
            }

        }
    }
    public void ActivarBajadaBlur()
    {
        blurBajar = true;
    }
}
