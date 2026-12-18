using UnityEngine;
using UnityEngine.SceneManagement;

public class Tutorial : MonoBehaviour
{
    [SerializeField]
    private GameObject tutorialCanvas;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tutorialCanvas.SetActive(true);
    }
    
    public void StartButton()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
