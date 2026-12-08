using UnityEngine;

internal enum GemColor
{
    Blue,
    Red
}

[DisallowMultipleComponent]
public sealed class GemPickup : WorldPickup
{
    [SerializeField] private GemColor gemColor;

    internal override string DisplayName => gemColor == GemColor.Blue ? "Blue Gem" : "Red Gem";

    protected override bool StoreIn(InventoryManager inventory) => inventory.TryCollectGem(gemColor);
}
