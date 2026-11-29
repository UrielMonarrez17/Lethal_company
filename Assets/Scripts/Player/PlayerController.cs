using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Minimal first-person player controller (no HUD) for testing all 5 Lethal Company enemies.
/// Controls: WASD move, Mouse look, Shift sprint (with stamina), C crouch (stealth), Space jump, Esc toggle cursor.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4.3f;
    public float sprintSpeed = 7.4f;
    public float crouchSpeed = 2.1f;
    public float jumpHeight = 1.25f;
    public float gravity = -20f;

    [Header("Crouch")]
    public float standingHeight = 1.8f;
    public float crouchHeight = 1.05f;
    public float standingCameraY = 1.62f;
    public float crouchCameraY = 0.92f;
    public float crouchLerpSpeed = 10f;

    [Header("Stamina (Internal, No HUD)")]
    public float maxStamina = 100f;
    public float staminaDrainPerSec = 26f;
    public float staminaRegenPerSec = 18f;
    public float exhaustionThreshold = 15f;

    [Header("Look")]
    public Camera playerCamera;
    public float mouseSensitivity = 0.14f;

    private CharacterController controller;
    private float verticalVelocity;
    private float pitch;
    private float currentStamina;
    private bool isExhausted;
    private bool isCrouching;
    private bool isSprinting;
    private bool controlsLocked;
    private Vector3 knockbackVelocity;
    private Vector3 lastPosition;

    public float HorizontalSpeed { get; private set; }
    public float LookDeltaMagnitude { get; private set; }
    public bool IsMoving => HorizontalSpeed > 0.15f;
    public bool IsSprinting => isSprinting;
    public bool IsCrouching => isCrouching;
    public bool IsGrounded => controller != null && controller.isGrounded;
    public bool IsControlsLocked => controlsLocked;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>();
        currentStamina = maxStamina;
        lastPosition = transform.position;
    }

    private void Start()
    {
        LockCursor(true);
    }

    private void Update()
    {
        HandleCursorToggle();

        if (controlsLocked)
        {
            HorizontalSpeed = 0f;
            LookDeltaMagnitude = 0f;
            isSprinting = false;
            return;
        }

        HandleLook();
        HandleMovement();
    }

    private void HandleCursorToggle()
    {
        Keyboard kb = Keyboard.current;
        Mouse mouse = Mouse.current;

        if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            LockCursor(Cursor.lockState != CursorLockMode.Locked);
        }
        else if (mouse != null && mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked && !controlsLocked)
        {
            LockCursor(true);
        }
    }

    public void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    private void HandleLook()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || Cursor.lockState != CursorLockMode.Locked)
        {
            LookDeltaMagnitude = 0f;
            return;
        }

        Vector2 delta = mouse.delta.ReadValue() * mouseSensitivity;
        LookDeltaMagnitude = delta.magnitude;

        transform.Rotate(Vector3.up * delta.x);
        pitch = Mathf.Clamp(pitch - delta.y, -85f, 85f);

        if (playerCamera != null)
        {
            Vector3 localEuler = playerCamera.transform.localEulerAngles;
            playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, localEuler.z);
        }
    }

    private void HandleMovement()
    {
        Keyboard kb = Keyboard.current;
        Vector2 moveInput = Vector2.zero;
        bool wantSprint = false;
        bool wantJump = false;

        if (kb != null)
        {
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) moveInput.y += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) moveInput.y -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInput.x += 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveInput.x -= 1f;
            if (moveInput.sqrMagnitude > 1f) moveInput.Normalize();

            if (kb.cKey.wasPressedThisFrame || kb.leftCtrlKey.wasPressedThisFrame)
            {
                isCrouching = !isCrouching;
            }

            wantSprint = kb.leftShiftKey.isPressed && moveInput.y > 0.1f && !isCrouching;
            wantJump = kb.spaceKey.wasPressedThisFrame;
        }

        // Stamina
        if (wantSprint && !isExhausted && currentStamina > 0f)
        {
            isSprinting = true;
            currentStamina = Mathf.Max(0f, currentStamina - staminaDrainPerSec * Time.deltaTime);
            if (currentStamina <= 0f) isExhausted = true;
        }
        else
        {
            isSprinting = false;
            currentStamina = Mathf.Min(maxStamina, currentStamina + staminaRegenPerSec * Time.deltaTime);
            if (isExhausted && currentStamina >= exhaustionThreshold) isExhausted = false;
        }

        // Smooth crouch collider & camera height
        float targetHeight = isCrouching ? crouchHeight : standingHeight;
        controller.height = Mathf.Lerp(controller.height, targetHeight, Time.deltaTime * crouchLerpSpeed);
        controller.center = new Vector3(0f, controller.height * 0.5f, 0f);

        if (playerCamera != null)
        {
            Vector3 camLocal = playerCamera.transform.localPosition;
            float targetCamY = isCrouching ? crouchCameraY : standingCameraY;
            camLocal.y = Mathf.Lerp(camLocal.y, targetCamY, Time.deltaTime * crouchLerpSpeed);
            playerCamera.transform.localPosition = camLocal;
        }

        float speed = isCrouching ? crouchSpeed : (isSprinting ? sprintSpeed : walkSpeed);
        Vector3 moveWorld = (transform.right * moveInput.x + transform.forward * moveInput.y) * speed;

        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (wantJump && controller.isGrounded)
        {
            isCrouching = false;
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 totalMotion = moveWorld + knockbackVelocity + Vector3.up * verticalVelocity;
        controller.Move(totalMotion * Time.deltaTime);

        knockbackVelocity = Vector3.Lerp(knockbackVelocity, Vector3.zero, Time.deltaTime * 6f);

        Vector3 horizontalDelta = transform.position - lastPosition;
        horizontalDelta.y = 0f;
        HorizontalSpeed = Time.deltaTime > 0f ? horizontalDelta.magnitude / Time.deltaTime : 0f;
        lastPosition = transform.position;
    }

    public void AddKnockback(Vector3 impulse)
    {
        knockbackVelocity += impulse;
    }

    public void SetControlsLocked(bool locked)
    {
        controlsLocked = locked;
    }

    public void TeleportTo(Vector3 position, Quaternion rotation)
    {
        controller.enabled = false;
        transform.SetPositionAndRotation(position, rotation);
        controller.enabled = true;

        verticalVelocity = 0f;
        knockbackVelocity = Vector3.zero;
        isCrouching = false;
        isSprinting = false;
        currentStamina = maxStamina;
        isExhausted = false;
        pitch = 0f;
        lastPosition = position;

        if (playerCamera != null)
        {
            playerCamera.transform.localPosition = new Vector3(0f, standingCameraY, 0f);
            playerCamera.transform.localRotation = Quaternion.identity;
        }
    }
}
