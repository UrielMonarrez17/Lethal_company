using System.Collections;
using UnityEngine;

/// <summary>
/// Manages player HP, damage camera punch, Bracken neck-snap drag sequence, and automatic respawn.
/// Zero HUD/UI by design.
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health & Respawn")]
    public int maxHealth = 100;
    public float respawnDelay = 2.0f;
    public Transform spawnPoint;

    [Header("Audio Hook (Optional)")]
    public AudioSource audioSource;
    public AudioClip hurtClip;
    public AudioClip deathClip;

    private PlayerController playerController;
    private CharacterController characterController;
    private int currentHealth;
    private bool isDead;
    private bool isBeingDragged;
    private Transform dragAnchor;
    private Vector3 initialSpawnPosition;
    private Quaternion initialSpawnRotation;
    private Vector3 initialCameraLocalPos;
    private Coroutine respawnCoroutine;
    private float cameraPunchRoll;

    public bool IsDead => isDead;
    public int CurrentHealth => currentHealth;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        characterController = GetComponent<CharacterController>();
        currentHealth = maxHealth;
        initialSpawnPosition = transform.position;
        initialSpawnRotation = transform.rotation;

        if (playerController.playerCamera != null)
        {
            initialCameraLocalPos = playerController.playerCamera.transform.localPosition;
        }
    }

    private void Update()
    {
        if (isBeingDragged && dragAnchor != null)
        {
            transform.position = Vector3.Lerp(transform.position, dragAnchor.position, Time.deltaTime * 12f);
            if (playerController.playerCamera != null)
            {
                playerController.playerCamera.transform.localPosition = Vector3.Lerp(
                    playerController.playerCamera.transform.localPosition,
                    new Vector3(0f, 0.45f, 0f),
                    Time.deltaTime * 8f);
                playerController.playerCamera.transform.localRotation = Quaternion.Slerp(
                    playerController.playerCamera.transform.localRotation,
                    Quaternion.Euler(15f, 0f, 75f),
                    Time.deltaTime * 10f);
            }
        }
        else if (!isDead && Mathf.Abs(cameraPunchRoll) > 0.05f && playerController.playerCamera != null)
        {
            cameraPunchRoll = Mathf.Lerp(cameraPunchRoll, 0f, Time.deltaTime * 8f);
            Vector3 euler = playerController.playerCamera.transform.localEulerAngles;
            playerController.playerCamera.transform.localRotation = Quaternion.Euler(euler.x, 0f, cameraPunchRoll);
        }
    }

    public void TakeDamage(int amount, Vector3 hitDirection)
    {
        if (isDead || amount <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        cameraPunchRoll = Random.value > 0.5f ? 10f : -10f;

        if (audioSource != null && hurtClip != null)
        {
            audioSource.PlayOneShot(hurtClip);
        }

        if (currentHealth <= 0)
        {
            Die(false);
        }
    }

    public void InstantKill()
    {
        if (isDead) return;
        currentHealth = 0;
        Die(false);
    }

    public void BeginBrackenNeckSnapAndDrag(Transform anchor, float maxDragSeconds = 3.5f)
    {
        if (isDead) return;
        currentHealth = 0;
        isDead = true;
        isBeingDragged = true;
        dragAnchor = anchor;

        playerController.SetControlsLocked(true);
        if (characterController != null) characterController.enabled = false;
        if (audioSource != null && deathClip != null) audioSource.PlayOneShot(deathClip);

        if (respawnCoroutine != null) StopCoroutine(respawnCoroutine);
        respawnCoroutine = StartCoroutine(RespawnAfterDrag(maxDragSeconds));
    }

    public void EndBrackenDrag()
    {
        isBeingDragged = false;
        dragAnchor = null;
    }

    private void Die(bool skipAutoRespawn)
    {
        isDead = true;
        playerController.SetControlsLocked(true);

        if (playerController.playerCamera != null)
        {
            playerController.playerCamera.transform.localPosition = new Vector3(0f, 0.35f, 0f);
            playerController.playerCamera.transform.localRotation = Quaternion.Euler(10f, 0f, 65f);
        }

        if (audioSource != null && deathClip != null)
        {
            audioSource.PlayOneShot(deathClip);
        }

        if (!skipAutoRespawn)
        {
            if (respawnCoroutine != null) StopCoroutine(respawnCoroutine);
            respawnCoroutine = StartCoroutine(RespawnAfterDelay(respawnDelay));
        }
    }

    private IEnumerator RespawnAfterDrag(float maxDragSeconds)
    {
        float elapsed = 0f;
        while (isBeingDragged && elapsed < maxDragSeconds)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        isBeingDragged = false;
        dragAnchor = null;
        yield return new WaitForSeconds(0.5f);
        Respawn();
    }

    private IEnumerator RespawnAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Respawn();
    }

    public void Respawn()
    {
        isDead = false;
        isBeingDragged = false;
        dragAnchor = null;
        currentHealth = maxHealth;
        cameraPunchRoll = 0f;

        if (playerController.playerCamera != null)
        {
            playerController.playerCamera.transform.localPosition = initialCameraLocalPos;
            playerController.playerCamera.transform.localRotation = Quaternion.identity;
        }

        Vector3 targetPos = spawnPoint != null ? spawnPoint.position : initialSpawnPosition;
        Quaternion targetRot = spawnPoint != null ? spawnPoint.rotation : initialSpawnRotation;

        playerController.TeleportTo(targetPos, targetRot);
        playerController.SetControlsLocked(false);
        respawnCoroutine = null;
    }
}