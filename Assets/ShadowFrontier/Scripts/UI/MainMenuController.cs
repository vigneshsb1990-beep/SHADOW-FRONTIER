using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string worldSelectScene = "WorldSelect";
    [SerializeField] private InputField joinCodeInput;
    [SerializeField] private Text onlineStatus;

    public void PlayOffline()
    {
        GameSession.SelectOffline();
        OpenWorldSelection();
    }

    public void PlayOnline()
    {
        GameSession.SelectOnline();
        OnlineSessionManager manager = FindObjectOfType<OnlineSessionManager>();
        if (manager == null) { SetStatus("Online services are not initialized."); return; }
        manager.StatusChanged += SetStatus;
        manager.HostOnline();
    }

    public void JoinOnline()
    {
        GameSession.SelectOnline();
        OnlineSessionManager manager = FindObjectOfType<OnlineSessionManager>();
        if (manager == null) { SetStatus("Online services are not initialized."); return; }
        manager.StatusChanged += SetStatus;
        manager.JoinOnline(joinCodeInput != null ? joinCodeInput.text : "");
    }

    private void SetStatus(string message)
    {
        if (onlineStatus != null) onlineStatus.text = message;
        Debug.Log(message);
    }

    public void OpenWorldSelection()
    {
        if (Application.CanStreamedLevelBeLoaded(worldSelectScene))
            SceneManager.LoadScene(worldSelectScene);
        else
            Debug.LogError("WorldSelect scene is missing from the Build Profile Scene List.");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("SHADOW FRONTIER closed.");
    }
}
