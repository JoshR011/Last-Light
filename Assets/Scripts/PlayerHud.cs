/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-11-19
 * Date Last Updated: 2026-12-07
 * Summary: Updates the HUD lives, compass, quest counters, flashlight charge meter, and firing crosshair.
 */

using System.Collections.Generic;
using MyIndieGames.FantasticUI;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas), typeof(GraphicRaycaster))]
public class PlayerHud : MonoBehaviour
{
    [Header("Inventory and Hotbar")]
    [SerializeField] internal Image backdrop;
    [SerializeField] internal FantasticInventory hotbar;
    [SerializeField] internal FantasticInventory bag;
    [SerializeField] internal FantasticWindow inventoryWindow;
    [SerializeField] internal Image selectedFrame;

    [Header("Map")]
    [SerializeField] private GameObject mapPanel;

    [Header("Interaction")]
    [SerializeField] private DoorInteractionPrompt interactionPrompt;

    [Header("Health and Dash")]
    [SerializeField] internal FantasticBar healthBar;
    [SerializeField] internal TMP_Text dashCooldown;

    [Header("Lives")]
    [SerializeField] private RectTransform lifeCounter;
    [SerializeField] private Sprite heartSprite;

    [Header("Compass")]
    [SerializeField] private RectTransform compassDial;

    [Header("Flashlight Charge")]
    [SerializeField] private GameObject flashlightMeter;
    [SerializeField] private RectTransform flashlightChargeFill;
    [SerializeField] private TMP_Text flashlightChargePercent;

    [Header("Quest Items")]
    [FormerlySerializedAs("gemDisplay")]
    [SerializeField] private GameObject questCounters;
    [SerializeField] private TMP_Text gemCounter;
    [SerializeField] private TMP_Text fuseCounter;

    [Header("Firing Crosshair")]
    [SerializeField] private CanvasGroup crosshair;
    [SerializeField] private RectTransform crosshairTop;
    [SerializeField] private RectTransform crosshairBottom;
    [SerializeField] private RectTransform crosshairLeft;
    [SerializeField] private RectTransform crosshairRight;
    [SerializeField] private float crosshairGap = 10f;
    [SerializeField] private float spreadPerShot = 6f;
    [SerializeField] private float maxSpread = 24f;
    [SerializeField] private float spreadRecoverySpeed = 60f;

    private float crosshairSpread;

    private static readonly Color FilledHeart = new Color32(237, 82, 87, 255);
    private static readonly Color LostHeart = new Color32(173, 164, 162, 105);
    private readonly List<Image> lifeHearts = new List<Image>();
    private Transform compassHeading;
    private FlashlightController flashlight;
    private GameSession gameSession;
    private int displayedLives = -1;
    private int displayedChargePercent = -1;
    private int displayedGemCount = -1;
    private bool? displayedFuseCollected;

    internal bool HasMap => mapPanel != null;

    internal void SetMapVisible(bool visible)
    {
        if (mapPanel == null) return;
        if (visible) mapPanel.transform.SetAsLastSibling();
        mapPanel.SetActive(visible);
    }

    internal void BindPlayer(Transform player)
    {
        compassHeading = player;
        if (interactionPrompt != null)
        {
            interactionPrompt.BindPlayer(player.gameObject);
        }
        UpdateCompass();
    }

    internal void BindFlashlight(FlashlightController controller)
    {
        flashlight = controller;
        displayedChargePercent = -1;
        if (flashlightMeter != null) flashlightMeter.SetActive(flashlight != null);
        UpdateFlashlightCharge();
    }

    internal void BindSession(GameSession session)
    {
        gameSession = session;
        interactionPrompt?.BindSession(session);
        ConfigureLifeCounter();
        displayedGemCount = -1;
        displayedFuseCollected = null;
        if (questCounters != null) questCounters.SetActive(gameSession != null);
        UpdateQuestCounters();
    }

    private void OnEnable()
    {
        WeaponAmmo.Fired += OnWeaponFired;
        UpdateLifeCounter();
    }

    private void OnDisable()
    {
        // The static event can outlive this HUD when the player dies or changes scenes.
        WeaponAmmo.Fired -= OnWeaponFired;
    }

    private void OnWeaponFired()
    {
        crosshairSpread = Mathf.Min(crosshairSpread + spreadPerShot, maxSpread);
    }

    private void LateUpdate()
    {
        UpdateCompass();
        UpdateFlashlightCharge();
        UpdateLifeCounter();
        UpdateQuestCounters();
        UpdateCrosshair();
    }

    private void ConfigureLifeCounter()
    {
        if (lifeCounter == null) return;

        int count = gameSession != null && heartSprite != null ? gameSession.StartingLives : 0;
        lifeCounter.gameObject.SetActive(count > 0);
        while (lifeHearts.Count < count)
        {
            var heartObject = new GameObject($"Life {lifeHearts.Count + 1}", typeof(RectTransform), typeof(Image), typeof(Shadow));
            heartObject.layer = lifeCounter.gameObject.layer;
            heartObject.transform.SetParent(lifeCounter, false);
            Image heart = heartObject.GetComponent<Image>();
            heart.sprite = heartSprite;
            heart.preserveAspect = true;
            heart.raycastTarget = false;
            RectTransform rect = heart.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one;
            rect.sizeDelta = new Vector2(40f, 40f);

            Shadow shadow = heartObject.GetComponent<Shadow>();
            shadow.effectColor = new Color32(14, 12, 14, 200);
            shadow.effectDistance = new Vector2(1f, -2f);
            lifeHearts.Add(heart);
        }

        for (int index = 0; index < lifeHearts.Count; index++)
        {
            Image heart = lifeHearts[index];
            heart.gameObject.SetActive(index < count);
            heart.rectTransform.anchoredPosition = new Vector2(-48f * (count - index - 1), 0f);
        }

        displayedLives = -1;
        UpdateLifeCounter();
    }

    private void UpdateLifeCounter()
    {
        if (gameSession == null || displayedLives == gameSession.LivesRemaining) return;

        displayedLives = gameSession.LivesRemaining;
        for (int index = 0; index < lifeHearts.Count; index++)
        {
            lifeHearts[index].color = index < displayedLives ? FilledHeart : LostHeart;
        }
    }

    private void UpdateQuestCounters()
    {
        if (gameSession == null) return;

        if (gemCounter != null && displayedGemCount != gameSession.GemCount)
        {
            displayedGemCount = gameSession.GemCount;
            gemCounter.SetText("Gems: {0}/{1}", displayedGemCount, GameSession.RequiredGems);
        }

        bool fuseCollected = WarehouseGenerator.HasFuse;
        if (fuseCounter != null && displayedFuseCollected != fuseCollected)
        {
            displayedFuseCollected = fuseCollected;
            fuseCounter.SetText("Fuse Collected: {0}/1", fuseCollected ? 1 : 0);
        }
    }

    private void UpdateFlashlightCharge()
    {
        if (flashlight == null || flashlightChargeFill == null || flashlightChargePercent == null) return;

        // Round up so the meter reaches 0% only when the battery is depleted.
        int percent = Mathf.CeilToInt(flashlight.Charge * 100f);
        if (percent == displayedChargePercent) return;

        displayedChargePercent = percent;
        flashlightChargeFill.anchorMax = new Vector2(percent / 100f, 1f);
        flashlightChargePercent.SetText("{0:0}%", percent);
    }

    private void UpdateCompass()
    {
        if (compassDial == null || compassHeading == null)
        {
            return;
        }

        // World +Z is north. Turning east rotates the E on the dial up to the fixed marker.
        Vector3 forward = compassHeading.forward;
        float heading = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
        compassDial.localRotation = Quaternion.Euler(0f, 0f, heading);
    }

    private void UpdateCrosshair()
    {
        if (crosshair == null)
        {
            return;
        }

        crosshair.alpha = InventoryManager.IsInventoryOpen ? 0f : 1f;

        if (crosshairTop == null || crosshairBottom == null || crosshairLeft == null || crosshairRight == null)
        {
            return;
        }

        crosshairSpread = Mathf.MoveTowards(crosshairSpread, 0f, spreadRecoverySpeed * Time.deltaTime);

        float distance = crosshairGap + crosshairSpread;
        crosshairTop.anchoredPosition = new Vector2(0f, distance);
        crosshairBottom.anchoredPosition = new Vector2(0f, -distance);
        crosshairLeft.anchoredPosition = new Vector2(-distance, 0f);
        crosshairRight.anchoredPosition = new Vector2(distance, 0f);
    }

}
