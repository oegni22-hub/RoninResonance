using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class RythmController : MonoBehaviour
{
    private bool first;
    
    public static RythmController instance;
    enum SongStates { parte1, parte2 }

    private SongStates SongState;
    public bool attackWindow = false; 
    private float tAttack = 0.06f;
    
    // segundos entre el bpm = 60 / 100
    private float dNegra = 0.6f;

    [SerializeField] private AudioClip musicSFX;
    [SerializeField] private GameObject indicador;
    
    void Start()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (attackWindow)
        {
            indicador.SetActive(true);
        }
        else
        {
            indicador.SetActive(false);
        }
    }

    void ChangeSongState(SongStates newSongState)
    {
        SongState = newSongState;
        switch (SongState)
        {
            case SongStates.parte1:
                StartCoroutine(Parte1());
                break;
            case SongStates.parte2:
                StartCoroutine(Parte2());
                
                break;
            default:
                break;
        }
    }

    public void StartSong()
    {
        ChangeSongState(SongStates.parte2);
    }

    //No va
    IEnumerator Parte1()
    {
        AudioManager.instance.PlayMusic(musicSFX);
        first = true;
        for (int i = 0; i < 14; i++)
        {
            //Espacio entre ultima corchera y primera negra solo en bucle
            if(!first)
            {
                yield return new WaitForSeconds(dNegra - tAttack);
            }
            first = false;
            attackWindow = true;
            //Ventana ataque enemy
            yield return new WaitForSeconds(tAttack);
            attackWindow = false;
        
            //Espacio entre negra y segunda corchera
            yield return new WaitForSeconds((dNegra + (dNegra/2)) - tAttack);
            attackWindow = true;
            //Ventana ataque
            yield return new WaitForSeconds(tAttack);
            attackWindow = false;

            yield return new WaitForSeconds(dNegra);
            for (int pepe = 0; pepe < 3; pepe++)
            {
                //Espacio entre corchera y siguiente corchera
                yield return new WaitForSeconds((dNegra/2) - tAttack);
                attackWindow = true;
                //Ventana ataque
                yield return new WaitForSeconds(tAttack);
                attackWindow = false;
            }
        }
    }

    
    //Se supone que si
    IEnumerator Parte2()
    {
        AudioManager.instance.PlayMusic(musicSFX);
        for (int i = 0; i < 13; i++)
        {
            attackWindow = true;
            yield return new WaitForSecondsRealtime(tAttack);
            attackWindow = false;
            yield return new WaitForSecondsRealtime(dNegra + dNegra/2 - tAttack);
        
            attackWindow = true;
            yield return new WaitForSecondsRealtime(tAttack);
            attackWindow = false;
            yield return new WaitForSecondsRealtime(dNegra / 2 + dNegra / 2 - tAttack);

            for (int pepe = 0; pepe < 3; pepe++)
            {
                attackWindow = true;
                yield return new WaitForSecondsRealtime(tAttack);
                attackWindow = false;
                yield return new WaitForSecondsRealtime(dNegra / 2 - tAttack);
            }
        }
        ChangeSongState(SongStates.parte2);
    }

        
}
