using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ManagerPantallasDeCarga : MonoBehaviour
{
    //O hacer una instancia o el nombre statico
    [Header("Controlador Escritura Pantalla Carga")]
    [SerializeField] UI_Jefa jefa;
    [Header("Animador Pantalla de Carga")]
    public Animator animadorPantallasCarga;
    [Header("InformacionNiveles")]
    public static string nombreSiguienteNivel;
    public string archivoNivelPantallaCarga;
    public GameObject asignacionObjetosDictionary;
    public GameObject asignacionDataPlayer;

    bool establecerObjetos;

    public List<InfoNivel> informacionNiveles;
    void Start()
    {
        for(int i = 0; i < informacionNiveles.Count; i++)
        {
            if(informacionNiveles[i].nivelNombre == nombreSiguienteNivel)
            {
                //indexListInfoNivel = i;
                ListaReliquias.instancia.numReliquiaNivel = informacionNiveles[i].numReliquia;
                //EscribirPantallaCargaNiveles es un mera referencia para acordarme de los datos que tengo que obtener
                //EscribirPantallaCargaNiveles.EscribirTextoStatic(idiomaSelecionado.ToString(), nameArchivo, textoUICarga, velocidadLetra, letraInvisible);
                EstructuraNiveles.nivel = informacionNiveles[i].scenaNivel;
                EstructuraNiveles.nombreNivel = informacionNiveles[i].nombreNivelEscena;
                CheckPointController.numeroCheckPoint = informacionNiveles[i].spawnInicial;
                //StartCoroutine(SpawneoListaObjetosNivel(informacionNiveles));
                //Spawn Listas objetos y objetivos
                Instantiate(asignacionDataPlayer);
                Instantiate(informacionNiveles[i].listaObjetosNivel);
                Instantiate(informacionNiveles[i].listaObjectives);

                switch (IdiomaGlobalManager.instanciaIdioma.idiomaActual)
                {
                    case "Español":
                        archivoNivelPantallaCarga = informacionNiveles[i].archiveSpanish + ".txt";
                        break;
                    case "English":
                        archivoNivelPantallaCarga = informacionNiveles[i].archiveEnglish + ".txt";
                        break;
                }
                break;
            }
        }
    }
    private void Update()
    {
        if (Input.GetButtonDown("Jump") && !establecerObjetos)
        {
            //Spawneas el objeto que asigna los nombres de los objetos del nivel
            Instantiate(asignacionObjetosDictionary);

            //Establece que archivo va a escribir el controlador de escritura
            jefa.nombreArchivoCarga = archivoNivelPantallaCarga;

            //Cambias al siguiente estado de la animación
            animadorPantallasCarga.SetTrigger("EntrarLlamada");

            //Evitas spawnear más de la cuenta
            establecerObjetos = true;
        }
    }
}
[System.Serializable]
public class InfoNivel
{
    [Header("Nombre Nivel")]
    public string nivelNombre;
    [Header("Index Escena Nivel")]
    public int scenaNivel;
    public string nombreNivelEscena;
    public int spawnInicial;
    [Header("Numero de la Reliquia en Nivel")]
    public int numReliquia;
    [Header("Nombre Archivos Pantallas Carga")]
    public string archiveSpanish;
    public string archiveEnglish;
    [Header("Lista Objetivos")]
    public GameObject listaObjectives;
    [Header("Lista Objetos Nivel")]
    public GameObject listaObjetosNivel;
}
