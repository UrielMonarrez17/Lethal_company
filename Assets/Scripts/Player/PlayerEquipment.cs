using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles player Lethal Company essentials (no HUD):
/// - F: Flashlight toggle
/// - LMB: Shovel melee swing OR Shotgun blast
/// - E: Pick up dropped Nutcracker Shotgun
/// - 1 / 2: Switch between Shovel and Shotgun
/// - R: Reload Shotgun (2-shell double-barrel)
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class PlayerEquipment : MonoBehaviour
{
    public enum WeaponSlot { Shovel = 1, Shotgun = 2 }

    [Header("References")]
    public Camera playerCamera;
    public Light flashlight;
    public Transform shovelHolder;
    public Transform shotgunHolder;
    public Light shotgunMuzzleLight;

    [Header("Shovel")]
    public int shovelDamage = 1;
    public float shovelRange = 2.6f;
    public float shovelRadius = 0.35f;
    public float shovelCooldown = 0.55f;
    public float shovelHitNoiseRadius = 12f;

    [Header("Looted Shotgun")]
    public bool hasShotgun = false;
    public int loadedShells = 2;
    public int reserveShells = 4;
    public int pelletCount = 8;
    public float spreadAngle = 6.5f;
    public float shotgunRange = 18f;
    public float shotgunFireCooldown = 0.45f;
    public float shotgunReloadTime = 1.6f;
    public float shotgunNoiseRadius = 35f;

    [Header("Pickup")]
    public float pickupRange = 3.2f;

    [Header("Audio Hooks (Optional)")]
    public AudioSource audioSource;
    public AudioClip shovelSwingClip;
    public AudioClip shovelHitClip;
    public AudioClip shotgunFireClip;
    public AudioClip shotgunReloadClip;
    public AudioClip flashlightToggleClip;

    private PlayerController playerController;
    private PlayerNoiseEmitter noiseEmitter;
    private WeaponSlot activeSlot = WeaponSlot.Shovel;
    private float nextUseTime;
    private bool isReloading;
    private Quaternion shovelRestRotation;
    private Quaternion shotgunRestRotation;
    private Coroutine swingRoutine;
    private Coroutine muzzleRoutine;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        noiseEmitter = GetComponent<PlayerNoiseEmitter>();
        if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>();
        if (shovelHolder != null) shovelRestRotation = shovelHolder.localRotation;
        if (shotgunHolder != null) shotgunRestRotation = shotgunHolder.localRotation;
        if (shotgunMuzzleLight != null) shotgunMuzzleLight.enabled = false;
        RefreshHeldVisuals();
    }

    private void Update()
    {
        if (playerController == null || playerController.IsControlsLocked) return;

        Keyboard kb = Keyboard.current;
        Mouse mouse = Mouse.current;

        if (kb != null)
        {
            if (kb.fKey.wasPressedThisFrame) ToggleFlashlight();
            if (kb.digit1Key.wasPressedThisFrame) SelectSlot(WeaponSlot.Shovel);
            if (kb.digit2Key.wasPressedThisFrame && hasShotgun) SelectSlot(WeaponSlot.Shotgun);
            if (kb.eKey.wasPressedThisFrame) TryPickupShotgun();
            if (kb.rKey.wasPressedThisFrame && activeSlot == WeaponSlot.Shotgun) TryStartReload();
        }

        if (mouse != null && mouse.leftButton.wasPressedThisFrame && Cursor.lockState == CursorLockMode.Locked)
        {
            if (Time.time >= nextUseTime && !isReloading)
            {
                if (activeSlot == WeaponSlot.Shovel)
                {
                    SwingShovel();
                }
                else if (activeSlot == WeaponSlot.Shotgun && hasShotgun)
                {
                    FireShotgun();
                }
            }
        }
    }

    private void ToggleFlashlight()
    {
        if (flashlight == null) return;
        flashlight.enabled = !flashlight.enabled;
        if (audioSource != null && flashlightToggleClip != null)
        {
            audioSource.PlayOneShot(flashlightToggleClip, 0.7f);
        }
    }

    private void SelectSlot(WeaponSlot slot)
    {
        if (slot == WeaponSlot.Shotgun && !hasShotgun) return;
        activeSlot = slot;
        RefreshHeldVisuals();
    }

    private void RefreshHeldVisuals()
    {
        if (shovelHolder != null) shovelHolder.gameObject.SetActive(activeSlot == WeaponSlot.Shovel);
        if (shotgunHolder != null) shotgunHolder.gameObject.SetActive(hasShotgun && activeSlot == WeaponSlot.Shotgun);
    }

    private void SwingShovel()
    {
        nextUseTime = Time.time + shovelCooldown;
        if (audioSource != null && shovelSwingClip != null) audioSource.PlayOneShot(shovelSwingClip);

        if (shovelHolder != null)
        {
            if (swingRoutine != null) StopCoroutine(swingRoutine);
            swingRoutine = StartCoroutine(AnimateShovelSwing());
        }

        if (playerCamera == null) return;
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.SphereCast(ray, shovelRadius, out RaycastHit hit, shovelRange, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform)) return;

            noiseEmitter?.EmitActionNoise(shovelHitNoiseRadius, 0.85f);
            if (audioSource != null && shovelHitClip != null) audioSource.PlayOneShot(shovelHitClip);

            IDamageable target = hit.collider.GetComponentInParent<IDamageable>();
            if (target != null && !ReferenceEquals(target, GetComponent<PlayerHealth>()))
            {
                target.TakeDamage(shovelDamage, ray.direction);
            }
        }
    }

    private IEnumerator AnimateShovelSwing()
    {
        float half = 0.14f;
        float t = 0f;
        Quaternion windup = shovelRestRotation * Quaternion.Euler(-25f, 15f, -10f);
        Quaternion strike = shovelRestRotation * Quaternion.Euler(55f, -30f, 18f);

        while (t < half * 0.5f)
        {
            t += Time.deltaTime;
            shovelHolder.localRotation = Quaternion.Slerp(shovelRestRotation, windup, t / (half * 0.5f));
            yield return null;
        }

        t = 0f;
        while (t < half)
        {
            t += Time.deltaTime;
            shovelHolder.localRotation = Quaternion.Slerp(windup, strike, t / half);
            yield return null;
        }

        t = 0f;
        while (t < half * 1.4f)
        {
            t += Time.deltaTime;
            shovelHolder.localRotation = Quaternion.Slerp(strike, shovelRestRotation, t / (half * 1.4f));
            yield return null;
        }

        shovelHolder.localRotation = shovelRestRotation;
    }

    private void FireShotgun()
    {
        if (loadedShells <= 0)
        {
            TryStartReload();
            return;
        }

        loadedShells--;
        nextUseTime = Time.time + shotgunFireCooldown;
        noiseEmitter?.EmitActionNoise(shotgunNoiseRadius, 2.0f);
        if (audioSource != null && shotgunFireClip != null) audioSource.PlayOneShot(shotgunFireClip);

        if (shotgunMuzzleLight != null)
        {
            if (muzzleRoutine != null) StopCoroutine(muzzleRoutine);
            muzzleRoutine = StartCoroutine(FlashMuzzleLight());
        }

        if (shotgunHolder != null)
        {
            StartCoroutine(AnimateShotgunRecoil());
        }

        if (playerCamera == null) return;

        // Track pellets per target so a point-blank blast deals heavy Lethal Company damage (~5 max).
        var hitsPerTarget = new System.Collections.Generic.Dictionary<IDamageable, int>();
        var lastDirPerTarget = new System.Collections.Generic.Dictionary<IDamageable, Vector3>();

        for (int i = 0; i < pelletCount; i++)
        {
            Vector3 spreadDir = Quaternion.Euler(
                Random.Range(-spreadAngle, spreadAngle),
                Random.Range(-spreadAngle, spreadAngle),
                0f) * playerCamera.transform.forward;

            if (Physics.Raycast(playerCamera.transform.position, spreadDir, out RaycastHit hit, shotgunRange, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
                IDamageable dmg = hit.collider.GetComponentInParent<IDamageable>();
                if (dmg != null && !ReferenceEquals(dmg, GetComponent<PlayerHealth>()))
                {
                    if (!hitsPerTarget.ContainsKey(dmg)) hitsPerTarget[dmg] = 0;
                    hitsPerTarget[dmg]++;
                    lastDirPerTarget[dmg] = spreadDir;
                }
            }
        }

        foreach (var kvp in hitsPerTarget)
        {
            int damage = Mathf.Clamp(Mathf.CeilToInt(kvp.Value * 0.65f), 1, 5);
            kvp.Key.TakeDamage(damage, lastDirPerTarget[kvp.Key]);
        }
    }

    private void TryStartReload()
    {
        if (isReloading || loadedShells >= 2 || reserveShells <= 0) return;
        StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        isReloading = true;
        if (audioSource != null && shotgunReloadClip != null) audioSource.PlayOneShot(shotgunReloadClip);
        yield return new WaitForSeconds(shotgunReloadTime);

        int needed = 2 - loadedShells;
        int toLoad = Mathf.Min(needed, reserveShells);
        loadedShells += toLoad;
        reserveShells -= toLoad;
        isReloading = false;
    }

    private IEnumerator FlashMuzzleLight()
    {
        shotgunMuzzleLight.enabled = true;
        yield return new WaitForSeconds(0.06f);
        shotgunMuzzleLight.enabled = false;
    }

    private IEnumerator AnimateShotgunRecoil()
    {
        Quaternion kick = shotgunRestRotation * Quaternion.Euler(-18f, 0f, 0f);
        float t = 0f;
        while (t < 0.07f)
        {
            t += Time.deltaTime;
            shotgunHolder.localRotation = Quaternion.Slerp(shotgunRestRotation, kick, t / 0.07f);
            yield return null;
        }
        t = 0f;
        while (t < 0.18f)
        {
            t += Time.deltaTime;
            shotgunHolder.localRotation = Quaternion.Slerp(kick, shotgunRestRotation, t / 0.18f);
            yield return null;
        }
        shotgunHolder.localRotation = shotgunRestRotation;
    }

    private void TryPickupShotgun()
    {
        if (playerCamera == null) return;
        Collider[] hits = Physics.OverlapSphere(transform.position + Vector3.up, pickupRange);
        for (int i = 0; i < hits.Length; i++)
        {
            ShotgunPickup pickup = hits[i].GetComponentInParent<ShotgunPickup>();
            if (pickup != null)
            {
                AcquireShotgun(pickup.loadedShells, pickup.extraShells);
                Destroy(pickup.gameObject);
                return;
            }
        }
    }

    public void AcquireShotgun(int shellsInGun, int extraShells)
    {
        hasShotgun = true;
        loadedShells = Mathf.Clamp(shellsInGun, 0, 2);
        reserveShells += extraShells;
        SelectSlot(WeaponSlot.Shotgun);
    }
}
