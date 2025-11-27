using UnityEngine;
using UnityEngine.SceneManagement;

public class pauseMenu : MonoBehaviour
{
    public GameObject pMenu;
    public GameObject gameManager;
    public void Home()
    {
        SceneManager.LoadScene("MainMenuScene");
        Time.timeScale = 1;
        AudioListener.pause = false;
    }

    public void Resume()
    {
        gameManager.GetComponent<inputManager>().pause = !gameManager.GetComponent<inputManager>().pause;
        pMenu.SetActive(false);
        AudioListener.pause = false;
        Time.timeScale = 1;
    }

    public void Restart()
    {
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        AudioListener.pause = false;
        Time.timeScale = 1;
    }
}
