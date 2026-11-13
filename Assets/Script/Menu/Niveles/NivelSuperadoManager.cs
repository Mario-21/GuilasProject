using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using FMODUnity;
using System.IO;
using TMPro;

public class NivelSuperadoManager : MonoBehaviour
{
	[Header("Información Pantalla Mision Cumplida")]
	[SerializeField] TextMeshProUGUI textoSuperiorMisionCumplida;
	[SerializeField] MiniTextosProMenu textoMiniSuperior;

	[Header("Nombre Escenas")]
	[SerializeField] string nombreEscenaMenuCampaña;
	[SerializeField] string nombrePantallaCarga;
	[SerializeField] string nombreEscenaFinal;

	[Header("Información Pantalla Reliquia")]
	[SerializeField] string rutaArchivoInfoReliquia;
	[SerializeField] Image imageReliquiaPrincipal;
	[SerializeField] Texture2D texturePrincipalReliquia;
	[SerializeField] TextMeshProUGUI textoPrincipalReliquia;
	[SerializeField] Button botonReliquia;
	[SerializeField] Image botonReliquiaImage;
	//[SerializeField] Text textBotonReliquia;
	string contenidoSpanish;
	string contentEnglish;

	[Header("Canvas de Escena")]
	public GameObject canvasReliquia;
	public GameObject canvasMisionCumplida;

	[Header("Información Niveles")]
	[SerializeField] string definicionNivelSeleccionado;
	public List<InformacionNivelPantallaSuperada> listaInfoNiveles;

	void Start()
	{
		//imageReliquiaPrincipal.material.SetTexture("_MainTex", texturePrincipalReliquia);
		//Revisar cual es el último nivel superado

		for (int i = 0; i < listaInfoNiveles.Count; i++)
		{
			////Primero revisas que nivel acabas de superar
			if (listaInfoNiveles[i].definicionNivel == GameDataNoDestroy.instance.gameData.ultimoNivelSuperado)
			{

				//Boton Información Reliquia

				//Comprueba si se ha obtenido la reliquia
				GameDataNoDestroy.instance.gameData.reliquiasCollected.TryGetValue(listaInfoNiveles[i].idReliquia, out listaInfoNiveles[i].reliquiaAdquirida);

				//Si se ha obtenido establece el texto y la imagen en la parte superior de la pantalla.
				if (listaInfoNiveles[i].reliquiaAdquirida)
				{
					//Coloca la ruta Español
					
					string rutaCompletaReliquiaSpanish = Path.Combine(IdiomaGlobalManager.instanciaIdioma.rutaReliquiaSpanish, listaInfoNiveles[i].nombreArchivoReliquia + ".txt");
					contenidoSpanish = File.ReadAllText(rutaCompletaReliquiaSpanish);
					Debug.Log(rutaCompletaReliquiaSpanish);
					
					string rutaCompletaReliquiaEnglish = Path.Combine(IdiomaGlobalManager.instanciaIdioma.routeRelicEnglish, listaInfoNiveles[i].nameArchiveRelic + ".txt");
					Debug.Log(rutaCompletaReliquiaEnglish);
					contentEnglish = File.ReadAllText(rutaCompletaReliquiaEnglish);

					IdiomaGlobalManager.instanciaIdioma.SelectorTextoMeshProIdioma(textoPrincipalReliquia, contenidoSpanish, contentEnglish);

					imageReliquiaPrincipal.sprite = listaInfoNiveles[i].imagenReliquia;
				}
				//Si NO se ha obtenido, desactiva el boton e inhabilita el color
				else
				{
					//Si el nivel NO tiene reliquia de base
					if (string.IsNullOrEmpty(listaInfoNiveles[i].idReliquia)) 
					{
						botonReliquia.gameObject.SetActive(false);
					}
					//SI tiene reliquia lo pasa que no la has obtenido
					else
					{
						botonReliquia.interactable = false;
						botonReliquiaImage.color = new Color(1f, 1f, 1f, 0.25f);
					}
				}

				//Establecer que nivel es al que te diriges en el boton de Continuar
				if (i < listaInfoNiveles.Count - 1) definicionNivelSeleccionado = listaInfoNiveles[i + 1].definicionNivel;

				//Si el último nivel que has superado es el final, regresa al menu principal; 
				else if (i >= listaInfoNiveles.Count - 1)
				{
					definicionNivelSeleccionado = listaInfoNiveles[listaInfoNiveles.Count - 1].definicionNivel;
					//Inhabilitar boton de continuar
					//Colocar boton Salir
					EstructuraNiveles.nombreNivel = "No hay escena"; //Nombre de la escena menu inicial;
				}

				if (listaInfoNiveles[i].hayMisiones)
				{
					//Añadir un efecto diferente a las letras de MisionCumplida;
				}
				break;
			}
		}
	}
	public void Atras()
	{
		//Dirigete a la pantalla de carga del siguiente nivel
		EstructuraNiveles.nombreNivel = nombreEscenaMenuCampaña;
		AnimationHud.detectar_echar.SetTrigger("Detectar_Echar");
	}

	public void SiguienteNivel()
	{
		//Guarda el nivel que acabas de seleccionar
		GameDataNoDestroy.instance.gameData.ultimoNivelSeleccionado = definicionNivelSeleccionado;

		//Dirigete a la pantalla de carga del siguiente nivel
		EstructuraNiveles.nombreNivel = nombrePantallaCarga;
		AnimationHud.detectar_echar.SetTrigger("Detectar_Echar");
	}

	public void InfoReliquia()
	{
		//Llama a la animación de bajar pantalla
		canvasMisionCumplida.SetActive(false);
		canvasReliquia.SetActive(true);
		//Desactiva todo las letras botones del primer menu
	}
	public void AtrasReliquia() 
	{
		canvasMisionCumplida.SetActive(true);
		canvasReliquia.SetActive(false);
	}
	public void TextoActualizarSeleccionar(string defTexto)
	{
		textoMiniSuperior.idTextoPro = defTexto;
	}
}

[System.Serializable]
public class InformacionNivelPantallaSuperada //El total es el mismo numero que niveles haya
{

	public string definicionNivel;
	public string idReliquia;
	public Sprite imagenReliquia;
	public string nombreArchivoReliquia;
	public string nameArchiveRelic;
	public bool reliquiaAdquirida;
	public bool hayMisiones;

}
