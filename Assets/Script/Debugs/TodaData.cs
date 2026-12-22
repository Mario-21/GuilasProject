using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TodaData : MonoBehaviour
{
    public static TodaData instance { get; private set; }
    //TodaData es un script que tendrá toda la informacion relacionada con la Data: ID niveles, ID reliquias, textos de los objetos pequeños,
    //pantallas de carga, objetivos. etc.
    //Este servirá para que cuando detecte que no existe dicho archivo, cogerá y lo escribirá con los datos que se encuentren aquí
    [Header("Informacion Base del Archivo de Guardado")]
    public string nombreArchivoGameData;
    public GameData gameBase;
    [Header("Informacion Base de los Textos del Juego")]
    public string nombreArchivoInterfaceText;
    public InterfaceText interfaceDataBase;
    [Header("Informacion Base de los Nombre Objetos del Juego")]
    public string nombreArchivoItemDataLanguage;
    public ItemDataLanguage objetosNombreBase;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}

