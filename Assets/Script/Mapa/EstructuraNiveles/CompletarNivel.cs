using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CompletarNivel : MonoBehaviour //, IDataPersistence
{
    [Header("Datos del Nivel")]
    [SerializeField] private string idNivel;
    [SerializeField] private bool triggerPasarNivel;
    [Header("Información del Siguiente Nivel")]
    public int siguienteNivel;
    public string nombreSiguienteEscenaNivel;
    [Header("informacion definiciones Nivel")]
    public string definicionNivelActual;
    public string definicionSiguienteNivel;
    [Header("Extras")]
    [SerializeField] bool hayMisiones;
    [Tooltip("Esto se activará solo en el nivel final")]
    [SerializeField] bool nivelFinal;
    //[Header("Bloquear Movimiento")]
    //[SerializeField] BloquearMovimientoPlayer blockPlayer;
    private void Start()
    {
        GameDataNoDestroy.instance.gameData.nivelesComplete.TryGetValue(idNivel, out triggerPasarNivel);
        if (triggerPasarNivel) Debug.Log("Este Nivel ya ha sido pasado");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            //NOTA: TODOS ESTOS DATOS SEGURAMENTE LOS COLOCARÉ EN EL GAMEDATA Y SOLO TENGA QUE LLAMARSE DESDE AHÍ, TANTO EL RESETEO DE DATOS, COMO LOS GUARDADOS.

            triggerPasarNivel = true;
            /* /////////////////////////////////// */
            //Cuando acabes un nivel, te reestablecera la posibilidad de volver a cargar tu munición ya que la DataPlayer se elimina, n
            //blockPlayer.pistol.ammoData = true;
            GameDataNoDestroy.instance.gameData.ammoActual = BloquearMovimientoPlayer.instanceBloqPlayerMov.pistol.municion;
            //En caso de estar en el último nivel del juego que establezca que te has pasado el juego.
            if (nivelFinal) GameDataNoDestroy.instance.gameData.juegoCompletadoNiveles = true;
            //Guardar GameData
            GuardarNivel();
            //Guardar el nivel que acabas de pasarte
            GameDataNoDestroy.instance.gameData.ultimoNivelSuperado = definicionNivelActual;

            //Lo reescribe en la data para que luego cuando inicies de nuevo el juego pueda reestablecer los últimos datos con los que te quedaste
            GameDataNoDestroy.instance.SaveGame();
            //Bloqueamos las acciones del Jugador
            BloquearMovimientoPlayer.instanceBloqPlayerMov.BloquearMovPlayer();
            //Limpiamos los sonidos para cambiar de zona
            AudioManager.instancia.CleanUp();
            MusicAmbienceManager.instance.CleanAmbienceMusic();
            //Colocamos a que nivel te diriges
            EstructuraNiveles.nivel = siguienteNivel;
            EstructuraNiveles.nombreNivel = nombreSiguienteEscenaNivel;
            //Si no hay misiones en el nivel normal, pues que simplemente coloque la defición del mismo Script
            if (!hayMisiones)
            {
                ManagerPantallasDeCarga.nombreSiguienteNivel = definicionSiguienteNivel;
            }
            //En caso de si existir misiones, que pase directamente a la ListMissions y que allí te establezca la definición en base al número de misiones completadas
            else
            {
                ListMissions.instanceMissions.MisionesCompletasPantallaCarga();
            }

            //Llamamos a la estatica final tanto al 
            AnimationHud.detectar_echar.SetTrigger("EstaticaFinalNivel");
            AudioManager.instancia.PlayOneShot(FMODEvent.instancia.estatica_UI);

            //Reestablecemos los checkpoints
            CheckPointController.numeroCheckPoint = 0;
            //Limpiamos el inventario
            InventoryManager.instanciaInventory.indexInventoryPosition = 0;
            //Limpiamos todos los objetivos
            //Ya no es necesario, ya que forma parte de las listas que se destruyen
            //MostrarTextObjectives.indexLine = 0;

            //Destruye las listas del nivel
            for(int e = 0; e < ListDestroyEndLevel.levelList.levelListDestroy.Count; e++)
            {
                Destroy(ListDestroyEndLevel.levelList.levelListDestroy[e].gameObject);
                //Debug.Log("La Lista " + ListDestroyEndLevel.levelList.levelListDestroy[e].name + " ha sido eliminada");
                
            }
            Destroy(ListDestroyEndLevel.levelList.gameObject);
        }

    }
    void GuardarNivel()
    {
        if (GameDataNoDestroy.instance.gameData.nivelesComplete.ContainsKey(idNivel))
        {
            //Ahora ya se pueden ver las Keys
            GameDataNoDestroy.instance.gameData.nivelesComplete.Remove(idNivel);
        }
        GameDataNoDestroy.instance.gameData.nivelesComplete.Add(idNivel, triggerPasarNivel);
        Debug.Log("Te has pasado el nivel " + idNivel);
    }
}
