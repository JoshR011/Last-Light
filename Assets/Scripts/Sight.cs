/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-10-06
 * Date Last Updated: 2026-12-16
 * Summary: Finds the first unobstructed target inside the sensor's viewing cone.
 */

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Sight : MonoBehaviour
{
    private static int? playerLayers;
    private static Collider[] candidates = new Collider[8];
    private static readonly List<Collider> playerColliders = new List<Collider>();
    private static GameObject player;
    private static Bounds? playerBounds;
    private static int playerBoundsFrame = -1;

    private static int PlayerLayers => playerLayers ??= LayerMask.GetMask("Player");

    [Header("Viewing Cone")]
    [FormerlySerializedAs("distance")]
    public float viewDistance;
    // The angle test measures from forward to one edge, so this is half the full viewing cone.
    [FormerlySerializedAs("angle")]
    public float viewHalfAngle;

    [Header("Detection Layers")]
    // Separate filters let scenery block sight without becoming a target itself.
    [FormerlySerializedAs("objectsLayers")]
    public LayerMask targetLayers;
    [FormerlySerializedAs("obstaclesLayers")]
    public LayerMask obstacleLayers;
    [SerializeField, Tooltip("Use the tagged player's collider bounds when the Player layer contains only the player hierarchy.")]
    private bool usePlayerBounds;

    [Header("Detection Result")]
    [FormerlySerializedAs("detectedObject")]
    public Collider detectedTarget;

    private void Update()
    {
        // Replacing the result with null when nothing is visible prevents chasing a stale detection.
        detectedTarget = FindVisibleTarget();
    }

    private Collider FindVisibleTarget()
    {
        Vector3 origin = transform.position;
        if (usePlayerBounds && targetLayers.value == PlayerLayers && IsOutsidePlayerRange(origin, viewDistance))
        {
            return null;
        }

        int count = Physics.OverlapSphereNonAlloc(origin, viewDistance, candidates, targetLayers);
        while (count == candidates.Length)
        {
            // A full buffer can omit targets, so grow it and retry before choosing a visible collider.
            candidates = new Collider[candidates.Length * 2];
            count = Physics.OverlapSphereNonAlloc(origin, viewDistance, candidates, targetLayers);
        }

        Vector3 forward = transform.forward;
        for (int index = 0; index < count; index++)
        {
            if (IsTargetVisible(candidates[index], origin, forward))
            {
                return candidates[index];
            }
        }

        return null;
    }

    private static bool IsOutsidePlayerRange(Vector3 origin, float range)
    {
        if (playerBoundsFrame != Time.frameCount)
        {
            playerBoundsFrame = Time.frameCount;
            if (player == null || !player.activeInHierarchy)
            {
                player = GameObject.FindWithTag("Player");
            }

            playerBounds = null;
            if (player != null)
            {
                player.GetComponentsInChildren(false, playerColliders);
                foreach (Collider collider in playerColliders)
                {
                    if (!collider.enabled || (PlayerLayers & (1 << collider.gameObject.layer)) == 0)
                    {
                        continue;
                    }

                    Bounds bounds = collider.bounds;
                    if (playerBounds.HasValue) bounds.Encapsulate(playerBounds.Value);
                    playerBounds = bounds;
                }
            }
        }

        // A bounds check can reject a distant sensor without changing where the exact collider test starts.
        return playerBounds.HasValue && playerBounds.Value.SqrDistance(origin) > range * range;
    }

    private bool IsTargetVisible(Collider candidate, Vector3 origin, Vector3 forward)
    {
        // Test the collider center because a character's transform can be at its feet.
        Vector3 targetCenter = candidate.bounds.center;
        Vector3 directionToTarget = (targetCenter - origin).normalized;
        float angleToTarget = Vector3.Angle(forward, directionToTarget);

        // Short-circuiting avoids an obstacle query for targets outside the viewing cone.
        return angleToTarget < viewHalfAngle
            && !Physics.Linecast(origin, targetCenter, obstacleLayers);
    }
}
