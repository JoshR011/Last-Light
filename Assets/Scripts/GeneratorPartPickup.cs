/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-07
 * Date Last Updated: 2026-12-07
 * Summary: Gives the player the fuse that powers the warehouse generator.
 */

using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class GeneratorPartPickup : MonoBehaviour
{
    [Header("Fuse Pickup Audio")]
    [SerializeField] private AudioClip pickupSound;

    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        // Several child colliders may enter before Unity destroys the pickup.
        if (collected) return;

        // Resolve the player root even if a collider lower in the hierarchy touched the trigger.
        Transform player = other.attachedRigidbody != null ? other.attachedRigidbody.transform : other.transform.root;
        if (!player.CompareTag("Player")) return;

        collected = true;
        WarehouseGenerator.HasFuse = true;
        if (pickupSound != null) AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        print("Picked up the generator fuse.");

        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
