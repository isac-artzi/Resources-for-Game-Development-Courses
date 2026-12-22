// SceneChanger.cs
// Put this on an empty GameObject. Your buttons call LoadScene with a scene name.
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quit");      // in the editor you only see this message
        Application.Quit();     // in a real build the game closes
    }
}
