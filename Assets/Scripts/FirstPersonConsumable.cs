/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-16
 * Date Last Updated: 2026-12-16
 * Summary: Positions a held consumable in the first-person view and supplies its hand grip.
 */

using UnityEngine;

[DisallowMultipleComponent]
public sealed class FirstPersonConsumable : MonoBehaviour
{
    [Header("Hand Grip")]
    [SerializeField] private Transform grip;

    private Vector3 restPosition;

    internal Transform Grip => grip;

    private void Awake()
    {
        restPosition = transform.localPosition;
    }

    internal void ApplyPose(Transform view, Vector3 offset)
    {
        transform.localPosition = restPosition + transform.parent.InverseTransformVector(view.TransformVector(offset));
    }
}
