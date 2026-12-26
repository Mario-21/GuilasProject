using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] string escenaNombreMenuPausa;
    public static bool pause;

    // Update is called once per frame

    void Update()
    {
        Debug.Log("Estado Pausa " + pause);
        if (Input.GetButtonDown("Cancel"))
        {
            PausaLogica();
            /*
            if (openTries < 1)
           {
                Time.timeScale = 0;
                pause = true;
                SceneManager.LoadSceneAsync(escenaNombreMenuPausa, LoadSceneMode.Additive);
                openTries++;
            }
           else if (openTries >= 1)
            {
                Time.timeScale = 1;
                pause = false;
                SceneManager.UnloadSceneAsync(escenaNombreMenuPausa);
                openTries = 0;
                
            }*/
        }
    }
    void PausaLogica() 
    {

        Scene scenaPausa = SceneManager.GetSceneByName(escenaNombreMenuPausa);

        if (!scenaPausa.isLoaded)
        {
            Time.timeScale = 0;
            SceneManager.LoadSceneAsync(escenaNombreMenuPausa, LoadSceneMode.Additive);
            pause = true;
        }
        else
        {
            Time.timeScale = 1;
            Debug.Log("Como ya esta cargada hay que descargarla");
            SceneManager.UnloadSceneAsync(escenaNombreMenuPausa);
            pause = false;
        }
    }
}
