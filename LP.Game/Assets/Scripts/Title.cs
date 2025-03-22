using UnityEngine;
using UnityEngine.SceneManagement;

public class Title : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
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
