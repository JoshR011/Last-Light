/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-07
 * Date Last Updated: 2026-12-07
 * Summary: Animates the lake surface, detects wading, and plays splash audio.
 */

using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(BoxCollider))]
public sealed class LakeWater : MonoBehaviour
{
    internal const float PlayerSpeedLimit = 3.1f;
    internal const float ZombieSpeedMultiplier = 0.5f;

    [Header("Water Surface")]
    [SerializeField] private Renderer surfaceRenderer;

    [Header("Splash Audio")]
    [SerializeField] private AudioMixerGroup splashOutput;
    [SerializeField] private AudioClip[] footsteps;
    [SerializeField] private AudioClip[] largerSplashes;

    private static LakeWater activeLake;
    private BoxCollider waterVolume;
    private Material surfaceMaterial;

    private void Awake()
    {
        waterVolume = GetComponent<BoxCollider>();
        if (surfaceRenderer != null)
        {
            surfaceMaterial = surfaceRenderer.material;
        }
    }

    private void OnEnable()
    {
        activeLake = this;
    }

    private void OnDisable()
    {
        if (activeLake == this)
        {
            activeLake = null;
        }
    }

    private void OnDestroy()
    {
        if (surfaceMaterial != null)
        {
            Destroy(surfaceMaterial);
        }
    }

    private void Update()
    {
        if (surfaceMaterial != null)
        {
            float time = Time.time;
            surfaceMaterial.SetTextureOffset("_BaseMap",
                new Vector2(Mathf.Repeat(time * 0.027f, 1f), Mathf.Repeat(time * 0.016f, 1f)));
        }
    }

    internal static bool ContainsFeet(Vector3 feet)
    {
        // Sample just above the ground so feet at the bottom of the trigger still count as wading.
        return activeLake != null &&
            activeLake.waterVolume.bounds.Contains(feet + Vector3.up * 0.06f);
    }

    internal static bool IsBelowSurface(Vector3 point)
    {
        if (activeLake == null) return false;

        Bounds water = activeLake.waterVolume.bounds;
        return point.y <= water.max.y && point.x >= water.min.x && point.x <= water.max.x &&
            point.z >= water.min.z && point.z <= water.max.z;
    }

    internal static bool PlaySplash(GameObject owner, ref AudioSource source, bool spatial, bool heavy = false)
    {
        LakeWater lake = activeLake;
        if (lake == null || (!heavy && source != null && source.isPlaying))
        {
            return false;
        }

        AudioClip[] clips = heavy ? lake.largerSplashes : lake.footsteps;
        if (clips == null || clips.Length == 0)
        {
            return false;
        }

        int index = Random.Range(0, clips.Length);
        if (source != null && clips.Length > 1 && clips[index] == source.clip)
        {
            index = (index + Random.Range(1, clips.Length)) % clips.Length;
        }
        if (clips[index] == null)
        {
            return false;
        }

        if (source == null)
        {
            source = owner.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = spatial ? 1f : 0f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 1.5f;
            source.maxDistance = 11f;
            source.dopplerLevel = 0f;
            source.outputAudioMixerGroup = lake.splashOutput;
        }

        source.clip = clips[index];
        source.pitch = Random.Range(0.94f, 1.06f);
        source.volume = spatial ? 0.065f : (heavy ? 0.14f : 0.105f);
        source.Play();
        return true;
    }
}
