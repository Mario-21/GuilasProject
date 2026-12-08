using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerHere))]
public class ChangeTurnsRest : MonoBehaviour
{
    public int limitTurnos; 
    PlayerHere player;

    int turnosTotales;

    [Header("Cuerpo Turnos")]
    [SerializeField] SpriteRenderer cuerpoA;
    [SerializeField] SpriteRenderer cuerpoB;
    [SerializeField] SpriteRenderer cuerpoC;
    [SerializeField] List<SpriteRenderer> marcosTurns;

    private void Awake()
    {
        turnosTotales = System.Enum.GetValues(typeof(TurnosDeTrabajo)).Length;
    }
    void Start()
    {
        player = GetComponent<PlayerHere>();
        MarcoColor();
    }

    void Update()
    {
        Demo_Turnos turnosCambio = new Demo_Turnos();
        turnosCambio.ChangeTurnos(TurnosWorked.extras.turnosWork);

        PressButtonChangeTurn();
        //TurnoReset();
    }
    void PressButtonChangeTurn()
    {
        if (player.playerImHere)
        {
            if (Input.GetButtonDown("Action"))
            {
                AudioManager.instancia.PlayOneShot(FMODEvent.instancia.botonGeneral);
                TurnosWorked.extras.turnosWork++;
                PasarTurno();
                MarcoColor();
            }
        }
    }
    void PasarTurno()
    {
        //Aquí calculas al turno al que te vas a dirigir, pillando el indice del turno actual, sumando 1 y dividiendo el resultado por el número total de turnos, obteniendo su resto
        int siguienteTurno = ((int)NivelManager.instanciaNivel.informacionDelNivel.turnosTrabajoDelNivel.turnoActual + 1) % turnosTotales;

        //Transformas ese resultado por el enum TurnosDeTrabajo
        NivelManager.instanciaNivel.informacionDelNivel.turnosTrabajoDelNivel.turnoActual = (TurnosDeTrabajo)siguienteTurno;
    }
    void TurnoReset()
    {
        if(TurnosWorked.extras.turnosWork >= limitTurnos)
        {
            TurnosWorked.extras.turnosWork = 0;
            MarcoColor();
        }
    }
    void MarcoColor()
    {
        switch (TurnosWorked.extras.turnosWork)
        {
            case 0:
                //Turno_0 = A y B en verde, C en rojo.
                //A
                marcosTurns[0].color = Color.green;
                //B
                marcosTurns[1].color = Color.green;
                //C
                marcosTurns[2].color = Color.red;
                break;
            case 1:
                //Turno_1 = A y C en verde, B en rojo.
                //A
                marcosTurns[0].color = Color.green;
                //B
                marcosTurns[1].color = Color.red;
                //C
                marcosTurns[2].color = Color.green;
                break;
            case 2:
                //Turno_2 = C y B en verde, A en rojo
                //A
                marcosTurns[0].color = Color.red;
                //B
                marcosTurns[1].color = Color.green;
                //C
                marcosTurns[2].color = Color.green;
                break;
        }
    }
    void TurnosCartelColores()
    {
        switch (NivelManager.instanciaNivel.informacionDelNivel.turnosTrabajoDelNivel.turnoActual)
        {
            case TurnosDeTrabajo.AB:
                //Turno_0 = A y B en verde, C en rojo.
                //A
                cuerpoA.color = Color.green;
                //B
                cuerpoB.color = Color.green;
                //C
                cuerpoC.color = Color.red;
                break;
            case TurnosDeTrabajo.AC:
                //Turno_1 = A y C en verde, B en rojo.
                //A
                cuerpoA.color = Color.green;
                //B
                cuerpoB.color = Color.red;
                //C
                cuerpoC.color = Color.green;
                break;
            case TurnosDeTrabajo.CB:
                //Turno_2 = C y B en verde, A en rojo
                //A
                cuerpoA.color = Color.red;
                //B
                cuerpoB.color = Color.green;
                //C
                cuerpoC.color = Color.green;
                break;
        }
    }
}
