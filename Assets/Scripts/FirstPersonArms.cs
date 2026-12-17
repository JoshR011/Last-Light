/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-11-20
 * Date Last Updated: 2026-12-16
 * Summary: Renders camera-specific arms and aligns their sleeves with the equipped weapon.
 */

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
[RequireComponent(typeof(Animator))]
[DefaultExecutionOrder(10)]
public sealed class FirstPersonArms : MonoBehaviour
{
    [Header("First-Person Arm Rendering")]
    [SerializeField] private Camera view;
    [SerializeField] private SkinnedMeshRenderer worldArms;
    [SerializeField] private Mesh viewMesh;

    private SkinnedMeshRenderer viewArms;
    private InventoryManager inventory;
    private PlayerBodyAnimation bodyAnimation;
    private Transform[] worldBones;
    private Transform[] viewBones;
    private Arm leftArm;
    private Arm rightArm;
    private bool showViewArms;
    private bool worldArmsWereHidden;
    private int gripBlendShapeIndex;

    private struct Arm
    {
        public int Elbow;
        public int Hand;
        public int[] Fingers;
        public Transform SleeveRoot;
        public float ScreenSide;
    }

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

        worldBones = worldArms.bones;
        leftArm = FindArm(animator, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, 0.14f);
        rightArm = FindArm(animator, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, 0.86f);
        if (leftArm.Elbow < 0 || rightArm.Elbow < 0 || leftArm.Hand < 0 || rightArm.Hand < 0)
        {
            enabled = false;
            return;
        }

        var armsObject = new GameObject("First Person Arms");
        armsObject.layer = worldArms.gameObject.layer;
        armsObject.transform.SetParent(worldArms.transform, false);
        viewArms = armsObject.AddComponent<SkinnedMeshRenderer>();
        viewArms.forceRenderingOff = true;
        viewArms.sharedMesh = viewMesh;
        viewArms.sharedMaterials = worldArms.sharedMaterials;
        viewArms.rootBone = worldArms.rootBone;
        CreateViewBones();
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
        FirstPersonWeapon weapon = inventory.EquippedFirstPersonWeapon;
        FirstPersonConsumable consumable = inventory.EquippedConsumable;
        showViewArms = weapon != null || consumable != null;
        if (!showViewArms) return;

        float reloadWeight = bodyAnimation != null && weapon != null ? bodyAnimation.ReloadWeight : 0f;
        CopyAnimatedPose(reloadWeight);

        Transform leftHand = viewBones[leftArm.Hand];
        Transform supportGrip = weapon != null ? weapon.SupportGrip : null;
        Vector3 leftWrist = supportGrip != null
            ? Vector3.Lerp(supportGrip.position, leftHand.position, reloadWeight)
            : leftHand.position;
        if (consumable != null) leftWrist = GetRestingHandPosition(leftWrist);
        PositionArm(leftArm, leftWrist, leftHand.rotation);

        Transform rightHand = viewBones[rightArm.Hand];
        Transform grip = weapon != null ? weapon.Grip : consumable.Grip;
        Vector3 rightWrist = grip != null ? grip.position : rightHand.position;
        Quaternion rightRotation = weapon != null && grip != null ? weapon.RightHandRotation : rightHand.rotation;
        PositionArm(rightArm, rightWrist, rightRotation);
        if (gripBlendShapeIndex >= 0)
        {
            viewArms.SetBlendShapeWeight(gripBlendShapeIndex, worldArms.GetBlendShapeWeight(gripBlendShapeIndex));
        }
    }

    private Arm FindArm(Animator animator, HumanBodyBones elbow, HumanBodyBones hand, float screenSide)
    {
        Transform handBone = animator.GetBoneTransform(hand);
        var fingers = new List<int>();
        for (int i = 0; i < worldBones.Length; i++)
        {
            Transform bone = worldBones[i];
            if (handBone != null && bone != null && bone != handBone && bone.IsChildOf(handBone))
            {
                fingers.Add(i);
            }
        }

        Transform elbowBone = animator.GetBoneTransform(elbow);
        return new Arm
        {
            Elbow = elbowBone != null ? Array.IndexOf(worldBones, elbowBone) : -1,
            Hand = handBone != null ? Array.IndexOf(worldBones, handBone) : -1,
            Fingers = fingers.ToArray(),
            ScreenSide = screenSide
        };
    }

    private void CopyAnimatedPose(float reloadWeight)
    {
        for (int i = 0; i < worldBones.Length; i++)
        {
            Transform source = worldBones[i];
            if (source == null || i == leftArm.Elbow || i == rightArm.Elbow) continue;
            if (reloadWeight > 0f)
            {
                viewBones[i].SetPositionAndRotation(bodyAnimation.ReloadViewPosition(source.position),
                    bodyAnimation.ReloadViewRotation(source.rotation));
            }
            else
            {
                viewBones[i].SetPositionAndRotation(source.position, source.rotation);
            }
        }
    }

    private void CreateViewBones()
    {
        viewBones = new Transform[worldBones.Length];
        Vector3 parentScale = viewArms.transform.lossyScale;
        for (int i = 0; i < worldBones.Length; i++)
        {
            Transform source = worldBones[i];
            if (source == null) continue;

            Transform bone = new GameObject(source.name).transform;
            bone.SetParent(viewArms.transform, false);
            Vector3 scale = source.lossyScale;
            bone.localScale = new Vector3(scale.x / parentScale.x, scale.y / parentScale.y, scale.z / parentScale.z);
            viewBones[i] = bone;
        }

        AttachSleeveRoot(ref leftArm, "Left Sleeve");
        AttachSleeveRoot(ref rightArm, "Right Sleeve");
    }

    private void AttachSleeveRoot(ref Arm arm, string name)
    {
        arm.SleeveRoot = new GameObject(name).transform;
        arm.SleeveRoot.SetParent(viewArms.transform, false);
        viewBones[arm.Elbow].SetParent(arm.SleeveRoot, false);
    }

    private Vector3 GetRestingHandPosition(Vector3 wrist)
    {
        // An idle hand can swing up into view when the camera looks down at a one-handed item.
        Vector3 resting = view.WorldToViewportPoint(wrist);
        resting.x = Mathf.Clamp(resting.x, 0.16f, 0.28f);
        resting.y = Mathf.Clamp(resting.y, -0.38f, -0.27f);
        resting.z = Mathf.Clamp(resting.z, 0.34f, 0.46f);
        return view.ViewportToWorldPoint(resting);
    }

    private void PositionArm(Arm arm, Vector3 wrist, Quaternion wristRotation)
    {
        Transform hand = viewBones[arm.Hand];

        // Keep a free hand in front of the near plane during poses that pass close to the player.
        float wristDepth = view.transform.InverseTransformPoint(wrist).z;
        wrist += view.transform.forward * Mathf.Max(0f, view.nearClipPlane + 0.095f - wristDepth);
        Quaternion handTurn = wristRotation * Quaternion.Inverse(hand.rotation);
        foreach (int index in arm.Fingers)
        {
            Transform finger = viewBones[index];
            finger.SetPositionAndRotation(wrist + handTurn * (finger.position - hand.position), handTurn * finger.rotation);
        }
        hand.SetPositionAndRotation(wrist, wristRotation);

        // Stretch the sleeve along its length so its open end stays below the frame as the hand animates.
        Transform elbow = worldBones[arm.Elbow];
        Vector3 forearm = worldBones[arm.Hand].position - elbow.position;
        float length = forearm.magnitude;
        if (length < 0.001f) return;

        float depth = Mathf.Clamp(view.transform.InverseTransformPoint(wrist).z * 0.48f, 0.16f, 0.32f);
        Vector3 root = view.ViewportToWorldPoint(new Vector3(arm.ScreenSide, -0.36f, depth));
        Vector3 sleeve = wrist - root;
        Quaternion sleeveRotation = Quaternion.LookRotation(sleeve, view.transform.up);
        Quaternion elbowRotation = Quaternion.FromToRotation(forearm, sleeve) * elbow.rotation;
        arm.SleeveRoot.SetPositionAndRotation(root, sleeveRotation);
        arm.SleeveRoot.localScale = new Vector3(1f, 1f, sleeve.magnitude / length);
        viewBones[arm.Elbow].localRotation = Quaternion.Inverse(sleeveRotation) * elbowRotation;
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
