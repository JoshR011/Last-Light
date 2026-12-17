/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-11-19
 * Date Last Updated: 2026-12-16
 * Summary: Shows nearby interactions and their hold progress.
 */

using UnityEngine;
using UnityEngine.UI;

public class DoorInteractionPrompt : MonoBehaviour
{
    [Header("Interaction Prompt")]
    [SerializeField] private Text textPrompt;

    [Header("Hold Progress")]
    [SerializeField] private Text holdPrompt;
    [SerializeField] private RectTransform holdProgressFill;

    private GameObject textBox;
    private GameObject holdBox;
    private GameObject player;
    private GameSession gameSession;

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

    internal void BindSession(GameSession session)
    {
        gameSession = session;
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

        if (gameSession != null && gameSession.FindReadableStoryNote() != null)
        {
            Show("(E) Read Note");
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
