    using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MiniTextosProMenu : MonoBehaviour
{
    public string idTextoPro;
    TextMeshProUGUI textMeshProUGUI;
    void Start()
    {
        textMeshProUGUI = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        IdiomaGlobalManager.instanciaIdioma.EstablecerTextosProMenuFlechas(DataPersistenceManager.instance.interfaceDataText.interfaceText, idTextoPro, textMeshProUGUI);
    }
}
