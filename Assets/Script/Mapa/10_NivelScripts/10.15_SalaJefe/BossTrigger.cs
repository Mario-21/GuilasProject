using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossTrigger : MonoBehaviour
{
    public int indexMod;
    public int indexModPeluca;

    [Header("Time Scene Boss")]
    public float waitBossLimit;
    public float waitBoss;
    [Header("Scena Boss")]
    public int scenaBoss;
    public string nombreEscenaJefe;
    public int spawnBoss;
    [Header("Ascensor")]
    [SerializeField] Camino_CambiarZona ascensor;
    [Header("Peluca Condicions")]
    [SerializeField] PutGasMask peluca;

    bool bossWait;
    void Start()
    {
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            this.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        BossAppear();
    }
    void BossAppear()
    {
        if (bossWait)
        {
            waitBoss += Time.deltaTime;
            if(waitBoss >= waitBossLimit)
            {
                NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada = true;
                if(peluca.putMask) NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexModPeluca].variableActivada = true;
                ascensor.enabled = false;
                CheckPointController.numeroCheckPoint = spawnBoss;
                EstructuraNiveles.nivel = scenaBoss;
                EstructuraNiveles.nombreNivel = nombreEscenaJefe;
                AnimationHud.detectar_echar.SetTrigger("Detectar_Echar");
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            bossWait = true;
        }
    }
}
