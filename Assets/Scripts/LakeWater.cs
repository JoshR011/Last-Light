using System.Collections;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Audio;

[RequireComponent(typeof(BoxCollider))]
public sealed class LakeWater : MonoBehaviour
{
    internal const float PlayerSpeedLimit = 3.1f;
    internal const float ZombieSpeedMultiplier = 0.5f;

    [SerializeField] private Renderer surfaceRenderer;
    [SerializeField] private NavMeshSurface navigationSurface;
    [SerializeField] private AudioMixerGroup splashOutput;
    [SerializeField] private AudioClip[] footsteps;
    [SerializeField] private AudioClip[] largerSplashes;

    private static LakeWater activeLake;
    private BoxCollider waterVolume;
    private Material surfaceMaterial;
    private NavMeshData runtimeNavigation;

    private void Awake()
    {
        waterVolume = GetComponent<BoxCollider>();
        if (surfaceRenderer != null)
        {
            surfaceMaterial = surfaceRenderer.material;
        }
    }

    private IEnumerator Start()
    {
        if (navigationSurface == null)
        {
            yield break;
        }

        // Wait for the outdoor scene and its menu to finish initializing before collecting geometry.
        yield return null;

        var rebuilt = new NavMeshData(navigationSurface.agentTypeID)
        {
            position = navigationSurface.transform.position,
            rotation = navigationSurface.transform.rotation
        };

        // Keep the baked land routes available while Unity rebuilds navigation on the new lakebed.
        AsyncOperation update = navigationSurface.UpdateNavMesh(rebuilt);
        if (update == null)
        {
            Destroy(rebuilt);
            yield break;
        }

        update.completed += _ =>
        {
            if (this == null || navigationSurface == null)
            {
                Destroy(rebuilt);
                return;
            }

            navigationSurface.RemoveData();
            navigationSurface.navMeshData = rebuilt;
            runtimeNavigation = rebuilt;
            if (navigationSurface.isActiveAndEnabled)
            {
                navigationSurface.AddData();
            }
        };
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
        if (runtimeNavigation != null)
        {
            if (navigationSurface != null && navigationSurface.navMeshData == runtimeNavigation)
            {
                navigationSurface.RemoveData();
            }
            Destroy(runtimeNavigation);
        }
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
        return activeLake != null &&
            activeLake.waterVolume.bounds.Contains(feet + Vector3.up * 0.06f);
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
