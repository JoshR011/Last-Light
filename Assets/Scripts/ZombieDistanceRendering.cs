/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-16
 * Date Last Updated: 2026-12-16
 * Summary: Selects zombie model detail by distance and hides bodies obscured by fog.
 */

using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class ZombieDistanceRendering : MonoBehaviour
{
    private const float TransitionMargin = 2f;
    private static readonly HashSet<ZombieDistanceRendering> ActiveZombies = new();

    [Header("Zombie Renderers")]
    [SerializeField] private SkinnedMeshRenderer fullBody;
    [SerializeField] private SkinnedMeshRenderer distantBody;

    [Header("Detail Distance")]
    [SerializeField, Min(0f)] private float detailDistance = 20f;

    private enum Detail
    {
        Full,
        Distant,
        Hidden
    }

    private bool originalForceRenderingOff;
    private float boundsRadius;
    private Detail currentDetail;

    private void OnEnable()
    {
        if (fullBody == null || distantBody == null) return;

        // Keep the entire body inside the cutoff, including its animated bounds.
        Bounds bounds = fullBody.bounds;
        boundsRadius = bounds.extents.magnitude + Vector3.Distance(bounds.center, transform.position);
        originalForceRenderingOff = fullBody.forceRenderingOff;
        ActiveZombies.Add(this);
    }

    private void OnDisable()
    {
        if (!ActiveZombies.Remove(this)) return;
        SetDetail(Detail.Full);
    }

    internal static void UpdateForCamera(Vector3 cameraPosition, float fogCutoff)
    {
        foreach (ZombieDistanceRendering zombie in ActiveZombies)
        {
            zombie.UpdateVisibility(cameraPosition, fogCutoff);
        }
    }

    private void UpdateVisibility(Vector3 cameraPosition, float fogCutoff)
    {
        // A transition margin prevents repeated switches when the camera hovers near a cutoff.
        float distanceSquared = (transform.position - cameraPosition).sqrMagnitude;
        float hideDistance = fogCutoff + boundsRadius + (currentDetail == Detail.Hidden ? 0f : TransitionMargin);
        if (distanceSquared > hideDistance * hideDistance)
        {
            SetDetail(Detail.Hidden);
            return;
        }

        float swapDistance = detailDistance + (currentDetail == Detail.Full ? TransitionMargin : 0f);
        SetDetail(distanceSquared > swapDistance * swapDistance ? Detail.Distant : Detail.Full);
    }

    private void SetDetail(Detail detail)
    {
        if (currentDetail == detail) return;

        // Separate renderers keep a fixed mesh layout and skin the same animated bones.
        if (fullBody != null) fullBody.forceRenderingOff = detail != Detail.Full || originalForceRenderingOff;
        if (distantBody != null) distantBody.enabled = detail == Detail.Distant && !originalForceRenderingOff;
        currentDetail = detail;
    }
}
