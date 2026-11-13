using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public int scenaAditiva;
    public string escenaNombreMenuPausa;
    public static int openTries;
    public static bool pause;

    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Cancel"))
        {   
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
                
            }
        }
    }
}
