using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rest_Work : MonoBehaviour
{
    public int indexMod; //La idea es que como funciona
    [Header("Informacion Turno de Descanso")]
    public TurnosDeTrabajo turnoDescanso;
    [Header("Definicion exacta de la zona")]
    public Zona zonaNivel;
    [Header("Informacion Soldados de la zona")]
    public List<SoldierLife> lista_Soldados;
    [Header("Informacion Objetos Turno")]
    [Tooltip("Estos objetos desaparecen en el descanso")]
    public List<GameObject> listaObjetosMismoTurno;
    [Tooltip("Estos objetos desaparecen en el trabajo")]
    public List<GameObject> listaObjetosOtroTurno;
    void Start()
    {
        //Esto es para que se desactive en cuanto ve el evento se ha cumplido.
        //if(!indexMod) {IdentificarTurnoDescansoTrabajo()} 


        Demo_Turnos turno = new Demo_Turnos();
        turno.ChangeTurnos(TurnosWorked.extras.turnosWork);
        Turno_Zona turno_Zona = new Turno_Zona();
        Turno_Excavacion turno_Excavacion = new Turno_Excavacion();
        switch (zonaNivel)
        {
            case Zona.zona_A:
                turno_Zona.TurnosDemo(lista_Soldados, turno.turnoActual, Demo_Turnos.TurnosTrabajo.CB);
                break;
            case Zona.Excavacion_A:
                turno_Excavacion.TurnosDemo(lista_Soldados, turno.turnoActual, Demo_Turnos.TurnosTrabajo.CB);
                break;
            case Zona.zona_B:
                turno_Zona.TurnosDemo(lista_Soldados, turno.turnoActual, Demo_Turnos.TurnosTrabajo.AC);
                break;
            case Zona.Excavacion_B:
                turno_Excavacion.TurnosDemo(lista_Soldados, turno.turnoActual, Demo_Turnos.TurnosTrabajo.AC);
                break;
            case Zona.zona_C:
                turno_Zona.TurnosDemo(lista_Soldados, turno.turnoActual, Demo_Turnos.TurnosTrabajo.AB);
                break;
            case Zona.Excavacion_C:
                turno_Excavacion.TurnosDemo(lista_Soldados, turno.turnoActual, Demo_Turnos.TurnosTrabajo.AB);
                break;

        }

    }
    void IdentificarTurnoDescansoTrabajo()
    {
        switch (zonaNivel)
        {
            case Zona.zona_A:
            case Zona.zona_B:
            case Zona.zona_C:
                //Si mi turno actual no coincide con el de descanso, significa que estoy trabajando
                if (turnoDescanso != NivelManager.instanciaNivel.informacionDelNivel.turnosTrabajoDelNivel.turnoActual)
                {
                    QuitarSoldados();
                }
                break;
            case Zona.Excavacion_A:
            case Zona.Excavacion_B:
            case Zona.Excavacion_C:
                //Si el turno actual coincide con el descanso, significa que NO estoy trabajando 
                if (turnoDescanso == NivelManager.instanciaNivel.informacionDelNivel.turnosTrabajoDelNivel.turnoActual)
                {
                    QuitarSoldados();
                    //Si yo estoy descansando los objetos del mismo turno desaparecen.
                    QuitarObjetosZona(listaObjetosMismoTurno);
                }
                else
                {
                    //Si estas en un turno de trabajo los objetos de otro turno desaparecem
                    QuitarObjetosZona(listaObjetosOtroTurno);
                }
                    break;

        }
    }
    void QuitarSoldados()
    {
        foreach (SoldierLife vidasSoldados in lista_Soldados)
        {
            if (vidasSoldados.vida > 0)
            {
                vidasSoldados.gameObject.SetActive(false);
            }
        }
    }
    void QuitarObjetosZona(List<GameObject> listaObjetosZona)
    {
        foreach(GameObject objetoLista in listaObjetosZona)
        {
            objetoLista.SetActive(false);
        }
    }
}
public enum Zona
{
    zona_A,
    Excavacion_A,
    zona_B,
    Excavacion_B,
    zona_C,
    Excavacion_C,
}
