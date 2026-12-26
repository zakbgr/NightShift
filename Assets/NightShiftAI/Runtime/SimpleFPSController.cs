using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// First-person player movement, smooth mouse look, head-bob, footsteps, and flashlight toggle.
/// Uses the Unity Input System so it works cleanly with Active Input Handling set to Input System.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class SimpleFPSController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 3.2f;
    public float runSpeed = 5.4f;
    public float mouseSensitivity = 2.0f;
    public float gravity = -18f;

    [Header("References")]
    public Transform cameraPivot;
    public Light flashlight;

    [Header("Audio & Head Bob")]
    public AudioSource audioSource;
    public AudioClip footstepClip;
    public AudioClip flashlightClickClip;
    public float walkStepInterval = 0.52f;
    public float runStepInterval = 0.34f;
    public float bobAmplitude = 0.035f;

    private CharacterController controller;
    private float pitch;
    private float verticalVelocity;
    private float stepTimer;
    private float bobTimer;
    private Vector3 baseCamLocalPos;

    public bool IsRunning { get; private set; }
    public bool IsFlashlightOn => flashlight != null && flashlight.enabled;
    public Transform FlashlightTransform => flashlight != null ? flashlight.transform : cameraPivot;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraPivot == null && Camera.main != null)
            cameraPivot = Camera.main.transform;

        if (cameraPivot != null)
            baseCamLocalPos = cameraPivot.localPosition;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (NightShiftGameManager.Instance != null && NightShiftGameManager.Instance.IsGameplayBlocked)
            return;

        HandleLook();
        HandleMovement();
        HandleFlashlight();
    }

    private void HandleLook()
    {
        if (Mouse.current == null) return;

        Vector2 delta = Mouse.current.delta.ReadValue();
        float sens = mouseSensitivity * GameSettings.MouseSensitivity * 0.12f;

        transform.Rotate(Vector3.up * (delta.x * sens));
        pitch = Mathf.Clamp(pitch - delta.y * sens, -80f, 80f);

        if (cameraPivot != null)
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void HandleMovement()
    {
        float x = 0f;
        float z = 0f;
        bool shiftHeld = false;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) z -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) z += 1f;
            shiftHeld = Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed;
        }

        Vector3 move = (transform.right * x + transform.forward * z).normalized;
        IsRunning = shiftHeld && move.sqrMagnitude > 0.01f;
        float speed = IsRunning ? runSpeed : walkSpeed;

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;
        Vector3 velocity = move * speed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        UpdateFootstepsAndBob(move.sqrMagnitude > 0.01f && controller.isGrounded);
    }

    private void UpdateFootstepsAndBob(bool isMovingOnGround)
    {
        if (!isMovingOnGround)
        {
            stepTimer = 0.15f;
            if (cameraPivot != null)
            {
                cameraPivot.localPosition = Vector3.Lerp(
                    cameraPivot.localPosition, baseCamLocalPos, Time.deltaTime * 8f);
            }
            return;
        }

        float interval = IsRunning ? runStepInterval : walkStepInterval;
        stepTimer -= Time.deltaTime;
        if (stepTimer <= 0f)
        {
            stepTimer = interval;
            if (audioSource != null && footstepClip != null)
            {
                audioSource.pitch = Random.Range(0.92f, 1.08f);
                audioSource.PlayOneShot(footstepClip, IsRunning ? 0.55f : 0.35f);
            }
        }

        if (cameraPivot != null)
        {
            bobTimer += Time.deltaTime * (IsRunning ? 12f : 8f);
            float offsetY = Mathf.Sin(bobTimer) * bobAmplitude * (IsRunning ? 1.35f : 1f);
            cameraPivot.localPosition = baseCamLocalPos + new Vector3(0f, offsetY, 0f);
        }
    }

    private void HandleFlashlight()
    {
        if (flashlight == null || Keyboard.current == null) return;

        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            flashlight.enabled = !flashlight.enabled;
            if (audioSource != null && flashlightClickClip != null)
            {
                audioSource.pitch = 1f;
                audioSource.PlayOneShot(flashlightClickClip, 0.7f);
            }
        }
    }
}
