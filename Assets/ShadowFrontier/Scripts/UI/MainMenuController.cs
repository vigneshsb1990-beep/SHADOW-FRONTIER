using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string worldSelectScene = "WorldSelect";

    public void PlayOffline()
    {
        GameSession.SelectOffline();
        OpenWorldSelection();
    }

    public void PlayOnline()
    {
        GameSession.SelectOnline();

        Debug.LogWarning(
            "Online multiplayer is planned for a future phase. " +
            "Please use Offline Play for now."
        );
    }

    public void OpenWorldSelection()
    {
        if (Application.CanStreamedLevelBeLoaded(worldSelectScene))
        {
            SceneManager.LoadScene(worldSelectScene);
        }
        else
        {
            Debug.LogError(
                "WorldSelect scene is missing from the Build Profile Scene List."
            );
        }
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("SHADOW FRONTIER closed.");
    }
}
