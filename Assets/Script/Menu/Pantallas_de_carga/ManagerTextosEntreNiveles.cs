using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManagerTextosEntreNiveles : MonoBehaviour
{
    [Header("Controlador Escritura Dentro del Juego")]
    [SerializeField] UI_Jefa jefaInGame;
    [Header("Animador Pantalla de Carga")]
    public Animator animPantallasCarga;
    //Textos que definen el archivo que va a salir en la pantalla de carga
    public static string definicionTextoEntreNiveles;
    public string nombreArchivoTexto;
    [Header("Informacion de los Textos entre Niveles")]
    public List<InfoTextosNiveles> informacionTextosEntreNiveles;

    bool entrarALlamada;
    void Start()
    {
        for (int i = 0; i < informacionTextosEntreNiveles.Count; i++)
        {
            if (informacionTextosEntreNiveles[i].definicionTexto == definicionTextoEntreNiveles)
            {
                EstructuraNiveles.nivel = informacionTextosEntreNiveles[i].scenaNivel;
                EstructuraNiveles.nombreNivel = informacionTextosEntreNiveles[i].nombreNivelEscena;
                CheckPointController.numeroCheckPoint = informacionTextosEntreNiveles[i].spawnInicial;

                switch (IdiomaGlobalManager.instanciaIdioma.idiomaActual)
                {
                    case "Español":
                        nombreArchivoTexto = informacionTextosEntreNiveles[i].archiveSpanish + ".txt";
                        break;
                    case "English":
                        nombreArchivoTexto = informacionTextosEntreNiveles[i].archiveEnglish + ".txt";
                        break;
                }
                break;
            }
        }
    }
    private void Update()
    {
        if (Input.GetButtonDown("Jump") && !entrarALlamada)
        {
            //Establece que archivo va a escribir el controlador de escritura
            jefaInGame.nombreArchivoCarga = nombreArchivoTexto;

            //Cambias al siguiente estado de la animación
            animPantallasCarga.SetTrigger("EntrarLlamada");

            //Evitas spawnear más de la cuenta
            entrarALlamada = true;
        }
    }
}
[System.Serializable]
public class InfoTextosNiveles
{
    [Header("Nombre Nivel")]
    public string definicionTexto;
    [Header("Index Escena Nivel")]
    public int scenaNivel;
    public string nombreNivelEscena;
    public int spawnInicial;
    [Header("Nombre Archivos Pantallas Carga")]
    public string archiveSpanish;
    public string archiveEnglish;
}