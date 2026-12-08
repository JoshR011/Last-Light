/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-10-07
 * Date Last Updated: 2026-12-07
 * Summary: Handles Rigidbody movement, grounded jumping, and first-person camera look.
 */

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class PlayerMovement : MonoBehaviour
{
    internal static event Action<Vector3> WalkingFootstepPlayed;

    [Header("Movement")]
    public float speed;
    [Min(0f)]
    public float horizontalDrag = 2f;
    [Min(0f)]
    public float groundBrakingDeceleration = 80f;

    [Header("Horizontal Look")]
    public float rotationSpeed;

    [Header("Jumping")]
    public float jumpForce = 5f;
    [Min(0f)]
    public float jumpBufferSeconds = 0.15f;
    [Min(0f)]
    public float coyoteTimeSeconds = 0.1f;

    [Header("Vertical Look")]
    public Transform cameraTransform;
    public float verticalLookSpeed;

    [Header("Footstep Audio")]
    public AudioSource footstepSound;
    public AudioClip grassWalk;
    public AudioClip grassJump;
    public AudioClip grassLand;
    public AudioClip woodWalk;
    public AudioClip woodJump;
    public AudioClip woodLand;

    private const float MaximumPitchDegrees = 80f;
    private const float MinimumGroundNormalY = 0.5f;
    internal const int MinMouseSensitivity = 25;
    internal const int MaxMouseSensitivity = 200;
    private const string MouseSensitivityPreference = "MouseSensitivityPercent";
    // Keep the existing sensitivity tuning at its 60 FPS reference while using degrees per pixel.
    private const float PointerSensitivityScale = 1f / 60f;
    private readonly HashSet<Collider> groundContacts = new HashSet<Collider>();
    private Vector2 movementForce;
    private Vector2 lookInput;
    private bool lookInputIsDelta;
    private float pendingYawDegrees;
    private float cameraPitchDegrees;
    private bool jumpRequested;
    private float jumpBufferExpiresAt = float.NegativeInfinity;
    private float lastGroundedTime = float.NegativeInfinity;
    private bool waitingForGroundSeparation;
    private Rigidbody playerRigidbody;
    private Collider playerCollider;
    private PlayerInput playerInput;
    private PhysicMaterial movementMaterial;
    private PlayerCrouchSlide crouchSlide;
    private MovingParkourPlatform groundPlatform;
    internal Vector3 PlatformHorizontalVelocity { get; private set; }
    private float stepTimer;
    private bool wasWading;
    private AudioSource waterStepSound;
    private bool waitingForJumpLanding;
    private bool jumpClearedGround;
    internal int MouseSensitivityPercent { get; private set; }

    private void Awake()
    {
        MouseSensitivityPercent = Mathf.Clamp(PlayerPrefs.GetInt(MouseSensitivityPreference, 100),
            MinMouseSensitivity, MaxMouseSensitivity);

        // Locking the pointer lets mouse-look continue when the mouse reaches the screen edge.
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        // Cache these components once because movement and ground checks reuse them throughout play.
        playerRigidbody = GetComponent<Rigidbody>();
        playerCollider = GetComponent<Collider>();
        playerInput = GetComponent<PlayerInput>();
        crouchSlide = GetComponent<PlayerCrouchSlide>();
        ConfigureMovementPhysics();
    }

    private void ConfigureMovementPhysics()
    {
        // Wall friction can counter gravity while movement pushes the capsule into a wall.
        // Use a private material so every player instance slides without changing world materials.
        movementMaterial = new PhysicMaterial("Player Movement")
        {
            staticFriction = 0f,
            dynamicFriction = 0f,
            frictionCombine = PhysicMaterialCombine.Minimum,
            bounciness = 0f,
            bounceCombine = PhysicMaterialCombine.Minimum
        };
        playerCollider.sharedMaterial = movementMaterial;

        // Apply drag horizontally ourselves so it cannot slow the player's fall.
        playerRigidbody.drag = 0f;

        // Contacts cannot turn the body; mouse look explicitly controls its rotation.
        playerRigidbody.constraints |= RigidbodyConstraints.FreezeRotation;
    }

    public void OnMove(InputValue value)
    {
        // Retain the input between callbacks so holding a direction continues to apply movement.
        movementForce = value.Get<Vector2>() * speed;
    }

    public void OnLook(InputValue value)
    {
        if (!isActiveAndEnabled) return;

        // Pointer deltas already contain all motion reported in the current input update.
        lookInput = value.Get<Vector2>();
        InputControl lookControl = playerInput?.actions?.FindAction("Player/Look")?.activeControl;
        lookInputIsDelta = lookControl is DeltaControl;
        if (lookControl?.device is Mouse)
        {
            lookInput *= MouseSensitivityPercent / 100f;
        }
    }

    internal void SetMouseSensitivity(int percent)
    {
        MouseSensitivityPercent = Mathf.Clamp(percent, MinMouseSensitivity, MaxMouseSensitivity);
        PlayerPrefs.SetInt(MouseSensitivityPreference, MouseSensitivityPercent);
    }

    public void OnJump(InputValue value)
    {
        // Retain a press until the next physics step, ignoring button releases.
        if (value.isPressed)
        {
            jumpRequested = true;
        }
    }

    private void ApplyJump(bool wading)
    {
        if (jumpRequested)
        {
            jumpRequested = false;
            jumpBufferExpiresAt = Time.time + jumpBufferSeconds;
        }

        bool grounded = IsGrounded();
        if (waitingForGroundSeparation)
        {
            // The launch contact can survive for a physics step. Do not rearm from it.
            // A blocked jump can rearm once upward motion stops, even under a low ceiling.
            if (!grounded || playerRigidbody.velocity.y <= 0f)
            {
                waitingForGroundSeparation = false;
            }
            else
            {
                grounded = false;
            }
        }

        if (grounded)
        {
            lastGroundedTime = Time.time;
        }

        // Briefly retain presses before landing and ground support after walking off an edge.
        if (Time.time > jumpBufferExpiresAt || Time.time - lastGroundedTime > coyoteTimeSeconds)
        {
            return;
        }

        // Consume both windows so neither coyote time nor a lingering contact permits a second jump.
        jumpBufferExpiresAt = float.NegativeInfinity;
        lastGroundedTime = float.NegativeInfinity;
        waitingForGroundSeparation = true;

        // Inherit lift momentum while keeping jump height consistent on stationary ground.
        Vector3 velocity = playerRigidbody.velocity;
        float liftSpeed = groundPlatform != null ? groundPlatform.Velocity.y : 0f;
        playerRigidbody.velocity = new Vector3(velocity.x, liftSpeed, velocity.z);
        float jumpImpulse = wading ? jumpForce * 0.65f : jumpForce;
        playerRigidbody.AddForce(Vector3.up * jumpImpulse, ForceMode.Impulse);

        waitingForJumpLanding = true;
        jumpClearedGround = false;
        if (wading)
        {
            LakeWater.PlaySplash(gameObject, ref waterStepSound, spatial: false);
        }
        else
        {
            PlayFootSound(grassJump, woodJump);
        }
    }

    private bool IsGrounded()
    {
        // Keep sleeping contacts, but discard support that was disabled or destroyed.
        groundContacts.RemoveWhere(IsInvalidGroundContact);
        return groundContacts.Count > 0;
    }

    private static bool IsInvalidGroundContact(Collider contact)
    {
        return contact == null || !contact.enabled || !contact.gameObject.activeInHierarchy;
    }

    private void OnCollisionEnter(Collision collision)
    {
        UpdateGroundContact(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        UpdateGroundContact(collision);
    }

    private void OnCollisionExit(Collision collision)
    {
        groundContacts.Remove(collision.collider);
    }

    private void UpdateGroundContact(Collision collision)
    {
        if (!isActiveAndEnabled)
        {
            return;
        }

        // Use the capsule's real support across its full footprint, including slopes and edges.
        // Trigger pickups do not generate collision contacts, and steep walls fail the normal check.
        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint contact = collision.GetContact(i);
            if (contact.thisCollider == playerCollider && contact.normal.y >= MinimumGroundNormalY)
            {
                groundContacts.Add(collision.collider);
                return;
            }
        }

        groundContacts.Remove(collision.collider);
    }

    private void OnDisable()
    {
        // Door travel can disable movement and teleport the player away from the old floor.
        lookInput = Vector2.zero;
        pendingYawDegrees = 0f;
        groundContacts.Clear();
        groundPlatform = null;
        PlatformHorizontalVelocity = Vector3.zero;
        stepTimer = 0f;
        wasWading = false;
        if (waterStepSound != null)
        {
            waterStepSound.Stop();
        }
        waitingForJumpLanding = false;
        jumpClearedGround = false;
        jumpRequested = false;
        jumpBufferExpiresAt = float.NegativeInfinity;
        lastGroundedTime = float.NegativeInfinity;
        waitingForGroundSeparation = false;
    }

    private void OnDestroy()
    {
        Destroy(movementMaterial);
    }

    internal void ResetForRespawn()
    {
        movementForce = Vector2.zero;
        lookInput = Vector2.zero;
        pendingYawDegrees = 0f;
        SetViewPitch(0f);
    }

    internal void SetViewPitch(float pitch)
    {
        cameraPitchDegrees = Mathf.Clamp(pitch, -MaximumPitchDegrees, MaximumPitchDegrees);
        cameraTransform.localRotation = Quaternion.Euler(cameraPitchDegrees, 0f, 0f);
    }

    private void Update()
    {
        // A pointer reports displacement. Sticks and hats continue to turn at a rate while held.
        Vector2 lookStep = lookInput * (lookInputIsDelta ? PointerSensitivityScale : Time.deltaTime);
        if (lookInputIsDelta) lookInput = Vector2.zero;

        if (Time.timeScale <= 0f || InventoryManager.IsInventoryOpen)
        {
            pendingYawDegrees = 0f;
            return;
        }

        // Accumulate yaw so physics steps neither lose nor repeat rendered-frame turns.
        pendingYawDegrees += lookStep.x * rotationSpeed;
        // Subtract vertical input so moving the mouse upward makes the camera look upward.
        SetViewPitch(cameraPitchDegrees - lookStep.y * verticalLookSpeed);
    }

    private void FixedUpdate()
    {
        bool wading = LakeWater.ContainsFeet(transform.position);
        ApplyHorizontalDrag(wading);
        ApplyMovement(wading);
        ApplyBodyRotation();
        UpdateFootstepAudio(wading, wading && !wasWading);
        wasWading = wading;
        ApplyJump(wading);
    }

    private void UpdateFootstepAudio(bool wading, bool enteredWater)
    {
        if (footstepSound == null && !wading)
        {
            return;
        }

        if (enteredWater)
        {
            LakeWater.PlaySplash(gameObject, ref waterStepSound, spatial: false, heavy: true);
            stepTimer = 0.7f;
        }

        bool grounded = IsGrounded();
        if (waitingForJumpLanding)
        {
            if (!grounded)
            {
                jumpClearedGround = true;
            }
            else if (jumpClearedGround)
            {
                if (!wading)
                {
                    PlayFootSound(grassLand, woodLand);
                }
                else if (!enteredWater)
                {
                    LakeWater.PlaySplash(gameObject, ref waterStepSound, spatial: false, heavy: true);
                }
                waitingForJumpLanding = false;
                jumpClearedGround = false;
                stepTimer = 0.35f;
                return;
            }
            else if (!waitingForGroundSeparation)
            {
                // A blocked jump may never leave the floor.
                waitingForJumpLanding = false;
            }
        }

        Vector3 velocity = playerRigidbody.velocity - PlatformHorizontalVelocity;
        float groundSpeed = new Vector2(velocity.x, velocity.z).magnitude;
        // Require both input and ground speed so pushing into a wall stays quiet.
        bool crouching = crouchSlide != null && crouchSlide.IsCrouching;
        if (!grounded || waitingForGroundSeparation || (!wading && crouching) ||
            movementForce.sqrMagnitude < 0.01f || groundSpeed < 0.5f)
        {
            stepTimer = 0f;
            return;
        }

        stepTimer -= Time.fixedDeltaTime;
        if (stepTimer > 0f)
        {
            return;
        }

        bool playedStep = wading
            ? LakeWater.PlaySplash(gameObject, ref waterStepSound, spatial: false)
            : PlayFootSound(grassWalk, woodWalk);
        if (playedStep && !crouching)
        {
            WalkingFootstepPlayed?.Invoke(transform.position);
        }
        stepTimer = wading ? 0.7f : 0.45f;
    }

    private bool PlayFootSound(AudioClip grass, AudioClip wood)
    {
        DockHouseTravel travel = GetComponent<DockHouseTravel>();
        AudioClip step = travel != null && travel.IsInside ? wood : grass;
        if (footstepSound == null || step == null)
        {
            return false;
        }

        footstepSound.clip = step;
        footstepSound.Play();
        return true;
    }

    private void ApplyHorizontalDrag(bool wading)
    {
        bool grounded = IsGrounded();
        groundPlatform = grounded && !waitingForGroundSeparation ? FindGroundPlatform() : null;
        Vector3 velocity = playerRigidbody.velocity;
        float damping = Mathf.Clamp01(1f - horizontalDrag * Time.fixedDeltaTime);
        Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);
        if (groundPlatform != null)
        {
            // Brake relative to the deck. Leaving it keeps the player's world momentum.
            horizontalVelocity -= PlatformHorizontalVelocity;
        }
        horizontalVelocity *= damping;
        if (wading)
        {
            horizontalVelocity = Vector3.ClampMagnitude(horizontalVelocity, LakeWater.PlayerSpeedLimit);
        }

        // Replace the missing floor friction with quick braking when movement is released.
        // Braking only on the ground preserves jump momentum and never slows the fall.
        if (movementForce.sqrMagnitude < 0.01f && grounded && !waitingForGroundSeparation)
        {
            horizontalVelocity = Vector3.MoveTowards(
                horizontalVelocity, Vector3.zero, groundBrakingDeceleration * Time.fixedDeltaTime);
        }

        Vector3 surfaceVelocity = groundPlatform != null ? groundPlatform.Velocity : Vector3.zero;
        PlatformHorizontalVelocity = new Vector3(surfaceVelocity.x, 0f, surfaceVelocity.z);
        playerRigidbody.velocity = horizontalVelocity + PlatformHorizontalVelocity + Vector3.up * velocity.y;
    }

    private MovingParkourPlatform FindGroundPlatform()
    {
        foreach (Collider groundContact in groundContacts)
        {
            Rigidbody support = groundContact.attachedRigidbody;
            if (support != null && support.TryGetComponent(out MovingParkourPlatform platform) && platform.isActiveAndEnabled)
            {
                return platform;
            }
        }

        return null;
    }

    private void ApplyMovement(bool wading)
    {
        // Local axes make forward input follow the player's facing direction after turning.
        float movementStep = Time.fixedDeltaTime * (wading ? 0.42f : 1f);
        playerRigidbody.AddRelativeForce(
            movementForce.x * movementStep,
            0,
            movementForce.y * movementStep);
    }

    private void ApplyBodyRotation()
    {
        // Explicit rotation still turns the body and its camera when physics rotation is frozen.
        Quaternion yawRotation = Quaternion.Euler(0, pendingYawDegrees, 0);
        playerRigidbody.MoveRotation(playerRigidbody.rotation * yawRotation);
        pendingYawDegrees = 0f;
    }

}
