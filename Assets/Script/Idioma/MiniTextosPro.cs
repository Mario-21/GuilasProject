using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MiniTextosPro : MonoBehaviour
{
    public string idTextoPro;
    TextMeshProUGUI textMeshProUGUI;
    string idiomaGuardado;
    void Start()
    {
        textMeshProUGUI = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        IdiomaGlobalManager.instanciaIdioma.EstablecerTextosProIdiomas(DataPersistenceManager.instance.interfaceDataText.interfaceText, idTextoPro, textMeshProUGUI, ref idiomaGuardado);
    }
}
