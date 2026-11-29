using UnityEngine;

/// <summary>
/// Bracken (Flowerman) OOP FSM Controller.
/// Stealthily stalks players from behind; brief glances force a retreat toward the secluded
/// Bracken Room, while prolonged staring provokes an enraged chase and lethal neck-snap drag.
/// </summary>
public class BrackenController : EnemyController
{
    [Header("Bracken Territory")]
    public Transform brackenRoomPoint;
    public Transform dragAnchor;

    [Header("Bracken Speeds")]
    public float patrolSpeed = 3.0f;
    public float stalkSpeed = 4.1f;
    public float retreatSpeed = 6.2f;
    public float enragedSpeed = 7.4f;
    public float dragSpeed = 4.4f;

    [Header("Bracken Sensing & Provocation")]
    public float stalkDetectionRange = 24f;
    public float killRange = 1.65f;
    public float stareAngleDegrees = 26f;
    public float stareMaxDistance = 26f;
    public float briefGlanceThreshold = 0.25f;
    public float enrageStareDuration = 3.5f;
    public float angerDecayPerSecond = 0.35f;
    public float retreatCooldown = 5.5f;
    public float dragDuration = 3.5f;

    [Header("Bracken Audio Hooks (Optional)")]
    public AudioClip spottedClip;
    public AudioClip enragedClip;
    public AudioClip neckSnapClip;
    public AudioClip deathClip;

    public float AngerTimer { get; set; }
    public float RetreatCooldownTimer { get; set; }

    public Vector3 BrackenRoomPosition => brackenRoomPoint != null ? brackenRoomPoint.position : spawnPosition;

    protected override void Awake()
    {
        maxHealth = 3;
        isKillable = true;
        eyeHeight = 1.9f;
        base.Awake();

        if (dragAnchor == null)
        {
            GameObject anchorObj = new GameObject("DragAnchor");
            anchorObj.transform.SetParent(transform, false);
            anchorObj.transform.localPosition = new Vector3(0f, 0.9f, 0.8f);
            dragAnchor = anchorObj.transform;
        }
    }

    protected override void Update()
    {
        if (RetreatCooldownTimer > 0f)
        {
            RetreatCooldownTimer = Mathf.Max(0f, RetreatCooldownTimer - Time.deltaTime);
        }

        base.Update();
    }

    protected override State CreateInitialState()
    {
        return new BrackenPatrolState(this);
    }

    public bool IsPlayerLookingAtMe()
    {
        if (!IsPlayerAlive() || playerCamera == null) return false;
        return EnemySensors.IsPlayerStaringDirectlyAt(
            playerCamera,
            EyePosition,
            stareAngleDegrees,
            stareMaxDistance,
            obstacleMask,
            transform,
            player);
    }

    public bool IsInPlayerPeripheralView()
    {
        if (!IsPlayerAlive() || playerCamera == null) return false;
        return EnemySensors.IsInCameraViewWithLOS(
            playerCamera,
            GetVisualBounds(),
            stareMaxDistance,
            obstacleMask,
            transform,
            player);
    }

    protected override void OnDamaged(int amount, Vector3 hitDirection)
    {
        if (isDead) return;
        AngerTimer = enrageStareDuration;
        if (currentState == null || (currentState.name != State.STATE.ENRAGED && currentState.name != State.STATE.KILL_DRAG))
        {
            ForceState(new BrackenEnragedState(this));
        }
    }

    protected override void OnDied()
    {
        playerHealth?.EndBrackenDrag();
        PlayClip(deathClip);
        ForceState(new BrackenDeadState(this));
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        Gizmos.color = new Color(0.7f, 0.1f, 0.2f, 0.6f);
        Gizmos.DrawWireSphere(transform.position, stalkDetectionRange);
        if (brackenRoomPoint != null)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(brackenRoomPoint.position, 1.0f);
            Gizmos.DrawLine(transform.position, brackenRoomPoint.position);
        }
    }
}

// EOF
