/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-16
 * Date Last Updated: 2026-12-16
 * Summary: Finds readable story notes and presents their text in a focused reading view.
 */

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public sealed class StoryNote : MonoBehaviour
{
    private const float ReadDistance = 2f;
    private const float MinimumViewAlignment = 0.72f;
    private static readonly List<StoryNote> activeNotes = new List<StoryNote>();

    private MeshRenderer paperRenderer;
    private TextMeshPro lettering;
    private Renderer inkRenderer;
    private PaperNoteView readingView;
    private Vector3 restingPosition;
    private Quaternion restingRotation;

    private void Awake()
    {
        paperRenderer = GetComponent<MeshRenderer>();
        lettering = GetComponentInChildren<TextMeshPro>();
        if (lettering != null) inkRenderer = lettering.GetComponent<Renderer>();
    }

    private void OnEnable()
    {
        if (lettering != null && inkRenderer != null) activeNotes.Add(this);
    }

    private void OnDisable()
    {
        activeNotes.Remove(this);
        EndReading();
    }

    internal static StoryNote FindReachable(Transform player, Transform view)
    {
        if (view == null) return null;

        StoryNote closest = null;
        float closestDistance = ReadDistance * ReadDistance;
        foreach (StoryNote note in activeNotes)
        {
            if (note.gameObject.scene != player.gameObject.scene) continue;

            // The visible side of the paper faces along its local negative Z axis.
            Vector3 paperFront = -note.transform.forward;
            Vector3 target = note.transform.position + paperFront * 0.02f;
            Vector3 direction = target - view.position;
            float distance = direction.sqrMagnitude;
            if (distance >= closestDistance || Vector3.Dot(paperFront, direction) >= 0f ||
                Vector3.Dot(view.forward, direction.normalized) < MinimumViewAlignment ||
                Physics.Linecast(view.position, target, WorldPickup.SolidWorldLayers, QueryTriggerInteraction.Ignore))
            {
                continue;
            }

            closest = note;
            closestDistance = distance;
        }
        return closest;
    }

    internal IEnumerator Read(Transform view, Transform overlayParent)
    {
        restingPosition = transform.position;
        restingRotation = transform.rotation;
        readingView = new PaperNoteView(overlayParent, "Story Note Screen", paperRenderer.sharedMaterial.mainTexture,
            "(Enter / Esc) Close Note");

        var messageObject = new GameObject("Message", typeof(RectTransform), typeof(TextMeshProUGUI));
        messageObject.transform.SetParent(readingView.Page, false);
        var message = messageObject.GetComponent<TextMeshProUGUI>();
        message.font = lettering.font;
        message.color = PaperNoteView.Ink;
        message.alignment = TextAlignmentOptions.TopLeft;
        message.enableAutoSizing = true;
        message.fontSizeMin = 24f;
        message.fontSizeMax = 34f;
        message.raycastTarget = false;
        message.text = lettering.text;
        PaperNoteView.Position(message.rectTransform, new Vector2(0f, 36f), new Vector2(772f, 428f));

        yield return readingView.LiftPaper(transform, view);
        paperRenderer.forceRenderingOff = true;
        inkRenderer.forceRenderingOff = true;
        yield return readingView.ShowUntilClosed(allowEscape: true);
        RestorePaper();
        yield return PaperNoteView.Animate(0.2f, progress => readingView.SetShade(1f - progress));
    }

    internal void EndReading()
    {
        if (readingView == null) return;

        RestorePaper();
        readingView.Root.SetActive(false);
        Destroy(readingView.Root);
        readingView = null;
    }

    private void RestorePaper()
    {
        transform.SetPositionAndRotation(restingPosition, restingRotation);
        paperRenderer.forceRenderingOff = false;
        inkRenderer.forceRenderingOff = false;
    }
}
