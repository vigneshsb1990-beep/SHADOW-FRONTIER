using System;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

public class OnlineSessionManager : MonoBehaviour
{
    public static OnlineSessionManager Instance { get; private set; }
    [SerializeField] private int maxConnections = 4;
    public string LastJoinCode { get; private set; }
    public event Action<string> StatusChanged;

    private bool busy;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public async void HostOnline()
    {
        if (busy) return;
        busy = true;
        try
        {
            await EnsureServices();
            Allocation allocation = await RelayService.Instance.CreateAllocationAsync(Mathf.Clamp(maxConnections - 1, 1, 3));
            LastJoinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
            UnityTransport transport = GetTransportOrThrow();
            transport.SetRelayServerData(
                allocation.RelayServer.IpV4,
                (ushort)allocation.RelayServer.Port,
                allocation.AllocationIdBytes,
                allocation.Key,
                allocation.ConnectionData,
                allocation.ConnectionData,
                true);
            if (!NetworkManager.Singleton.StartHost())
                throw new Exception("Netcode could not start the host.");
            Publish("HOST READY. SHARE JOIN CODE: " + LastJoinCode);
        }
        catch (Exception e) { Publish("HOST FAILED: " + e.Message); }
        finally { busy = false; }
    }

    public async void JoinOnline(string joinCode)
    {
        if (busy) return;
        if (string.IsNullOrWhiteSpace(joinCode)) { Publish("Enter the host join code."); return; }
        busy = true;
        try
        {
            await EnsureServices();
            JoinAllocation allocation = await RelayService.Instance.JoinAllocationAsync(joinCode.Trim());
            UnityTransport transport = GetTransportOrThrow();
            transport.SetRelayServerData(
                allocation.RelayServer.IpV4,
                (ushort)allocation.RelayServer.Port,
                allocation.AllocationIdBytes,
                allocation.Key,
                allocation.ConnectionData,
                allocation.HostConnectionData,
                true);
            if (!NetworkManager.Singleton.StartClient())
                throw new Exception("Netcode could not start the client.");
            Publish("JOIN REQUEST SENT.");
        }
        catch (Exception e) { Publish("JOIN FAILED: " + e.Message); }
        finally { busy = false; }
    }

    private static UnityTransport GetTransportOrThrow()
    {
        if (NetworkManager.Singleton == null)
            throw new InvalidOperationException("NetworkManager is not initialized.");

        var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
        if (transport == null)
            throw new InvalidOperationException("UnityTransport component is missing from NetworkManager.");

        return transport;
    }

    private static async Task EnsureServices()
    {
        if (UnityServices.State == ServicesInitializationState.Uninitialized)
            await UnityServices.InitializeAsync();
        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
    }

    private void Publish(string message)
    {
        Debug.Log("[SHADOW FRONTIER ONLINE] " + message);
        StatusChanged?.Invoke(message);
    }
}