using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;


public class Stairs_Hidden : MonoBehaviour
{
    [Header("Escalar Data")]
    public float velocidadSubir;
    Rigidbody2D rb;
    [HideInInspector] public bool zonaEscalada;
    public bool escalar;
    float vertical;
    [Header("Hidden Data")]
    OcultacionByWeapon weaponHidden;

    [Header("Icono Hidden")]
    public GameObject iconoZone;
    public SpriteRenderer iconeZoneSprite;
    public Sprite hiddenIcon;
    public bool imHidden;
    public bool canHidden = false;
    [Header("Layer Hidden")]
    public int layerDesocultacion;
    [Header("Stop Hidden Player")]
    public ArmaController arma;
    public B8Arma b8;
    public GameObject mira;
    JugadorMovimiento mov;

    [Header("Efecto Particles")]
    public Transform cuerpoPlayer;
    public GameObject particulaEsconderse;

    public EventInstance laddersSound;
    public EventReference hiddenSound;

    [Header("Ocultar Cuerpo Jugador")]
    public List<SpriteRenderer> listaCuerpo;
    [SerializeField] int conteoPiezasCuerpo;
    [SerializeField] bool itemEquipadoSpriteMask;
    [SerializeField] SpriteMask maskItemEquipado;

    [Header("Limitador Particles")]
    public int limiteParticulas;
    List<GameObject> particleClonList;
    bool overParticulas;

    int soundPlayOne;
    VidaPlayer vidaPlayer;

    private void Start()
    {
        particleClonList = new List<GameObject>();
        //Debug.Log("Lista de body" + listaCuerpo.Count);
        vidaPlayer = GetComponent<VidaPlayer>();
        weaponHidden = GetComponent<OcultacionByWeapon>();
        //soundManager = FindObjectOfType<SoundManager>();
        rb = GetComponent<Rigidbody2D>();
        mov = GetComponent<JugadorMovimiento>();
        imHidden = false;
    }
    void Update()
    {
        //Si estas vivo, puedes esconderte // escalar
        if (vidaPlayer.vidaActual > 0)
        {
            StairsSound();
            //Subir escalera 
            Up_Down_Stairs();
            //Poder Esconderte
            if (mov.onGround)
            {
                if (canHidden)
                {
                    //hacer que se quede completamente quieto en mov
                    if (Input.GetButtonDown("Fire2"))
                    {
                        //Esto lo hago porque no me acuerdo si hay algun script que oculte piezas de mi cuerpo en algun lado, así que para librarme de todo mal, existe este conteo
                        conteoPiezasCuerpo = 0;
                        //Sonido de la ocultacion
                        AudioManager.instancia.PlayOneShot(hiddenSound);
                        //Parar Movimiento
                        //weaponHidden.tiempoVisible += 99;
                        mov.playerStepsGrass.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
                        mov.horizontalMov = 0;
                        mov.GetComponent<Rigidbody2D>().velocity = new Vector2(0f, 0f);

                        //Icono
                        if(particleClonList.Count < limiteParticulas)
                        {
                            //particleClon = Instantiate(particulaEsconderse, cuerpoPlayer.position, Quaternion.identity);
                            particleClonList.Add(Instantiate(particulaEsconderse, cuerpoPlayer.position, Quaternion.identity));
                        }
                        //soundManager.SeleccionAudio(soundManager.audiosAmbiente, 0, 1f, 0);
                        iconoZone.SetActive(false);

                        imHidden = !imHidden;

                        Hidden();

                    }
                }
            }
        }

        //Podría llamarlo en cuanto detecte el exceso de particulas si la lista es superior al límite, esto se accionara haciendo que se mantenga activo hasta volve a zero la lista.
        LimiteParticulas();
    }
    private void FixedUpdate()
    {
        if (escalar)
        {
            //Debug.Log("Axis vertical " + escalar);
            rb.gravityScale = 0;
            rb.velocity = new Vector2(rb.velocity.x, vertical * velocidadSubir);
        }
    }

    void Hidden()
    {
        if (imHidden)
        {
            //Esconder las partes del cuerpo
            CuerpoOcultar();
            if (itemEquipadoSpriteMask) maskItemEquipado.enabled = false;

            //disable OcultacionByWeapon for tags don't get problems 
            weaponHidden.enabled = false;

            //If you hide meanwhile you aim, mira disappear
            mira.SetActive(false);
            //can't move and shoot
            arma.enabled = false;
            b8.enabled = false;
            mov.enabled = false;
            

            //Cambiar Layer y tag, para ocultarte
            mov.torso.layer = 31;
            cuerpoPlayer.tag = "Escondite";

        }
        else
        {
            //Reaparecer el cuerpo
            CuerpoReaparecer();
            if (itemEquipadoSpriteMask) maskItemEquipado.enabled = true;

            //enabled OcultacionByWeapon 
            weaponHidden.enabled = true;

            //If you hide meanwhile you aim, mira appear
            mira.SetActive(true);
            //you can see again the icon
            iconoZone.SetActive(true);
            //can move and shoot
            arma.enabled = true;
            b8.enabled = true;
            mov.enabled = true;

            ////Cambiar Layer y tag, para desocultarte
            mov.torso.layer = layerDesocultacion;
            cuerpoPlayer.tag = "Player";


        }
    }
    void Up_Down_Stairs()
    {
        vertical = Input.GetAxisRaw("Vertical");
        if (zonaEscalada && Mathf.Abs(vertical) > 0f)
        {
            escalar = true;
        }
    }
    void StairsSound()
    {
        if (Mathf.Abs(rb.velocity.y) > 1 && !mov.onGround && escalar)
        {
            PLAYBACK_STATE playbackStairs;
            laddersSound.getPlaybackState(out playbackStairs);
            if (playbackStairs.Equals(PLAYBACK_STATE.STOPPED))
            {
                laddersSound.start();
            }
        }
        else
        {
            laddersSound.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        }
    }
    void CuerpoOcultar()
    {
        if(conteoPiezasCuerpo < listaCuerpo.Count)
        {
            foreach (SpriteRenderer spriteBody in listaCuerpo)
            {
                spriteBody.enabled = false;
                conteoPiezasCuerpo++;
            }
        }
        
    }
    void CuerpoReaparecer() 
    {
        if(conteoPiezasCuerpo < listaCuerpo.Count)
        {
            foreach (SpriteRenderer spriteBody in listaCuerpo)
            {
                spriteBody.enabled = true;
                conteoPiezasCuerpo++;
            }
        }
    }
    void LimiteParticulas()
    {
        //Cuando llegas al limite del numero de particulas se activa el detector overParticulas para saber si se han sobrepasado el numero total maximo de particulas
        if(particleClonList.Count >= limiteParticulas - 1)
        {
            overParticulas = true;
        }
        //Hasta que no quede limpia la lista no se desactivara overParticulas
        else if(particleClonList.Count == 0)
        {
            overParticulas = false;
        }
        //Cuando overParticulas se activa, comienza a revisar la lista de particulas, después de que una de las particulas se destruya la eliminara, esto se repite hasta limpiar
        //la lista al completo
        if (overParticulas)
        {
            for (int e = 0; e < particleClonList.Count; e++)
            {
                if (particleClonList[e] == null)
                {
                    //Debug.Log("Soy el numero " + e + " en la lista y me he pirado");
                    particleClonList.Remove(particleClonList[e]);
                }
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "EscalerasMano")
        {
            zonaEscalada = true;
        }
        if (collision.gameObject.tag == "Escondite")
        {
            //Aparece el icono, si no estoy escondido
            if (!imHidden)
            {
                iconoZone.SetActive(true);
                iconeZoneSprite.sprite = hiddenIcon;
            }
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Escondite")
        {
            canHidden = true;
        }
        if (collision.gameObject.tag == "EscalerasMano")
        {
            zonaEscalada = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "EscalerasMano")
        {
            zonaEscalada = false;
            escalar = false;
            rb.gravityScale = mov.fallMultiplier;
            //soundManager.controlAudio[2].Stop();
            soundPlayOne = 0;
            //Usar el WalkSource porque necesito pararlo y con PlayOneShot no se puede parar
        }
        if (collision.gameObject.tag == "Escondite")
        {
            iconoZone.SetActive(false);
            canHidden = false;
            
        }
    }
    private void OnDestroy()
    {
        laddersSound.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
    }
}
