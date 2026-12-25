using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class OnlineNetworkBootstrap : MonoBehaviour
{
    private void Awake()
    {
        if (NetworkManager.Singleton != null) return;
        GameObject root = new GameObject("NetworkManager");
        DontDestroyOnLoad(root);
        var manager = root.AddComponent<NetworkManager>();
        var transport = root.AddComponent<UnityTransport>();
        var config = new NetworkConfig
        {
            NetworkTransport = transport,
            EnableSceneManagement = true,
            TickRate = 30
        };
        GameObject playerPrefab = Resources.Load<GameObject>("OnlinePlayer");
        if (playerPrefab == null)
            Debug.LogError("Online player prefab missing. Run Shadow Frontier > Import Cinematic Hero GLBs after placing the Shadow_Warrior GLB in Characters/Source.");
        else
            config.PlayerPrefab = playerPrefab;
        manager.NetworkConfig = config;
        if (FindFirstObjectByType<OnlineSessionManager>() == null)
            new GameObject("Online Session Manager").AddComponent<OnlineSessionManager>();
    }
}
