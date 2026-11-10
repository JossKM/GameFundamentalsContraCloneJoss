using UnityEditor;
using UnityEngine;

public class MenuController : MonoBehaviour
{
    public void StartGame()
    {
        Debug.Log("Starting!");

        UnityEngine.SceneManagement.SceneManager.LoadScene("Happylittleworld");
    }

    public void QuitGame()
    {
        Debug.Log("Quitting!");
        Application.Quit();
    }
}
