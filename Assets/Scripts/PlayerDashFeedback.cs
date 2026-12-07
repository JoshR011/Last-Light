/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-07
 * Date Last Updated: 2026-12-07
 * Summary: Gives each dash a burst: a fov kick that eases back.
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
    private float baseFov;
    private float kickTime = -1f;

    private void Awake()
    {
        dash = GetComponent<PlayerDash>();
        playerCamera = GetComponentInChildren<Camera>();
        if (playerCamera != null)
        {
            baseFov = playerCamera.fieldOfView;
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
        kickTime = -1f;
        ApplyKick(0f);
    }

    private void CreateDashVolume()
    {
        // Same setup as the damage flash: a global volume on the player layer, faded by its weight.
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
        // Restart the kick on every dash.
        kickTime = 0f;

        if (dashSound != null)
        {
            // A slightly different pitch each time keeps repeated dashes from sounding copy-pasted.
            dashSound.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            dashSound.Play();
        }
    }

    private void Update()
    {
        if (kickTime < 0f) return;

        kickTime += Time.deltaTime;

        // Punch out fast, then ease back slowly; 0 = no effect, 1 = full effect.
        float strength;
        if (kickTime < kickInSeconds)
        {
            strength = kickTime / kickInSeconds;
        }
        else
        {
            float settle = (kickTime - kickInSeconds) / kickOutSeconds;
            strength = 1f - Mathf.SmoothStep(0f, 1f, settle);
            if (settle >= 1f) kickTime = -1f;
        }

        ApplyKick(strength);
    }

    private void ApplyKick(float strength)
    {
        if (playerCamera != null)
        {
            // A wider view for a moment reads as a sudden burst of speed.
            playerCamera.fieldOfView = baseFov + fovKick * strength;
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