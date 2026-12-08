/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-11-03
 * Date Last Updated: 2026-12-07
 * Summary: Stores a ground weapon in the player's inventory when collected.
 */

using UnityEngine;

public class WeaponPickup : WorldPickup
{
    [Header("Weapon Pickup")]
    public WeaponType weaponType;

    internal override string DisplayName => weaponType switch
    {
        WeaponType.Pistol => "Pistol",
        WeaponType.AssaultRifle => "AR",
        WeaponType.BurstSMG => "SMG",
        _ => "Weapon"
    };

    protected override bool StoreIn(InventoryManager inventory) => inventory.TryCollectWeapon(weaponType);
}
