/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-07
 * Date Last Updated: 2026-12-07
 * Summary: A temporary pickup that gives the player the part the warehouse generator needs.
 */

using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class GeneratorPartPickup : MonoBehaviour
{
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
        WarehouseGenerator.HasPart = true;
        if (pickupSound != null) AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        print("Picked up the generator part.");

        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}