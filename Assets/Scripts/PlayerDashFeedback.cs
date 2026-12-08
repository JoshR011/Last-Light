/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-07
 * Date Last Updated: 2026-12-07
 * Summary: Plays the dash sound and briefly widens the camera view with a post-processing effect.
 */

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(PlayerDash))]
public class PlayerDashFeedback : MonoBehaviour
{
    [Header("Field of View Kick")]
    [Min(0f)] public float fovKick = 12f;
    [Min(0.01f)] public float kickInSeconds = 0.06f;
    [Min(0.01f)] public float kickOutSeconds = 0.35f;

    [Header("Screen Effect")]
    public VolumeProfile dashProfile;

    [Header("Sound")]
    public AudioSource dashSound;
    [Range(0f, 0.3f)] public float pitchVariation = 0.08f;

    private PlayerDash dash;
    private Camera playerCamera;
    private Volume dashVolume;
    private float restingFieldOfView;
    private float effectElapsedSeconds = -1f;

    private void Awake()
    {
        dash = GetComponent<PlayerDash>();
        playerCamera = GetComponentInChildren<Camera>();
        if (playerCamera != null)
        {
            restingFieldOfView = playerCamera.fieldOfView;
            if (dashProfile != null) CreateDashVolume();
        }
    }

    private void OnEnable()
    {
        dash.Dashed += OnDashed;
    }

    private void OnDisable()
    {
        dash.Dashed -= OnDashed;
        effectElapsedSeconds = -1f;
        ApplyDashEffect(0f);
    }

    private void CreateDashVolume()
    {
        // Put the effect on the player layer so it follows the player camera's volume mask.
        UniversalAdditionalCameraData cameraData = playerCamera.GetUniversalAdditionalCameraData();
        cameraData.renderPostProcessing = true;
        cameraData.volumeLayerMask |= 1 << gameObject.layer;

        GameObject volumeObject = new GameObject("Player Dash Volume");
        volumeObject.transform.SetParent(transform, false);
        volumeObject.layer = gameObject.layer;
        dashVolume = volumeObject.AddComponent<Volume>();
        dashVolume.isGlobal = true;
        dashVolume.priority = 90f;
        dashVolume.weight = 0f;
        dashVolume.sharedProfile = dashProfile;
        dashVolume.enabled = false;
    }

    private void OnDashed()
    {
        effectElapsedSeconds = 0f;

        if (dashSound != null)
        {
            // Vary the pitch so successive dashes sound less repetitive.
            dashSound.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            dashSound.Play();
        }
    }

    private void Update()
    {
        if (effectElapsedSeconds < 0f) return;

        effectElapsedSeconds += Time.deltaTime;

        // A fast onset emphasizes the dash impulse, then an eased return avoids a camera snap.
        float strength;
        if (effectElapsedSeconds < kickInSeconds)
        {
            strength = effectElapsedSeconds / kickInSeconds;
        }
        else
        {
            float returnProgress = (effectElapsedSeconds - kickInSeconds) / kickOutSeconds;
            strength = 1f - Mathf.SmoothStep(0f, 1f, returnProgress);
            if (returnProgress >= 1f) effectElapsedSeconds = -1f;
        }

        ApplyDashEffect(strength);
    }

    private void ApplyDashEffect(float strength)
    {
        if (playerCamera != null)
        {
            playerCamera.fieldOfView = restingFieldOfView + fovKick * strength;
        }

        if (dashVolume != null)
        {
            dashVolume.weight = strength;
            dashVolume.enabled = strength > 0f;
        }
    }

    private void OnDestroy()
    {
        if (dashVolume != null) Destroy(dashVolume.gameObject);
    }
}
