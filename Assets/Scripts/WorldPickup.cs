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
        float closestDistance = PickupRadius * PickupRadius;
        foreach (WorldPickup pickup in activePickups)
        {
            Vector3 point = pickup.pickupCollider.bounds.center;
            float distance = (point - playerPoint).sqrMagnitude;
            if (distance < closestDistance &&
                !Physics.Linecast(playerPoint, point, SolidWorldLayers, QueryTriggerInteraction.Ignore))
            {
                closest = pickup;
                closestDistance = distance;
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
