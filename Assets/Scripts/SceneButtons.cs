using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneButtons : MonoBehaviour
{
    public void PlayGame()
    {
        GameManager.score = 0;
        SceneManager.LoadScene("Level1");
    }

    public void NextLevel()
    {
        SceneManager.LoadScene("Level" + (GameManager.currentLevel + 1));
    }

    public void TryAgain()
    {
        SceneManager.LoadScene("Level" + GameManager.currentLevel);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
