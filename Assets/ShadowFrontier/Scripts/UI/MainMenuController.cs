using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string worldSelectScene = "WorldSelect";
    public InputField joinCodeInput;
    public Text onlineStatus;

    public void PlayOffline()
    {
        GameSession.SelectOffline();
        OpenWorldSelection();
    }

    private OnlineSessionManager subscribedManager;

    public void PlayOnline()
    {
        GameSession.SelectOnline();
        OnlineSessionManager manager = GetSessionManager();
        if (manager == null) { SetStatus("Online services are not initialized."); return; }
        manager.HostOnline();
    }

    public void JoinOnline()
    {
        GameSession.SelectOnline();
        OnlineSessionManager manager = GetSessionManager();
        if (manager == null) { SetStatus("Online services are not initialized."); return; }
        manager.JoinOnline(joinCodeInput != null ? joinCodeInput.text : "");
    }

    private OnlineSessionManager GetSessionManager()
    {
        OnlineSessionManager manager = FindFirstObjectByType<OnlineSessionManager>();
        if (manager != subscribedManager)
        {
            if (subscribedManager != null)
                subscribedManager.StatusChanged -= SetStatus;
            subscribedManager = manager;
            if (subscribedManager != null)
                subscribedManager.StatusChanged += SetStatus;
        }
        return manager;
    }

    private void OnDestroy()
    {
        if (subscribedManager != null)
        {
            subscribedManager.StatusChanged -= SetStatus;
            subscribedManager = null;
        }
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
