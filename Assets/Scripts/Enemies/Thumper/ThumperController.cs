using UnityEngine;

/// <summary>
/// Thumper (Crawler / Halfling) OOP FSM Controller.
/// Completely DEAF (ignores NoiseSystem) with wide forward vision and straight-line momentum:
/// accelerates dramatically down straight corridors, but slows & struggles around sharp 90-degree corners.
/// </summary>
public class ThumperController : EnemyController
{
    [Header("Thumper Vision (100% Deaf)")]
    public float visionRange = 22f;
    public float visionHalfFov = 70f;
    public float loseSightTimeout = 4.5f;

    [Header("Thumper Momentum Movement")]
    public float patrolSpeed = 2.8f;
    public float minChargeSpeed = 3.2f;
    public float maxChargeSpeed = 11.4f;
    public float straightAcceleration = 4.2f;
    public float turnDeceleration = 12.5f;
    public float patrolAngularSpeed = 300f;
    public float chargeAngularSpeed = 115f;

    [Header("Thumper Bite Attack")]
    public float biteRange = 1.75f;
    public int biteDamage = 35;
    public float biteCooldown = 0.85f;

    [Header("Thumper Audio Hooks (Optional)")]
    public AudioClip roarClip;
    public AudioClip biteClip;
    public AudioClip hurtClip;
    public AudioClip deathClip;

    public float CurrentChargeSpeed { get; set; }

    protected override void Awake()
    {
        maxHealth = 4;
        isKillable = true;
        eyeHeight = 0.85f;
        base.Awake();
    }

    protected override State CreateInitialState()
    {
        return new ThumperPatrolState(this);
    }

    public bool CanSeePlayerThumper()
    {
        if (!IsPlayerAlive()) return false;
        return EnemySensors.CanSeeTarget(
            EyePosition,
            transform.forward,
            GetPlayerTargetPoint(),
            visionRange,
            visionHalfFov,
            obstacleMask,
            transform,
            player);
    }

    protected override void OnDamaged(int amount, Vector3 hitDirection)
    {
        if (isDead) return;
        PlayClip(hurtClip);
        // Brief speed stagger when hit by shovel
        CurrentChargeSpeed = Mathf.Max(minChargeSpeed, CurrentChargeSpeed * 0.6f);

        if (currentState == null || currentState.name == State.STATE.PATROL)
        {
            ForceState(new ThumperChargeState(this));
        }
    }

    protected override void OnDied()
    {
        PlayClip(deathClip);
        ForceState(new ThumperDeadState(this));
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        Gizmos.color = new Color(0.9f, 0.25f, 0.1f, 0.7f);
        Vector3 leftDir = Quaternion.Euler(0f, -visionHalfFov, 0f) * transform.forward;
        Vector3 rightDir = Quaternion.Euler(0f, visionHalfFov, 0f) * transform.forward;
        Gizmos.DrawLine(EyePosition, EyePosition + leftDir * visionRange);
        Gizmos.DrawLine(EyePosition, EyePosition + rightDir * visionRange);
    }
}
