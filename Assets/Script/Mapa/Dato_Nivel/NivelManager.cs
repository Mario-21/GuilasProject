using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Linq;
using UnityEngine.SceneManagement;

public class NivelManager : MonoBehaviour
{
	public static NivelManager instanciaNivel;

	public string nombreEscenaInicialNivel;

	public InformacionDelNivel informacionDelNivel;
	[Header("Informacion punto Guardado")]
	public InformacionDelNivel informacionPuntoGuardado;
	[Header("Informacion Inicial")]
	public InformacionDelNivel informacionInicial;
	//3 Informacion Del Nivel

	// Informacion del Nivel Actual --------> Este es el que se actualiza en tiempo real cada accion que realices en el nivel

	// Informacion del Nivel Checkpoint ----> Este solo actualiza su informacion al hacer un checkpoint en el nivel con la informacion actual de ese momento

	// Informacion del Nivel Inicial -------> Es la informacion inicial con la que empezaste en el nivel.
	private void Awake()
	{
		if(instanciaNivel == null)
		{
			instanciaNivel = this;
			DontDestroyOnLoad(gameObject);
		}
		else
		{
			Destroy(gameObject);
		}

		informacionDelNivel.tutorialesDelNivel.colaTutorialesNivel = new Queue<GameObject>();
		//NOTA: QUIZAS AÑADIR UN PUNTO A CADA UNO UN BOOL DE ACTUALIZADO + NOMBRE DEL APARTADO, LA ÚNICA FUNCION DE ESTE SERÍA LA GUARDAR LOS PUNTOS CON EL ACTUALIZADOR ENCENDIDO. ESTO MÁS QUE NADA PARA NO TENER QUE ESTAR 
		//GUARDANDO COSAS QUE NI SIQUIERA SE HAN CAMBIADO.
	}
	private void Start()
	{
		//Revisas si inicialmente has obtenido la reliquia para ver si hara falta resetearla.
		//Si la he obtenido coloco como que reliquiaObtenida tambien es true
		if (GameDataNoDestroy.instance.gameData.reliquiasCollected.TryGetValue(informacionDelNivel.reliquiaNivel.idReliquia, out informacionDelNivel.reliquiaNivel.reliquiaInicial)) 
		{
			if(informacionDelNivel.reliquiaNivel.reliquiaInicial) informacionDelNivel.reliquiaNivel.reliquiaObtenida = true;
		}

		//Establecemos los datos iniciales del jugador
		//Municion
		informacionDelNivel.datosJugador.municionInicial = GameDataNoDestroy.instance.gameData.ammoActual;
		informacionDelNivel.datosJugador.municionPlayer = GameDataNoDestroy.instance.gameData.ammoActual;
		//Arma BCat
		informacionDelNivel.datosJugador.bCatInicial = GameDataNoDestroy.instance.gameData.bCat;
		informacionDelNivel.datosJugador.bCatObtenida = GameDataNoDestroy.instance.gameData.bCat;
		//Orientacion al comienzo del nivel
		informacionDelNivel.datosJugador.orientacionPlayerInicial = informacionDelNivel.datosJugador.orientacionPlayer;

		//Revisar Misiones
		RevisarMisionesInicial();

		//Revisar Tutoriales
		RevisarTutoriales();

		//Clonar Datos Iniciales
		informacionInicial = informacionDelNivel.ClonarInformacion();
		informacionPuntoGuardado = informacionDelNivel.ClonarInformacion();
	}

	private void Update()
	{
		//Actualizar tutoriales del nivel
		//En caso de pasar por más de un trigger tutorial lo añadira a una queue. La queue servirá para que si sales de la escena mantenga en cola la información de los tutoriales y no se pierda 
		
		if(informacionDelNivel.tutorialesDelNivel.colaTutorialesNivel.Count > 0)
		{
			if (!informacionDelNivel.tutorialesDelNivel.tutorialObjeto)
			{
				informacionDelNivel.tutorialesDelNivel.tutorialObjeto = Instantiate(informacionDelNivel.tutorialesDelNivel.colaTutorialesNivel.FirstOrDefault());
			}
		}
	}
	public void RestablecerDatosNivel()
	{
		//Escena Inicial
		EstructuraNiveles.nombreNivel = nombreEscenaInicialNivel;

		//Reliquia 
		ResetearDatosReliquia();

		//Jugador
		ResetearDatosJugador();

		//Palabra Clave
		informacionDelNivel.palabraClave = "";

		//Numero Clave
		informacionDelNivel.numeroClave = 0;

		//Lista Variables
		ResetearDatosVariables();

		//Lista Objetos
		ResetearDatosObjetos();

		//Lista ObjetosUI
		ResetearDatosObjetosUI();

		//Lista Municion
		ResetearDatosMunicion();

		//Lista Soldados
		ResetearDatosSoldados();

		//Lista Misiones
		ResetearDatosMisiones();

		//Lista Tutoriales
		ResetearDatosTutoriales();

		//Index de los objetivos
		informacionDelNivel.objetivosDelNivel.indexLineaObjetivo = 0;

		//Cronometro
		informacionDelNivel.cronometroDelNivel.tiempoActualTranscurrido = 0;

		//Liquidos
		informacionDelNivel.liquidoDelNivel.numConsumicion = 0;

		//Turnos
		informacionDelNivel.turnosTrabajoDelNivel.turnoActual = TurnosDeTrabajo.AB;
		informacionDelNivel.turnosTrabajoDelNivel.energiaConsumida = 0;

		//Lista Aguas
	}
	[ContextMenu("Aplicar Reinicio")]
	public void ReiniciarDatosNivel()
    {
		//Primero Revisas como han quedado las misiones para saber si hay que quitar algo del GameDataNoDestroy
		ReiniciarMisiones();

		informacionDelNivel = informacionInicial.ClonarInformacion();
		informacionPuntoGuardado = informacionInicial.ClonarInformacion();

		//Establece la escena y el checkpoint Inicial
		EstructuraNiveles.nombreNivel = informacionInicial.nombreEscena;
		CheckPointController.numeroCheckPoint = 0;
		
    }

	void ReiniciarMisiones()
    {
		//Si hay misiones en el nivel
		if(informacionDelNivel.misionesDelNivel.datosMisiones.Count > 0)
        {
			//Recorre las misiones que haya buscando cual se cumplio inicialmente
			foreach(DatosMisiones datoMision in informacionDelNivel.misionesDelNivel.datosMisiones)
            {
				//Si no se cumplio, la quitas del dictionary del GameDataNoDestroy
				if (!datoMision.misionCumplidaInicial)
                {
					//Revisa si existe en el dictionary
					if (GameDataNoDestroy.instance.gameData.missionsComplete.ContainsKey(datoMision.idMision))
					{
						//Ahora ya se pueden ver las Keys
						GameDataNoDestroy.instance.gameData.missionsComplete.Remove(datoMision.idMision);
						Debug.Log("Se ha quitado la reliquia " + datoMision.idMision);
					}
					GameDataNoDestroy.instance.gameData.missionsComplete.Add(datoMision.idMision, false);
				}
            }
        }
    }
	[ContextMenu("Aplicar Carga Punto Guardado")]
	public void CargarPuntoGuardado()
	{
		//Mira si algo en las listas de las misiones ha sido modificado para quitarlo de GameData
		CargarPuntoGuardadoMisiones();

		//Primero estableces los datos que no requiere modificar nada en la Data
		informacionDelNivel = informacionPuntoGuardado.ClonarInformacion();

		EstructuraNiveles.nombreNivel = informacionPuntoGuardado.nombreEscena;
		CheckPointController.numeroCheckPoint = informacionPuntoGuardado.indexPuntoSpawn;

	}

	void CargarPuntoGuardadoMisiones()
    {
		//Primero hay que revisar si existen las misiones
		if(informacionDelNivel.misionesDelNivel.datosMisiones.Count > 0)
        {

			//Ahora hay que revisar si dentro de las mismas misiones ya se han cumplido o no
			for (int i = 0; i < informacionDelNivel.misionesDelNivel.datosMisiones.Count; i++)
            {
				//Si no se ha cumplido debes comparar la informacionNivel con la del punto de Guardado
				if (!informacionDelNivel.misionesDelNivel.datosMisiones[i].misionCumplidaInicial)
                {
					//Si son diferentes quiere decir que no guardaste cuando superaste la mision, por tanto, debes resetearla
					if(informacionDelNivel.misionesDelNivel.datosMisiones[i].misionCumplida != informacionPuntoGuardado.misionesDelNivel.datosMisiones[i].misionCumplida)
                    {
						//Revisa si existe en el dictionary
						if (GameDataNoDestroy.instance.gameData.missionsComplete.ContainsKey(informacionDelNivel.misionesDelNivel.datosMisiones[i].idMision))
						{
							//Ahora ya se pueden ver las Keys
							GameDataNoDestroy.instance.gameData.missionsComplete.Remove(informacionDelNivel.misionesDelNivel.datosMisiones[i].idMision);
							Debug.Log("Se ha quitado la reliquia " + informacionDelNivel.misionesDelNivel.datosMisiones[i].idMision);
						}
						GameDataNoDestroy.instance.gameData.missionsComplete.Add(informacionDelNivel.misionesDelNivel.datosMisiones[i].idMision, false);
					}
                }
            }

		}
    }

	[ContextMenu("Aplicar punto guardado")]
	public void PuntoGuardadoDelNivel()
	{
		informacionPuntoGuardado = informacionDelNivel.ClonarInformacion();
	}

	public void AbandonarNivel()
    {
		//Hay que llamar al ReiniciarMisiones() y clonar la informacion para que limpie los datos de la GameData 
		ReiniciarMisiones();
		informacionDelNivel = informacionInicial.ClonarInformacion();

		//Obtienes el nombre de la escena en la que te encuentras actualmente para saber que tiene que descargar
		informacionDelNivel.nombreEscena = SceneManager.GetActiveScene().name;
	}

	//----------------------------------------------------------------------------------------------------------------------------

	void TutorialesCargarPuntoControl()
	{
		//Recorres la lista de los tutoriales y revisas si inicialmente ya se desbloqueo el tutorial
		for(int i = 0; i < informacionDelNivel.tutorialesDelNivel.datosTutoriales.Count; i++)
		{
			
			if (!informacionDelNivel.tutorialesDelNivel.datosTutoriales[i].tutorialYaDesbloqueado)
			{
				//Ahora revisas si desde el último punto de guardado hasta el estado actual del nivel cambiaron o no los tutoriales. En caso de ser así, quitalo de la GameData y coloca lo como que no completaste el tutorial
				if (informacionDelNivel.tutorialesDelNivel.datosTutoriales[i].completadoTutorial != informacionPuntoGuardado.tutorialesDelNivel.datosTutoriales[i].completadoTutorial) 
				{
					if (GameDataNoDestroy.instance.gameData.tutorialesCollected.ContainsKey(informacionDelNivel.tutorialesDelNivel.datosTutoriales[i].idTutorial))
					{
						GameDataNoDestroy.instance.gameData.tutorialesCollected.Remove(informacionDelNivel.tutorialesDelNivel.datosTutoriales[i].idTutorial);
					}
					GameDataNoDestroy.instance.gameData.tutorialesCollected.Add(informacionDelNivel.tutorialesDelNivel.datosTutoriales[i].idTutorial, false);

					informacionDelNivel.tutorialesDelNivel.datosTutoriales[i].completadoTutorial = false;

				}
			}
		}
	}

    //----------------------------------------------------------------------------------------------------------------------------

    #region Reseteos Antiguos

    //Reinicia los datos de la reliquia a como estaban al comenzar el nivel
    void ResetearDatosReliquia()
	{
		//Mirar el estado inicial
		if (!informacionDelNivel.reliquiaNivel.reliquiaInicial)
		{
			//Si obtenerReliquia es true, significa que has la pillado a lo largo del nivel, por tanto, debes quitarla en cuanto reinicie
			if (informacionDelNivel.reliquiaNivel.reliquiaObtenida)
			{
				if (GameDataNoDestroy.instance.gameData.reliquiasCollected.ContainsKey(informacionDelNivel.reliquiaNivel.idReliquia))
				{
					GameDataNoDestroy.instance.gameData.reliquiasCollected.Remove(informacionDelNivel.reliquiaNivel.idReliquia);
					//GameDataNoDestroy.instance.gameData.nivelesComplete.Add(idReliquia, reliquiaRecogida);
				}
				GameDataNoDestroy.instance.gameData.reliquiasCollected.Add(informacionDelNivel.reliquiaNivel.idReliquia, false);

				//Reinicias la variable para que al rejugarlo puedas obtenerla de nuevo
				informacionDelNivel.reliquiaNivel.reliquiaObtenida = false;
			}
		}
	}

	//Reinicia los datos del jugador a como estaban al comenzar el nivel
	void ResetearDatosJugador()
	{
		//Restaura la munición con la que comenzaste en el nivel
		informacionDelNivel.datosJugador.municionPlayer = informacionDelNivel.datosJugador.municionInicial;

		//Restaura el BCat a como comenzaste
		informacionDelNivel.datosJugador.bCatObtenida = informacionDelNivel.datosJugador.bCatInicial;

		//Establece la vida del jugador siempre a a 100
		informacionDelNivel.datosJugador.vidaPlayer = 100;

		//Establece la orientacion con la que comenzo el nivel
		informacionDelNivel.datosJugador.orientacionPlayer = informacionDelNivel.datosJugador.orientacionPlayerInicial;

	}

	//Reinicias las variables del nivel
	void ResetearDatosVariables()
	{
		foreach(VariablesDelNivel variable in informacionDelNivel.variablesDelNivel)
		{
			variable.variableActivada = false;
		}
	}

	//Reiniciar los objetos del nivel
	void ResetearDatosObjetos()
	{
		foreach (DatosObjetos datoObjeto in informacionDelNivel.objetosDelNivel.objetosInformacion)
		{
			//Quita que has obtenido el objeto
			datoObjeto.objetoObtenido = false;

			//Reinicia la posicion que obtuvo
			datoObjeto.posicionInventario = new Vector2(0f,0f);
			datoObjeto.indexPosInventario = 0;

			//Limpia las veces que usaste el objeto
			datoObjeto.vecesUsadoObjeto = 0;
		}
	}

	//Reiniciar los objetosUI del nivel
	void ResetearDatosObjetosUI()
	{
		//Primero revisas si hay algo en la lista
		if(informacionDelNivel.objetosUIDelNivel.Count > 0)
		{
			foreach (ObjetosUIDelNivel objetoUI in informacionDelNivel.objetosUIDelNivel)
			{
				objetoUI.objetoUIObtenido = false;
			}
		}
	}

	//Reiniciar la municion del nivel
	void ResetearDatosMunicion()
	{
		if(informacionDelNivel.municionDelNivel.Count > 0)
		{
			foreach (DatosMunicion municionNivel in informacionDelNivel.municionDelNivel)
			{
				municionNivel.municionAdquirida = false;
			}
		}
	}

	//Reiniciar soldados del nivel
	void ResetearDatosSoldados()
	{
		//Revisar si existen soldados en el nivel
		if(informacionDelNivel.soldadosDelNivel.datosSoldados.Count > 0)
		{
			foreach(DatosSoldadosEnemigos datoSoldado in informacionDelNivel.soldadosDelNivel.datosSoldados)
			{
				//Establece la vida que tenia al inicio de comenzar el nivel
				datoSoldado.vidaSoldado = datoSoldado.vidaSoldadoInicial;
			}
		}
	}

	//Reiniciar misiones del nivel
	void ResetearDatosMisiones()
	{
		//Primero miras si hay misiones en el nivel
		if (informacionDelNivel.misionesDelNivel.datosMisiones.Count > 0)
		{
			//Recorres cada una de las misiones y las colocas en falso
			foreach(DatosMisiones datoMision in informacionDelNivel.misionesDelNivel.datosMisiones)
			{
				datoMision.misionCumplida = false;
				//Si inicialmente detecta que la mision no te la habías pasado antes, quiere decir que puede el archivo que guarda ese dato puede ser cambiado
				if (!datoMision.misionCumplidaInicial)
				{
					if (GameDataNoDestroy.instance.gameData.missionsComplete.ContainsKey(datoMision.idMision))
					{
						GameDataNoDestroy.instance.gameData.missionsComplete.Remove(datoMision.idMision);

					}
					GameDataNoDestroy.instance.gameData.missionsComplete.Add(datoMision.idMision, false);
				}
			}
		}
	}

	//Reiniciar tutoriales del nivel
	void ResetearDatosTutoriales()
	{
		//Si existen los tutoriales
		if(informacionDelNivel.tutorialesDelNivel.datosTutoriales.Count > 0)
		{
			//Limpia la lista de queue para que no aparezca nada al reiniciar el nivel
			informacionDelNivel.tutorialesDelNivel.colaTutorialesNivel.Clear();

			//Recorre la lista del tutorial para saber cual se ha desbloqueado
			foreach(DatosTutoriales datoTutorial in informacionDelNivel.tutorialesDelNivel.datosTutoriales)
			{
				//Si todavia no se ha desbloquado quiere decir que puede ser cambiado en el GameDataNoDestroy y en esta misma lista
				if (!datoTutorial.tutorialYaDesbloqueado)
				{
					//Resetea los datos
					datoTutorial.completadoTutorial = false;

					if (GameDataNoDestroy.instance.gameData.tutorialesCollected.ContainsKey(datoTutorial.idTutorial))
					{
						GameDataNoDestroy.instance.gameData.tutorialesCollected.Remove(datoTutorial.idTutorial);
					}
					GameDataNoDestroy.instance.gameData.tutorialesCollected.Add(datoTutorial.idTutorial, false);

				}
			}
		}
	}

    #endregion

    //------------------------------------------------------------------------------------------------

    //Primero ves si ya se han cumplido las misiones para saber si en caso de reiniciar el nivel o recargar el ultimo punto de control, debe cambiar el dictionary del GameDataNoDestroy
    void RevisarMisionesInicial()
	{
		//Si hay misiones en el nivel
		if(informacionDelNivel.misionesDelNivel.datosMisiones.Count > 0)
		{
			//Recorre las misiones que existan en el nivel y revisa si se han superado ya o no
			foreach (DatosMisiones datoMisionInicial in informacionDelNivel.misionesDelNivel.datosMisiones)
			{
				GameDataNoDestroy.instance.gameData.missionsComplete.TryGetValue(datoMisionInicial.idMision, out datoMisionInicial.misionCumplidaInicial);
				//INtenta aqui clonar los datos de las misiones(?)
				
			}
		}
	}

	//Revisa si ya has desbloqueado previamente los tutoriales para que no te vuelvan a aparecer
	void RevisarTutoriales()
	{
		//Si hay tutoriales en el nivel
		if(informacionDelNivel.tutorialesDelNivel.datosTutoriales.Count > 0)
		{
			//Recorre las listas para saber si esos tutoriales han salido ya o no
			foreach(DatosTutoriales datoTutorial in informacionDelNivel.tutorialesDelNivel.datosTutoriales)
			{
				//En caso de salir ya colocara que el Tutorial ya se completo
				if(GameDataNoDestroy.instance.gameData.tutorialesCollected.TryGetValue(datoTutorial.idTutorial, out datoTutorial.tutorialYaDesbloqueado))
				{
					if (datoTutorial.tutorialYaDesbloqueado) datoTutorial.completadoTutorial = true;
				}
			}
		}
	}

	[ContextMenu("Copiar Datos Archivos antiguos nivel")]
	public void CopiarArchivosAntiguos()
	{
		//--------------------------------------------------------------------------------------------------------------
		StatusGameobjectsVariables listaVariablesAntiguas = FindObjectOfType<StatusGameobjectsVariables>();

		//Primero limpia la lista si queda algo
		if (informacionDelNivel.variablesDelNivel.Count >= 0)
		{
			informacionDelNivel.variablesDelNivel.Clear();
		}
		//Añade todos los elementos antiguos
		for (int i = 0; i < listaVariablesAntiguas.modificacion.Count; i++)
		{

			VariablesDelNivel variableFantasma = new VariablesDelNivel();

			variableFantasma.nombreVariable = listaVariablesAntiguas.modificacion[i].ObjetoQueSeVaModificar;

			informacionDelNivel.variablesDelNivel.Add(variableFantasma);
		}

		//--------------------------------------------------------------------------------------------------------------
		//Objetos del nivel Antiguo
		SaveScene objetosDelNivelSiObjetosNivel = FindObjectOfType<SaveScene>();

		if(informacionDelNivel.objetosDelNivel.objetosInformacion.Count >= 0)
		{
			informacionDelNivel.objetosDelNivel.objetosInformacion.Clear();
		}
		
		for (int i = 0; i < objetosDelNivelSiObjetosNivel.listaItemsNivelGuardar.Count; i++)
		{
			DatosObjetos datoObjetoFantasma = new DatosObjetos();

			datoObjetoFantasma.nombreObjeto = objetosDelNivelSiObjetosNivel.listaItemsNivelGuardar[i].nombreObjeto;
			datoObjetoFantasma.idObjeto = objetosDelNivelSiObjetosNivel.listaItemsNivelGuardar[i].idObjeto;

			informacionDelNivel.objetosDelNivel.objetosInformacion.Add(datoObjetoFantasma);
		}

		//--------------------------------------------------------------------------------------------------------------
		//Lista Objetos UI.
		ListaItemsUI listaUIAntigua;
		listaUIAntigua = FindObjectOfType<ListaItemsUI>();

		if (listaUIAntigua != null) 
		{ 
			if(informacionDelNivel.objetosUIDelNivel.Count >= 0)
			{
				informacionDelNivel.objetosUIDelNivel.Clear();
			}

			for(int i = 0; i < listaUIAntigua.listaAllItemUI.Count; i++)
			{
				ObjetosUIDelNivel objetoUIFantasma = new ObjetosUIDelNivel();
				objetoUIFantasma.nombreObjeto = listaUIAntigua.listaAllItemUI[i].nameUI;

				informacionDelNivel.objetosUIDelNivel.Add(objetoUIFantasma);
			}
		}
		else
		{
			Debug.Log("No hay ninguna lista ObjetosUI en el nivel");
		}

		//--------------------------------------------------------------------------------------------------------------

		//ListaMunicion -------> Municion se queda fuera porque no tiene ningun elemento que busque

		//--------------------------------------------------------------------------------------------------------------

		//LISTA SOLDADOS
		SoldierActiveInScene listaSoldadosAntiguos = FindObjectOfType<SoldierActiveInScene>();

		if(listaSoldadosAntiguos != null)
		{
			if(informacionDelNivel.soldadosDelNivel.datosSoldados.Count >= 0)
			{
				informacionDelNivel.soldadosDelNivel.datosSoldados.Clear();
			}
			for (int i = 0; i < listaSoldadosAntiguos.soldiersStatus.Count; i++)
			{
				DatosSoldadosEnemigos soldadoFantasma = new DatosSoldadosEnemigos();
				soldadoFantasma.vidaSoldado = listaSoldadosAntiguos.soldiersStatus[i].statusVida;

				informacionDelNivel.soldadosDelNivel.datosSoldados.Add(soldadoFantasma);
			}
		}
		else
		{
			Debug.Log("No hay ninguna lista Soldados en el nivel");
		}

		//--------------------------------------------------------------------------------------------------------------

		//LISTA MISIONES
		ListMissions listaMisionesAntigua = FindObjectOfType<ListMissions>();
		
		if(listaMisionesAntigua != null)
		{
			if(informacionDelNivel.misionesDelNivel.datosMisiones.Count >= 0)
			{
				informacionDelNivel.misionesDelNivel.datosMisiones.Clear();
			}
			if(informacionDelNivel.misionesDelNivel.definicionesSiguienteNivel.Count >= 0)
			{
				informacionDelNivel.misionesDelNivel.definicionesSiguienteNivel.Clear();
			}

			for(int i = 0; i < listaMisionesAntigua.missionsLevel.Count; i++)
			{
				DatosMisiones misionFantasma = new DatosMisiones();

				misionFantasma.nombreMision = listaMisionesAntigua.missionsLevel[i].nameMission;
				misionFantasma.idMision = listaMisionesAntigua.missionsLevel[i].idMission;

				informacionDelNivel.misionesDelNivel.datosMisiones.Add(misionFantasma);
			}

			for (int i = 0; i < listaMisionesAntigua.definicionSiguienteNivel.Count; i++)
			{
				string misionFantasmaDefinicion;

				misionFantasmaDefinicion = listaMisionesAntigua.definicionSiguienteNivel[i];

				informacionDelNivel.misionesDelNivel.definicionesSiguienteNivel.Add(misionFantasmaDefinicion);
			}

		}
		else
		{
			Debug.Log("No hay ninguna lista Misiones en el nivel");
		}

		//--------------------------------------------------------------------------------------------------------------

		//LISTA TUTORIALES
		ControlerTutoriales listaTutorialesAntiguos = FindObjectOfType<ControlerTutoriales>();

		if(listaTutorialesAntiguos != null)
		{
			if(informacionDelNivel.tutorialesDelNivel.datosTutoriales.Count >= 0)
			{
				informacionDelNivel.tutorialesDelNivel.datosTutoriales.Clear();
			}
			for(int i = 0; i < listaTutorialesAntiguos.infoTutoNivel.Count; i++)
			{
				DatosTutoriales tutorialFantasma = new DatosTutoriales();

				tutorialFantasma.idTutorial = listaTutorialesAntiguos.infoTutoNivel[i].idTuto;
				tutorialFantasma.nombreTutorial = listaTutorialesAntiguos.infoTutoNivel[i].nameTuto;

				informacionDelNivel.tutorialesDelNivel.datosTutoriales.Add(tutorialFantasma);
			}
		}
		else
		{
			Debug.Log("No hay ninguna lista Tutoriales en el nivel");
		}
		//--------------------------------------------------------------------------------------------------------------

		//LISTA Aguas

		ListWaters listaAguasAntiguos = FindObjectOfType<ListWaters>();

		if(listaAguasAntiguos != null)
		{
			if (informacionDelNivel.aguasDelNivel.datosAguas.Count >= 0)
			{
				informacionDelNivel.aguasDelNivel.datosAguas.Clear();
			}
			for(int i = 0; i < listaAguasAntiguos.infoAguas.Count; i++)
			{
				DatosAguas aguaFantasma = new DatosAguas();

				aguaFantasma.porcentajeAgua = listaAguasAntiguos.infoAguas[i].porcentajeAgua;

				informacionDelNivel.aguasDelNivel.datosAguas.Add(aguaFantasma);
			}
		}
		else
		{
			Debug.Log("No hay ninguna lista Aguas en el nivel");
		}

	}

	//Items UI -----> Este me estoy planteando si quitarlo, más que nada porque no creo que aporte nada, en el único nivel que diría que es relevante es el 11 con la reliquia y eso creo que podría trasladarlo a una variable normal.

	//Por lo demás, creo que simplemente dejando la nota para mostrar como hago con los libros funcionaría.Quiza queda raro por ser una nota, pero es que con los libros puedes aplicar el mismo razonamiento de "¿Por qué no me llevo el libro y ya?"
	//Adicionalmente me libraría de hacer esa parte de la interfaz del jugador.
	//También te digo, no entiendo porque lo separé, no se si fue simplemente por tenerlo separado como todo lo demás o fue algún problema real en el script. Esto último se me haría raro, más que nada, porque la ejecución es igual.

	[ContextMenu("Copiar Aguas Iniciales")]
	void CopiarAgua()
	{
		foreach (DatosAguas datoAgua in informacionDelNivel.aguasDelNivel.datosAguas)
		{
			datoAgua.porcentajeAguaInicial = datoAgua.porcentajeAgua;
			Debug.Log("Soy " + datoAgua.ubicacionAguas + " y mi porcentaje inicial es de " + datoAgua.porcentajeAguaInicial);
		}
	}
	[ContextMenu("Copiar Vida Soldados Iniciales")]
	void CopiarVidaSoldados()
	{
		foreach(DatosSoldadosEnemigos datoSoldado in informacionDelNivel.soldadosDelNivel.datosSoldados)
		{
			datoSoldado.vidaSoldadoInicial = datoSoldado.vidaSoldado;
			Debug.Log("Soy el soldado " + datoSoldado.nombreSoldado + " y mi vida inicial es de " + datoSoldado.vidaSoldadoInicial);

		}
	}
}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class InformacionDelNivel
{

	//Probar con un dictionary, aunque con el index que todos tiene ya hace que no sea necesario pillar otra definición.

	//Informacion de la escena
	[Header("Informacion Escena")]
	public string nombreEscena;
	public int indexPuntoSpawn;

	//Id reliquia, como cada nivel tendrá su propio manager solo necesitarás saber la id de su propia reliquia, no la una lista con todas, como estaba antes.
	[Header("Informacion Reliquia")]
	public ReliquiaDelNivel reliquiaNivel;

	//Informacion del Jugador
	[Header("Informacion Jugador")]
	public DatosPlayer datosJugador;

	//Informacion por si hay que conservar una palabra/Codigo o lo que sea
	[Header("Palabra Clave")]
	[Tooltip("Esto se usa para códigos")]
	public string palabraClave;

	//Conservar un numero
	[Header("Numero Clave")]
	public int numeroClave;

	//Lista informacion de las variables del nivel
	[Header("Lista Variables Nivel")]
	public List<VariablesDelNivel> variablesDelNivel;

	//Lista informacion de los objetos del nivel
	[Header("Lista Objetos Nivel")]
	public ObjetosDelNivel objetosDelNivel;

	//Lista informacion de los objetos UI del nivel
	[Header("Lista Objetos UI")]
	public List<ObjetosUIDelNivel> objetosUIDelNivel;

	//Lista informacion de las latas de municion del nivel
	[Header("Lista Municion Nivel")]
	public List<DatosMunicion> municionDelNivel;

	//Lista informacion de los soldados del nivel
	[Header("Lista Soldados Nivel")]
	public SoldadosDelNivel soldadosDelNivel;

	//Lista informacion de misiones del nivel
	[Header("Lista de las Misiones Nivel")]
	public MisionesDelNivel misionesDelNivel;

	//Lista informacion de los tutoriales del nivel
	[Header("Lista de los Tutoriales Nivel")]
	public TutorialesDelNivel tutorialesDelNivel;

	//Lista informacion de los objetivos
	[Header("Lista de los Objetivos Nivel")]
	public ObjetivosDelNivel objetivosDelNivel;

	//Informacion Mecanica Cronometro
	[Header("Mecanica Cronometro")]
	public CronometroNivel cronometroDelNivel;

	//Informacion Mecanica Liquidos en Bebidas
	[Header("Mecanica Liquidos en Bebidas")]
	public LiquidoDelNivel liquidoDelNivel;

	//Informacion sobre los turnos de trabajo
	[Header("Mecanica Turnos Trabajo")]
	public TurnosTrabajoDelNivel turnosTrabajoDelNivel;

	//Informacion sobre las Aguas del nivel
	[Header("Mecanica de Porcentaje de Aguas")]
	public AguasDelNivel aguasDelNivel;

	//ELEMENTOS QUE PUEDE SER CLONADOS: STRINGS, FLOATS E INTS
	public InformacionDelNivel ClonarInformacion()
	{
		return new InformacionDelNivel()
		{
			//Clonar Dato Escena
			nombreEscena = SceneManager.GetActiveScene().name,
			indexPuntoSpawn = CheckPointController.numeroCheckPoint,

			//Clonar Datos Reliquia
			reliquiaNivel = this.reliquiaNivel.ClonarReliquiaDatos(),

			//Clonar Datos Jugador
			datosJugador = this.datosJugador.ClonarPlayerDatos(),

			//Clonar la palabra Clave del Nivel
			palabraClave = this.palabraClave,

			//Clonar el numero Clave del Nivel
			numeroClave = this.numeroClave,

			//Clonar las variables
			variablesDelNivel = this.variablesDelNivel != null ? this.variablesDelNivel.Select(item => item.ClonarVariablesDatos()).ToList() : new List<VariablesDelNivel>(),

			//Clonar los objetos
			objetosDelNivel = this.objetosDelNivel.ClonarObjetosNivelDatos(),

			//Clonar los objetos UI
			objetosUIDelNivel = this.objetosUIDelNivel != null ? this.objetosUIDelNivel.Select(item => item.ClonarObjetosUIDatos()).ToList() : new List<ObjetosUIDelNivel>(),

			//Clonar las municiones
			municionDelNivel = this.municionDelNivel != null ? this.municionDelNivel.Select(item => item.ClonarMunicionDatos()).ToList() : new List<DatosMunicion>(),

			//Clonar los soldados
			soldadosDelNivel = this.soldadosDelNivel.ClonarSoldadosDatos(),

			//Clonar las misiones
			misionesDelNivel = this.misionesDelNivel.ClonarMisionesDatos(),

			//Clonar los tutoriales
			tutorialesDelNivel = this.tutorialesDelNivel.ClonarTutorialesDatos(),

			//Clonar los objetivos
			objetivosDelNivel = this.objetivosDelNivel.ClonarObjetivosDatos(),

			//Clonar tiempo cronometro
			cronometroDelNivel = this.cronometroDelNivel.ClonarCronometroDatos(),

			//Clonar liquidos
			liquidoDelNivel = this.liquidoDelNivel.ClonarLiquidoDatos(),

			//Clonar turnos trabajo
			turnosTrabajoDelNivel = this.turnosTrabajoDelNivel.ClonarTurnosTrabajoDatos(),

			//Clonar aguas
			aguasDelNivel = this.aguasDelNivel.ClonarAguaDatos()

		};
	}
}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class ReliquiaDelNivel

{
	public string nombreReliquia;
	public string idReliquia;
	public bool reliquiaObtenida;
	public bool ReliquiaDato
    {
		get => reliquiaObtenida;
        set
        {
			reliquiaObtenida = value;
			//datosSoldados = this.datosSoldados != null ? this.datosSoldados.Select(item => item.ClonarSoldadosEnemigosDatos()).ToList() : new List<DatosSoldadosEnemigos>()
			if (!reliquiaObtenida && !reliquiaInicial)
            {
				if (GameDataNoDestroy.instance.gameData.reliquiasCollected.ContainsKey(idReliquia))
				{
					//Ahora ya se pueden ver las Keys
					GameDataNoDestroy.instance.gameData.reliquiasCollected.Remove(idReliquia);
					Debug.Log("Se ha quitado la reliquia " + idReliquia);
				}
				GameDataNoDestroy.instance.gameData.reliquiasCollected.Add(idReliquia, false);
			} 
        }
    }
	public bool reliquiaInicial; //---------> Esto se hace para determinar si inicialmente ya la obtuviste antes, porque si no la obtuviste, pero a lo largo del nivel la consigues, si te da por reiniciar no tendría ninguna
	//manera de saber cual era el estado original

	public ReliquiaDelNivel ClonarReliquiaDatos()
	{
		return new ReliquiaDelNivel
		{
			nombreReliquia = this.nombreReliquia,
			idReliquia = this.idReliquia,
			reliquiaObtenida = this.reliquiaObtenida,
			ReliquiaDato = reliquiaObtenida,
			reliquiaInicial = this.reliquiaInicial
		};
	}
}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class DatosPlayer
{
	[HideInInspector] public int municionInicial;
	public int municionPlayer;
	[HideInInspector] public bool bCatInicial;
	public bool bCatObtenida;
	public int vidaPlayer;
	[HideInInspector] public int orientacionPlayerInicial;
	public int orientacionPlayer;

	public DatosPlayer ClonarPlayerDatos()
	{
		return new DatosPlayer	
		{
			municionInicial = this.municionInicial,
			municionPlayer = this.municionPlayer,
			bCatInicial = this.bCatInicial,
			bCatObtenida = this.bCatObtenida,
			vidaPlayer = this.vidaPlayer,
			orientacionPlayerInicial = this.orientacionPlayerInicial,
			orientacionPlayer = this.orientacionPlayer
		};
	}

}

//--------------------------------------------------------------------------------------------------
public enum EstadoSoldado
{
	Pasivo,
	Busqueda,
	Berserker
}

[System.Serializable]

public class DatosSoldadosEnemigos
{

	public string nombreSoldado;
	public string idSoldado;
	public int vidaSoldado;
	[HideInInspector] public int vidaSoldadoInicial;
	public EstadoSoldado estadoDelSoldado;
	public int escenaMuerte;
	//public bool berserker; ---> Hay que ver si lo conservo, dado que con el EstadoSoldado ya lo define
	[HideInInspector] public Vector2 ubicacionMuerte;

	public DatosSoldadosEnemigos ClonarSoldadosEnemigosDatos()
	{
		return new DatosSoldadosEnemigos
		{
			nombreSoldado = this.nombreSoldado,
			idSoldado = this.idSoldado,
			vidaSoldado = this.vidaSoldado,
			vidaSoldadoInicial = this.vidaSoldadoInicial,
			estadoDelSoldado = this.estadoDelSoldado,
			escenaMuerte = this.escenaMuerte,
			ubicacionMuerte = this.ubicacionMuerte
		};
	}
}
[System.Serializable]
public class SoldadosDelNivel
{
	public bool alertaSoldados;

	public List<DatosSoldadosEnemigos> datosSoldados;

	public SoldadosDelNivel ClonarSoldadosDatos()
	{
		return new SoldadosDelNivel 
		{
			alertaSoldados = this.alertaSoldados,
			datosSoldados = this.datosSoldados != null ? this.datosSoldados.Select(item => item.ClonarSoldadosEnemigosDatos()).ToList() : new List<DatosSoldadosEnemigos>()
		};
	}
}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class VariablesDelNivel

{
	public string nombreVariable;
	public bool variableActivada;
	public string ubicacion;

	public VariablesDelNivel ClonarVariablesDatos()
	{
		return new VariablesDelNivel
		{
			nombreVariable = this.nombreVariable,
			variableActivada = this.variableActivada,
			ubicacion = this.ubicacion
		};
	}

}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class InventarioPosiciones

{
	public int indexPosicion;
	public List<Vector2> posicionesDelInventario;

	public InventarioPosiciones ClonarInventarioPosicionesDatos()
	{
		return new InventarioPosiciones
		{
			indexPosicion = this.indexPosicion,
			posicionesDelInventario = this.posicionesDelInventario.ToList()
		};
	}
}

[System.Serializable]

public class DatosObjetos
{
	public string nombreObjeto;
	public string idObjeto;
	public string ubicacionObjeto;
	public int vecesUsadoObjeto;
	public bool objetoObtenido;
	public int indexPosInventario;
	public Vector2 posicionInventario;

	//Hay una cosa que puedo probar con los nombres, dado que tengo el textosMinus, los nombres de los objetos pueden entrar dentro de esta definición, por tanto, lo "único" que tendría que hacer es traslador los nombre al archivo de idminitextos.
	//Ya luego lo que habría que hacer es adaptar ese inventario a este sistema, se podría hacer que el texto general tuviera ese script de MiniTextos, luego hacer que cuando pases por encima en el inventario, por medio del OnEnterClick (o como se llame, el pasar por encima sin presionar) le transmite esa definición al MiniTexto. Por último solo quedaría que cuando cierres el inventario se vacie ese texto, para evitar que aparezca el nombre del último objeto seleccionado. 
	public string nombreSpanish;
	public string nombreEnglish;

	public DatosObjetos ClonarObjetosDatos()
	{
		return new DatosObjetos
		{
			nombreObjeto = this.nombreObjeto,
			idObjeto = this.idObjeto,
			ubicacionObjeto = this.ubicacionObjeto,
			vecesUsadoObjeto = this.vecesUsadoObjeto,
			objetoObtenido = this.objetoObtenido,
			indexPosInventario = this.indexPosInventario,
			posicionInventario = this.posicionInventario,
			nombreSpanish = this.nombreSpanish,
			nombreEnglish = this.nombreEnglish
		
		};

	}
}

[System.Serializable]

public class ObjetosDelNivel
{
	[Header("Información de Posiciones Inventario")]
	public InventarioPosiciones inventarioInformacion;

	[Header("Información Objetos Nivel")]
	public List<DatosObjetos> objetosInformacion = new List<DatosObjetos>();

	public ObjetosDelNivel ClonarObjetosNivelDatos()
	{
		return new ObjetosDelNivel
		{
			inventarioInformacion = this.inventarioInformacion.ClonarInventarioPosicionesDatos(),

			//Si la lista existe entonces selecciona cada uno de los elementos que tiene dentro y aplica un Clonar a esos mismo que componen los datos de esta lista. En caso de no existir no hagas nada.
			objetosInformacion = this.objetosInformacion != null ? this.objetosInformacion.Select(item => item.ClonarObjetosDatos()).ToList(): new List<DatosObjetos>()

		};
	}

}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class DatosMunicion

{

	public string nombreMunicion;
	public string ubicacionMuni;
	public bool municionAdquirida;

	public DatosMunicion ClonarMunicionDatos()
	{
		return new DatosMunicion
		{
			nombreMunicion = this.nombreMunicion,
			ubicacionMuni = this.ubicacionMuni,
			municionAdquirida = this.municionAdquirida
		};
	}

}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class ObjetosUIDelNivel

{
	public string nombreObjeto;
	public bool objetoUIObtenido;
	public string ubicacionObjetoUI;

	public ObjetosUIDelNivel ClonarObjetosUIDatos()
	{
		return new ObjetosUIDelNivel 
		{
			nombreObjeto = this.nombreObjeto,
			objetoUIObtenido = this.objetoUIObtenido,
			ubicacionObjetoUI = this.ubicacionObjetoUI
		};
	}
}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class MisionesDelNivel

{

	public bool hayMisiones;
	public int misionesCumplidas;
	public List<DatosMisiones> datosMisiones;
	public List<string> definicionesSiguienteNivel;

	public MisionesDelNivel ClonarMisionesDatos()
	{
		return new MisionesDelNivel 
		{
			hayMisiones = this.hayMisiones,
			misionesCumplidas = this.misionesCumplidas,
			datosMisiones = this.datosMisiones != null ? this.datosMisiones.Select(item => item.ClonarMisiones()).ToList() : new List<DatosMisiones>(),
			definicionesSiguienteNivel = this.definicionesSiguienteNivel.ToList()
		};
	}
	public MisionesDelNivel ClonarMisionesDatosCargarPuntoControl()
	{
		return new MisionesDelNivel
		{
			hayMisiones = this.hayMisiones,
			misionesCumplidas = this.misionesCumplidas,
			definicionesSiguienteNivel = this.definicionesSiguienteNivel.ToList()
		};
	}

}

[System.Serializable]

public class DatosMisiones

{

	public string nombreMision;
	public string idMision;
	public int indexMision;
	public string ubicacionMision;
	public bool misionCumplida;

	public bool MisionCumplidaDato 
	{
		get => misionCumplida;

        set
        {
			misionCumplida = value;

			if(!misionCumplidaInicial && !misionCumplida)
            {
				if (GameDataNoDestroy.instance.gameData.missionsComplete.ContainsKey(idMision))
				{
					if(GameDataNoDestroy.instance.gameData.missionsComplete.TryGetValue(idMision, out misionCumplidaInicial))
                    {
						bool mision;
                        if (misionCumplidaInicial)
                        {
							mision = true;
							Debug.Log("La mision "+idMision + " se cumplio" + mision);
							GameDataNoDestroy.instance.gameData.missionsComplete.Remove(idMision);
						}
                        else
                        {
							mision = false;
							GameDataNoDestroy.instance.gameData.missionsComplete.Remove(idMision);
							Debug.Log("Se ha quitado la mision cumplida " + idMision + " " + mision);
							//GameDataNoDestroy.instance.gameData.missionsComplete.Add(idMision, mision);
						}
						GameDataNoDestroy.instance.gameData.missionsComplete.Add(idMision, mision);
					}
					//Ahora ya se pueden ver las Keys
					//GameDataNoDestroy.instance.gameData.missionsComplete.Remove(idMision);
					//Debug.Log("Se ha quitado la mision cumplida " + idMision);
				}
				//GameDataNoDestroy.instance.gameData.missionsComplete.Add(idMision, misionCumplidaInicial);
			}
        }
	
	
	}

	public bool misionCumplidaInicial;

	public DatosMisiones ClonarMisiones()
	{
		return new DatosMisiones()
		{
			nombreMision = this.nombreMision,
			idMision = this.idMision,
			indexMision = this.indexMision,
			ubicacionMision = this.ubicacionMision,
			misionCumplida = this.misionCumplida,
			//MisionCumplidaDato = misionCumplida,
			misionCumplidaInicial = this.misionCumplidaInicial
		};
	}

}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class TutorialesDelNivel
{

	//Este podría revisar si en los tutoriales de GameDataNoDestroy se han realizado ya o no y así colocar si el tutorial se ha cumplido
	public Queue<GameObject> colaTutorialesNivel;
	[HideInInspector] public GameObject tutorialObjeto;

	public List<DatosTutoriales> datosTutoriales;

	public TutorialesDelNivel ClonarTutorialesDatos()
	{
		return new TutorialesDelNivel
		{
			colaTutorialesNivel = this.colaTutorialesNivel != null ? new Queue<GameObject>(this.colaTutorialesNivel) : new Queue<GameObject>(),
			tutorialObjeto = this.tutorialObjeto,
			datosTutoriales = this.datosTutoriales != null ? this.datosTutoriales.Select(item => item.ClonarTutoriales()).ToList() : new List<DatosTutoriales>()
		};
	}
	public TutorialesDelNivel ClonarTutorialesDatosCargarPuntoControl()
	{
		return new TutorialesDelNivel
		{
			colaTutorialesNivel = this.colaTutorialesNivel != null ? new Queue<GameObject>(this.colaTutorialesNivel) : new Queue<GameObject>(),
			tutorialObjeto = this.tutorialObjeto
		};
	}
}
[System.Serializable]

public class DatosTutoriales
{
	public string nombreTutorial;
	public string idTutorial;
	public bool completadoTutorial;
	public bool TutorialDato
	{
		get => completadoTutorial;
		set
		{
			completadoTutorial = value;
			if (!completadoTutorial && !tutorialYaDesbloqueado)
			{
				if (GameDataNoDestroy.instance.gameData.tutorialesCollected.ContainsKey(idTutorial))
				{
					//Ahora ya se pueden ver las Keys
					GameDataNoDestroy.instance.gameData.tutorialesCollected.Remove(idTutorial);
					Debug.Log("Se ha quitado rl tutorial " + idTutorial);
				}
				GameDataNoDestroy.instance.gameData.tutorialesCollected.Add(idTutorial, false);
			}
		}
	}
	public bool tutorialYaDesbloqueado;

	public DatosTutoriales ClonarTutoriales()
	{
		return new DatosTutoriales 
		{
			nombreTutorial = this.nombreTutorial,
			idTutorial = this.idTutorial,
			completadoTutorial = this.completadoTutorial,
			TutorialDato = completadoTutorial,
			tutorialYaDesbloqueado = this.tutorialYaDesbloqueado
		};
	}
}

//--------------------------------------------------------------------------------------------------

[System.Serializable]
public class ObjetivosDelNivel
{
	public string idObjetivo;

	public int indexLineaObjetivo;

	public string nombreArchivoSpanish;
	public string nombreArchivoEnglish;

	public List<DatosObjetivos> objetivos;

	public ObjetivosDelNivel ClonarObjetivosDatos()
	{
		return new ObjetivosDelNivel
		{
			idObjetivo = this.idObjetivo,
			indexLineaObjetivo = this.indexLineaObjetivo,
			nombreArchivoSpanish = this.nombreArchivoSpanish,
			nombreArchivoEnglish = this.nombreArchivoEnglish,

			objetivos = this.objetivos != null ? this.objetivos.Select(item => item.ClonarObjetivos()).ToList() : new List<DatosObjetivos>()
		};
	}
}

[System.Serializable]

public class DatosObjetivos

{
	public string nombreObjetivo;
	//public string idObjetivo;
	public bool objetivoCumplido;

	public DatosObjetivos ClonarObjetivos()
	{
		return new DatosObjetivos 
		{
			nombreObjetivo = this.nombreObjetivo,
			objetivoCumplido = this.objetivoCumplido
		};
	}
	//public string contenidoSpanish;
	//public string contenidoEnglish;
	/*
	 * NOTA: Quiza un replanteamiento de los objetivos, y hacer un .data aparte para ellos donde se encuentren todos los textos, así no tendrías "x" cantidad de txt 
	 * 
	 */

}

//--------------------------------------------------------------------------------------------------

[System.Serializable]
//Cronometro podría meterlo en el mismo objeto que lleve el NivelManager, porque como funciona de manera diferente al resto, no se aplica la misma idea.
public class CronometroNivel
{
	public bool activarCronometro; // -----> Esta bool solo la activan los script relacionados con la mecánica del cronometro. Esto se hace así para evitar que en la pantalla de carga comience el conteo, además, sirve para
	//cuando tienes que reiniciar no empiece la cuenta antes de tiempo.  -----> Presiono resetear ----> Coloca en falso el bool y en 0 el tiempo -------> Espera a que termine la animación de la UI
	public float tiempoActualTranscurrido;

	public CronometroNivel ClonarCronometroDatos()
	{
		return new CronometroNivel 
		{
			activarCronometro = this.activarCronometro,
			tiempoActualTranscurrido = this.tiempoActualTranscurrido
		};
	}
}

//--------------------------------------------------------------------------------------------------

public enum ContenidoLiquido
{
	Pera,
	Manzana,
	Naranja
}
[System.Serializable]
public class LiquidoDelNivel
{
	public int numConsumicion;
	public ContenidoLiquido contenidoLiquido;

	public Color colorBebida 
	{
		get
		{
			switch (contenidoLiquido)
			{
				case ContenidoLiquido.Pera:
					return Color.green;
				case ContenidoLiquido.Manzana:
					return Color.red;
				case ContenidoLiquido.Naranja:
					return new Color(1f, 0.5f, 0);
				default:
					return Color.white;
			}
		}
	}

	public LiquidoDelNivel ClonarLiquidoDatos()
	{
		return new LiquidoDelNivel 
		{
			numConsumicion = this.numConsumicion,
			contenidoLiquido = this.contenidoLiquido
		};
	}

}

//--------------------------------------------------------------------------------------------------
public enum TurnosDeTrabajo
{
	AB,
	AC,
	CB
}
[System.Serializable]
public class TurnosTrabajoDelNivel
{
	public TurnosDeTrabajo turnoActual;
	public int energiaConsumida;

	public TurnosTrabajoDelNivel ClonarTurnosTrabajoDatos()
	{
		return new TurnosTrabajoDelNivel
		{
			turnoActual = this.turnoActual,
			energiaConsumida = this.energiaConsumida
		};
	}
}

//--------------------------------------------------------------------------------------------------
[System.Serializable]
public class AguasDelNivel
{
	public List<DatosAguas> datosAguas;

	public AguasDelNivel ClonarAguaDatos()
	{
		return new AguasDelNivel 
		{
			datosAguas = this.datosAguas != null ? this.datosAguas.Select(item => item.ClonarAgua()).ToList() : new List<DatosAguas>()
		};
	}
}
[System.Serializable]
public class DatosAguas
{
	public string ubicacionAguas;
	public int porcentajeAgua;
	[HideInInspector] public int porcentajeAguaInicial;

	public DatosAguas ClonarAgua()
	{
		return new DatosAguas
		{
			ubicacionAguas = this.ubicacionAguas,
			porcentajeAgua = this.porcentajeAgua,
			porcentajeAguaInicial = this.porcentajeAguaInicial
		};
	}
}

public class AdquirirNombreEscena
{
	public string adquirirNombreEscena
	{
		get
		{
			return SceneManager.GetActiveScene().name;
		}
	}
}
