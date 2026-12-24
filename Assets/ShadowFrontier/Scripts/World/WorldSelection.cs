using UnityEngine;
using UnityEngine.SceneManagement;

public class WorldSelection : MonoBehaviour
{
    // Add the corresponding scenes to File > Build Profiles > Scene List.
    public void LoadFantasy() => Load("FantasyWorld");
    public void LoadMilitary() => Load("MilitaryWorld");
    public void LoadSurvival() => Load("SurvivalWorld");
    public void LoadCity() => Load("CityWorld");

    private void Load(string sceneName)
    {
        if (Application.CanStreamedLevelBeLoaded(sceneName))
            SceneManager.LoadScene(sceneName);
        else
            Debug.LogError(
                $"Scene '{sceneName}' is not in the Build Profile scene list."
            );
    }
}
