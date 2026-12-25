using System.Collections;
using UnityEngine;

/// <summary>
/// Hitscan rifle with mobile-friendly public controls, recoil, muzzle flash,
/// tracers, impact particles and animator hooks. Assign authored weapon assets
/// and transforms in the Inspector; no placeholder weapon geometry is created.
/// </summary>
public sealed class ShadowFrontierWeapon : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private Camera aimCamera;
    [SerializeField] private Transform muzzle;
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private string fireTrigger = "Fire";
    [SerializeField] private string reloadTrigger = "Reload";
    [SerializeField, Min(1)] private int magazineSize = 30;
    [SerializeField, Min(0.1f)] private float roundsPerSecond = 8f;
    [SerializeField, Min(1f)] private float range = 180f;
    [SerializeField, Min(0f)] private float damage = 28f;
    [SerializeField] private LayerMask hitMask = ~0;

    [Header("Effects")]
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private ParticleSystem impactEffect;
    [SerializeField] private GameObject tracerPrefab;
    [SerializeField] private float tracerLifetime = 0.07f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip fireClip;
    [SerializeField] private AudioClip reloadClip;

    [Header("Recoil")]
    [SerializeField] private Transform recoilPivot;
    [SerializeField] private float recoilAngle = 2.2f;
    [SerializeField] private float recoilRecovery = 14f;
    [SerializeField] private float reloadDuration = 1.8f;

    private int rounds;
    private float nextShot;
    private bool reloading;
    private Quaternion recoilRest;
    private float recoilOffset;

    public int AmmoInMagazine => rounds;
    public bool IsReloading => reloading;

    private void Awake()
    {
        rounds = magazineSize;
        if (aimCamera == null) aimCamera = Camera.main;
        if (recoilPivot != null) recoilRest = recoilPivot.localRotation;
    }

    private void Update()
    {
        if (recoilPivot == null) return;
        recoilOffset = Mathf.Lerp(recoilOffset, 0f, recoilRecovery * Time.deltaTime);
        recoilPivot.localRotation = recoilRest * Quaternion.Euler(-recoilOffset, 0f, 0f);
    }

    // Connect to the mobile FIRE button's PointerDown/UnityEvent.
    public void Fire()
    {
        if (reloading || Time.time < nextShot) return;
        if (rounds <= 0) { Reload(); return; }
        if (aimCamera == null || muzzle == null) return;

        nextShot = Time.time + 1f / roundsPerSecond;
        rounds--;
        if (characterAnimator != null && !string.IsNullOrEmpty(fireTrigger))
            characterAnimator.SetTrigger(fireTrigger);
        if (muzzleFlash != null) muzzleFlash.Play(true);
        if (audioSource != null && fireClip != null) audioSource.PlayOneShot(fireClip);

        recoilOffset = Mathf.Min(recoilOffset + recoilAngle, recoilAngle * 3f);

        Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 end = ray.origin + ray.direction * range;
        if (Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
        {
            end = hit.point;
            EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
            if (enemy != null) enemy.TakeDamage(damage);
            if (impactEffect != null)
            {
                impactEffect.transform.SetPositionAndRotation(hit.point,
                    Quaternion.LookRotation(hit.normal));
                impactEffect.Play(true);
            }
        }
        SpawnTracer(end);
    }

    public void Reload()
    {
        if (reloading || rounds == magazineSize) return;
        StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        reloading = true;
        if (characterAnimator != null && !string.IsNullOrEmpty(reloadTrigger))
            characterAnimator.SetTrigger(reloadTrigger);
        if (audioSource != null && reloadClip != null) audioSource.PlayOneShot(reloadClip);
        yield return new WaitForSeconds(reloadDuration);
        rounds = magazineSize;
        reloading = false;
    }

    private void SpawnTracer(Vector3 end)
    {
        if (tracerPrefab == null || muzzle == null) return;
        GameObject tracer = Instantiate(tracerPrefab, muzzle.position, Quaternion.identity);
        Vector3 delta = end - muzzle.position;
        tracer.transform.rotation = Quaternion.LookRotation(delta);
        tracer.transform.localScale = new Vector3(1f, 1f, Mathf.Max(0.01f, delta.magnitude));
        Destroy(tracer, tracerLifetime);
    }
}
