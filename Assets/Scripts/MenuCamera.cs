/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-16
 * Date Last Updated: 2026-12-16
 * Summary: Plays the main menu's camera shots and masks the cuts with fades.
 */

using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Camera))]
public sealed class MenuCamera : MonoBehaviour
{
    [Serializable]
    private struct Shot
    {
        [Header("Camera Path")]
        public Vector3 start;
        public Vector3 end;
        public Vector3 lookAt;

        [Header("Lens")]
        [Range(20f, 90f)] public float fieldOfView;
    }

    [Header("Camera Sequence")]
    [SerializeField] private Shot[] shots;

    [Header("Shot Transition")]
    [SerializeField] private Image transition;

    private const float ShotSeconds = 8f;
    private const float FadeSeconds = 0.35f;

    private Camera view;
    private double startedAt;

    private void OnEnable()
    {
        if (shots == null || shots.Length == 0)
        {
            enabled = false;
            return;
        }

        view = GetComponent<Camera>();
        startedAt = Time.unscaledTimeAsDouble;
        LateUpdate();
    }

    private void LateUpdate()
    {
        double elapsedSeconds = Time.unscaledTimeAsDouble - startedAt;
        int shotIndex = (int)(elapsedSeconds / ShotSeconds % shots.Length);
        float shotElapsedSeconds = (float)(elapsedSeconds % ShotSeconds);
        Shot shot = shots[shotIndex];

        Vector3 position = Vector3.Lerp(shot.start, shot.end, shotElapsedSeconds / ShotSeconds);
        view.transform.SetPositionAndRotation(position, Quaternion.LookRotation(shot.lookAt - position));
        view.fieldOfView = shot.fieldOfView;

        if (transition != null)
        {
            // The first shot is already visible when the menu opens.
            float fadeIn = elapsedSeconds < ShotSeconds ? 0f : 1f - Mathf.Clamp01(shotElapsedSeconds / FadeSeconds);
            float fadeOut = Mathf.InverseLerp(ShotSeconds - FadeSeconds, ShotSeconds, shotElapsedSeconds);
            float opacity = Mathf.SmoothStep(0f, 1f, Mathf.Max(fadeIn, fadeOut));
            transition.color = new Color(0.04f, 0.05f, 0.06f, opacity);
        }
    }
}
