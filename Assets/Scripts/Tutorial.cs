using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Tutorial : MonoBehaviour
{
    [SerializeField]
    private GameObject tutorialCanvas;
    [SerializeField]
    private GameObject gameOverCanvas;
    private RythmController rythmController;

    [SerializeField] private float maxLife;
    [SerializeField] private Image lifeBar;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 0;
        tutorialCanvas.SetActive(true);
        gameOverCanvas.SetActive(false);
        rythmController = GameObject.Find("RythmController").GetComponent<RythmController>();
        tutorialCanvas.transform.GetChild(1).GetComponent<Button>().Select();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }
    
    public void StartButton()
    {
        Time.timeScale = 1;
        tutorialCanvas.SetActive(false);
        rythmController.StartSong();
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void GameOver()
    {
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0;
        gameOverCanvas.SetActive(true);
        gameOverCanvas.transform.GetChild(1).GetComponent<Button>().Select();
    }

    public void RestartButton()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void UpdateLifeBar(float _life)
    {
        float vida = _life / maxLife;
        lifeBar.fillAmount = vida;
    }
}
