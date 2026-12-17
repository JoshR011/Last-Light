/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-16
 * Date Last Updated: 2026-12-16
 * Summary: Builds the shared reading overlay for tutorial paper and story notes.
 */

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

internal sealed class PaperNoteView
{
    internal static readonly Color Ink = new Color32(42, 34, 27, 255);
    private static readonly Color Paper = new Color32(233, 218, 185, 255);

    internal GameObject Root { get; }
    internal Image Shade { get; }
    internal RectTransform Page { get; }

    private readonly Font font;

    internal PaperNoteView(Transform parent, string name, Texture texture, string closePrompt)
    {
        Root = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        Root.transform.SetParent(parent, false);
        Canvas canvas = Root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 120;
        CanvasScaler scaler = Root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1040f, 680f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Shade = CreateGraphic<Image>(Root.transform, "Reading Shade", Color.clear);
        Stretch(Shade.rectTransform);
        Page = CreateGraphic<Image>(Root.transform, "Paper", Paper).rectTransform;
        Position(Page, Vector2.zero, new Vector2(940f, 624f));
        if (texture != null)
        {
            RawImage grain = CreateGraphic<RawImage>(Page, "Paper Texture", new Color(1, 1, 1, 0.28f));
            grain.texture = texture;
            Stretch(grain.rectTransform);
        }

        Text close = CreateText(Page, "Close Prompt", closePrompt, 20, TextAnchor.MiddleCenter);
        close.fontStyle = FontStyle.Bold;
        Position(close.rectTransform, new Vector2(0f, -260f), new Vector2(480f, 38f));
        Page.gameObject.SetActive(false);
    }

    internal IEnumerator LiftPaper(Transform paper, Transform view)
    {
        Vector3 restingPosition = paper.position;
        Quaternion restingRotation = paper.rotation;
        Vector3 readPosition = view.position + view.forward * 0.65f;
        Quaternion readRotation = Quaternion.LookRotation(view.forward, view.up);
        return Animate(0.42f, progress =>
        {
            paper.SetPositionAndRotation(Vector3.Lerp(restingPosition, readPosition, progress),
                Quaternion.Slerp(restingRotation, readRotation, progress));
            SetShade(progress);
        });
    }

    internal IEnumerator ShowUntilClosed(bool allowEscape = false)
    {
        Page.gameObject.SetActive(true);
        IEnumerator expandPage = Animate(0.16f,
            progress => Page.localScale = Vector3.one * Mathf.Lerp(0.91f, 1f, progress));
        while (!ClosePressed(allowEscape) && expandPage.MoveNext())
        {
            yield return null;
        }
        while (!ClosePressed(allowEscape))
        {
            yield return null;
        }
        Page.gameObject.SetActive(false);
    }

    private static bool ClosePressed(bool allowEscape)
    {
        Keyboard keyboard = Keyboard.current;
        return keyboard != null && (keyboard.enterKey.wasPressedThisFrame ||
            keyboard.numpadEnterKey.wasPressedThisFrame || (allowEscape && keyboard.escapeKey.wasPressedThisFrame));
    }

    internal void SetShade(float progress) => Shade.color = new Color(0f, 0f, 0f, 0.68f * progress);

    internal static IEnumerator Animate(float seconds, Action<float> applyProgress)
    {
        // Notes can be opened while gameplay time is paused.
        for (float elapsed = 0f; elapsed < seconds; elapsed += Time.unscaledDeltaTime)
        {
            applyProgress(Mathf.SmoothStep(0f, 1f, elapsed / seconds));
            yield return null;
        }
        applyProgress(1f);
    }

    internal Text CreateText(Transform parent, string name, string text, int size, TextAnchor alignment)
    {
        Text label = CreateGraphic<Text>(parent, name, Ink);
        label.font = font;
        label.fontSize = size;
        label.alignment = alignment;
        label.text = text;
        return label;
    }

    internal static T CreateGraphic<T>(Transform parent, string name, Color color) where T : Graphic
    {
        var item = new GameObject(name, typeof(RectTransform));
        item.transform.SetParent(parent, false);
        T graphic = item.AddComponent<T>();
        graphic.color = color;
        graphic.raycastTarget = false;
        return graphic;
    }

    internal static void Position(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    internal static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
}
