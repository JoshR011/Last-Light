using UnityEngine;

public sealed class AmmoPickup : WorldPickup
{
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
