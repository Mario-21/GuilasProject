using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.IO;
using System;
public class DataPersistenceManager : MonoBehaviour
{
    [Header("File Storage Config")]
    //Solo faltaria colocarle un nombre
    //[SerializeField] private string fileName;

    [SerializeField] private bool useEncryptionSave;
    [SerializeField] private bool useEncryptionLoad;
    //[SerializeField] private bool guardarGameData;

    //public GameData gameData;
    //private List<IDataPersistence> dataPersistencesObjects;
    //private FileDataHandler dataHandler;
    public static DataPersistenceManager instance { get; private set; }
    [Header("File No Encrypt")]
    [SerializeField] private string fileNameNoEncrypt;

    public NoEncryptedGameData gamedataNoEncrypt;
    private List<IDataPersistenceNoCrypted> dataPersistencesObjectsNoCrypted;
    private FileDataHandlerNoEncrypt dataHandlerNoEncrypt;
    [Header("File Language")]
    [SerializeField] private string fileNameLanguage;

    public LanguageData languageData;
    private List<IDataLanguage> languageDatas;
    private FileDataHandlerNoEncrypt dataHandlerLanguage;
    [Header("Dictionary Item Language")]
    [SerializeField] private string fileDictionaryItem;

    public ItemDataLanguage itemDataLanguage;
    //private FileDataHandler dataHandlerItemName;
    private FileDataHandlerNoEncrypt dataHandlerItemName;
    [Header("File Interface Text")]
    [SerializeField] private string fileNameInterface;

    public InterfaceText interfaceDataText;
    [HideInInspector] public FileDataHandlerNoEncrypt dataHandlerInterfaceText;

    void Awake()
    {

        if (instance != null)
        {
            Debug.LogError("Se ha encontrado más de Data Persistence Manager en escena");
            //Destroy(gameObject);
        }
        instance = this;
    }
    //NOTA: ESTO ES UNA MERA PRUEBA COMO EN EL TUTORIAL SEGUIDO.

    void Start()
    {
        //Crypted Items
        //this.dataHandler = new FileDataHandler(Application.persistentDataPath, fileName,useEncryptionSave,useEncryptionLoad);
        //this.dataPersistencesObjects = FindAllDataPersistenceObjects();
        //LoadGame();
        //No Crypted Items

        //-------------------------------------------------------------------------------------------------------------

        this.dataHandlerNoEncrypt = new FileDataHandlerNoEncrypt(Application.persistentDataPath, fileNameNoEncrypt);
        this.dataPersistencesObjectsNoCrypted = FindAllDataPersistenceObjectsNoCrypted();
        LoadGameNoEncrypt();
        //No Crypted Language 
        this.dataHandlerLanguage = new FileDataHandlerNoEncrypt(Application.persistentDataPath, fileNameLanguage);
        this.languageDatas = FindAllDataPersistanceObjectsLanguage();
        LoadLanguage();
        //Name Items Languages
        //this.dataHandlerItemName = new FileDataHandler(Application.persistentDataPath, fileDictionaryItem, useEncryptionSave, useEncryptionLoad);
        this.dataHandlerItemName = new FileDataHandlerNoEncrypt(Application.persistentDataPath, fileDictionaryItem);
        LoadItemDataLanguage();
        //Pequeños textos
        this.dataHandlerInterfaceText = new FileDataHandlerNoEncrypt(Application.persistentDataPath, fileNameInterface);
        LoadInterfaceData();




    }
    public void NewGameNoEncrypt()
    {
        this.gamedataNoEncrypt = new NoEncryptedGameData();
    }
    public void LoadGameNoEncrypt()
    {
        //Carga el archivo de la respectiva carpeta data handler
        this.gamedataNoEncrypt = dataHandlerNoEncrypt.LoadNoEncrypt();
        //Si no hay datos crea unos nuevos
        if (this.gamedataNoEncrypt == null)
        {
            Debug.Log("no hay archivos. Creando unos nuevos predeterminados");
            NewGameNoEncrypt();
        }
        //Cargar todos los archivos necesarios 
        foreach (IDataPersistenceNoCrypted dataPersistenceObjNoEnc in dataPersistencesObjectsNoCrypted)
        {
            dataPersistenceObjNoEnc.LoadDataNoCrypted(gamedataNoEncrypt);
        }
    }
    public void SaveGameNoEncrypt()
    {
        // Validación de seguridad para evitar NullReferenceException
        if (dataPersistencesObjectsNoCrypted == null)
        {
            Debug.LogWarning("No se puede guardar: dataPersistencesObjectsNoCrypted es nulo.");
            return;
        }
        //Guarda los datos en una carpeta usando un data handler
        //Pasar los datos a otros script

        foreach (IDataPersistenceNoCrypted dataPersistenceObjNoEnc in dataPersistencesObjectsNoCrypted)
        {
            dataPersistenceObjNoEnc.SavaDataNoCrypted(ref gamedataNoEncrypt);
        }
        dataHandlerNoEncrypt.SaveNoEncrypt(this.gamedataNoEncrypt);
    }

    //---------------------------------------------------------------------------------------------------------

    public void NewLanguage()
    {
        this.languageData = new LanguageData();
    }
    public void LoadLanguage()
    {
        //Carga el archivo de la respectiva carpeta data handler
        this.languageData = dataHandlerLanguage.LoadLanguage();
        //Si no hay datos crea unos nuevos
        if (this.languageData == null)
        {
            //Debug.Log("No hay archivos relacionado con el idioma. Creando unos nuevos predeterminados");
            NewLanguage();
        }
        //Cargar todos los archivos necesarios 
        foreach (IDataLanguage dataPersistenceObjNoEnc in languageDatas)
        {
            dataPersistenceObjNoEnc.LoadDataLanguage(languageData);
        }
        //Debug.Log("Lenguaje Cargado");
    }
    public void SaveLanguage()
    {
        //Guarda los datos en una carpeta usando un data handler
        //Pasar los datos a otros script
        //Debug.Log("Lenguaje Guardado");
        foreach (IDataLanguage dataPersistenceObjNoEnc in languageDatas)
        {
            dataPersistenceObjNoEnc.SaveDataLanguage(ref languageData);
        }
        dataHandlerLanguage.SaveLanguage(this.languageData);
    }

    //---------------------------------------------------------------------------------------------------------
    public void LoadItemDataLanguage()
    {
        //Si el archivo existe lo leera
        dataHandlerItemName.LoadData(ref itemDataLanguage);

        //En caso de no existir el archivo, creara y escribira uno en base a la informacion almacenada del TodaData
        if (this.itemDataLanguage == null)
        {
            Debug.Log("No hay archivos del DictionaryItem. Creando unos nuevos predeterminados con la informacion base");
            //Establece un nuevo ItemDataLanguage
            this.itemDataLanguage = new ItemDataLanguage();
            //Escribe el archivo
            EscribirObjetosDataBase();
            //Crea el .data
            CrearData(itemDataLanguage, fileDictionaryItem);
        }
    }

    //---------------------------------------------------------------------------------------------------------

    void LoadInterfaceData()
    {
        //Si el archivo existe lo leera
        dataHandlerInterfaceText.LoadData(ref interfaceDataText);

        //En caso de no existir el archivo, creara y escribira uno en base a la informacion almacenada del TodaData
        if (this.interfaceDataText == null)
        {
            Debug.Log("No hay archivos de InterfaceData. Creando unos nuevos predeterminados con la informacion base");
            //Establece un nuevo InterfaceText
            this.interfaceDataText = new InterfaceText();
            //Escribe el archivo
            EscribirInterfaceDataBase();
            //Crea el .data
            CrearData(interfaceDataText, fileNameInterface);
        }
    }

    //---------------------------------------------------------------------------------------------------------

    //NOTA: ESTO ES UNA MERA PRUEBA COMO EN EL TUTORIAL SEGUIDO.
    //POSTERIOR AL TUTORIAL ESTE VOID HABRÁ QUE QUITARLO DADO QUE YO NO QUIERO QUE AQUÍ ME GUARDE LOS DATOS, SINO A LA HORA DE PASARTE UN NIVEL
    void OnApplicationQuit()
    {
        SaveGameNoEncrypt();

    }

    //---------------------------------------------------------------------------------------------------------

    //Crear Archivo InterfaceData

    void CrearData<T>(T data, string nombreData)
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

    //Escribir Archivo InterfaceData

    void EscribirInterfaceDataBase()
    {
        //Escribir InterfaceTextos
        foreach (KeyValuePair<string, SerializableDictionary<string, string>> interfaceDato in TodaData.instance.interfaceDataBase.interfaceText)
        {
            interfaceDataText.interfaceText.Add(interfaceDato.Key, interfaceDato.Value);
        }

        //Escribir Objetivos
        foreach (KeyValuePair<string, SerializableDictionary<string, string>> objetivosDato in TodaData.instance.interfaceDataBase.objectiveText)
        {
            interfaceDataText.objectiveText.Add(objetivosDato.Key, objetivosDato.Value);
        }

        //Escribir Tutoriales
        foreach (KeyValuePair<string, SerializableDictionary<string, string>> tutorialDato in TodaData.instance.interfaceDataBase.tutorialesText)
        {
            interfaceDataText.tutorialesText.Add(tutorialDato.Key, tutorialDato.Value);
        }
        Debug.Log("Se ha escrito el interfaceDataBase");
    }

    //---------------------------------------------------------------------------------------------------------

    //Escribe nombres objetos niveles 
    void EscribirObjetosDataBase()
    {
        foreach (KeyValuePair<string, IdiomasItems> objeto in TodaData.instance.objetosNombreBase.itemsName)
        {
            itemDataLanguage.itemsName.Add(objeto.Key, objeto.Value);
        }
        Debug.Log("Se ha escrito la data de los objetos");
    }

    //---------------------------------------------------------------------------------------------------------
    private List<IDataPersistenceNoCrypted> FindAllDataPersistenceObjectsNoCrypted()
    {
        IEnumerable<IDataPersistenceNoCrypted> dataPersistencesObjects = FindObjectsOfType<MonoBehaviour>().OfType<IDataPersistenceNoCrypted>();
        return new List<IDataPersistenceNoCrypted>(dataPersistencesObjects);
    }
    private List<IDataLanguage> FindAllDataPersistanceObjectsLanguage()
    {
        IEnumerable<IDataLanguage> dataPersistencesObjects = FindObjectsOfType<MonoBehaviour>().OfType<IDataLanguage>();
        return new List<IDataLanguage>(dataPersistencesObjects);
    }
}
