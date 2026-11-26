using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using FMODUnity;
using TMPro;

public class NivelMenuManager : MonoBehaviour
{
	[Header("Animador Menu")]
	public Animator animadorMenu;

	[Header("Información Principal Menu")]
	[SerializeField] Image imagenNivelMenu;
	[SerializeField] TextMeshProUGUI textoNombreNivel;
	[SerializeField] MiniTextosProMenu idTextoMenu;
	[SerializeField] Image contornoReliquiaImage;
	[SerializeField] Image reliquiaImage;
	[SerializeField] Button botonPrincipalNivel;
	[SerializeField] Image checkNivelCompletado;
	[SerializeField] Button flechaIzq;
	[SerializeField] Button flechaDrcha;

	[Header("Nombre de escenas")]
	//Esto se quitara con el tiempo, debido a que es provisional para hacer pruebas
	public string pantallaCarga;
	public string menuPrincipal;

	[Header("Menu Inicial")]
	[SerializeField] List<Button> botonesMenuInicial;

	[Header("Canvas Menus")]
	[SerializeField] GameObject canvasMenuNiveles;
	[SerializeField] GameObject canvasJugar;
	[SerializeField] GameObject canvasOpciones;

	[Header("Informacion Niveles Bloqueados")]
	[SerializeField] Sprite imageNivelBloqueado;
	[SerializeField] int indexBloqueoNivel;
	[SerializeField] string indexTextoBloqueado;

	[Header("Información Escenas")]
	[SerializeField] string nombreEscenaPantallaCarga;

	[Header("Lista Informacion Niveles Menu")]
	[SerializeField] int indexInformacionNivelMenu;
	public List<InformacionNivelMenu> informacionNivelMenu;

	[HideInInspector] public bool flechas;

	void Start()
	{

		//Si no has terminado el juego que compruebe que niveles estan bloqueados o no y cuales superados
		if (!GameDataNoDestroy.instance.gameData.juegoCompletadoNiveles)
		{
			for (int i = 0; i < informacionNivelMenu.Count; i++)
			{
				//Primero comprueba si el nivel ha sido completado
				GameDataNoDestroy.instance.gameData.nivelesComplete.TryGetValue(informacionNivelMenu[i].idNivel, out informacionNivelMenu[i].nivelCompletado);

				//Si has completado el nivel, comprueba el estado de la reliquia
				if (informacionNivelMenu[i].nivelCompletado)
				{
					GameDataNoDestroy.instance.gameData.reliquiasCollected.TryGetValue(informacionNivelMenu[i].idReliquia, out informacionNivelMenu[i].reliquiaObtenida);
				}

				//En caso de encontrar un nivel no superado rompe el bucle
				else
				{
					//Obtengo el índice del nivel que todavía no te has pasado.
					indexBloqueoNivel = i + 1;
					break;
				}
			}

			//Identificar que niveles estan bloqueados
			for (; indexBloqueoNivel < informacionNivelMenu.Count; indexBloqueoNivel++)
			{
				informacionNivelMenu[indexBloqueoNivel].imagenNivel = imageNivelBloqueado;
				informacionNivelMenu[indexBloqueoNivel].nivelBloqueado = true;
				informacionNivelMenu[indexBloqueoNivel].idTextoNombreNivel = indexTextoBloqueado;
			}
		}

		//Si has terminado el juego ya no hace falta revisar los niveles completados, ni colocar los niveles bloqueados.
		if (GameDataNoDestroy.instance.gameData.juegoCompletadoNiveles)
		{
			//Si has terminado el juego no necesitas revisar si aparece el check de nivel completado o no
			//Aunque esto depende de como se mote el canvas, dependiendo de como se tendré que colocarlo en otro lado o no
			checkNivelCompletado.gameObject.SetActive(true);

			for (int i = 0; i < informacionNivelMenu.Count; i++)
			{
				GameDataNoDestroy.instance.gameData.reliquiasCollected.TryGetValue(informacionNivelMenu[i].idReliquia, out informacionNivelMenu[i].reliquiaObtenida);
				if (informacionNivelMenu[i].definicionNivel == GameDataNoDestroy.instance.gameData.ultimoNivelSeleccionado)
				{
					ActualizarUI(i);
				}
			}
		}

	}

//--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	
	public void BotonJugar()
	{
		//Llamar a la animación de la estática

		//Si no existe ningun dato de que hayas superadado un nivel, entonces que establezca el nivel 1 como el inicial
		if (string.IsNullOrEmpty(GameDataNoDestroy.instance.gameData.ultimoNivelSuperado))
		{
			ActualizarUI(0);
			//Quita la flecha izquierda porque has llegado al límite inferior de la lista
			flechaIzq.gameObject.SetActive(false);
			//Quita la reliquia que el nivel 1 no tiene
			contornoReliquiaImage.gameObject.SetActive(false);
			//Regresa porque no quiero ejecutes las líneas siguientes
			return;
		}
		//Reubicarte en el nivel siguiente al último que superaste
		for (int i = 0; i < informacionNivelMenu.Count; i++)
		{
			//En cuanto encuentra cual es el último nivel superado, te ubica en el siguiente
			if (!GameDataNoDestroy.instance.gameData.juegoCompletadoNiveles)
			{
				if (informacionNivelMenu[i].definicionNivel == GameDataNoDestroy.instance.gameData.ultimoNivelSuperado)
				{
					//Si has superado el último nivel

					int numeroSiguienteNivel = i + 1;

					ActualizarUI(numeroSiguienteNivel);

					//Si has superado el último nivel
					//En caso de que el numero resultante sea el nivel final quitarás la flecha derecha.
					flechaDrcha.gameObject.SetActive(numeroSiguienteNivel < informacionNivelMenu.Count - 1);

					//Rompe la secuencia porque ya no necesito recorrer
					return;
				}
			}
			//Si has terminado el juego que establezca el nivel en base al último nivel seleccionado
			else
			{
				if (informacionNivelMenu[i].definicionNivel == GameDataNoDestroy.instance.gameData.ultimoNivelSeleccionado)
				{
					ActualizarUI(i);
					//En caso de ser el primer nivel también quita la reliquia
					contornoReliquiaImage.gameObject.SetActive(i >= 1);
					//Si tu último nivel seleccionado es el primero, quita la flecha de la derecha
					flechaIzq.gameObject.SetActive(i >= 1);
					//Si tu último nivel seleccionado es el último, quita la flecha de la izquierda
					flechaDrcha.gameObject.SetActive(i < informacionNivelMenu.Count - 1);
					return;
				}
			}
		}
	}

//--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

	public void PresionarBotonNivel()
	{
		//Establece la pantalla de carga
		EstructuraNiveles.nombreNivel = nombreEscenaPantallaCarga;

		Debug.Log("Me dirijo a " + EstructuraNiveles.nombreNivel);

		//Pasa la definicion del nivel para saber que información debe trasladar en la pantalla de carga
		ManagerPantallasDeCarga.nombreSiguienteNivel = informacionNivelMenu[indexInformacionNivelMenu].definicionNivel;

		//Animación de transición a la pantalla carga
		//Dirigete a la pantalla de carga del siguiente nivel
		//Provisional
		//AnimationHud.detectar_echar.SetTrigger("Detectar_Echar");

		//Sobreescribe el nivel al que te diriges actualmente
		GameDataNoDestroy.instance.gameData.ultimoNivelSeleccionado = informacionNivelMenu[indexInformacionNivelMenu].definicionNivel;

		//Por si acaso, anular los botones, dado que no sé si te dara tiempo en medio de que salte la animación de cambiar de escena a algo más.
	}

//--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
/// <summary>
/// Flecha Derecha = true, Flecha Izquierda = false;
/// </summary>
	public void Flechas()
	{
		switch (flechas)
		{
			case true:
				FlechaDerecha();
				break;
			case false:
				FlechaIzquierda();
				break;
		}
	}
	public void FlechaDerecha()
	{
		AudioManager.instancia.PlayOneShot(FMODEvent.instancia.botonMenu_UI);
		if (indexInformacionNivelMenu < informacionNivelMenu.Count - 1)
		{
			indexInformacionNivelMenu++;

			//Actualizamos la UI
			ActualizarUI(indexInformacionNivelMenu);

			//En caso de ser la primera posición haz que comience aparecer la reliquia
			contornoReliquiaImage.gameObject.SetActive(indexInformacionNivelMenu >= 1);

			//Haz aparecer la flecha
			flechaIzq.gameObject.SetActive(indexInformacionNivelMenu >= 1);

			//Al llegar a la último ubicación de la lista y actualizar la UI debe desaparecer la flecha
			flechaDrcha.gameObject.SetActive(indexInformacionNivelMenu < informacionNivelMenu.Count - 1);

		}

	}
	public void FlechaIzquierda()
	{
		AudioManager.instancia.PlayOneShot(FMODEvent.instancia.botonMenuPitch_UI);
		if (indexInformacionNivelMenu > 0)
		{
			indexInformacionNivelMenu--;

			//Actualizamos la UI
			ActualizarUI(indexInformacionNivelMenu);

			//Quita la reliquia que el nivel 1 no tiene
			contornoReliquiaImage.gameObject.SetActive(indexInformacionNivelMenu >= 1);

			//Quita la flecha en la posición inicial
			flechaIzq.gameObject.SetActive(indexInformacionNivelMenu >= 1);

			//Siempre aparece la flecha derecha mientras no te encuentres en la posición final
			flechaDrcha.gameObject.SetActive(indexInformacionNivelMenu < informacionNivelMenu.Count - 1);

		}
	}


//--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

	public void ActualizarUI(int index)
	{
		//Coloca la idTextosMinus del nivel siguiente al superado
		idTextoMenu.idTextoPro = informacionNivelMenu[index].idTextoNombreNivel;

		//Coloca la imagen del nivel siguiente al superado
		imagenNivelMenu.sprite = informacionNivelMenu[index].imagenNivel;

		//Revisar si en ese nivel has obtenido la reliquia, en caso de tenerla que la muestre.
		reliquiaImage.enabled = informacionNivelMenu[index].reliquiaObtenida;

		//Establece el index en el que se encuentra la lista
		indexInformacionNivelMenu = index;

		//Revisa si el nivel al que te diriges esta bloqueado o no
		BloqueoNivelesCompletados();
	}

//--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
	
	/// <summary>
	/// Esto solo se ejecutará si NO te has terminado el juego
	/// </summary>

	void BloqueoNivelesCompletados()
	{

		if (!GameDataNoDestroy.instance.gameData.juegoCompletadoNiveles)
		{
			//En caso te terminar el nivel quitala opción de rejugarlo
			if (informacionNivelMenu[indexInformacionNivelMenu].nivelCompletado)
			{
				//Desactiva el boton
				botonPrincipalNivel.enabled = false;

				//Si te has pasado el nivel que aparezca el check de nivel completado
				checkNivelCompletado.gameObject.SetActive(true);

				//Cambiar el color a uno más apagado tanto la imagen como el nombre para reforzar la idea de que esta inhabilitado
				imagenNivelMenu.color =  new Color(1f, 1f, 1f, 0.25f);
				//textoNombreNivel.color = new Color(1f, 1f, 1f, 0.25f);
			}
			//Si todavía no te has pasado el nivel que restaure los botones
			else
			{

				//Si el nivel se encuentra bloqueado, no actives el boton //Si el nivel NO se encuentra bloqueado, activa el boton
				botonPrincipalNivel.enabled = !informacionNivelMenu[indexInformacionNivelMenu].nivelBloqueado;

				//Si no te has terminado el nivel o no has llegado ni a desbloquearlo, que el check desaparezca
				checkNivelCompletado.gameObject.SetActive(false);

				//Cambiar el color para que recupere la sensación de estar habilitado
				imagenNivelMenu.color = new Color(1f, 1f, 1f, 1f);
				//textoNombreNivel.color = new Color(1f, 1f, 1f, 1f);
			}
		}
	}

//--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

	public void CambiarCanvasJugarMenuNiveles()
	{
		//Cambia los canvas de Jugar al SelectorNiveles
		//Anim.Estatica
		canvasMenuNiveles.SetActive(true);
		canvasJugar.SetActive(false);
	}

	public void CambiarCanvasMenuNivelesJugar()
	{
		//Cambia los canvas de SelectorNiveles a Jugar
		//Anim.Estatica
		canvasMenuNiveles.SetActive(false);
		canvasJugar.SetActive(true);
	}
	public void SalirAlMenuPrincipal()
	{
		//Sal
		EstructuraNiveles.nombreNivel = menuPrincipal;
	}

//--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

	public void RetrocerMenu()
	{
		//Sube la pantalla del menu y reactiva los botones iniciales
		//Anim.SubirPantalla
		foreach (Button botones in botonesMenuInicial)
		{
			botones.enabled = true;
		}
	}

	public void EntrarMenu()
	{
		//Bajar la pantalla del menu y reactiva los botones iniciales
		//Anim.BajarPantalla
		foreach (Button botones in botonesMenuInicial)
		{
			botones.enabled = false;
		}
	}
}

[System.Serializable]

public class InformacionNivelMenu
{
	[Header("Datos Nivel")]
	public string definicionNivel;
	public string idNivel;
	public string idReliquia;
	public bool reliquiaObtenida;
	public string idTextoNombreNivel;
	public bool nivelCompletado;
	public bool nivelBloqueado;
	[Header("Imagen Nivel")]
	public Sprite imagenNivel;

}
