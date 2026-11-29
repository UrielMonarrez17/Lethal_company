using System.Collections;
using UnityEngine;

/// <summary>
/// Nutcracker OOP FSM Controller.
/// Patrols hallways carrying a double-barrel shotgun, pauses to Scan 360° detecting ONLY
/// moving players (standing still fools it!), fires 2 shotgun shells (or melee-kicks point-blank),
/// pauses stationary to Reload (vulnerable window), and drops its usable Shotgun on death.
/// </summary>
public class NutcrackerController : EnemyController
{
    [Header("Nutcracker Patrol & Scan")]
    public float patrolSpeed = 2.6f;
    public float chaseSpeed = 4.1f;
    public float scanInterval = 6.5f;
    public float scanDuration = 4.5f;
    public float scanVisionRange = 22f;
    public float scanHalfFov = 55f;
    public float motionSpeedThreshold = 0.16f;
    public float motionLookThreshold = 2.0f;

    [Header("Nutcracker Combat")]
    public int maxShells = 2;
    public float fireRange = 16f;
    public float aimWindupDuration = 0.78f;
    public float postShotCooldown = 0.55f;
    public float loseTargetTimeout = 4.0f;
    public float shotgunSpreadAngle = 7.5f;
    public int shotgunPellets = 6;
    public float reloadDuration = 2.6f;

    [Header("Nutcracker Melee Kick")]
    public float kickRange = 1.9f;
    public int kickDamage = 50;
    public float kickKnockback = 9.5f;
    public float kickDuration = 0.85f;

    [Header("Nutcracker Shotgun & Muzzle")]
    public GameObject shotgunPickupPrefab;
    public Transform muzzlePoint;
    public Light muzzleFlashLight;

    [Header("Nutcracker Audio Hooks (Optional)")]
    public AudioClip scanOpenClip;
    public AudioClip spotTargetClip;
    public AudioClip shotgunFireClip;
    public AudioClip reloadClip;
    public AudioClip kickClip;
    public AudioClip deathClip;

    public int ShellsLoaded { get; set; }
    public Vector3 LastKnownPlayerPos { get; set; }

    private Coroutine muzzleRoutine;
    private bool shotgunDropped;

    protected override void Awake()
    {
        maxHealth = 5;
        isKillable = true;
        eyeHeight = 1.65f;
        ShellsLoaded = maxShells;
        base.Awake();

        if (muzzlePoint == null)
        {
            GameObject mp = new GameObject("MuzzlePoint");
            mp.transform.SetParent(transform, false);
            mp.transform.localPosition = new Vector3(0.25f, 1.35f, 0.9f);
            muzzlePoint = mp.transform;
        }

        if (muzzleFlashLight != null) muzzleFlashLight.enabled = false;
    }

    protected override State CreateInitialState()
    {
        return new NutcrackerPatrolState(this);
    }

    /// <summary>
    /// Motion-sensing eye check during Scan: ignores completely still players!
    /// </summary>
    public bool CanSeeMovingPlayer()
    {
        if (!CanSeePlayerAny()) return false;
        if (playerController == null) return true;

        bool isMovingBody = playerController.HorizontalSpeed > motionSpeedThreshold;
        bool isTurningFast = playerController.LookDeltaMagnitude > motionLookThreshold;
        return isMovingBody || isTurningFast;
    }

    public bool CanSeePlayerAny()
    {
        if (!IsPlayerAlive()) return false;
        return EnemySensors.CanSeeTarget(
            EyePosition,
            transform.forward,
            GetPlayerTargetPoint(),
            scanVisionRange,
            scanHalfFov,
            obstacleMask,
            transform,
            player);
    }

    public bool HasDirectLineOfSightToPlayer()
    {
        if (!IsPlayerAlive()) return false;
        return EnemySensors.HasLineOfSight(
            muzzlePoint.position,
            GetPlayerTargetPoint(),
            obstacleMask,
            transform,
            player);
    }

    public void FireShotgunAtPlayer()
    {
        if (ShellsLoaded <= 0) return;
        ShellsLoaded--;

        PlayClip(shotgunFireClip);
        NoiseSystem.EmitNoise(muzzlePoint.position, 35f, 2.0f, gameObject);

        if (muzzleFlashLight != null)
        {
            if (muzzleRoutine != null) StopCoroutine(muzzleRoutine);
            muzzleRoutine = StartCoroutine(FlashMuzzle());
        }

        if (!IsPlayerAlive()) return;

        Vector3 aimOrigin = muzzlePoint.position;
        Vector3 aimDir = (GetPlayerTargetPoint() - aimOrigin).normalized;
        int pelletsHit = 0;
        float closestDist = fireRange;

        for (int i = 0; i < shotgunPellets; i++)
        {
            Vector3 spreadDir = Quaternion.Euler(
                Random.Range(-shotgunSpreadAngle, shotgunSpreadAngle),
                Random.Range(-shotgunSpreadAngle, shotgunSpreadAngle),
                0f) * aimDir;

            if (Physics.Raycast(aimOrigin, spreadDir, out RaycastHit hit, fireRange + 2f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
                if (hit.transform == player || hit.transform.IsChildOf(player))
                {
                    pelletsHit++;
                    if (hit.distance < closestDist) closestDist = hit.distance;
                }
            }
        }

        if (pelletsHit > 0 && playerHealth != null)
        {
            // Lethal Company style: devastating up close (up to 100), forgiving at long range.
            float rangeFactor = Mathf.Lerp(1.0f, 0.32f, Mathf.Clamp01(closestDist / fireRange));
            int totalDamage = Mathf.Clamp(Mathf.RoundToInt(pelletsHit * 22f * rangeFactor), 18, 100);
            playerHealth.TakeDamage(totalDamage, aimDir);
        }
    }

    private IEnumerator FlashMuzzle()
    {
        muzzleFlashLight.enabled = true;
        yield return new WaitForSeconds(0.08f);
        muzzleFlashLight.enabled = false;
    }

    public void DropShotgunPickup()
    {
        if (shotgunDropped) return;
        shotgunDropped = true;

        Vector3 dropPos = transform.position + transform.forward * 0.6f + Vector3.up * 0.45f;
        GameObject spawned;
        if (shotgunPickupPrefab != null)
        {
            spawned = Instantiate(shotgunPickupPrefab, dropPos, transform.rotation);
        }
        else
        {
            spawned = GameObject.CreatePrimitive(PrimitiveType.Cube);
            spawned.name = "NutcrackerShotgun_Pickup";
            spawned.transform.SetPositionAndRotation(dropPos, transform.rotation);
            spawned.transform.localScale = new Vector3(0.14f, 0.16f, 0.95f);
        }

        ShotgunPickup pickup = spawned.GetComponent<ShotgunPickup>();
        if (pickup == null) pickup = spawned.AddComponent<ShotgunPickup>();
        pickup.loadedShells = Mathf.Max(1, ShellsLoaded);
        pickup.extraShells = 4;
    }

    protected override void OnDamaged(int amount, Vector3 hitDirection)
    {
        if (isDead) return;
        if (player != null) LastKnownPlayerPos = player.position;

        // Staying vulnerable during Reload is the signature Lethal Company Nutcracker counterplay!
        if (currentState != null && currentState.name == State.STATE.RELOAD)
        {
            return;
        }

        if (currentState == null || currentState.name == State.STATE.PATROL || currentState.name == State.STATE.SCAN)
        {
            PlayClip(spotTargetClip);
            ForceState(new NutcrackerAimFireState(this));
        }
    }

    protected override void OnDied()
    {
        PlayClip(deathClip);
        DropShotgunPickup();
        ForceState(new NutcrackerDeadState(this));
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        Gizmos.color = new Color(0.85f, 0.15f, 0.15f, 0.65f);
        Vector3 leftDir = Quaternion.Euler(0f, -scanHalfFov, 0f) * transform.forward;
        Vector3 rightDir = Quaternion.Euler(0f, scanHalfFov, 0f) * transform.forward;
        Gizmos.DrawLine(EyePosition, EyePosition + leftDir * scanVisionRange);
        Gizmos.DrawLine(EyePosition, EyePosition + rightDir * scanVisionRange);
    }
}
