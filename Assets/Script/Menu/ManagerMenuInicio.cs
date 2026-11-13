using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManagerMenuInicio : MonoBehaviour
{
    public string nombrePantallaEscena;
    
    public void QuitarPanelEvento()
    {
        EstructuraNiveles.nombreNivel = nombrePantallaEscena;
    }
}
