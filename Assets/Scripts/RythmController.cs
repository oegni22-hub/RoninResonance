using System.Collections;
using UnityEngine;

public class RythmController : MonoBehaviour
{
    public static RythmController instance;
    enum SongStates { parte1, parte2 }

    private SongStates SongState;
    public bool attackWindow = false; 
    private float tAttack = 0.02f;
    
    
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
        ChangeSongState(SongStates.parte1);
    }

    void Update()
    {
        
    }

    void ChangeSongState(SongStates newSongState)
    {
        switch (SongState)
        {
            case SongStates.parte1:
                StartCoroutine(Parte1());
                break;
            case SongStates.parte2:
                break;
            default:
                break;
        }
    }

    IEnumerator Parte1()
    {
        for (int i = 0; i < 14; i++)
        {
            //Espacio entre comienzo de cancion y negra
            yield return new WaitForSeconds(0.15f - tAttack);
            attackWindow = true;
            //Ventana ataque enemy
            yield return new WaitForSeconds(tAttack*2);
            attackWindow = false;
        
            //Espacio entre negra y segunda corchera
            yield return new WaitForSeconds(0.225f - tAttack*2);
            attackWindow = true;
            //Ventana ataque
            yield return new WaitForSeconds(tAttack*2);
            attackWindow = false;

            for (int pepe = 0; pepe < 4; pepe++)
            {
                //Espacio entre corchera y siguiente corchera
                yield return new WaitForSeconds(0.75f - tAttack*2);
                attackWindow = true;
                //Ventana ataque
                yield return new WaitForSeconds(tAttack * 2);
                attackWindow = false;
            }
        }
    }
}
