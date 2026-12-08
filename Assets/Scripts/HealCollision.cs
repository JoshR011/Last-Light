/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-10-06
 * Date Last Updated: 2026-12-07
 * Summary: Stores a healing potion with its configured healing amount.
 */

using UnityEngine;
using UnityEngine.Serialization;

public class HealCollision : WorldPickup
{
    [Header("Healing")]
    [FormerlySerializedAs("heal")]
    public float healAmount;

    internal override string DisplayName => "Healing Potion";

    protected override bool StoreIn(InventoryManager inventory) => inventory.TryCollectHealingPotion(healAmount);
}
