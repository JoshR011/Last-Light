/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-11-19
 * Date Last Updated: 2026-12-07
 * Summary: Shows a nearby pickup or door interaction and its hold progress.
 */

using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class DoorInteractionPrompt : MonoBehaviour
{
    private UIDocument document;
    private VisualElement documentRoot;
    private VisualElement prompt;
    private VisualElement holdProgressFill;
    private Label promptLabel;

    private void Awake()
    {
        document = GetComponent<UIDocument>();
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
        // A UIDocument can rebuild its visual tree while this component is still enabled.
        VisualElement root = document.rootVisualElement;
        if (root != documentRoot)
        {
            documentRoot = root;
            prompt = root?.Q<VisualElement>("door-prompt");
            holdProgressFill = root?.Q<VisualElement>("door-fill");
            promptLabel = root?.Q<Label>("door-label");
            if (root != null)
            {
                root.pickingMode = PickingMode.Ignore;
            }
        }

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
        WarehouseGenerator generator = door == null ? WarehouseGenerator.GetClosestAvailable(gameObject) : null;
        if (door == null && generator == null)
        {
            prompt.style.display = DisplayStyle.None;
            return;
        }

        string blockReason = door != null ? door.GetBlockReason(gameObject) : null;
        promptLabel.text = blockReason ?? (door != null ? door.PromptText : generator.PromptText);
        holdProgressFill.parent.style.display = blockReason == null ? DisplayStyle.Flex : DisplayStyle.None;
        float progress = door != null ? door.HoldProgress : generator.HoldProgress;
        holdProgressFill.style.width = Length.Percent(progress * 100f);
        prompt.style.display = DisplayStyle.Flex;
    }

}
