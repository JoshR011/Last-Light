/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-16
 * Date Last Updated: 2026-12-16
 * Summary: Adds reserve ammunition for the pickup's weapon type to the player's inventory.
 */

using UnityEngine;

public sealed class AmmoPickup : WorldPickup
{
    [Header("Ammunition Pickup")]
    [SerializeField] private WeaponType weaponType;
    [SerializeField, Min(1)] private int rounds = 12;

    internal int Rounds => rounds;

    internal override string DisplayName => weaponType switch
    {
        WeaponType.Pistol => "Pistol Ammo",
        WeaponType.AssaultRifle => "AR Ammo",
        WeaponType.BurstSMG => "SMG Ammo",
        _ => "Ammo"
    };

    protected override bool StoreIn(InventoryManager inventory) => inventory.TryCollectAmmo(weaponType, rounds);
}
