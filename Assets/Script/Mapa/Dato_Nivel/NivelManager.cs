using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Linq;

public class NivelManager : MonoBehaviour
{
	public static NivelManager instanciaNivel;

	public string nombreArchivoEnemigos;
	public List<string> nombres;

	public InformacionDelNivel informacionDelNivel;
	public InformacionDelNivel informacionDelNivelCopia;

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

		//NOTA: QUIZAS AÑADIR UN PUNTO A CADA UNO UN BOOL DE ACTUALIZADO + NOMBRE DEL APARTADO, LA ÚNICA FUNCION DE ESTE SERÍA LA GUARDAR LOS PUNTOS CON EL ACTUALIZADOR ENCENDIDO. ESTO MÁS QUE NADA PARA NO TENER QUE ESTAR 
		//GUARDANDO COSAS QUE NI SIQUIERA SE HAN CAMBIADO.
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
	//Variables del Nivel

	//items Nivel -----> Añadirle la posición en el inventario

	//Reliquia

	//Enemigos

	//Municion

	//Items UI -----> Este me estoy planteando si quitarlo, más que nada porque no creo que aporte nada, en el único nivel que diría que es relevante es el 11 con la reliquia y eso creo que podría trasladarlo a una variable normal.

	/*Por lo demás, creo que simplemente dejando la nota para mostrar como hago con los libros funcionaría.Quiza queda raro por ser una nota, pero es que con los libros puedes aplicar el mismo razonamiento de "¿Por qué no me llevo el libro y ya?"
Adicionalmente me libraría de hacer esa parte de la interfaz del jugador.
También te digo, no entiendo porque lo separé, no se si fue simplemente por tenerlo separado como todo lo demás o fue algún problema real en el script. Esto último se me haría raro, más que nada, porque la ejecución es igual.

	//Inventory Position -----> Aquí debería revisarlo, más que nada para no tener el tema de las posición apuntadas, que sea rollo por gameobject y hay ya pilla su posición, por comidad, pero claro, ahora mismo no caigo como hacer eso, porque como el inventario se destruye todo el rato entre escenas, pues no podría colocarlo sin que se pierdan esos datos.
	Para ello habría que hacer un inventario no destruible, o, seguramente algo relacionado con scriptable object.
	*/

	//NumeroMisionesCumplidasStart

	//MisionesStart --------> Esto se une con el apartado de numero de misiones

	//TutorialesNiveles

	//NUEVO APARTADO JUGADOR

	//MuniciónPlayer

	//VidaPlayer

	//NotasObjetivosPlayer

	//MECÁNICAS EXTRAS NIVELES

	//LiquidoNivel

	//ClotheNivel --------> Aparicione: Nivel 7, Nivel 10, Nivel 13, Nivel 14
	//7 : El conteo es inútil no sirve para
	//10: Es de un script antiguo
	//13 y 14: son los únicos que conservar el número es útil -------> Dividir en 2 uno que conserve un numero y el otro que conserve un string

	//TurnosWorkNivel

	//WaterLevelNivel
	[ContextMenu("Leer y colocar nombre enemigos")]
	public void LeerYEscribirNombreEnemigos()
	{
		string ruta = "C:/Users/mario/OneDrive/Escritorio/" + nombreArchivoEnemigos + ".txt";
		if (File.Exists(ruta))
		{
			nombres = File.ReadAllLines(ruta).ToList();
		}
		for (int i = 0; i < informacionDelNivel.soldadosDelNivel.datosSoldados.Count; i++)
		{
			informacionDelNivel.soldadosDelNivel.datosSoldados[i].idSoldado = "";
			informacionDelNivel.soldadosDelNivel.datosSoldados[i].nombreSoldado = nombres[i];
		}
	}

}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class InformacionDelNivel
{

	//Probar con un dictionary, aunque con el index que todos tiene ya hace que no sea necesario pillar otra definición.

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

}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class ReliquiaDelNivel

{
	public string nombreReliquia;
	public string idReliquia;
	public bool reliquiaObtenida;
	public bool reliquiaInicial; //---------> Esto se hace para determinar si inicialmente ya la obtuviste antes, porque si no la obtuviste, pero a lo largo del nivel la consigues, si te da por reiniciar no tendría ninguna
	//manera de saber cual era el estado original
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
	public int orientacionPlayer;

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
	public EstadoSoldado estadoDelSoldado;
	public int escenaMuerte;
	//public bool berserker; ---> Hay que ver si lo conservo, dado que con el EstadoSoldado ya lo define
	[HideInInspector] public Vector2 ubicacionMuerte;

}
[System.Serializable]
public class SoldadosDelNivel
{
	public bool alertaSoldados;

	public List<DatosSoldadosEnemigos> datosSoldados;
}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class VariablesDelNivel

{
	public string nombreVariable;
	public bool variableActivada;
	public string ubicacion;

}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class InventarioPosiciones

{
	public int indexPosicion;
	public List<Vector2> posicionesDelInventario;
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
}

[System.Serializable]

public class ObjetosDelNivel
{
	[Header("Información de Posiciones Inventario")]
	public InventarioPosiciones inventarioInformacion;

	[Header("Información Objetos Nivel")]
	public List<DatosObjetos> objetosInformacion;

}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class DatosMunicion

{

	public string nombreMunicion;
	public string ubicacionMuni;
	public bool municionAdquirida;

}

[System.Serializable]

public class MunicionDelNivel

{
	//public int municionPlayer; ------> Prefiero separarlo en un apartado exclusivo para el jugador.
	public List<DatosMunicion> municionInformacion;

}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class ObjetosUIDelNivel

{
	public string nombreObjeto;
	public bool objetoUIObtenido;
	public string ubicacionObjetoUI;
}

//--------------------------------------------------------------------------------------------------

[System.Serializable]
public class DatosInventarioPosiciones

{
	public int indexPosicion;
	public List<Vector2> posicionesDelInventario;
}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class MisionesDelNivel

{

	public bool hayMisiones;
	public int misionesCumplidas;
	public List<DatosMisiones> datosMisiones;
	public List<string> definicionesSiguienteNivel;

}

[System.Serializable]

public class DatosMisiones

{

	public string nombreMision;
	public string idMision;
	public int indexMision;
	public string ubicacionMision;
	public bool misionCumplida;

}

//--------------------------------------------------------------------------------------------------

[System.Serializable]

public class TutorialesDelNivel
{

	//Este podría revisar si en los tutoriales de GameDataNoDestroy se han realizado ya o no y así colocar si el tutorial se ha cumplido
	public Queue<GameObject> colaTutorialesNivel;
	GameObject tutorialObjeto;

	public List<DatosTutoriales> datosTutoriales;

}
[System.Serializable]

public class DatosTutoriales
{
	public string nombreTutorial;
	public string idTutorial;
	public bool completadoTutorial;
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
}

[System.Serializable]

public class DatosObjetivos

{
	public string nombreObjetivo;
	//public string idObjetivo;
	public bool objetivoCumplido;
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
}

//--------------------------------------------------------------------------------------------------
[System.Serializable]
public class AguasDelNivel
{
	public List<DatosAguas> datosAguas;
}
[System.Serializable]
public class DatosAguas
{
	public string ubicacionAguas;
	public int porcentajeAgua;
	[HideInInspector] public int porcentajeAguaInicial;
}
