/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-11-20
 * Date Last Updated: 2026-12-07
 * Summary: Stores a flashlight battery in the player's inventory when collected.
 */

using UnityEngine;

[DisallowMultipleComponent]
public sealed class BatteryPickup : WorldPickup
{
    internal override string DisplayName => "Battery";

    protected override bool StoreIn(InventoryManager inventory) => inventory.TryCollectBattery();
}
