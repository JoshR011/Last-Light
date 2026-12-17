/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-10-19
 * Date Last Updated: 2026-12-16
 * Summary: Handles pickups, consumable use, and weapon selection in the inventory and hotbar.
 */

using System;
using System.Collections.Generic;
using MyIndieGames.FantasticUI;
using NavKeypad;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum WeaponType
{
    Pistol,
    AssaultRifle,
    BurstSMG
}

[DefaultExecutionOrder(-10)]
public class InventoryManager : MonoBehaviour
{
    [Header("HUD References")]
    [SerializeField] private PlayerHud hudPrefab;
    [SerializeField] private PlayerHud sceneHud;

    [Header("Item Icons")]
    [SerializeField] private Sprite pistolIcon;
    [SerializeField] private Sprite rifleIcon;
    [SerializeField] private Sprite smgIcon;
    [SerializeField] private Sprite batteryIcon;
    [SerializeField] private Sprite healingPotionIcon;

    [Header("Held Consumables")]
    [SerializeField] private FirstPersonConsumable batteryView;
    [SerializeField] private FirstPersonConsumable healingPotionView;

    private static InventoryManager instance;
    private readonly Dictionary<WeaponType, FantasticItem> weaponItems = new Dictionary<WeaponType, FantasticItem>();
    private readonly Dictionary<FantasticItem, GameObject> heldModels = new Dictionary<FantasticItem, GameObject>();
    private readonly Dictionary<float, FantasticItem> healingPotions = new Dictionary<float, FantasticItem>();
    private readonly Dictionary<FantasticItem, Func<bool>> consumableEffects = new Dictionary<FantasticItem, Func<bool>>();
    private FantasticItem battery;
    private PlayerHud hud;
    private GraphicRaycaster raycaster;
    private PlayerInput playerInput;
    private Life playerLife;
    private PlayerDash playerDash;
    private FlashlightController flashlight;
    private Transform player;
    private DockHouseTravel travel;
    private GameSession gameSession;
    private int displayedDashTenths;
    private GameObject equippedItem;
    private WeaponAmmo equippedAmmo;
    private int selectedSlotIndex = -1;
    private bool hotbarChanged;
    private bool inventoryOpen;
    private bool restorePlayerInput;
    private float timeScaleBeforeInventory;
    private bool audioPausedBeforeInventory;

    public static bool IsInventoryOpen => instance != null && instance.inventoryOpen;
    public static WeaponAmmo EquippedAmmo => instance != null ? instance.equippedAmmo : null;
    internal static WorldPickup NearbyPickup { get; private set; }
    internal static bool InteractPressUsed { get; private set; }
    internal FirstPersonWeapon EquippedFirstPersonWeapon { get; private set; }
    internal FirstPersonConsumable EquippedConsumable { get; private set; }

    private void Awake()
    {
        instance = this;
        playerInput = GetComponentInParent<PlayerInput>();
        if (sceneHud == null && hudPrefab == null)
        {
            Debug.LogError("Assign a Player HUD to the Inventory Manager.", this);
            return;
        }

        foreach (Transform child in transform)
        {
            GameObject weapon = child.gameObject;
            if (weapon.TryGetComponent(out PistolWeapon _))
            {
                RegisterWeapon(WeaponType.Pistol, weapon, pistolIcon, "Pistol", "Semi-automatic sidearm");
            }
            else if (weapon.TryGetComponent(out AutomaticWeapon _))
            {
                RegisterWeapon(WeaponType.AssaultRifle, weapon, rifleIcon, "AR", "Automatic assault rifle");
            }
            else if (weapon.TryGetComponent(out BurstWeapon _))
            {
                RegisterWeapon(WeaponType.BurstSMG, weapon, smgIcon, "SMG", "Burst-fire submachine gun");
            }
        }

        InitializeHud();
        EquipStartingPistol();
    }

    private void EquipStartingPistol()
    {
        if (TryCollectWeapon(WeaponType.Pistol))
        {
            SelectInventorySlot(0);
        }
        else
        {
            Debug.LogError("The player's inventory needs a pistol child for the starting weapon.", this);
        }
    }

    internal void ResetForRespawn()
    {
        if (hud == null) return;

        selectedSlotIndex = -1;
        hud.selectedFrame.enabled = false;
        UpdateHeldItem();
        hud.hotbar.Clear();
        hud.bag.Clear();

        // Ammo belongs to the weapon models, which survive even after their inventory items are lost.
        foreach (FantasticItem weapon in weaponItems.Values)
        {
            if (heldModels[weapon].TryGetComponent(out WeaponAmmo ammo)) ammo.ResetAmmo();
        }

        EquipStartingPistol();
        hotbarChanged = false;
    }

    private void RegisterWeapon(WeaponType type, GameObject weapon, Sprite icon, string displayName, string description)
    {
        weapon.SetActive(false);
        FantasticItem item = CreateItem(displayName, description, icon, FantasticItemCategory.Weapon);
        weaponItems.Add(type, item);
        heldModels.Add(item, weapon);
    }

    public bool TryCollectWeapon(WeaponType weaponType)
    {
        return weaponItems.TryGetValue(weaponType, out FantasticItem item) && !HasWeaponItem(item) && TryStoreItem(item);
    }

    internal static bool PlayerOwnsWeapon(WeaponType weaponType) => instance != null && instance.OwnsWeapon(weaponType);

    internal bool OwnsWeapon(WeaponType weaponType) =>
        weaponItems.TryGetValue(weaponType, out FantasticItem item) && HasWeaponItem(item);

    private bool HasWeaponItem(FantasticItem item) =>
        hud != null && (hud.hotbar.CountOf(item) > 0 || hud.bag.CountOf(item) > 0);

    internal bool TryCollectAmmo(WeaponType weaponType, int rounds)
    {
        if (rounds <= 0 || !weaponItems.TryGetValue(weaponType, out FantasticItem item) || !HasWeaponItem(item) ||
            !heldModels[item].TryGetComponent(out WeaponAmmo ammo))
        {
            return false;
        }

        ammo.AddReserveAmmo(rounds);
        return true;
    }

    internal bool TryCollectGem(GemColor color) => gameSession != null && gameSession.TryCollectGem(playerLife, color);

    internal bool TryCollectBattery()
    {
        if (battery == null)
        {
            battery = RegisterConsumable("Battery", "Fully recharges the flashlight.", batteryIcon, batteryView,
                () => flashlight != null && flashlight.TryRecharge());
        }

        return TryStoreItem(battery);
    }

    internal bool TryCollectHealingPotion(float amount)
    {
        if (!(amount > 0f)) return false;

        if (!healingPotions.TryGetValue(amount, out FantasticItem potion))
        {
            potion = RegisterConsumable("Healing Potion", $"Restores up to {amount:0.##} health.", healingPotionIcon, healingPotionView,
                () => TryHeal(amount));
            healingPotions.Add(amount, potion);
        }

        return TryStoreItem(potion);
    }

    private bool TryStoreItem(FantasticItem item) => hud != null && (hud.hotbar.Add(item) == 0 || hud.bag.Add(item) == 0);

    private FantasticItem RegisterConsumable(string displayName, string description, Sprite icon,
        FirstPersonConsumable heldView, Func<bool> effect)
    {
        FantasticItem item = CreateItem(displayName, description, icon, FantasticItemCategory.Consumable);
        item.MaxStack = 10;
        consumableEffects.Add(item, effect);
        if (heldView != null)
        {
            heldModels.Add(item, heldView.gameObject);
        }
        return item;
    }

    private static FantasticItem CreateItem(string displayName, string description, Sprite icon, FantasticItemCategory category)
    {
        FantasticItem item = ScriptableObject.CreateInstance<FantasticItem>();
        item.name = displayName;
        item.DisplayName = displayName;
        item.Description = description;
        item.Icon = icon;
        item.Category = category;
        return item;
    }

    private bool TryHeal(float amount)
    {
        if (playerLife == null || playerLife.currentHealth >= Life.PlayerMaxHealth) return false;

        playerLife.currentHealth = Mathf.Min(Life.PlayerMaxHealth, playerLife.currentHealth + amount);
        playerLife.GetComponent<PlayerDamageFeedback>()?.ShowHealFlash();
        playerLife.GetComponent<PlayerHealthAudio>()?.PlayHeal();
        return true;
    }

    private void UseConsumable(FantasticSlot slot)
    {
        if (CanUseItems() && !slot.IsEmpty && consumableEffects.TryGetValue(slot.Item, out Func<bool> effect) && effect())
        {
            slot.Remove();
            FantasticTooltip.Hide();
        }
    }

    private void OnSlot1() => SelectInventorySlot(0);
    private void OnSlot2() => SelectInventorySlot(1);
    private void OnSlot3() => SelectInventorySlot(2);
    private void OnSlot4() => SelectInventorySlot(3);
    private void OnSlot5() => SelectInventorySlot(4);
    private void OnSlot6() => SelectInventorySlot(5);

    public void SelectInventorySlot(int slotIndex)
    {
        if (hud == null || slotIndex < 0 || slotIndex >= hud.hotbar.Slots.Count || hud.hotbar.Slots[slotIndex].IsEmpty)
        {
            return;
        }

        selectedSlotIndex = slotIndex;
        hud.selectedFrame.transform.SetParent(hud.hotbar.Slots[slotIndex].transform, false);
        hud.selectedFrame.transform.SetAsLastSibling();
        hud.selectedFrame.enabled = true;
        UpdateHeldItem();
    }

    private void LateUpdate()
    {
        UpdateDashCooldown();
        if (hud != null && playerLife != null)
        {
            float health = Mathf.Clamp(playerLife.currentHealth, 0f, Life.PlayerMaxHealth);
            if (hud.healthBar.Value != health)
            {
                hud.healthBar.SetValue(health);
            }
        }

        if (hotbarChanged && hud != null)
        {
            // FantasticSlot changes both slots during a swap. Equip once the swap is complete.
            hotbarChanged = false;
            UpdateHeldItem();
        }
    }

    private void UpdateDashCooldown()
    {
        if (hud == null || playerDash == null)
        {
            return;
        }

        // Round up so the countdown stays positive until a dash is available.
        int tenths = Mathf.CeilToInt(playerDash.CooldownRemaining * 10f);
        if (tenths == displayedDashTenths)
        {
            return;
        }

        displayedDashTenths = tenths;
        hud.dashCooldown.gameObject.SetActive(tenths > 0);
        if (tenths > 0)
        {
            hud.dashCooldown.SetText("{0}.{1}", tenths / 10, tenths % 10);
        }
    }

    private void UpdateHeldItem()
    {
        FantasticItem item = selectedSlotIndex >= 0 ? hud.hotbar.Slots[selectedSlotIndex].Item : null;
        GameObject model = null;
        if (item != null)
        {
            heldModels.TryGetValue(item, out model);
        }
        if (model == equippedItem)
        {
            return;
        }

        if (equippedItem != null)
        {
            equippedItem.SetActive(false);
        }
        equippedItem = model;
        EquippedFirstPersonWeapon = model != null ? model.GetComponent<FirstPersonWeapon>() : null;
        EquippedConsumable = model != null ? model.GetComponent<FirstPersonConsumable>() : null;
        equippedAmmo = model != null ? model.GetComponent<WeaponAmmo>() : null;
        if (model != null)
        {
            model.SetActive(true);
        }
    }

    private void Update()
    {
        NearbyPickup = null;
        InteractPressUsed = false;
        if (!CanUseItems()) return;

        Keyboard keyboard = Keyboard.current;
        bool gameplayInputActive = playerInput == null || playerInput.inputIsActive;
        // Read Tab directly so it can close the inventory even while gameplay input is disabled.
        if (keyboard != null && keyboard.tabKey.wasPressedThisFrame && (inventoryOpen || gameplayInputActive))
        {
            hud.inventoryWindow.Toggle();
            return;
        }

        if (inventoryOpen || !gameplayInputActive) return;

        NearbyPickup = WorldPickup.FindClosest(player.position + Vector3.up * 1.2f);
        if (keyboard != null && keyboard.eKey.wasPressedThisFrame)
        {
            if (NearbyPickup != null)
            {
                InteractPressUsed = true;
                NearbyPickup.TryCollect(this);
            }
            else if (gameSession != null && gameSession.TryReadStoryNote())
            {
                InteractPressUsed = true;
                return;
            }
        }

        if (selectedSlotIndex >= 0 && !KeypadInteractionFPV.ConsumingClick &&
            Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            UseConsumable(hud.hotbar.Slots[selectedSlotIndex]);
        }
    }

    private bool CanUseItems()
    {
        bool canInteract = inventoryOpen ? gameSession == null || gameSession.IsPlaying : Time.timeScale > 0f;
        return hud != null && canInteract && Application.isFocused &&
            (playerLife == null || playerLife.currentHealth > 0f) && (travel == null || !travel.IsTransitioning);
    }

    private void OnInventoryVisibilityChanged(FantasticWindow window, bool open)
    {
        if (inventoryOpen == open) return;

        inventoryOpen = open;
        if (open)
        {
            timeScaleBeforeInventory = Time.timeScale;
            audioPausedBeforeInventory = AudioListener.pause;
            Time.timeScale = 0f;
            AudioListener.pause = true;

            // Only restore input on close if the inventory was responsible for disabling it.
            restorePlayerInput = playerInput != null && playerInput.inputIsActive;
            if (restorePlayerInput)
            {
                playerInput.DeactivateInput();
            }
        }
        else
        {
            if (FantasticSlot.Dragging != null && FantasticSlot.Dragging.transform.IsChildOf(hud.transform))
            {
                FantasticSlot.Dragging.CancelDrag();
            }
            FantasticTooltip.Hide();
            if (restorePlayerInput && playerInput != null && playerInput.isActiveAndEnabled)
            {
                playerInput.ActivateInput();
            }
            restorePlayerInput = false;

            // A session transition such as death takes ownership of the pause.
            if (gameSession == null || gameSession.IsPlaying)
            {
                Time.timeScale = timeScaleBeforeInventory;
                AudioListener.pause = audioPausedBeforeInventory;
            }
        }

        hud.backdrop.gameObject.SetActive(open);
        raycaster.enabled = open;
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;
    }

    private void OnEnable()
    {
        if (hud != null)
        {
            hud.gameObject.SetActive(true);
        }
    }

    private void OnDisable()
    {
        if (instance == this)
        {
            NearbyPickup = null;
            InteractPressUsed = false;
        }
        if (hud != null)
        {
            if (inventoryOpen)
            {
                hud.inventoryWindow.SetOpen(false, true);
            }
            hud.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
        if (hud != null)
        {
            Destroy(hud.gameObject);
        }
        foreach (FantasticItem item in weaponItems.Values)
        {
            Destroy(item);
        }
        foreach (FantasticItem item in consumableEffects.Keys)
        {
            Destroy(item);
        }
    }

    private void InitializeHud()
    {
        // Keep UI event handlers outside the hierarchy that receives PlayerInput broadcasts.
        hud = sceneHud != null ? sceneHud : Instantiate(hudPrefab);
        if (hud.transform.parent != null)
        {
            hud.transform.SetParent(null, false);
        }
        if (hud.gameObject.scene != gameObject.scene)
        {
            SceneManager.MoveGameObjectToScene(hud.gameObject, gameObject.scene);
        }

        raycaster = hud.GetComponent<GraphicRaycaster>();
        raycaster.enabled = false;
        hud.backdrop.gameObject.SetActive(false);
        hud.selectedFrame.enabled = false;
        hud.dashCooldown.gameObject.SetActive(false);
        hud.inventoryWindow.SetOpen(false, true);
        hud.inventoryWindow.VisibilityChanged += OnInventoryVisibilityChanged;

        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var events = new GameObject("Inventory Event System", typeof(FantasticEventSystem));
            events.transform.SetParent(hud.transform, false);
        }

        BindHudToPlayer();
        ConfigureInventorySlotActions();
    }

    private void BindHudToPlayer()
    {
        playerLife = GetComponentInParent<Life>();
        playerDash = GetComponentInParent<PlayerDash>();
        player = playerInput != null ? playerInput.transform : transform.root;
        travel = player.GetComponent<DockHouseTravel>();
        gameSession = FindFirstObjectByType<GameSession>();
        flashlight = player.GetComponentInChildren<FlashlightController>(true);
        hud.BindPlayer(player);
        hud.BindFlashlight(flashlight);
        hud.BindSession(gameSession);
        if (playerLife != null)
        {
            hud.healthBar.SetValues(playerLife.currentHealth, Life.PlayerMaxHealth, true);
        }
    }

    private void ConfigureInventorySlotActions()
    {
        var hotbarSlots = hud.hotbar.Slots;
        for (int index = 0; index < hotbarSlots.Count; index++)
        {
            // Capture this iteration's index so each listener selects its own slot.
            int slotIndex = index;
            FantasticSlot slot = hotbarSlots[index];
            slot.GetComponent<Button>().onClick.AddListener(() =>
            {
                if (!slot.IsEmpty && slot.Item.Category == FantasticItemCategory.Consumable)
                {
                    UseConsumable(slot);
                }
                else
                {
                    SelectInventorySlot(slotIndex);
                }
            });
            slot.OnUse.AddListener(usedSlot =>
            {
                if (usedSlot.Item?.Category == FantasticItemCategory.Weapon && heldModels.ContainsKey(usedSlot.Item))
                {
                    SelectInventorySlot(slotIndex);
                }
            });
        }
        foreach (FantasticSlot slot in hud.bag.Slots)
        {
            slot.LeftDoubleClickOnly = true;
            slot.OnUse.AddListener(UseConsumable);
        }
        hud.hotbar.OnChanged.AddListener(() => hotbarChanged = true);
    }
}
