/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-11-03
 * Date Last Updated: 2026-12-16
 * Summary: Stores a ground weapon in the player's inventory when collected.
 */

using UnityEngine;

public class WeaponPickup : WorldPickup
{
    [Header("Weapon Pickup")]
    public WeaponType weaponType;
    [SerializeField] private AmmoPickup ammoDrop;

    internal AmmoPickup AmmoDrop => ammoDrop;

    internal override string DisplayName => ammoDrop != null && InventoryManager.PlayerOwnsWeapon(weaponType)
        ? ammoDrop.DisplayName
        : WeaponName;

    private string WeaponName => weaponType switch
    {
        WeaponType.Pistol => "Pistol",
        WeaponType.AssaultRifle => "AR",
        WeaponType.BurstSMG => "SMG",
        _ => "Weapon"
    };

    protected override bool StoreIn(InventoryManager inventory)
    {
        // A crate might have dropped this weapon before the player picked up another copy.
        if (inventory.OwnsWeapon(weaponType))
        {
            return ammoDrop != null && inventory.TryCollectAmmo(weaponType, ammoDrop.Rounds);
        }

        return inventory.TryCollectWeapon(weaponType);
    }
}
