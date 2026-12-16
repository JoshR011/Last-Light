/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-07
 * Date Last Updated: 2026-12-07
 * Summary: Starts after the player collects the fuse and holds E, powering the warehouse lights.
 */

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WarehouseGenerator : MonoBehaviour
{
    [Header("Interaction")]
    [Min(0.1f)] public float interactionRadius = 2f;
    [Min(0.1f)] public float holdSeconds = 2f;
    [Tooltip("Local position of the point the player must stand near.")]
    public Vector3 interactionOffset = new Vector3(0f, 1f, 0f);

    [Header("Sound")]
    [Tooltip("Plays once when the generator starts.")]
    public AudioSource startSound;
    [Tooltip("A looping hum while the generator runs.")]
    public AudioSource runningSound;

    internal static bool HasFuse { get; set; }
    internal static bool IsPowered { get; private set; }

    // Lets lights that are already loaded react the moment power comes on.
    internal static event Action PowerChanged;

    // The prompt reads this list to find the generator the player is standing near.
    private static readonly List<WarehouseGenerator> activeGenerators = new List<WarehouseGenerator>();
    private GameObject player;
    private float heldSeconds;
    private bool needsRelease;

    internal float HoldProgress => HasFuse ? Mathf.Clamp01(heldSeconds / holdSeconds) : 0f;
    internal string PromptText => HasFuse ? "(E) Hold to Start Generator" : "Generator Needs a Fuse";

    private void Awake()
    {
        // Reset here because the outdoor scene survives interior travel but reloads for a fresh run.
        HasFuse = false;
        IsPowered = false;
    }

    private void OnEnable()
    {
        activeGenerators.Add(this);
        heldSeconds = 0f;
        // Holding E from another interaction must not start the generator by accident.
        needsRelease = Keyboard.current != null && Keyboard.current.eKey.isPressed;
    }

    private void OnDisable()
    {
        activeGenerators.Remove(this);
        heldSeconds = 0f;
    }

    internal static WarehouseGenerator GetClosestAvailable(GameObject player)
    {
        if (player == null || IsPowered || Time.timeScale <= 0f || InventoryManager.IsInventoryOpen)
        {
            return null;
        }

        Life life = player.GetComponent<Life>();
        DockHouseTravel travel = player.GetComponent<DockHouseTravel>();

        if ((life != null && life.currentHealth <= 0f) ||
            (travel != null && (travel.IsInside || travel.IsTransitioning)))
        {
            return null;
        }


        Vector3 playerPoint = player.transform.position + Vector3.up * 1.2f;
        WarehouseGenerator closest = null;
        float closestDistance = float.PositiveInfinity;
        foreach (WarehouseGenerator generator in activeGenerators)
        {
            float distance = Vector3.Distance(playerPoint, generator.transform.TransformPoint(generator.interactionOffset));
            if (distance <= generator.interactionRadius && distance < closestDistance)
            {
                closest = generator;
                closestDistance = distance;
            }
        }

        return closest;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.eKey.isPressed)
        {
            heldSeconds = 0f;
            needsRelease = false;
            return;
        }

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        if (InventoryManager.InteractPressUsed)
        {
            needsRelease = true;
        }

        if (needsRelease || !HasFuse || GetClosestAvailable(player) != this)
        {
            heldSeconds = 0f;
            return;
        }

        heldSeconds += Time.deltaTime;
        if (heldSeconds >= holdSeconds)
        {
            heldSeconds = 0f;
            needsRelease = true;
            StartGenerator();
        }
    }

    private void StartGenerator()
    {
        IsPowered = true;
        PowerChanged?.Invoke();

        if (startSound != null)
        {
            startSound.Play();
        }

        if (runningSound != null)
        {
            runningSound.loop = true;
            runningSound.Play();
        }
    }
}
