using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
public class OnlinePlayerAvatar : NetworkBehaviour
{
    [SerializeField] private float moveSpeed = 4.5f;
    [SerializeField] private Renderer[] playerRenderers;
    private readonly NetworkVariable<Vector3> serverPosition =
        new NetworkVariable<Vector3>(writePerm: NetworkVariableWritePermission.Server);
    private readonly NetworkVariable<Quaternion> serverRotation =
        new NetworkVariable<Quaternion>(writePerm: NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        if (IsServer) { serverPosition.Value = transform.position; serverRotation.Value = transform.rotation; }
        if (IsOwner) SetVisible(true);
        else SetVisible(true);
    }

    private void Update()
    {
        if (!IsSpawned) return;
        if (IsOwner && IsClient)
        {
            Vector2 input = Vector2.zero;
#if ENABLE_LEGACY_INPUT_MANAGER
            input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
            Vector3 move = new Vector3(input.x, 0, input.y).normalized;
            SubmitMovementServerRpc(transform.position + move * moveSpeed * Time.deltaTime,
                move.sqrMagnitude > 0.01f ? Quaternion.LookRotation(move) : transform.rotation);
        }
        if (!IsServer)
        {
            transform.position = Vector3.Lerp(transform.position, serverPosition.Value, 12f * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, serverRotation.Value, 12f * Time.deltaTime);
        }
    }

    [ServerRpc]
    private void SubmitMovementServerRpc(Vector3 position, Quaternion rotation)
    {
        // Server-authoritative bounds/speed validation prevents arbitrary client teleporting.
        Vector3 delta = position - serverPosition.Value;
        float maxStep = moveSpeed * Time.deltaTime * 2.5f + 0.05f;
        if (delta.magnitude > maxStep) position = serverPosition.Value + delta.normalized * maxStep;
        serverPosition.Value = position;
        serverRotation.Value = rotation;
    }

    private void SetVisible(bool visible)
    {
        if (playerRenderers == null) return;
        foreach (Renderer r in playerRenderers) if (r != null) r.enabled = visible;
    }
}
