/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-07
 * Date Last Updated: 2026-12-07
 * Summary: Finds reachable world pickups and removes them after collection succeeds.
 */

using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public abstract class WorldPickup : MonoBehaviour
{
    private const float PickupRadius = 2f;
    private static readonly List<WorldPickup> activePickups = new List<WorldPickup>();
    private static int? solidWorldLayers;

    private Collider pickupCollider;

    internal abstract string DisplayName { get; }
    internal static int SolidWorldLayers => solidWorldLayers ??= ~LayerMask.GetMask(
        "Player", "PlayerWorldModel", "Enemy", "PlayerBullet", "Weapon", "Ignore Raycast");

    protected void OnEnable()
    {
        pickupCollider = GetComponent<Collider>();
        activePickups.Add(this);
    }

    protected void OnDisable()
    {
        activePickups.Remove(this);
    }

    internal static WorldPickup FindClosest(Vector3 playerPoint)
    {
        WorldPickup closest = null;
        float closestDistanceSquared = PickupRadius * PickupRadius;
        foreach (WorldPickup pickup in activePickups)
        {
            Vector3 pickupCenter = pickup.pickupCollider.bounds.center;
            float distanceSquared = (pickupCenter - playerPoint).sqrMagnitude;
            // A nearby pickup still needs a clear path so it cannot be collected through walls.
            if (distanceSquared < closestDistanceSquared &&
                !Physics.Linecast(playerPoint, pickupCenter, SolidWorldLayers, QueryTriggerInteraction.Ignore))
            {
                closest = pickup;
                closestDistanceSquared = distanceSquared;
            }
        }

        return closest;
    }

    internal void TryCollect(InventoryManager inventory)
    {
        if (isActiveAndEnabled && StoreIn(inventory))
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }

    protected abstract bool StoreIn(InventoryManager inventory);
}
