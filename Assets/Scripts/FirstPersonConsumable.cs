using UnityEngine;

[DisallowMultipleComponent]
public sealed class FirstPersonConsumable : MonoBehaviour
{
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
