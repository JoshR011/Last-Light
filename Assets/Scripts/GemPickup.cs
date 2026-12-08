/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-07
 * Date Last Updated: 2026-12-07
 * Summary: Identifies a quest gem by color so the session can track both required gems.
 */

using UnityEngine;

internal enum GemColor
{
    Blue,
    Red
}

[DisallowMultipleComponent]
public sealed class GemPickup : WorldPickup
{
    [Header("Quest Gem")]
    [SerializeField] private GemColor gemColor;

    internal override string DisplayName => gemColor == GemColor.Blue ? "Blue Gem" : "Red Gem";

    protected override bool StoreIn(InventoryManager inventory) => inventory.TryCollectGem(gemColor);
}
