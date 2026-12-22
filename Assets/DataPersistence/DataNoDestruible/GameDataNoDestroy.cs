using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.IO;
using System;
public class GameDataNoDestroy : MonoBehaviour
{
    [Header("File Storage Config")]
    //Solo faltaria colocarle un nombre
    [SerializeField] private string fileName;

    [SerializeField] private bool useEncryptionSave;
    [SerializeField] private bool useEncryptionLoad;
    [SerializeField] private bool guardarGameData;


    public GameData gameData;
    private List<IDataPersistence> dataPersistencesObjects;
    private FileDataHandler dataHandler;
    public static GameDataNoDestroy instance { get; private set; }
    // Start is called before the first frame update


    private void Awake()
    {
        //Anula todos los debug.Log para comprobar si funciona mejor
        //Debug.unityLogger.logEnabled = false;
        if (GameDataNoDestroy.instance == null)
        {
            GameDataNoDestroy.instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        this.dataHandler = new FileDataHandler(Application.persistentDataPath, fileName, useEncryptionSave, useEncryptionLoad);
        this.dataPersistencesObjects = FindAllDataPersistenceObjects();
        LoadGame();
    }

    public void NewGame()
    {
        this.gameData = new GameData();
        EscribirDataBase();
    }
    public void LoadGame()
    {
        //Carga el archivo de la respectiva carpeta data handler
        this.gameData = dataHandler.Load();
        //Si no hay datos crea unos nuevos
        if (this.gameData == null)
        {
            Debug.Log("No hay archivo principal de GameData. Creando unos nuevos predeterminados con la informacion base");
            NewGame();
            CrearArchivoGameData(gameData, fileName);
        }
        //Cargar todos los archivos necesarios 
        foreach (IDataPersistence dataPersistenceObj in dataPersistencesObjects)
        {
            dataPersistenceObj.LoadData(gameData);
        }
    }
    public void SaveGame()
    {
        //Guarda los datos en una carpeta usando un data handler
        //Pasar los datos a otros script
        foreach (IDataPersistence dataPersistenceObj in dataPersistencesObjects)
        {
            dataPersistenceObj.SaveData(ref gameData);
            Debug.Log("Guardado con SaveData");
        }
        dataHandler.Save(this.gameData);
    }
    public void CambiarGuardadoReliquia(int indexReliquia, bool reliquiaObtenido)
    {
        if (gameData.reliquiasCollected.ContainsKey(ListaReliquias.instancia.listaReliquiasTotal[indexReliquia].idReliquia))
        {
            gameData.reliquiasCollected.Remove(ListaReliquias.instancia.listaReliquiasTotal[indexReliquia].idReliquia);
            //GameDataNoDestroy.instance.gameData.nivelesComplete.Add(idReliquia, reliquiaRecogida);
        }
        gameData.reliquiasCollected.Add(ListaReliquias.instancia.listaReliquiasTotal[indexReliquia].idReliquia, reliquiaObtenido);
    }
    private void OnApplicationQuit()
    {
        if (guardarGameData) SaveGame();
    }
    //No va a funcionar, porque no los va a buscar inicialmente, necesitas que esto busque constantemente los scripts con los que se asocia la carga
    private List<IDataPersistence> FindAllDataPersistenceObjects()
    {
        IEnumerable<IDataPersistence> dataPersistencesObjects = FindObjectsOfType<MonoBehaviour>().OfType<IDataPersistence>();
        return new List<IDataPersistence>(dataPersistencesObjects);
    }
    void EscribirDataBase()
    {
        //Establece la municion inicial
        gameData.ammoActual = 10;
        //Quitar informacion de los ultimos niveles superados
        gameData.ultimoNivelSeleccionado = "";
        gameData.ultimoNivelSuperado = "";
        //Quitar que te hayas pasado los niveles
        gameData.juegoCompletadoNiveles = false;
        //Escribir Reliquias
        foreach (string idReliquia in TodaData.instance.gameBase.reliquiasCollected.keys)
        {
            gameData.reliquiasCollected.Add(idReliquia, false);
        }
        //Escribir Niveles
        foreach (string idNivele in TodaData.instance.gameBase.nivelesComplete.keys)
        {
            gameData.nivelesComplete.Add(idNivele, false);
        }
        //Escribir Misiones
        foreach (string idMision in TodaData.instance.gameBase.missionsComplete.keys)
        {
            gameData.missionsComplete.Add(idMision, false);
        }
        //Escribir Tutoriales
        foreach (string idTutorial in TodaData.instance.gameBase.tutorialesCollected.keys)
        {
            gameData.tutorialesCollected.Add(idTutorial, false);
        }

        Debug.Log("Se ha ejecutado la escritura");
    }
    void CrearArchivoGameData<T>(T data, string nombreData)
    {
        string fullPath = Path.Combine(Application.persistentDataPath, nombreData);
        try
        {
            //Crea un archivo en el directorio asignado si no hay uno existente
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            //Transforma C# gamedata objeto en Json
            string dataToStore = JsonUtility.ToJson(data, true);

            //Escribe los datos serializados en el archivo
            using (FileStream stream = new FileStream(fullPath, FileMode.Create))
            {
                using (StreamWriter writer = new StreamWriter(stream))
                {
                    writer.Write(dataToStore);
                }

            }
        }
        catch (Exception e)
        {
            Debug.LogError("Error al intentar al intentar guardar el archivo" + fullPath + "\n" + e);
        }
    }

}
