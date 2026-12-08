/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-11-19
 * Date Last Updated: 2026-11-20
 * Summary: Shows a nearby pickup or door interaction and its hold progress.
 */

using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class DoorInteractionPrompt : MonoBehaviour
{
    private VisualElement prompt;
    private VisualElement holdProgressFill;
    private Label promptLabel;

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        prompt = root?.Q<VisualElement>("door-prompt");
        holdProgressFill = root?.Q<VisualElement>("door-fill");
        promptLabel = root?.Q<Label>("door-label");
        if (root != null)
        {
            root.pickingMode = PickingMode.Ignore;
        }
    }

    private void OnDisable()
    {
        if (prompt != null)
        {
            prompt.style.display = DisplayStyle.None;
        }
    }

    private void LateUpdate()
    {
        if (prompt == null || holdProgressFill == null || promptLabel == null)
        {
            return;
        }

        WorldPickup pickup = InventoryManager.NearbyPickup;
        if (pickup != null && pickup.isActiveAndEnabled)
        {
            promptLabel.text = $"Press E to pick up {pickup.DisplayName}";
            holdProgressFill.parent.style.display = DisplayStyle.None;
            prompt.style.display = DisplayStyle.Flex;
            return;
        }

        // Read after the door has processed this frame's E input.
        HoldDoorInteraction door = HoldDoorInteraction.GetClosestAvailable(gameObject);
        if (door == null)
        {
            prompt.style.display = DisplayStyle.None;
            return;
        }

        string blockReason = door.GetBlockReason(gameObject);
        promptLabel.text = blockReason ?? door.PromptText;
        holdProgressFill.parent.style.display = blockReason == null ? DisplayStyle.Flex : DisplayStyle.None;
        holdProgressFill.style.width = Length.Percent(door.HoldProgress * 100f);
        prompt.style.display = DisplayStyle.Flex;
    }
}
