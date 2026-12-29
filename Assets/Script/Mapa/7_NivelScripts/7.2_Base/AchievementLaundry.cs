using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AchievementLaundry : MonoBehaviour
{
    public int indexCaja;
    public int indexLavadora;
    int once;
    [Header("Cinematic Zone")]
    [SerializeField] GameObject completarLevel;
    [SerializeField] GameObject achievementArea;
    void Update()
    {
        if(NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexCaja].variableActivada && NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexLavadora].variableActivada)
        {
            ActiveAchievement();
        }
    }
    void ActiveAchievement()
    {
        if(once < 1)
        {
            completarLevel.SetActive(false);
            achievementArea.SetActive(true);
            once++;
        }
        
    }
}
