using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasMainScene : MonoBehaviour
{
    [SerializeField] GameObject[] uiSections;

    public void GoToStartScene()
    {
        SceneManager.LoadScene("Play");
    }

    public void SwitchUI(GameObject uiSection)
    {
        foreach (GameObject ui in uiSections)
        {
            ui.SetActive(false);
        }

        uiSection.SetActive(true);
    }
}
