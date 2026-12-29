using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PalancaMantenimiento))]
public class PalancaPuzzle : MonoBehaviour
{
    public int indexMod;

    [Header("Número Contraseña")]
    [SerializeField] int numCodigo;

    [SerializeField] AdminPalancaPuzzle adminPalancaPuzle;

    [HideInInspector] public PalancaMantenimiento palancaMant;

    private void Awake()
    {
        palancaMant = GetComponent<PalancaMantenimiento>();
    }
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
        if (NivelManager.instanciaNivel.informacionDelNivel.variablesDelNivel[indexMod].variableActivada)
        {
            adminPalancaPuzle.codigoString += numCodigo.ToString();
            ClotheData.clotheInfo.numCloth  = int.Parse(adminPalancaPuzle.codigoString);
            adminPalancaPuzle.digitosClotheData++;
            this.enabled = false;
        }
        //No se si debería meter aquí que 
    }
}
