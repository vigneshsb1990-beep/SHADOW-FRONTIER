using System.Collections;
using UnityEngine;

/// <summary>
/// Lightweight mobile-safe third-person camera response. Add to the Main Camera.
/// Call OnWeaponFired/OnPlayerDamaged from combat events and SetSprinting from UI.
/// </summary>
[DefaultExecutionOrder(10000)]
[RequireComponent(typeof(Camera))]
public sealed class ShadowFrontierCinematicCamera : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float normalFov = 58f;
    [SerializeField] private float sprintFov = 64f;
    [SerializeField] private float aimFov = 48f;
    [SerializeField] private float fovSmooth = 8f;
    [SerializeField] private float shotKick = 0.7f;
    [SerializeField] private float damageShake = 0.18f;
    [SerializeField] private float shakeDamping = 9f;

    private float targetFov;
    private float kick;
    private float shake;
    private bool sprinting;
    private bool aiming;

    private void Awake()
    {
        if (targetCamera == null) targetCamera = GetComponent<Camera>();
        targetFov = normalFov;
        if (targetCamera != null) targetCamera.fieldOfView = normalFov;
    }

    private void LateUpdate()
    {
        if (targetCamera == null) return;
        targetFov = aiming ? aimFov : (sprinting ? sprintFov : normalFov);
        targetCamera.fieldOfView = Mathf.Lerp(targetCamera.fieldOfView,
            targetFov, fovSmooth * Time.deltaTime);

        kick = Mathf.Lerp(kick, 0f, shakeDamping * Time.deltaTime);
        shake = Mathf.Lerp(shake, 0f, shakeDamping * Time.deltaTime);
        float noiseX = (Mathf.PerlinNoise(Time.time * 31f, 0.2f) - 0.5f) * shake;
        float noiseY = (Mathf.PerlinNoise(0.3f, Time.time * 37f) - 0.5f) * shake;
        transform.localRotation *= Quaternion.Euler(-kick + noiseY, noiseX, -noiseX * 0.35f);
    }

    public void OnWeaponFired()
    {
        kick = Mathf.Min(kick + shotKick, shotKick * 2.5f);
    }

    public void OnPlayerDamaged()
    {
        shake = Mathf.Max(shake, damageShake);
    }

    public void SetSprinting(bool value) { sprinting = value; }
    public void SetAiming(bool value) { aiming = value; }
}