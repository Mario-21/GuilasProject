using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MiniTextosMenu : MonoBehaviour
{
    public string idTextoMinus;
    Text textoPrincipal;
    string idiomaGuardado;
    // Start is called before the first frame update
    void Start()
    {
        textoPrincipal = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        IdiomaGlobalManager.instanciaIdioma.EstablecerTextosIdiomas(DataPersistenceManager.instance.interfaceDataText.interfaceText, idTextoMinus, textoPrincipal, ref idiomaGuardado);
    }
}
