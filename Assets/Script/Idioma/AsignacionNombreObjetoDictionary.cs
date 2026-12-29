using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AsignacionNombreObjetoDictionary : MonoBehaviour
{
    void Start()
    {
        EstablecerNombresObjetosNivel();
        //Invoke("EstablecerNombresObjetosNivel", 1f);
    }
    private void Update()
    {

    }
    public void EstablecerNombresObjetosNivel()
    {
        if (SaveScene.instancia == null || DataPersistenceManager.instance == null || DataPersistenceManager.instance.itemDataLanguage == null)
        {
            Debug.LogWarning("No se pueden establecer nombres: Faltan instancias de persistencia o escena.");
            return;
        }

        for (int i = 0; i < NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion.Count; i++)
        {
            //IdiomasItems idiomasItems = new IdiomasItems();

            if(NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[i].idObjeto == "")
            {
                //Debug.Log("Esto esta vacio y soy " + NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[i].nombreObjeto);
            }
            else
            {

                //Debug.Log("Esto esta relleno y soy " + NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[i].nombreObjeto);

                // Guardamos el resultado del TryGetValue en un booleano
                bool encontrado = DataPersistenceManager.instance.itemDataLanguage.itemsName.TryGetValue(
                    NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[i].idObjeto,
                    out IdiomasItems idiomasItems);

                // Solo asignamos si se encontró en el diccionario y el objeto no es nulo
                if (encontrado && idiomasItems != null)
                {
                    NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[i].nombreSpanish = idiomasItems.spanish;
                    NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[i].nombreEnglish = idiomasItems.english;
                }
                else
                {
                    Debug.LogWarning("No se encontró ninguna traducción en el diccionario para el ID: " + NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[i].idObjeto);
                    // Opcional: Puedes poner un texto por defecto para saber cuál falló en la Build
                    NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[i].nombreSpanish = "Sin Traducción";
                    NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[i].nombreEnglish = "Missing Translation";
                }

                //idioma = new IdiomasItems();
                /*
                Debug.Log("Esto esta relleno y soy " + NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[i].nombreObjeto);
                DataPersistenceManager.instance.itemDataLanguage.itemsName.TryGetValue(NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[i].idObjeto, out idiomasItems);
                NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[i].nombreObjetoEspañol = idiomasItems.spanish;
                NivelManager.instanciaNivel.informacionDelNivel.objetosDelNivel.objetosInformacion[i].nombreObjetoIngles = idiomasItems.english;
                */
            }
        }
    }
}
