using UnityEngine;

/// <summary>
/// Eyeless Dog OOP FSM Controller.
/// Completely blind outdoor predator that hunts strictly via NoiseSystem events.
/// Tracks a suspicion meter from footsteps/sprinting/shouting/gunfire, investigates sounds,
/// and roars into a high-speed lethal lunge once provoked.
/// </summary>
public class EyelessDogController : EnemyController
{
    [Header("Eyeless Dog Hearing (100% Blind)")]
    public float hearingRangeMultiplier = 1.2f;
    public float maxHearingRange = 36f;
    public float suspicionDecayPerSecond = 0.18f;
    public float lungeSuspicionThreshold = 1.0f;
    public float bodyBumpRadius = 1.35f;

    [Header("Eyeless Dog Movement & Attack")]
    public float patrolSpeed = 2.9f;
    public float investigateSpeed = 4.9f;
    public float lungeSpeed = 11.4f;
    public float lungeTelegraphDuration = 0.42f;
    public float lungeMaxDuration = 2.2f;
    public float recoverDuration = 1.45f;
    public float biteRange = 1.95f;

    [Header("Eyeless Dog Audio Hooks (Optional)")]
    public AudioClip growlClip;
    public AudioClip roarClip;
    public AudioClip biteClip;
    public AudioClip deathClip;

    public float Suspicion { get; set; }
    public Vector3 LastHeardPosition { get; set; }
    public bool HasNewNoise { get; set; }
    public float LastNoiseTime { get; set; }

    protected override void Awake()
    {
        maxHealth = 12;
        isKillable = true;
        eyeHeight = 1.1f;
        base.Awake();
    }

    private void OnEnable()
    {
        NoiseSystem.OnNoiseEmitted += HandleNoiseHeard;
    }

    private void OnDisable()
    {
        NoiseSystem.OnNoiseEmitted -= HandleNoiseHeard;
    }

    protected override State CreateInitialState()
    {
        return new EyelessDogPatrolState(this);
    }

    private void HandleNoiseHeard(NoiseSystem.NoiseEvent evt)
    {
        if (isDead) return;
        if (evt.Source == gameObject) return;

        float effectiveRange = Mathf.Min(evt.Radius * hearingRangeMultiplier, maxHearingRange);
        float dist = Vector3.Distance(transform.position, evt.Position);
        if (dist > effectiveRange) return;

        float proximityFactor = 1f - Mathf.Clamp01(dist / Mathf.Max(0.1f, effectiveRange));
        float addedSuspicion = evt.Loudness * Mathf.Lerp(0.45f, 1.45f, proximityFactor);

        Suspicion = Mathf.Clamp(Suspicion + addedSuspicion, 0f, lungeSuspicionThreshold * 1.6f);
        LastHeardPosition = evt.Position;
        HasNewNoise = true;
        LastNoiseTime = Time.time;
    }

    public bool IsPlayerTouchingBody()
    {
        if (!IsPlayerAlive()) return false;
        return Vector3.Distance(transform.position, player.position) <= bodyBumpRadius;
    }

    protected override void OnDamaged(int amount, Vector3 hitDirection)
    {
        if (isDead) return;
        Suspicion = lungeSuspicionThreshold * 1.25f;
        if (player != null)
        {
            LastHeardPosition = player.position;
            HasNewNoise = true;
            LastNoiseTime = Time.time;
        }

        if (currentState == null || currentState.name != State.STATE.LUNGE)
        {
            ForceState(new EyelessDogLungeState(this));
        }
    }

    protected override void OnDied()
    {
        PlayClip(deathClip);
        ForceState(new EyelessDogDeadState(this));
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        Gizmos.color = new Color(1f, 0.55f, 0.1f, 0.5f);
        Gizmos.DrawWireSphere(transform.position, maxHearingRange);
        if (LastNoiseTime > 0f)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(LastHeardPosition, 0.6f);
        }
    }
}
