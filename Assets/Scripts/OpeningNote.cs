/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-07
 * Date Last Updated: 2026-12-07
 * Summary: Places the player at a safe starting spot and presents the story and controls on a note.
 */

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public sealed class OpeningNote : MonoBehaviour
{
    [Header("Starting Area")]
    [SerializeField] private Transform outdoorGround;
    [SerializeField] private Vector3[] startingSpots;

    [Header("Tutorial Paper")]
    [SerializeField] private Material paperMaterial;
    [SerializeField, TextArea(4, 12)] private string noteText;

    private const float PaperDistance = 1.75f;
    private const float GroundClearance = 0.08f;
    private static readonly Color Ink = new Color32(42, 34, 27, 255);
    private static readonly Color Paper = new Color32(233, 218, 185, 255);
    private static readonly (string Key, string Action)[] MovementAndCombatControls =
    {
        ("(WASD / Arrow Keys)", "Move"),
        ("(Mouse)", "Look Around"),
        ("(Space)", "Jump"),
        ("(Left Shift)", "Dash"),
        ("(C)", "Toggle Crouch"),
        ("(Left Ctrl)", "Slide, Crouch or Stand"),
        ("(Left Click)", "Shoot / Use Selected Consumable"),
        ("(R)", "Reload"),
        ("(F)", "Toggle Flashlight"),
        ("(1–6)", "Select Hotbar Slot"),
        ("(P)", "Pause / Resume"),
        ("(M)", "Open / Close Map")
    };
    private static readonly (string Key, string Action)[] InteractionAndInventoryControls =
    {
        ("(E)", "Read Note / Pick Up Loot"),
        ("Hold (E)", "Use Doors / Start Generator"),
        ("Walk over Fuse", "Collect Generator Fuse"),
        ("(Tab)", "Open / Close Inventory"),
        ("(Left Click)", "Click Menu or Keypad Buttons"),
        ("(Left Click)", "Use a Hotbar Consumable"),
        ("(Left or Right Click)", "Equip a Hotbar Weapon"),
        ("(Double Left-Click)", "Use an Inventory Consumable"),
        ("(Left-Click and Drag)", "Move Items Between Slots"),
        ("(WASD / Arrow Keys)", "Navigate Menus"),
        ("(Enter)", "Confirm Menu Selection")
    };

    private Font font;
    private GameObject overlay;
    private Image fade;
    private Image dim;
    private Text prompt;
    private RectTransform page;
    private GameObject worldPaper;
    private Transform view;
    private PlayerMovement movement;
    private float paperPitch;

    internal void PrepareTutorial(Life player)
    {
        movement = player.GetComponent<PlayerMovement>();
        view = movement.cameraTransform;
        Quaternion facing = player.transform.rotation;
        Vector3 forward = facing * Vector3.forward;
        Vector3 position = player.transform.position;
        Vector3 paperPosition = position + forward * PaperDistance + Vector3.up * 0.06f;
        Vector3 paperNormal = Vector3.up;

        var capsule = player.GetComponent<CapsuleCollider>();
        Vector3 scale = player.transform.lossyScale;
        float radius = capsule.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
        float halfHeight = Mathf.Max(radius, capsule.height * Mathf.Abs(scale.y) * 0.5f);
        Vector3 center = facing * Vector3.Scale(capsule.center, scale);
        int validClearingCount = 0;
        foreach (Vector3 spot in startingSpots)
        {
            if (!FindOutdoorGround(spot, out RaycastHit ground) ||
                !FindOutdoorGround(spot + forward * PaperDistance, out RaycastHit noteGround) ||
                Mathf.Abs(ground.point.y - noteGround.point.y) > 0.6f)
            {
                continue;
            }

            Vector3 bottom = ground.point + Vector3.up * (radius + GroundClearance);
            Vector3 top = bottom + Vector3.up * (2f * (halfHeight - radius));
            if (Physics.CheckCapsule(bottom, top, radius, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                continue;
            }

            // Replacing the current choice with probability 1/count gives each valid clearing an equal chance.
            validClearingCount++;
            if (Random.Range(0, validClearingCount) != 0)
            {
                continue;
            }

            position = (bottom + top) * 0.5f - center;
            paperNormal = noteGround.normal;
            paperPosition = noteGround.point + paperNormal * 0.035f;
        }

        if (validClearingCount == 0)
        {
            // A changed map can block a clearing. Fall back to its authored starting position.
            if (FindOutdoorGround(paperPosition, out RaycastHit noteGround))
            {
                paperNormal = noteGround.normal;
                paperPosition = noteGround.point + paperNormal * 0.035f;
            }
            Debug.LogWarning("Opening Note is using the authored player spawn because the clearings are blocked.", this);
        }

        player.transform.SetPositionAndRotation(position, facing);
        Rigidbody body = player.GetComponent<Rigidbody>();
        body.position = position;
        body.rotation = facing;
        Vector3 toPaper = paperPosition - view.position;
        paperPitch = Mathf.Atan2(-toPaper.y, Vector3.Dot(toPaper, forward)) * Mathf.Rad2Deg;
        movement.SetViewPitch(paperPitch);

        worldPaper = GameObject.CreatePrimitive(PrimitiveType.Quad);
        worldPaper.name = "Paper on the ground";
        worldPaper.transform.SetParent(transform, false);
        worldPaper.GetComponent<Collider>().enabled = false;
        worldPaper.GetComponent<Renderer>().sharedMaterial = paperMaterial;
        worldPaper.transform.SetPositionAndRotation(paperPosition,
            Quaternion.LookRotation(-paperNormal, Vector3.ProjectOnPlane(forward, paperNormal)));
        worldPaper.transform.localScale = new Vector3(0.53f, 0.46f, 1f);
        CreateOverlay();
    }

    private bool FindOutdoorGround(Vector3 point, out RaycastHit hit)
    {
        return Physics.Raycast(point + Vector3.up * 14f, Vector3.down, out hit, 28f,
                   Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
               hit.collider.transform.IsChildOf(outdoorGround) &&
               hit.normal.y >= 0.93f && !LakeWater.ContainsFeet(hit.point);
    }

    internal IEnumerator ShowTutorial()
    {
        PlayerHud hud = FindFirstObjectByType<PlayerHud>();
        Canvas hudCanvas = hud != null ? hud.GetComponent<Canvas>() : null;
        bool restoreHud = hudCanvas != null && hudCanvas.enabled;
        if (restoreHud)
        {
            hudCanvas.enabled = false;
        }
        WeaponAmmo equipped = InventoryManager.EquippedAmmo;
        bool restoreWeapon = equipped != null && equipped.gameObject.activeSelf;
        if (restoreWeapon)
        {
            equipped.gameObject.SetActive(false);
        }

        yield return AnimateUnscaled(1.4f, progress => fade.color = new Color(0, 0, 0, 1f - progress));
        fade.gameObject.SetActive(false);
        prompt.gameObject.SetActive(true);
        while (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame)
        {
            yield return null;
        }

        prompt.gameObject.SetActive(false);
        yield return LiftPaperIntoView();
        worldPaper.SetActive(false);
        Destroy(worldPaper);
        page.gameObject.SetActive(true);

        // Check Enter while the page scales in so a quick press is still honored.
        IEnumerator expandPage = AnimateUnscaled(0.16f,
            progress => page.localScale = Vector3.one * Mathf.Lerp(0.91f, 1f, progress));
        while (!WasCloseKeyPressed() && expandPage.MoveNext())
        {
            yield return null;
        }
        while (!WasCloseKeyPressed())
        {
            yield return null;
        }

        page.gameObject.SetActive(false);
        yield return AnimateUnscaled(0.24f, progress =>
        {
            movement.SetViewPitch(Mathf.Lerp(paperPitch, 0f, progress));
            dim.color = new Color(0, 0, 0, 0.68f * (1f - progress));
        });
        if (restoreHud)
        {
            hudCanvas.enabled = true;
        }
        if (restoreWeapon)
        {
            equipped.gameObject.SetActive(true);
        }
        Destroy(overlay);
    }

    private IEnumerator LiftPaperIntoView()
    {
        Transform paper = worldPaper.transform;
        Vector3 restingPosition = paper.position;
        Quaternion restingRotation = paper.rotation;
        Vector3 readPosition = view.position + view.forward * 0.65f;
        Quaternion readRotation = Quaternion.LookRotation(view.forward, view.up);
        return AnimateUnscaled(0.42f, progress =>
        {
            paper.SetPositionAndRotation(Vector3.Lerp(restingPosition, readPosition, progress),
                Quaternion.Slerp(restingRotation, readRotation, progress));
            dim.color = new Color(0, 0, 0, 0.68f * progress);
        });
    }

    private static bool WasCloseKeyPressed()
    {
        Keyboard keyboard = Keyboard.current;
        return keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame);
    }

    private static IEnumerator AnimateUnscaled(float durationSeconds, Action<float> applyProgress)
    {
        // The tutorial runs while gameplay is paused, so its animations use unscaled time.
        for (float elapsed = 0f; elapsed < durationSeconds; elapsed += Time.unscaledDeltaTime)
        {
            applyProgress(Mathf.SmoothStep(0f, 1f, elapsed / durationSeconds));
            yield return null;
        }
        applyProgress(1f);
    }

    private void CreateOverlay()
    {
        overlay = new GameObject("Opening Note Screen", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        overlay.transform.SetParent(transform, false);
        Canvas canvas = overlay.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 120;
        CanvasScaler scaler = overlay.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1040f, 680f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        dim = CreateGraphic<Image>(overlay.transform, "Reading Shade", Color.clear);
        Stretch(dim.rectTransform);
        prompt = CreateText(overlay.transform, "Read Prompt", "(E) Read Note", 27, TextAnchor.MiddleCenter);
        prompt.color = new Color32(255, 150, 158, 255);
        Position(prompt.rectTransform, new Vector2(0f, -108f), new Vector2(270f, 48f));
        var shadow = prompt.gameObject.AddComponent<Shadow>();
        shadow.effectDistance = new Vector2(1.5f, -1.5f);
        prompt.gameObject.SetActive(false);

        Image sheet = CreateGraphic<Image>(overlay.transform, "Paper", Paper);
        page = sheet.rectTransform;
        Position(page, Vector2.zero, new Vector2(940f, 624f));
        Texture texture = paperMaterial.mainTexture;
        if (texture != null)
        {
            RawImage grain = CreateGraphic<RawImage>(page, "Paper Texture", new Color(1, 1, 1, 0.28f));
            grain.texture = texture;
            Stretch(grain.rectTransform);
        }

        Text letter = CreateText(page, "Message", noteText, 23, TextAnchor.UpperLeft);
        letter.resizeTextForBestFit = true;
        letter.resizeTextMinSize = 15;
        letter.resizeTextMaxSize = 23;
        Position(letter.rectTransform, new Vector2(0f, 204f), new Vector2(840f, 132f));
        Image rule = CreateGraphic<Image>(page, "Divider", new Color32(125, 96, 65, 150));
        Position(rule.rectTransform, new Vector2(0f, 126f), new Vector2(840f, 1f));

        CreateControlColumn("MOVEMENT AND COMBAT", MovementAndCombatControls, -420f);
        CreateControlColumn("INTERACTION AND INVENTORY", InteractionAndInventoryControls, 8f);

        Text close = CreateText(page, "Close Prompt", "(Enter) Close Note", 20, TextAnchor.MiddleCenter);
        close.fontStyle = FontStyle.Bold;
        Position(close.rectTransform, new Vector2(0f, -260f), new Vector2(480f, 38f));
        page.gameObject.SetActive(false);

        fade = CreateGraphic<Image>(overlay.transform, "Wake-up Fade", Color.black);
        Stretch(fade.rectTransform);
    }

    private void CreateControlColumn(string title, (string Key, string Action)[] controls, float left)
    {
        const float KeyWidth = 170f;
        const float ActionWidth = 242f;
        const float RowHeight = 26f;
        Text heading = CreateText(page, "Controls Heading", title, 17, TextAnchor.MiddleLeft);
        heading.fontStyle = FontStyle.Bold;
        Position(heading.rectTransform, new Vector2(left + (KeyWidth + ActionWidth) / 2f, 96f),
            new Vector2(KeyWidth + ActionWidth, RowHeight));

        float y = 62f;
        foreach (var control in controls)
        {
            Text key = CreateText(page, "Control Key", control.Key, 16, TextAnchor.MiddleLeft);
            key.fontStyle = FontStyle.Bold;
            Position(key.rectTransform, new Vector2(left + KeyWidth / 2f, y), new Vector2(KeyWidth, RowHeight));
            Text action = CreateText(page, "Control Action", control.Action, 16, TextAnchor.MiddleLeft);
            Position(action.rectTransform, new Vector2(left + KeyWidth + ActionWidth / 2f, y),
                new Vector2(ActionWidth, RowHeight));
            y -= RowHeight;
        }
    }

    private Text CreateText(Transform parent, string name, string text, int size, TextAnchor alignment)
    {
        Text label = CreateGraphic<Text>(parent, name, Ink);
        label.font = font;
        label.fontSize = size;
        label.alignment = alignment;
        label.text = text;
        return label;
    }

    private static T CreateGraphic<T>(Transform parent, string name, Color color) where T : Graphic
    {
        var item = new GameObject(name, typeof(RectTransform));
        item.transform.SetParent(parent, false);
        T graphic = item.AddComponent<T>();
        graphic.color = color;
        graphic.raycastTarget = false;
        return graphic;
    }

    private static void Position(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
}
