using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AparatosApagados : MonoBehaviour
{
    public int indexAparato;
    public int indexGenerador;

    public List<int> indexSoldados;

    public int cargaElectrica;
    public bool soldadoVivo;

    PlayerHere player;

    TurnosDeTrabajo turnoGuardado;
    private void Awake()
    {
        //Aplicar la misma idea que el cambio de turnos. Recoge el index actual de los turnos y lo mete en una variable, cuando cambie esa variable aplica los cambios y la actualiza.
        player = GetComponent<PlayerHere>();
    }
    void Start()
    {
        turnoGuardado = NivelManager.instanciaNivel.informacionDelNivel.turnosTrabajoDelNivel.turnoActual;

        //Recorre a los enemigos asignados para saber si se puede apagar el dispositivo o no
        //RevisarSoldadoVivo();

        //Quieres que solo se haga una vez al tocar el cambio de turno
        Demo_Turnos offDispositivos = new Demo_Turnos();
        offDispositivos.OffAparatosTurnos(indexSoldados, ref soldadoVivo);
        //Si el dispositivo esta apagado no hay necesidad de activar el script
        if (!NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexAparato].variableActivada)
        {
            this.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //ApagarDispositivosCondicion();
        if (player.playerImHere)
        {
            if (Input.GetButtonDown("Action"))
            {
                Apagar();
            }
        }
    }
    void Apagar()
    {
        //Si los soldados asociados estan vivos, el aparato se puede apagar.
        //Si el generador no esta a punto de sobrecargarse, se puede apagar.
        //Si el aparato esta encendido, se puede apagar. NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexAparato].variableActivada
        if (soldadoVivo && !NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexGenerador].variableActivada)
        {
            //Se apaga el aparato, se resta la cantidad de energia
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexAparato].variableActivada = false;
            TurnosWorked.extras.valorGenerador -= cargaElectrica;
            //Se resta en el fillAmount para que visualmente se vea que se ha restado
            float decrementoElect = (float)cargaElectrica / 100;
            GeneradorEscavacion_B.DecrementoGenerador(decrementoElect);
            //Inhabilitas el script
            this.enabled = false;
        }
    }
    void ApagarDispositivosCondicion()
    {
        //Cada vez que cambias de turno revisa si los dispositivos tienen que ser cambiados
        if(turnoGuardado != NivelManager.instanciaNivel.informacionDelNivel.turnosTrabajoDelNivel.turnoActual)
        {
            //Se apaga el aparato, se resta la cantidad de energia
            NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexAparato].variableActivada = false;
            NivelManager.instanciaNivel.informacionDelNivel.turnosTrabajoDelNivel.energiaConsumida -= cargaElectrica; 

            //Inhabilitas el script
            this.enabled = false;
        }
    }
    void RevisarSoldadoVivo()
    {
        for(int i = 0; i < indexSoldados.Count; i++)
        {
            if (NivelManager.instanciaNivel.informacionDelNivel.soldadosDelNivel.datosSoldados[indexSoldados[i]].vidaSoldado > 0)
            {
                soldadoVivo = true;
                break;
            }
        }
    }
}
