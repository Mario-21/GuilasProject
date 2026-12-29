using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyOnDispositivo : MonoBehaviour
{
    public int indexModEnemy;
    DispositivoElectrico device;
    void Start()
    {
        device = GetComponent<DispositivoElectrico>();
        //El enemigo ha pasado cerca del aparato y lo ha encendido

        if(NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModEnemy].variableActivada)
        {
            this.enabled = false;
        }
        if (device.aparatoEncendido)
        {
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModEnemy].variableActivada = true;
        }
    }
    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && !NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModEnemy].variableActivada)
        {
            device.gastarElectricidad = true;
            //Enemigo encendera el dispositivo manualmente
            device.aparatoEncendido = true;
            //Calcula el gasto Electrico
            //TipoDispositivo dispositivo = new TipoDispositivo();
            //dispositivo.GastoElectrico(ref TurnosWorked.extras.valorGenerador, device.gastoElectrico, ref device.luzOn);
            //Variable para desactivar este trigger ya que solo quieres hacerlo una única vez
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModEnemy].variableActivada = true;
            //Deja encendido el dispositivo en concreto
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[device.indexMod].variableActivada = true;
            //Desactiva Script
            this.enabled = false;
        }
    }
    void ActivarDispositivoEnemigo()
    {
        //Enemigo encendera el dispositivo manualmente para saber que tiene que ejecutar
        device.aparatoEncendido = true;

        //Acciona el dispositivo
        device.Dispositivo();

        //Acciona su variable para que solo la ejecute una vez
        NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModEnemy].variableActivada = true;

        //Desactiva Script
        this.enabled = false;
    }
}
