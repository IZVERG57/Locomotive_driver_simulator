using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    
    public void PlayGame()
    {
        SceneManager.LoadScene("dl");
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void Continue()
    {
        SceneManager.LoadScene("Info");
    }
    public void Continue2()
    {
        SceneManager.LoadScene("123");
    }
}
