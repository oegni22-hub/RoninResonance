using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class RythmController : MonoBehaviour
{
    //la he puesto como global 
    private bool first;
    
    public static RythmController instance;
    enum SongStates { parte1, parte2 }

    private SongStates SongState;
    public bool attackWindow = false; 
    private float tAttack = 0.06f;
    private float dNegra = 0.6f;

    [SerializeField] private AudioClip musicSFX;
    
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
        AudioManager.instance.PlayMusic(musicSFX);
        first = true;
        for (int i = 0; i < 14; i++)
        {
            //Espacio entre ultima corchera y primera negra solo en bucle
            if(!first)
            {
                yield return new WaitForSeconds(dNegra / 2 - tAttack);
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

            for (int pepe = 0; pepe < 4; pepe++)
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
}
