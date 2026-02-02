using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneLoader : MonoBehaviour
{
    public void LoadGame()
    {
        SceneManager.LoadScene("Game");
    }
    public void LoadMainScreen()
    {
        SceneManager.LoadScene("MainScreen");
    }
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game Closed");
    }
}