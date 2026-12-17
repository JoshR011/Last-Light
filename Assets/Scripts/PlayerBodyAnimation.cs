/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-11-20
 * Date Last Updated: 2026-12-06
 * Summary: Drives locomotion, crouching, and weapon pose animation for the player model.
 */

using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Animator), typeof(Rigidbody), typeof(PlayerCrouchSlide))]
public class PlayerBodyAnimation : MonoBehaviour
{
    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveZ = Animator.StringToHash("MoveZ");
    private static readonly int WeaponPose = Animator.StringToHash("WeaponPose");
    private static readonly int WeaponAim = Animator.StringToHash("WeaponAim");
    private static readonly int ReloadProgress = Animator.StringToHash("ReloadProgress");
    private const float MoveDamping = 0.1f;
    private const float CrouchBlendSpeed = 8f;
    private const float WalkBlendSpeed = 2f;
    private const float AimBlendSpeed = 6f;
    private const float ElbowGuideWeight = 0.5f;
    private const float ReloadBlendFraction = 0.13f;
    private static readonly Vector3 LongGunCrouchOffset = new Vector3(0.10f, -0.02f, 0.055f);
    private static readonly Vector3 LongGunLookUpOffset = new Vector3(0.05f, -0.025f, 0.04f);

    [Header("Animation References")]
    [SerializeField] private InventoryManager inventory;
    [SerializeField] private Transform view;
    [SerializeField, FormerlySerializedAs("shoulderFlashlight")] private FlashlightController neckFlashlight;
    [SerializeField, FormerlySerializedAs("bodyMesh")] private SkinnedMeshRenderer armsMesh;

    [Header("Crouch Pose")]
    [SerializeField, Min(0f)] private float crouchDrop = 1.05f;

    private Animator animator;
    private Rigidbody body;
    private PlayerCrouchSlide stance;
    private float crouchWeight;
    private float aimWeight;
    private int gripShapeIndex = -1;
    private Vector3 standingFlashlightPosition;
    private int reloadLayer;
    private Transform rightHand;
    private Quaternion reloadViewRotation = Quaternion.identity;
    private Vector3 reloadViewOffset;

    internal FlashlightController MountedFlashlight => neckFlashlight;
    internal float ReloadWeight { get; private set; }
    internal Vector3 ReloadViewPosition(Vector3 position) => reloadViewRotation * position + reloadViewOffset;
    internal Quaternion ReloadViewRotation(Quaternion rotation) => reloadViewRotation * rotation;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        body = GetComponent<Rigidbody>();
        stance = GetComponent<PlayerCrouchSlide>();
        reloadLayer = animator.GetLayerIndex("Reload");
        if (animator.isHuman) rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand);
        if (armsMesh != null) gripShapeIndex = armsMesh.sharedMesh.GetBlendShapeIndex("Weapon Grip");
        if (neckFlashlight != null)
        {
            standingFlashlightPosition = neckFlashlight.transform.localPosition;
        }
    }

    private void Update()
    {
        Vector3 velocity = transform.InverseTransformDirection(body.velocity);
        Vector2 movement = stance.IsSliding ? Vector2.zero : new Vector2(velocity.x, velocity.z);
        Vector2 stride = Vector2.ClampMagnitude(movement, WalkBlendSpeed);

        animator.SetFloat(MoveX, stride.x, MoveDamping, Time.deltaTime);
        animator.SetFloat(MoveZ, stride.y, MoveDamping, Time.deltaTime);
        FirstPersonWeapon weapon = inventory.EquippedFirstPersonWeapon;
        animator.SetInteger(WeaponPose, weapon != null ? (int)weapon.Pose : 0);
        bool firing = weapon != null && weapon.WantsFiringPose;
        aimWeight = firing ? 1f : Mathf.MoveTowards(aimWeight, 0f, AimBlendSpeed * Time.deltaTime);
        animator.SetFloat(WeaponAim, aimWeight);
        if (reloadLayer >= 0)
        {
            float progress = weapon != null ? weapon.ReloadProgress : 0f;
            float edgeWeight = Mathf.Min(progress, 1f - progress) / ReloadBlendFraction;
            ReloadWeight = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(edgeWeight));
            animator.SetFloat(ReloadProgress, progress);
            animator.SetLayerWeight(reloadLayer, ReloadWeight);
        }
        bool holdingItem = weapon != null || inventory.EquippedConsumable != null;
        if (gripShapeIndex >= 0) armsMesh.SetBlendShapeWeight(gripShapeIndex, holdingItem ? 100f : 0f);
        crouchWeight = Mathf.MoveTowards(crouchWeight, stance.IsCrouching ? 1f : 0f, CrouchBlendSpeed * Time.deltaTime);
    }

    private void LateUpdate()
    {
        FirstPersonWeapon weapon = inventory.EquippedFirstPersonWeapon;
        if (weapon == null || rightHand == null)
        {
            return;
        }

        reloadViewRotation = Quaternion.identity;
        reloadViewOffset = Vector3.zero;
        if (ReloadWeight > 0f)
        {
            // Keep the reload below the center of the view while retaining the animated wrist motion.
            Vector3 right = transform.InverseTransformDirection(rightHand.position - view.position);
            float forward = Mathf.Max(0f, 0.58f - right.z);
            float lift = Mathf.Clamp((-0.28f - right.y) * 0.65f, -0.14f, 0.18f);
            float side = weapon.Pose == FirstPersonWeapon.AimPose.LongGun ? 0.09f * crouchWeight : 0f;
            Quaternion bodyToView = view.rotation * Quaternion.Inverse(transform.rotation);
            reloadViewRotation = Quaternion.Slerp(Quaternion.identity, bodyToView, ReloadWeight);
            reloadViewOffset = view.position - reloadViewRotation * view.position +
                view.TransformDirection(new Vector3(side, lift, forward)) * ReloadWeight;
        }

        weapon.ApplyReloadPose(ReloadViewPosition(rightHand.position), ReloadViewRotation(rightHand.rotation), ReloadWeight);
    }

    private void OnAnimatorIK(int layerIndex)
    {
        // Lower the hips while the feet keep the placement and lift from the locomotion clips.
        Vector3 leftFoot = animator.GetIKPosition(AvatarIKGoal.LeftFoot);
        Vector3 rightFoot = animator.GetIKPosition(AvatarIKGoal.RightFoot);
        Quaternion leftFootRotation = animator.GetIKRotation(AvatarIKGoal.LeftFoot);
        Quaternion rightFootRotation = animator.GetIKRotation(AvatarIKGoal.RightFoot);
        animator.bodyPosition -= transform.up * (crouchDrop * crouchWeight);
        animator.SetIKPosition(AvatarIKGoal.LeftFoot, leftFoot);
        animator.SetIKPosition(AvatarIKGoal.RightFoot, rightFoot);
        animator.SetIKPositionWeight(AvatarIKGoal.LeftFoot, crouchWeight);
        animator.SetIKPositionWeight(AvatarIKGoal.RightFoot, crouchWeight);
        animator.SetIKRotation(AvatarIKGoal.LeftFoot, leftFootRotation);
        animator.SetIKRotation(AvatarIKGoal.RightFoot, rightFootRotation);
        animator.SetIKRotationWeight(AvatarIKGoal.LeftFoot, crouchWeight);
        animator.SetIKRotationWeight(AvatarIKGoal.RightFoot, crouchWeight);

        if (neckFlashlight != null)
        {
            // Follow the stance height from the player root, away from the animated clavicle.
            neckFlashlight.transform.localPosition = standingFlashlightPosition - Vector3.up * (crouchDrop * crouchWeight);
        }

        // Keep held items within reach and leave room in front of the lens for a long gun's stock.
        float lookUp = Mathf.InverseLerp(0.25f, 1f, view.forward.y);
        float lookDown = Mathf.InverseLerp(0.45f, 1f, -view.forward.y);
        Vector3 offset = new Vector3(-0.035f * crouchWeight - 0.012f * lookUp,
            0.10f * crouchWeight + 0.14f * lookUp - 0.01f * lookDown,
            -0.17f * crouchWeight - 0.13f * lookUp + 0.08f * lookDown);
        FirstPersonWeapon weapon = inventory.EquippedFirstPersonWeapon;
        FirstPersonConsumable consumable = inventory.EquippedConsumable;
        if (weapon != null)
        {
            if (weapon.Pose == FirstPersonWeapon.AimPose.LongGun)
            {
                offset = LongGunCrouchOffset * crouchWeight + LongGunLookUpOffset * lookUp +
                    new Vector3(0f, -0.01f, 0.08f) * lookDown;
            }
            weapon.HoldOffset = offset;
            weapon.ApplyPose(aimWeight);
        }
        else if (consumable != null)
        {
            consumable.ApplyPose(view, offset * 0.6f);
        }
        PlaceHand(AvatarIKGoal.RightHand, AvatarIKHint.RightElbow, weapon != null ? weapon.Grip : consumable?.Grip);
        PlaceHand(AvatarIKGoal.LeftHand, AvatarIKHint.LeftElbow, weapon != null ? weapon.SupportGrip : null);
    }

    private void PlaceHand(AvatarIKGoal goal, AvatarIKHint elbow, Transform grip)
    {
        float weight = grip != null ? 1f - ReloadWeight : 0f;
        animator.SetIKPositionWeight(goal, weight);
        animator.SetIKRotationWeight(goal, weight);
        animator.SetIKHintPositionWeight(elbow, ElbowGuideWeight * weight);
        if (grip != null)
        {
            animator.SetIKPosition(goal, grip.position);
            animator.SetIKRotation(goal, grip.rotation);

            // Keep a slight outward bend without pulling the elbows across the chest.
            bool right = goal == AvatarIKGoal.RightHand;
            Vector3 elbowOffset = transform.right * (right ? 0.16f : -0.14f)
                - transform.up * (right ? 0.105f : 0.18f) - transform.forward * (right ? 0.40f : 0.33f);
            animator.SetIKHintPosition(elbow, grip.position + elbowOffset);
        }
    }
}
