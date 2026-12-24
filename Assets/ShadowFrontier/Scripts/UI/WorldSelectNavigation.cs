using UnityEngine;
using UnityEngine.SceneManagement;

public class WorldSelectNavigation : MonoBehaviour
{
    public void BackToMainMenu()
    {
        if (Application.CanStreamedLevelBeLoaded("MainMenu"))
        {
            SceneManager.LoadScene("MainMenu");
        }
        else
        {
            Debug.LogError(
                "MainMenu scene is missing from the Build Profile Scene List."
            );
        }
    }
}
