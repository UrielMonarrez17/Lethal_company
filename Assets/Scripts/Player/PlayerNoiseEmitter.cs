using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Emits deterministic simulated game sounds into NoiseSystem for the Eyeless Dog:
/// - Crouching = completely silent
/// - Walking = quiet short-range footsteps
/// - Sprinting = loud long-range footsteps
/// - Pressing V = loud Shout pulse
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class PlayerNoiseEmitter : MonoBehaviour
{
    [Header("Footstep Noise")]
    public float walkStepInterval = 0.55f;
    public float walkNoiseRadius = 5.5f;
    public float walkNoiseLoudness = 0.35f;

    public float sprintStepInterval = 0.32f;
    public float sprintNoiseRadius = 17f;
    public float sprintNoiseLoudness = 1.0f;

    [Header("Shout Key (V)")]
    public float shoutCooldown = 0.75f;
    public float shoutNoiseRadius = 26f;
    public float shoutNoiseLoudness = 1.6f;

    [Header("Audio Hook (Optional)")]
    public AudioSource audioSource;
    public AudioClip shoutClip;

    private PlayerController playerController;
    private float stepTimer;
    private float nextShoutTime;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    private void Update()
    {
        if (playerController == null || playerController.IsControlsLocked) return;

        HandleFootstepNoise();
        HandleShoutInput();
    }

    private void HandleFootstepNoise()
    {
        if (!playerController.IsGrounded || !playerController.IsMoving || playerController.IsCrouching)
        {
            stepTimer = 0f;
            return;
        }

        float interval = playerController.IsSprinting ? sprintStepInterval : walkStepInterval;
        stepTimer += Time.deltaTime;
        if (stepTimer >= interval)
        {
            stepTimer = 0f;
            float radius = playerController.IsSprinting ? sprintNoiseRadius : walkNoiseRadius;
            float loudness = playerController.IsSprinting ? sprintNoiseLoudness : walkNoiseLoudness;
            NoiseSystem.EmitNoise(transform.position, radius, loudness, gameObject);
        }
    }

    private void HandleShoutInput()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null && kb.vKey.wasPressedThisFrame && Time.time >= nextShoutTime)
        {
            nextShoutTime = Time.time + shoutCooldown;
            NoiseSystem.EmitNoise(transform.position, shoutNoiseRadius, shoutNoiseLoudness, gameObject);
            if (audioSource != null && shoutClip != null)
            {
                audioSource.PlayOneShot(shoutClip);
            }
        }
    }

    public void EmitActionNoise(float radius, float loudness)
    {
        NoiseSystem.EmitNoise(transform.position, radius, loudness, gameObject);
    }
}
