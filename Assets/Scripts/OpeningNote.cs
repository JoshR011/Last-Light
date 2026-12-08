using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public sealed class OpeningNote : MonoBehaviour
{
    [SerializeField] private Transform outdoorGround;
    [SerializeField] private Vector3[] startingSpots;
    [SerializeField] private Material paperMaterial;
    [SerializeField, TextArea(4, 12)] private string noteText;

    private const float PaperDistance = 1.75f;
    private const float GroundClearance = 0.08f;
    private static readonly Color Ink = new Color32(42, 34, 27, 255);
    private static readonly Color Paper = new Color32(233, 218, 185, 255);
    private const string MovementKeys = "WASD / Arrows\nMouse\nSpace\nLeft Shift\nC\nLeft Ctrl";
    private const string MovementActions = "Move\nLook around\nJump\nDash\nCrouch\nSlide";
    private const string ActionKeys = "Left click\nR\nF\nTab\n1–6\nHold E";
    private const string ActionNames = "Shoot\nReload\nFlashlight\nInventory\nSelect hotbar slot\nUse doors";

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

    internal void Prepare(Life player)
    {
        movement = player.GetComponent<PlayerMovement>();
        view = movement.cameraTransform;
        Quaternion facing = player.transform.rotation;
        Vector3 forward = facing * Vector3.forward;
        Vector3 position = player.transform.position;
        Vector3 paperPosition = position + forward * PaperDistance + Vector3.up * 0.06f;
        Vector3 paperNormal = Vector3.up;

        // Choose uniformly among the clearings whose ground and note location are both clear.
        var capsule = player.GetComponent<CapsuleCollider>();
        Vector3 scale = player.transform.lossyScale;
        float radius = capsule.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
        float halfHeight = Mathf.Max(radius, capsule.height * Mathf.Abs(scale.y) * 0.5f);
        Vector3 center = facing * Vector3.Scale(capsule.center, scale);
        int valid = 0;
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
            if (Physics.CheckCapsule(bottom, top, radius, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore) || Random.Range(0, ++valid) != 0)
            {
                continue;
            }

            position = (bottom + top) * 0.5f - center;
            paperNormal = noteGround.normal;
            paperPosition = noteGround.point + paperNormal * 0.035f;
        }

        if (valid == 0)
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

    internal IEnumerator Read()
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

        yield return Animate(1.4f, t => fade.color = new Color(0, 0, 0, 1f - t));
        fade.gameObject.SetActive(false);
        prompt.gameObject.SetActive(true);
        while (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame)
        {
            yield return null;
        }

        prompt.gameObject.SetActive(false);
        Transform paper = worldPaper.transform;
        Vector3 restingPosition = paper.position;
        Quaternion restingRotation = paper.rotation;
        Vector3 readPosition = view.position + view.forward * 0.65f;
        Quaternion readRotation = Quaternion.LookRotation(view.forward, view.up);
        yield return Animate(0.42f, t =>
        {
            paper.SetPositionAndRotation(Vector3.Lerp(restingPosition, readPosition, t),
                Quaternion.Slerp(restingRotation, readRotation, t));
            dim.color = new Color(0, 0, 0, 0.68f * t);
        });

        worldPaper.SetActive(false);
        Destroy(worldPaper);
        page.gameObject.SetActive(true);
        yield return Animate(0.16f, t => page.localScale = Vector3.one * Mathf.Lerp(0.91f, 1f, t));
        while (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            yield return null;
        }

        page.gameObject.SetActive(false);
        yield return Animate(0.24f, t =>
        {
            movement.SetViewPitch(Mathf.Lerp(paperPitch, 0f, t));
            dim.color = new Color(0, 0, 0, 0.68f * (1f - t));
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

    private static IEnumerator Animate(float seconds, Action<float> frame)
    {
        for (float elapsed = 0f; elapsed < seconds; elapsed += Time.unscaledDeltaTime)
        {
            frame(Mathf.SmoothStep(0f, 1f, elapsed / seconds));
            yield return null;
        }
        frame(1f);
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
        prompt = CreateText(overlay.transform, "Read Prompt", "E  Read note", 27, TextAnchor.MiddleCenter);
        prompt.color = Paper;
        Position(prompt.rectTransform, new Vector2(0f, -108f), new Vector2(270f, 48f));
        var shadow = prompt.gameObject.AddComponent<Shadow>();
        shadow.effectDistance = new Vector2(1.5f, -1.5f);
        prompt.gameObject.SetActive(false);

        Image sheet = CreateGraphic<Image>(overlay.transform, "Paper", Paper);
        page = sheet.rectTransform;
        Position(page, Vector2.zero, new Vector2(672f, 572f));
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
        Position(letter.rectTransform, new Vector2(0f, 150f), new Vector2(566f, 180f));
        Image rule = CreateGraphic<Image>(page, "Divider", new Color32(125, 96, 65, 150));
        Position(rule.rectTransform, new Vector2(0f, 44f), new Vector2(566f, 1f));
        Text heading = CreateText(page, "Controls", "CONTROLS", 16, TextAnchor.MiddleLeft);
        heading.fontStyle = FontStyle.Bold;
        Position(heading.rectTransform, new Vector2(0f, 21f), new Vector2(566f, 36f));

        CreateControlColumn(MovementKeys, MovementActions, -283f, 150f);
        CreateControlColumn(ActionKeys, ActionNames, 14f, 105f);

        Text close = CreateText(page, "Close Prompt", "Esc  Close note", 17, TextAnchor.MiddleCenter);
        close.fontStyle = FontStyle.Bold;
        Position(close.rectTransform, new Vector2(0f, -224f), new Vector2(480f, 34f));
        page.gameObject.SetActive(false);

        fade = CreateGraphic<Image>(overlay.transform, "Wake-up Fade", Color.black);
        Stretch(fade.rectTransform);
    }

    private void CreateControlColumn(string keys, string actions, float left, float keyWidth)
    {
        Text keyLabels = CreateText(page, "Keys", keys, 17, TextAnchor.UpperLeft);
        keyLabels.fontStyle = FontStyle.Bold;
        keyLabels.lineSpacing = 1.42f;
        Position(keyLabels.rectTransform, new Vector2(left + keyWidth / 2f, -102f),
            new Vector2(keyWidth, 180f));
        Text actionLabels = CreateText(page, "Actions", actions, 17, TextAnchor.UpperLeft);
        actionLabels.lineSpacing = 1.42f;
        Position(actionLabels.rectTransform, new Vector2(left + keyWidth + 78f, -102f),
            new Vector2(156f, 180f));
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
