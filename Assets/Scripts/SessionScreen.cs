using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

internal sealed class SessionScreen
{
    private static readonly Color Background = new Color32(17, 19, 22, 255);
    private static readonly Color PauseBackground = new Color32(17, 19, 22, 230);
    private static readonly Color Foreground = new Color32(237, 233, 225, 255);
    private static readonly Color DeathTitle = new Color32(230, 122, 109, 255);

    private readonly GameObject backdropCamera;
    private readonly GameObject panel;
    private readonly Image shade;
    private readonly Text title;
    private readonly Button primary;
    private readonly Text primaryLabel;
    private readonly Button restart;
    private readonly Button quit;
    private readonly Font font;

    internal SessionScreen(Transform owner, UnityAction continueAction, UnityAction restartAction, UnityAction quitAction,
        RuntimePlatform platform)
    {
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            var events = new GameObject("Menu Event System", typeof(EventSystem), typeof(InputSystemUIInputModule));
            events.transform.SetParent(owner, false);
        }

        backdropCamera = new GameObject("Menu Camera", typeof(Camera), typeof(AudioListener));
        backdropCamera.transform.SetParent(owner, false);
        Camera camera = backdropCamera.GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Background;
        camera.cullingMask = 0;
        backdropCamera.SetActive(false);

        panel = new GameObject("Session Screen", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler),
            typeof(GraphicRaycaster), typeof(Image));
        panel.transform.SetParent(owner, false);
        shade = panel.GetComponent<Image>();
        Canvas canvas = panel.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = panel.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;

        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        title = CreateText(panel.transform, "Title", "", 64);
        Position(title.rectTransform, new Vector2(0f, 82f), new Vector2(480f, 90f));
        primary = CreateButton("Play", continueAction);
        primaryLabel = primary.GetComponentInChildren<Text>();
        restart = CreateButton("Restart", restartAction);
        quit = CreateButton("Quit");
        if (platform == RuntimePlatform.WebGLPlayer)
        {
            quit.gameObject.SetActive(false);
        }
        else
        {
            quit.onClick.AddListener(quitAction);
        }
        panel.SetActive(false);
    }

    internal void ShowMenu()
    {
        Show("Last Light", Foreground, "Play", false);
    }

    internal void ShowDeath(bool canRespawn)
    {
        Show("You Died", DeathTitle, canRespawn ? "Respawn" : null, true);
    }

    internal void ShowPause()
    {
        Show("Paused", Foreground, "Resume", true, true);
    }

    internal void ShowVictory()
    {
        Show("You Win", Foreground, null, true);
    }

    private void Show(string heading, Color color, string action, bool showRestart, bool showWorld = false)
    {
        title.text = heading;
        title.color = color;
        primaryLabel.text = action;
        bool showPrimary = action != null;
        primary.gameObject.SetActive(showPrimary);
        restart.gameObject.SetActive(showRestart);
        primary.interactable = true;
        restart.interactable = true;
        quit.interactable = true;

        float restartY = showPrimary ? -68f : 0f;
        ((RectTransform)restart.transform).anchoredPosition = new Vector2(0f, restartY);
        ((RectTransform)quit.transform).anchoredPosition = new Vector2(0f, showRestart ? restartY - 68f : -68f);
        shade.color = showWorld ? PauseBackground : Background;
        backdropCamera.SetActive(!showWorld);
        panel.SetActive(true);
        (showPrimary ? primary : restart).Select();
    }

    internal void DisableActions()
    {
        primary.interactable = false;
        restart.interactable = false;
        quit.interactable = false;
    }

    internal void Hide()
    {
        panel.SetActive(false);
        backdropCamera.SetActive(false);
    }

    private Button CreateButton(string label, UnityAction action = null)
    {
        var item = new GameObject(label + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
        item.transform.SetParent(panel.transform, false);
        Position(item.GetComponent<RectTransform>(), Vector2.zero, new Vector2(244f, 54f));
        Button button = item.GetComponent<Button>();
        button.targetGraphic = item.GetComponent<Image>();
        ColorBlock colors = button.colors;
        colors.normalColor = new Color32(43, 47, 52, 255);
        colors.highlightedColor = new Color32(70, 76, 83, 255);
        colors.selectedColor = colors.highlightedColor;
        colors.pressedColor = new Color32(88, 95, 102, 255);
        button.colors = colors;
        if (action != null) button.onClick.AddListener(action);
        Text text = CreateText(item.transform, "Label", label, 25);
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = Vector2.zero;
        text.rectTransform.offsetMax = Vector2.zero;
        return button;
    }

    private Text CreateText(Transform parent, string name, string value, int size)
    {
        var item = new GameObject(name, typeof(RectTransform), typeof(Text));
        item.transform.SetParent(parent, false);
        Text text = item.GetComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.text = value;
        text.color = Foreground;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        return text;
    }

    private static void Position(RectTransform rect, Vector2 offset, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = offset;
        rect.sizeDelta = size;
    }
}
