using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class OnlineNetworkBootstrap : MonoBehaviour
{
    private void Awake()
    {
        if (NetworkManager.Singleton != null) return;
        GameObject root = new GameObject("NetworkManager");
        var manager = root.AddComponent<NetworkManager>();
        root.AddComponent<UnityTransport>();
        manager.NetworkConfig = new NetworkConfig
        {
            NetworkTransport = root.GetComponent<UnityTransport>(),
            EnableSceneManagement = true,
            TickRate = 30
        };
        Debug.LogWarning("NetworkManager created, but a registered NetworkObject player prefab is still required before sessions can spawn players.");
    }
}
