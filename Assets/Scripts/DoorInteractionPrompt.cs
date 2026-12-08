/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-11-19
 * Date Last Updated: 2026-11-20
 * Summary: Shows the nearest available door interaction and its hold progress.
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
        
        HoldDoorInteraction door = HoldDoorInteraction.GetClosestAvailable(gameObject);
        WarehouseGenerator generator = door == null ? WarehouseGenerator.GetClosestAvailable(gameObject) : null;
        if (door == null && generator == null)
        {
            prompt.style.display = DisplayStyle.None;
            return;
        }

        promptLabel.text = door != null ? door.PromptText : generator.PromptText;
        float progress = door != null ? door.HoldProgress : generator.HoldProgress;
        holdProgressFill.style.width = Length.Percent(progress * 100f);
        prompt.style.display = DisplayStyle.Flex;
    }

}
