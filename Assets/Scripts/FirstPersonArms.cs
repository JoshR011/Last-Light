/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-11-20
 * Date Last Updated: 2026-12-06
 * Summary: Renders camera-specific arms and aligns their sleeves with the equipped weapon.
 */

using System;
using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
[RequireComponent(typeof(Animator))]
[DefaultExecutionOrder(10)]
public sealed class FirstPersonArms : MonoBehaviour
{
    private static readonly Vector3 LeftForearm = new Vector3(0.34f, 0.32f, 0.66f).normalized;
    private static readonly Vector3 RightForearm = new Vector3(-0.46f, 0.32f, 0.66f).normalized;

    [Header("First-Person Arm Rendering")]
    [SerializeField] private Camera view;
    [SerializeField] private SkinnedMeshRenderer worldArms;
    [SerializeField] private Mesh viewMesh;

    private SkinnedMeshRenderer viewArms;
    private InventoryManager inventory;
    private PlayerBodyAnimation bodyAnimation;
    private Transform leftElbow;
    private Transform rightElbow;
    private Transform leftHand;
    private Transform rightHand;
    private Transform viewLeftElbow;
    private Transform viewRightElbow;
    private Transform[] viewBones;
    private Transform[] reloadBones;
    private bool usingReloadBones;
    private bool showViewArms;
    private bool worldArmsWereHidden;
    private int gripBlendShapeIndex;

    private void Awake()
    {
        var animator = GetComponent<Animator>();
        inventory = GetComponentInChildren<InventoryManager>(true);
        bodyAnimation = GetComponent<PlayerBodyAnimation>();
        if (!animator.isHuman || view == null || worldArms == null || viewMesh == null || inventory == null)
        {
            enabled = false;
            return;
        }

        leftElbow = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
        rightElbow = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
        leftHand = animator.GetBoneTransform(HumanBodyBones.LeftHand);
        rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand);
        Transform[] bones = worldArms.bones;
        int leftIndex = Array.IndexOf(bones, leftElbow);
        int rightIndex = Array.IndexOf(bones, rightElbow);
        if (leftElbow == null || rightElbow == null || leftHand == null || rightHand == null ||
            leftIndex < 0 || rightIndex < 0)
        {
            enabled = false;
            return;
        }

        // Give the view mesh its own forearm transforms so sleeve adjustments leave the world pose intact.
        viewLeftElbow = new GameObject("View Left Forearm").transform;
        viewRightElbow = new GameObject("View Right Forearm").transform;
        viewLeftElbow.SetParent(leftElbow, false);
        viewRightElbow.SetParent(rightElbow, false);
        bones[leftIndex] = viewLeftElbow;
        bones[rightIndex] = viewRightElbow;

        var armsObject = new GameObject("First Person Arms");
        armsObject.layer = worldArms.gameObject.layer;
        armsObject.transform.SetParent(worldArms.transform, false);
        viewArms = armsObject.AddComponent<SkinnedMeshRenderer>();
        viewArms.forceRenderingOff = true;
        viewArms.sharedMesh = viewMesh;
        viewArms.sharedMaterials = worldArms.sharedMaterials;
        viewArms.rootBone = worldArms.rootBone;
        viewBones = bones;
        viewArms.bones = viewBones;
        viewArms.shadowCastingMode = ShadowCastingMode.Off;
        viewArms.updateWhenOffscreen = true;
        gripBlendShapeIndex = viewMesh.GetBlendShapeIndex("Weapon Grip");
        worldArmsWereHidden = worldArms.forceRenderingOff;
    }

    private void OnEnable()
    {
        RenderPipelineManager.beginCameraRendering += ShowForCamera;
        RenderPipelineManager.endCameraRendering += RestoreWorldArms;
    }

    private void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= ShowForCamera;
        RenderPipelineManager.endCameraRendering -= RestoreWorldArms;
        if (viewArms != null)
        {
            worldArms.forceRenderingOff = worldArmsWereHidden;
            viewArms.forceRenderingOff = true;
        }
    }

    private void LateUpdate()
    {
        showViewArms = inventory.EquippedFirstPersonWeapon != null || inventory.EquippedConsumable != null;
        if (!showViewArms) return;

        PositionForearm(viewLeftElbow, leftElbow, leftHand, LeftForearm);
        PositionForearm(viewRightElbow, rightElbow, rightHand, RightForearm);
        UpdateReloadBones();
        if (gripBlendShapeIndex >= 0)
        {
            viewArms.SetBlendShapeWeight(gripBlendShapeIndex, worldArms.GetBlendShapeWeight(gripBlendShapeIndex));
        }
    }

    private void UpdateReloadBones()
    {
        bool reloading = bodyAnimation != null && bodyAnimation.ReloadWeight > 0f;
        if (reloading != usingReloadBones)
        {
            if (reloading && reloadBones == null)
            {
                reloadBones = CreateReloadBones();
            }
            viewArms.bones = reloading ? reloadBones : viewBones;
            usingReloadBones = reloading;
        }

        if (!reloading)
        {
            return;
        }

        for (int index = 0; index < reloadBones.Length; index++)
        {
            Transform source = viewBones[index];
            if (source != null)
            {
                reloadBones[index].SetPositionAndRotation(bodyAnimation.ReloadViewPosition(source.position),
                    bodyAnimation.ReloadViewRotation(source.rotation));
            }
        }
    }

    private Transform[] CreateReloadBones()
    {
        // The camera can reframe the view mesh independently of the animated world skeleton.
        var bones = new Transform[viewBones.Length];
        Vector3 parentScale = viewArms.transform.lossyScale;
        for (int index = 0; index < bones.Length; index++)
        {
            Transform source = viewBones[index];
            if (source == null)
            {
                continue;
            }

            Transform bone = new GameObject(source.name).transform;
            bone.SetParent(viewArms.transform, false);
            Vector3 scale = source.lossyScale;
            bone.localScale = new Vector3(scale.x / parentScale.x, scale.y / parentScale.y, scale.z / parentScale.z);
            bones[index] = bone;
        }
        return bones;
    }

    private void PositionForearm(Transform viewElbow, Transform elbow, Transform hand, Vector3 viewDirection)
    {
        // Keep the hand on the grip while the sleeve approaches it from below the camera.
        Vector3 forearm = hand.position - elbow.position;
        Vector3 direction = view.transform.TransformDirection(viewDirection);
        var rotation = Quaternion.FromToRotation(forearm, direction) * elbow.rotation;
        float viewWeight = bodyAnimation != null ? 1f - bodyAnimation.ReloadWeight : 1f;
        viewElbow.SetPositionAndRotation(Vector3.Lerp(elbow.position, hand.position - direction * forearm.magnitude, viewWeight),
            Quaternion.Slerp(elbow.rotation, rotation, viewWeight));
    }

    private void ShowForCamera(ScriptableRenderContext context, Camera camera)
    {
        bool useViewArms = showViewArms && camera == view;
        worldArms.forceRenderingOff = worldArmsWereHidden || useViewArms;
        viewArms.forceRenderingOff = !useViewArms;
    }

    private void RestoreWorldArms(ScriptableRenderContext context, Camera camera)
    {
        if (camera != view) return;
        worldArms.forceRenderingOff = worldArmsWereHidden;
        viewArms.forceRenderingOff = true;
    }
}
