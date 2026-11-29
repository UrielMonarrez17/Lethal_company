using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Abstract OOP base controller for all Lethal Company enemies.
/// Manages NavMeshAgent, Animator, AudioSource hook, health/damage, target references,
/// and the active State processed every frame.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public abstract class EnemyController : MonoBehaviour, IDamageable
{
    [Header("References")]
    public Transform player;
    public Camera playerCamera;
    public Transform[] patrolWaypoints;
    public LayerMask obstacleMask = ~0;

    [Header("Stats")]
    public int maxHealth = 4;
    public bool isKillable = true;
    public float eyeHeight = 1.4f;
    public float wanderRadius = 14f;

    [Header("Audio Hook (Optional)")]
    public AudioSource audioSource;

    [Header("Debug (Editor / Console Only)")]
    public bool logStateChanges = false;

    protected NavMeshAgent agent;
    protected Animator animator;
    protected State currentState;
    protected PlayerController playerController;
    protected PlayerHealth playerHealth;
    protected Vector3 spawnPosition;
    protected int currentHealth;
    protected bool isDead;

    private Renderer[] cachedRenderers;
    private int patrolIndex;
    private Coroutine hitFlashRoutine;

    public NavMeshAgent Agent => agent;
    public Animator Animator => animator;
    public Transform Player => player;
    public Camera PlayerCamera => playerCamera;
    public PlayerController PlayerController => playerController;
    public PlayerHealth PlayerHealth => playerHealth;
    public State CurrentState => currentState;
    public int CurrentHealth => currentHealth;
    public bool IsDead => isDead;
    public Vector3 SpawnPosition => spawnPosition;
    public Vector3 EyePosition => transform.position + Vector3.up * eyeHeight;

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (animator != null) animator.applyRootMotion = false;
        cachedRenderers = GetComponentsInChildren<Renderer>(true);
        spawnPosition = transform.position;
        currentHealth = maxHealth;
    }

    protected virtual void Start()
    {
        ResolvePlayerReferences();
        currentState = CreateInitialState();
    }

    protected virtual void Update()
    {
        if (player == null) ResolvePlayerReferences();
        if (currentState == null) return;

        State previous = currentState;
        currentState = currentState.Process();

        if (logStateChanges && currentState != previous)
        {
            Debug.Log($"[{gameObject.name}] State: {previous.name} -> {currentState.name}");
        }
    }

    protected void ResolvePlayerReferences()
    {
        if (player == null)
        {
            playerController = FindAnyObjectByType<PlayerController>();
            if (playerController != null)
            {
                player = playerController.transform;
            }
            else
            {
                GameObject tagged = GameObject.FindWithTag("Player");
                if (tagged != null) player = tagged.transform;
            }
        }

        if (player != null)
        {
            if (playerController == null) playerController = player.GetComponent<PlayerController>();
            if (playerHealth == null) playerHealth = player.GetComponent<PlayerHealth>();
            if (playerCamera == null) playerCamera = player.GetComponentInChildren<Camera>();
        }

        if (playerCamera == null) playerCamera = Camera.main;
    }

    protected abstract State CreateInitialState();

    public void ForceState(State newState)
    {
        if (newState == null) return;
        currentState?.Exit();
        State prev = currentState;
        currentState = newState;
        if (logStateChanges && prev != null)
        {
            Debug.Log($"[{gameObject.name}] Forced State: {prev.name} -> {currentState.name}");
        }
    }

    public virtual void TakeDamage(int amount, Vector3 hitDirection)
    {
        if (isDead || amount <= 0) return;

        if (!isKillable)
        {
            OnImmuneHit(hitDirection);
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - amount);
        TriggerHitFlash();
        OnDamaged(amount, hitDirection);

        if (currentHealth <= 0)
        {
            isDead = true;
            OnDied();
        }
    }

    protected virtual void OnImmuneHit(Vector3 hitDirection) { }
    protected virtual void OnDamaged(int amount, Vector3 hitDirection) { }
    protected virtual void OnDied() { }

    public Vector3 GetPlayerTargetPoint()
    {
        if (playerCamera != null) return playerCamera.transform.position - Vector3.up * 0.25f;
        if (player != null) return player.position + Vector3.up * 1.1f;
        return transform.position;
    }

    public bool IsPlayerAlive()
    {
        return player != null && (playerHealth == null || !playerHealth.IsDead);
    }

    public Bounds GetVisualBounds()
    {
        if (cachedRenderers == null || cachedRenderers.Length == 0)
        {
            return new Bounds(transform.position + Vector3.up * (eyeHeight * 0.5f), new Vector3(0.9f, Mathf.Max(1.4f, eyeHeight + 0.3f), 0.9f));
        }

        bool initialized = false;
        Bounds combined = default;
        for (int i = 0; i < cachedRenderers.Length; i++)
        {
            Renderer r = cachedRenderers[i];
            if (r == null || !r.enabled) continue;
            if (!initialized)
            {
                combined = r.bounds;
                initialized = true;
            }
            else
            {
                combined.Encapsulate(r.bounds);
            }
        }

        if (!initialized)
        {
            return new Bounds(transform.position + Vector3.up * 1.0f, new Vector3(0.9f, 1.8f, 0.9f));
        }

        return combined;
    }

    public Vector3 GetNextPatrolDestination()
    {
        if (patrolWaypoints != null && patrolWaypoints.Length > 0)
        {
            for (int attempts = 0; attempts < patrolWaypoints.Length; attempts++)
            {
                Transform wp = patrolWaypoints[patrolIndex % patrolWaypoints.Length];
                patrolIndex = (patrolIndex + 1) % patrolWaypoints.Length;
                if (wp != null) return wp.position;
            }
        }

        if (EnemySensors.TryGetRandomNavMeshPoint(spawnPosition, wanderRadius, out Vector3 randomPoint))
        {
            return randomPoint;
        }

        return spawnPosition;
    }

    public void FacePosition(Vector3 worldPos, float turnSpeedDegrees)
    {
        Vector3 dir = worldPos - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return;

        Quaternion targetRot = Quaternion.LookRotation(dir.normalized);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, turnSpeedDegrees * Time.deltaTime);
    }

    public void PlayClip(AudioClip clip, float volume = 1f)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }

    private void TriggerHitFlash()
    {
        if (hitFlashRoutine != null) StopCoroutine(hitFlashRoutine);
        hitFlashRoutine = StartCoroutine(HitFlashCoroutine());
    }

    private IEnumerator HitFlashCoroutine()
    {
        if (cachedRenderers == null) yield break;
        var block = new MaterialPropertyBlock();
        Color flashColor = new Color(0.65f, 0.1f, 0.1f, 1f);

        for (int i = 0; i < cachedRenderers.Length; i++)
        {
            if (cachedRenderers[i] == null) continue;
            cachedRenderers[i].GetPropertyBlock(block);
            block.SetColor("_EmissionColor", flashColor);
            cachedRenderers[i].SetPropertyBlock(block);
        }

        yield return new WaitForSeconds(0.12f);

        for (int i = 0; i < cachedRenderers.Length; i++)
        {
            if (cachedRenderers[i] == null) continue;
            cachedRenderers[i].GetPropertyBlock(block);
            block.SetColor("_EmissionColor", Color.black);
            cachedRenderers[i].SetPropertyBlock(block);
        }

        hitFlashRoutine = null;
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * eyeHeight, 0.18f);

        if (patrolWaypoints != null && patrolWaypoints.Length > 0)
        {
            Gizmos.color = Color.yellow;
            for (int i = 0; i < patrolWaypoints.Length; i++)
            {
                if (patrolWaypoints[i] == null) continue;
                Gizmos.DrawSphere(patrolWaypoints[i].position, 0.25f);
                Transform next = patrolWaypoints[(i + 1) % patrolWaypoints.Length];
                if (next != null)
                {
                    Gizmos.DrawLine(patrolWaypoints[i].position, next.position);
                }
            }
        }
    }
}
