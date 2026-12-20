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
        
        ChangeSongState(SongStates.parte2);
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
        switch (SongState)
        {
            case SongStates.parte1:
                StartCoroutine(Parte1());
                break;
            case SongStates.parte2:
                StartCoroutine(Parte2());
                /*StartCoroutine(AttackRhythm(0f, new List<float>{1f, 1/2f, 1/2f, 1/2f, 1/2f, 1/2f, 1/2f},
                    new List<bool>{true, false, true, false, true, true, true}));*/
                break;
            default:
                break;
        }
    }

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

    IEnumerator Parte2()
    {
        AudioManager.instance.PlayMusic(musicSFX);
        for (int t = 0; t < 13; t++)
        {
            attackWindow = true;
            yield return new WaitForSecondsRealtime(tAttack);
            attackWindow = false;
            yield return new WaitForSecondsRealtime(dNegra + dNegra/2 - tAttack);
        
            attackWindow = true;
            yield return new WaitForSecondsRealtime(tAttack);
            attackWindow = false;
            yield return new WaitForSecondsRealtime(dNegra / 2 + dNegra / 2 - tAttack);

            for (int i = 0; i < 3; i++)
            {
                attackWindow = true;
                yield return new WaitForSecondsRealtime(tAttack);
                attackWindow = false;
                yield return new WaitForSecondsRealtime(dNegra / 2 - tAttack);
            }
        }
        ChangeSongState(SongStates.parte2);
    }
    
    IEnumerator AttackRhythm(float initialDelay, List<float> notes, List<bool> canAttack)
    {
        yield return new WaitForSecondsRealtime(initialDelay);

        for (int i = 0; i < notes.Count; i++)
        {
            float noteDuration = dNegra * notes[i];

            if (canAttack[i])
            {
                attackWindow = true;
                yield return new WaitForSecondsRealtime(tAttack);
                attackWindow = false;
                yield return new WaitForSecondsRealtime(Mathf.Max(0f, noteDuration - tAttack));
            }
            else
            {
                yield return new WaitForSecondsRealtime(noteDuration);
            }
        }
    }
        
}
