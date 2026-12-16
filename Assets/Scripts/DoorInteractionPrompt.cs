/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-11-19
 * Date Last Updated: 2026-12-07
 * Summary: Shows a nearby pickup or door interaction and its hold progress.
 */

using UnityEngine;
using UnityEngine.UI;

public class DoorInteractionPrompt : MonoBehaviour
{
    [SerializeField] private Text textPrompt;
    [SerializeField] private Text holdPrompt;
    [SerializeField] private RectTransform holdProgressFill;

    private GameObject textBox;
    private GameObject holdBox;
    private GameObject player;

    private void Awake()
    {
        textBox = textPrompt.transform.parent.gameObject;
        holdBox = holdPrompt.transform.parent.gameObject;
        Hide();
    }

    internal void BindPlayer(GameObject owner)
    {
        player = owner;
    }

    private void OnDisable()
    {
        Hide();
    }

    private void LateUpdate()
    {
        if (player == null || !player.activeInHierarchy || Time.timeScale <= 0f || InventoryManager.IsInventoryOpen)
        {
            Hide();
            return;
        }

        WorldPickup pickup = InventoryManager.NearbyPickup;
        if (pickup != null && pickup.isActiveAndEnabled)
        {
            Show($"(E) Pick Up {pickup.DisplayName}");
            return;
        }

        // Read after the door has processed this frame's E input.
        HoldDoorInteraction door = HoldDoorInteraction.GetClosestAvailable(player);
        WarehouseGenerator generator = door == null ? WarehouseGenerator.GetClosestAvailable(player) : null;
        if (door == null && generator == null)
        {
            Hide();
            return;
        }

        if (door != null)
        {
            string blockReason = door.GetBlockReason(player);
            Show(blockReason ?? door.PromptText, blockReason == null ? door.HoldProgress : null);
            return;
        }

        Show(generator.PromptText, WarehouseGenerator.HasFuse ? generator.HoldProgress : null);
    }

    private void Show(string message, float? holdProgress = null)
    {
        if (holdProgress.HasValue)
        {
            holdPrompt.text = message;
            holdProgressFill.anchorMax = new Vector2(holdProgress.Value, 1f);
        }
        else
        {
            textPrompt.text = message;
        }

        textBox.SetActive(!holdProgress.HasValue);
        holdBox.SetActive(holdProgress.HasValue);
    }

    private void Hide()
    {
        textBox.SetActive(false);
        holdBox.SetActive(false);
    }
}
