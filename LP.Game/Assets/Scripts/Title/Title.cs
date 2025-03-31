using UnityEngine;
using UnityEngine.SceneManagement;

public class Title : MonoBehaviour
{
    public static void StartGame()
    {
        SceneManager.LoadScene("TumbleMode", LoadSceneMode.Single);
    }
    
    public static void Options()
    {
        SceneManager.LoadScene("Options", LoadSceneMode.Single);
    }
    
    public static void QuitGame()
    {
        Application.Quit();
    }
}
