using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasStart : MonoBehaviour
{
    public void GoToStartScene()
    {
        SceneManager.LoadScene("Play");
    }

    public void GoToSettingsScene()
    {
        SceneManager.LoadScene("Settings");
    }
}
