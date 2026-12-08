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

        if(StatusGameobjectsVariables.statusGameobject.modificacion[indexModEnemy].modificacion)
        {
            this.enabled = false;
        }
        if (device.aparatoEncendido)
        {
            StatusGameobjectsVariables.statusGameobject.modificacion[indexModEnemy].modificacion = true;
        }
    }
    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && !StatusGameobjectsVariables.statusGameobject.modificacion[indexModEnemy].modificacion)
        {
            device.gastarElectricidad = true;
            //Enemigo encendera el dispositivo manualmente
            device.aparatoEncendido = true;
            //Calcula el gasto Electrico
            //TipoDispositivo dispositivo = new TipoDispositivo();
            //dispositivo.GastoElectrico(ref TurnosWorked.extras.valorGenerador, device.gastoElectrico, ref device.luzOn);
            //Variable para desactivar este trigger ya que solo quieres hacerlo una única vez
            StatusGameobjectsVariables.statusGameobject.modificacion[indexModEnemy].modificacion = true;
            //Deja encendido el dispositivo en concreto
            StatusGameobjectsVariables.statusGameobject.modificacion[device.indexMod].modificacion = true;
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
        StatusGameobjectsVariables.statusGameobject.modificacion[indexModEnemy].modificacion = true;

        //Desactiva Script
        this.enabled = false;
    }
}
