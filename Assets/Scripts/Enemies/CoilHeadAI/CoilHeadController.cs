using UnityEngine;

/// <summary>
/// Coil-Head (Spring Man) OOP FSM Controller.
/// Unkillable indoor horror: sprints rapidly when outside player's sight,
/// and freezes instantaneously (motion + animation) whenever inside the player's camera view with clear LOS.
/// </summary>
public class CoilHeadController : EnemyController
{
    [Header("Coil-Head Movement")]
    public float patrolSpeed = 3.2f;
    public float pursueSpeed = 11.2f;
    public float detectionRange = 26f;
    public float observationMaxRange = 36f;
    public float unfreezeDelay = 0.08f;

    [Header("Coil-Head Attack")]
    public float attackRange = 1.65f;
    public int attackDamage = 45;
    public float attackInterval = 0.45f;

    [Header("Coil-Head Audio Hooks (Optional)")]
    public AudioClip freezeSpringClip;
    public AudioClip attackClip;
    public AudioClip immuneHitClip;

    protected override void Awake()
    {
        maxHealth = 9999;
        isKillable = false; // Unkillable in Lethal Company
        eyeHeight = 1.6f;
        base.Awake();

        if (agent != null)
        {
            agent.acceleration = 80f;
            agent.angularSpeed = 720f;
        }
    }

    protected override State CreateInitialState()
    {
        return new CoilHeadPatrolState(this);
    }

    public bool IsObservedByPlayer()
    {
        if (!IsPlayerAlive() || playerCamera == null) return false;
        return EnemySensors.IsInCameraViewWithLOS(
            playerCamera,
            GetVisualBounds(),
            observationMaxRange,
            obstacleMask,
            transform,
            player);
    }

    protected override void OnImmuneHit(Vector3 hitDirection)
    {
        PlayClip(immuneHitClip);
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}

// EOF
