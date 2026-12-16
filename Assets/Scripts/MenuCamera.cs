using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Camera))]
public sealed class MenuCamera : MonoBehaviour
{
    [Serializable]
    private struct Shot
    {
        public Vector3 start;
        public Vector3 end;
        public Vector3 lookAt;
        [Range(20f, 90f)] public float fieldOfView;
    }

    [SerializeField] private Shot[] shots;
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
        double elapsed = Time.unscaledTimeAsDouble - startedAt;
        int shotIndex = (int)(elapsed / ShotSeconds % shots.Length);
        float shotElapsed = (float)(elapsed % ShotSeconds);
        Shot shot = shots[shotIndex];

        Vector3 position = Vector3.Lerp(shot.start, shot.end, shotElapsed / ShotSeconds);
        view.transform.SetPositionAndRotation(position, Quaternion.LookRotation(shot.lookAt - position));
        view.fieldOfView = shot.fieldOfView;

        if (transition != null)
        {
            float fadeIn = elapsed < ShotSeconds ? 0f : 1f - Mathf.Clamp01(shotElapsed / FadeSeconds);
            float fadeOut = Mathf.InverseLerp(ShotSeconds - FadeSeconds, ShotSeconds, shotElapsed);
            float opacity = Mathf.SmoothStep(0f, 1f, Mathf.Max(fadeIn, fadeOut));
            transition.color = new Color(0.04f, 0.05f, 0.06f, opacity);
        }
    }
}
