/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-10-04
 * Date Last Updated: 2026-12-16
 * Summary: Plays break effects, drops loot, and resolves the crate puzzle or reveals a hint.
 */

using UnityEngine;

public class Crate : MonoBehaviour
{
    private const float HintLifetimeSeconds = 4f;

    [Header("Hint Prefab")]
    public GameObject hintLine;

    [Header("Break Effect")]
    public GameObject explosionEffect;
    [SerializeField] private AudioClip breakSound;
    [Min(0.01f)]
    public float explosionScale = 0.5f;
    [Min(0.1f)]
    public float explosionLifetime = 20f;

    [Header("Loot Drops")]
    public WeaponPickup[] weaponDrops;
    [SerializeField] private WorldPickup[] consumableDrops;

    private Life crateLife;
    private bool isBroken;

    private void Awake()
    {
        // Subscribing here lets any source of damage trigger the same crate response.
        crateLife = GetComponent<Life>();
        if (crateLife == null || crateLife.onBreak == null)
        {
            Debug.LogError("Crate requires a Life component with an onBreak event.", this);
            return;
        }

        crateLife.onBreak.AddListener(HandleCrateBroken);
    }

    private void HandleCrateBroken()
    {
        // Health events or multiple hits can arrive before Destroy runs at the end of the frame.
        if (isBroken)
        {
            return;
        }

        isBroken = true;
        Collider crateCollider = GetComponent<Collider>();
        Vector3 position = crateCollider != null ? crateCollider.bounds.center : transform.position;
        SpawnExplosion(position);
        if (breakSound != null) AudioSource.PlayClipAtPoint(breakSound, position);
        DropWeaponLoot(position);
        DropPickup(consumableDrops, position + Vector3.right * 0.4f);
        ResolvePuzzle(position);

        // Remove the broken crate so it cannot obstruct the player or produce more hints.
        Destroy(gameObject);
    }

    private void DropWeaponLoot(Vector3 position)
    {
        if (weaponDrops == null || weaponDrops.Length == 0) return;

        WeaponPickup weapon = weaponDrops[Random.Range(0, weaponDrops.Length)];
        if (weapon == null) return;

        WorldPickup loot = InventoryManager.PlayerOwnsWeapon(weapon.weaponType) ? weapon.AmmoDrop : weapon;
        if (loot != null)
        {
            DropPickup(loot.gameObject, position);
        }
    }

    private void ResolvePuzzle(Vector3 position)
    {
        CrateManager manager = CrateManager.instance;
        if (manager == null)
        {
            Debug.LogWarning("Crate broke without an active CrateManager; no hint can be shown.", this);
        }
        else
        {
            Crate target = manager.ResolveCrateBreak(this, out GeneratorPartPickup fuseDrop);
            if (target != null)
            {
                SpawnDirectionalHint(target);
            }
            else if (fuseDrop != null)
            {
                DropPickup(fuseDrop.gameObject, position + Vector3.left * 0.4f);
            }
        }
    }

    private void DropPickup(WorldPickup[] drops, Vector3 origin)
    {
        if (drops == null || drops.Length == 0)
        {
            return;
        }

        WorldPickup pickup = drops[Random.Range(0, drops.Length)];
        if (pickup == null)
        {
            return;
        }

        DropPickup(pickup.gameObject, origin);
    }

    private void DropPickup(GameObject pickup, Vector3 origin)
    {
        Vector3 position = origin;
        float nearestSurface = float.PositiveInfinity;
        foreach (RaycastHit hit in Physics.RaycastAll(origin, Vector3.down, 100f, WorldPickup.SolidWorldLayers, QueryTriggerInteraction.Ignore))
        {
            if (!hit.collider.transform.IsChildOf(transform) && hit.normal.y > 0.5f && hit.distance < nearestSurface)
            {
                nearestSurface = hit.distance;
                position = hit.point;
            }
        }

        GameObject drop = Instantiate(pickup, position, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
        Renderer model = drop.GetComponentInChildren<Renderer>();
        if (model != null && nearestSurface < float.PositiveInfinity)
        {
            // The pickup prefabs have different pivots. Rest the visible model above the floor.
            drop.transform.position += Vector3.up * (position.y - model.bounds.min.y + 0.03f);
        }
    }

    private void SpawnExplosion(Vector3 position)
    {
        if (explosionEffect == null)
        {
            return;
        }

        // Keep the prefab's authored orientation and leave it unparented so it survives the crate.
        GameObject explosion = Instantiate(explosionEffect, position, explosionEffect.transform.rotation);
        explosion.transform.localScale *= explosionScale;
        // Simple FX's rubble lives for 15 seconds; allow the entire effect to finish before cleanup.
        Destroy(explosion, explosionLifetime);
    }

    private void SpawnDirectionalHint(Crate target)
    {
        if (hintLine == null)
        {
            Debug.LogWarning("Crate has no hint prefab assigned.", this);
            return;
        }

        // Collider centers keep the hint aligned even when a model's pivot is offset.
        Collider sourceCollider = GetComponent<Collider>();
        Collider targetCollider = target.GetComponent<Collider>();
        Vector3 hintPosition = sourceCollider != null ? sourceCollider.bounds.center : transform.position;
        Vector3 targetPosition = targetCollider != null ? targetCollider.bounds.center : target.transform.position;
        Vector3 hintDirection = targetPosition - hintPosition;

        if (hintDirection.sqrMagnitude < 0.0001f)
        {
            return;
        }

        // Align the hint's forward axis with the target instead of inheriting the crate's rotation.
        GameObject hint = Instantiate(hintLine, hintPosition, Quaternion.identity);
        hint.transform.rotation = Quaternion.LookRotation(hintDirection, hint.transform.up);
        // A short lifetime gives the player a clue without leaving permanent scene clutter.
        Destroy(hint, HintLifetimeSeconds);
    }

    private void OnDestroy()
    {
        if (crateLife != null && crateLife.onBreak != null)
        {
            crateLife.onBreak.RemoveListener(HandleCrateBroken);
        }
    }
}
