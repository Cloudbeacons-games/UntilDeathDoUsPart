using UnityEngine;
using UnityEngine.SceneManagement;

public class mainMenu : MonoBehaviour
{
    
    public void PlayLevel()
    {
        SceneManager.LoadScene("Level Scene");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
