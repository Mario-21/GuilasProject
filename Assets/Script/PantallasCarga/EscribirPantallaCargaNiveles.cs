using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using TMPro;
using FMOD.Studio;

public class EscribirPantallaCargaNiveles : MonoBehaviour
{
    private static EscribirPantallaCargaNiveles instanciaEscribirPantalla;

    [HideInInspector] public List<EscribirPantallaSolo> escribirPantallaSolo;
    private void Awake()
    {
        instanciaEscribirPantalla = this;
        escribirPantallaSolo = new List<EscribirPantallaSolo>();
    }

    public static void EscribirTextoStatic(string rutaIdioma,string rutaTexto, TextMeshProUGUI textoUI, float velocidadLetra, bool letrasInvisibles)
    {
        instanciaEscribirPantalla.EscribirTexto(rutaIdioma,rutaTexto, textoUI,velocidadLetra,letrasInvisibles);
    }
    public void EscribirTexto(string rutaIdioma,string rutaTexto, TextMeshProUGUI textoUI, float velocidadLetra,bool letrasInvisibles)
    {
        //escribirPantallaSolo.EscribirPantallaCargaSola_2(rutaTexto, textoUI, velocidadLetra, letrasInvisibles);
        escribirPantallaSolo.Add(new EscribirPantallaSolo(rutaIdioma, rutaTexto, textoUI,velocidadLetra,letrasInvisibles));
    }
    private void Update()
    {
        for (int i = 0; i < escribirPantallaSolo.Count; i++)
        {
           bool destruirInstancia = escribirPantallaSolo[i].Update();
            if (destruirInstancia)
            {
                escribirPantallaSolo.RemoveAt(i);
                i--;
            }
        }
    }
    public class EscribirPantallaSolo
        {

        [Header("Nombre del Archivo del Texto")]
        private string pantallaCargaName;
        string textoDelDocumento;
        [Header("Texto UI")]
        TextMeshProUGUI textPantallasCarga;
        [HideInInspector] public string contenidoTextPantallaCarga;
        [Header("Velocidad Letra")]
        [HideInInspector] public int indexLetras;
        private float velocidadLetras;
        private bool letrasInvisibles;
        [Header("Tiempo en pantalla Textos")]
        private float timePerCharacter;
        private float timer;
        public EscribirPantallaSolo(string rutaIdioma,string rutaTexto, TextMeshProUGUI textoUI, float velocidadLetra, bool letrasInvisibles)
        {
            this.textPantallasCarga = textoUI;
            //Encontramos la ruta donde se encuentra el texto
            textoDelDocumento = Path.Combine(rutaIdioma, rutaTexto);
            //Leemos el texto
            textoUI.text = File.ReadAllText(textoDelDocumento);
            //Fuerza a actualizar el texto para que se vea invisible    
            textoUI.ForceMeshUpdate();
            //Ocultamos el texto
            textoUI.maxVisibleCharacters = 0;

            this.contenidoTextPantallaCarga = textoUI.text;
            this.timePerCharacter = velocidadLetra;
            this.letrasInvisibles = letrasInvisibles;
            indexLetras = 0;
        }
        public bool Update()
        {
            //Comprueba contra el total de letras REALES (ignorando etiquetas <color>)
            int totalLetrasVisibles = textPantallasCarga.textInfo.characterCount;

            if (indexLetras < totalLetrasVisibles)
            {
                if (Input.GetButtonDown("Jump"))
                {
                    indexLetras = totalLetrasVisibles;
                    textPantallasCarga.maxVisibleCharacters = totalLetrasVisibles;
                    return true; // Termina al instante en este mismo fotograma
                }
            }
            //Si hay algo escrito en el texto
            
            timer -= Time.deltaTime;
            while (timer < 0f)
            {
                //Aparece la siguiente letra
                //Aumenta el index para pasar a la siguiente letra
                indexLetras++;
                //Resetea el timer
                timer = timePerCharacter;
                //En cuanto el index sea mayor quiere decir que ya no queda nada por escribir.
                if (indexLetras > totalLetrasVisibles)//contenidoTextPantallaCarga.Length)
                {
                    return true;
                }
                else
                {
                    textPantallasCarga.maxVisibleCharacters = indexLetras;
                    /*
                    string texto = contenidoTextPantallaCarga.Substring(0, indexLetras);
                    if (letrasInvisibles)
                    {
                        texto += "<color=#00000000>" + contenidoTextPantallaCarga.Substring(indexLetras) + "</color>";
                    }
                    textPantallasCarga.text = texto;*/
                }

            }
            return false;
        }
    }
}
