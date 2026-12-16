/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-11-19
 * Date Last Updated: 2026-12-07
 * Summary: Tracks magazine and reserve ammo and synchronizes reload progress with audio cues.
 */

using System.Collections;
using NavKeypad;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponAmmo : MonoBehaviour
{
    [System.Serializable]
    private struct ReloadCue
    {
        [Range(0f, 1f)]
        [Tooltip("Fraction of the reload elapsed when this cue plays. Zero is the start and one is the end.")]
        public float progress;
        public AudioClip clip;
    }

    [Header("Ammo")]
    public int magazineSize = 12;
    public int reserveAmmo = 36;
    public float reloadSeconds = 1f;

    [Header("Reload Audio")]
    [SerializeField] private AudioSource reloadAudioSource;
    [SerializeField, Tooltip("List cues in the order they play during the reload.")]
    private ReloadCue[] reloadCues = System.Array.Empty<ReloadCue>();

    private int roundsInMagazine;
    private int? startingReserveAmmo;
    private bool isReloading;
    private float reloadStartTime;
    private float reloadDuration;
    private Coroutine reloadRoutine;

    // Raised every time a round is fired, so UI like the crosshair can react.
    public static event System.Action Fired;
    internal static event System.Action<Vector3> GunshotFired;

    public int RoundsInMagazine => roundsInMagazine;
    public bool IsReloading => isReloading;
    internal float ReloadProgress => isReloading && reloadDuration > 0f
        ? Mathf.Clamp01((Time.time - reloadStartTime) / reloadDuration)
        : 0f;

    internal bool HasRoundReady => Time.timeScale > 0f && !KeypadInteractionFPV.ConsumingClick && !isReloading && roundsInMagazine > 0;

    private void Awake()
    {
        startingReserveAmmo ??= reserveAmmo;
        roundsInMagazine = magazineSize;
    }

    private void OnDisable() => CancelReload();

    internal void ResetAmmo()
    {
        CancelReload();
        startingReserveAmmo ??= reserveAmmo;
        roundsInMagazine = magazineSize;
        reserveAmmo = startingReserveAmmo.Value;
    }

    private void CancelReload()
    {
        if (reloadRoutine != null)
        {
            StopCoroutine(reloadRoutine);
            reloadRoutine = null;
            reloadAudioSource?.Stop();
        }
        isReloading = false;
    }

    public bool TryUseRound()
    {
        // Weapon scripts call this right before firing; false means the shot must not happen.
        if (!HasRoundReady)
        {
            return false;
        }

        roundsInMagazine--;
        Fired?.Invoke();
        GunshotFired?.Invoke(transform.position);
        return true;
    }

    public void OnReload(InputValue value)
    {
        // PlayerInput broadcasts Reload to the active weapon, including on button release.
        if (value.isPressed)
        {
            TryStartReload();
        }
    }

    internal bool TryStartReload()
    {
        if (!isActiveAndEnabled || Time.timeScale <= 0f || isReloading || roundsInMagazine >= magazineSize || reserveAmmo <= 0)
        {
            return false;
        }

        reloadRoutine = StartCoroutine(ReloadMagazine());
        return true;
    }

    public void AddReserveAmmo(int amount)
    {
        // Ammo can be picked up for a holstered gun before its Awake runs.
        startingReserveAmmo ??= reserveAmmo;
        reserveAmmo += amount;
    }

    private IEnumerator ReloadMagazine()
    {
        isReloading = true;
        reloadStartTime = Time.time;
        reloadDuration = Mathf.Max(0f, reloadSeconds);

        if (reloadAudioSource != null)
        {
            foreach (ReloadCue cue in reloadCues)
            {
                if (cue.clip == null) continue;

                // Absolute cue times keep the sounds aligned with ReloadProgress despite frame delays.
                float untilCue = reloadStartTime + Mathf.Clamp01(cue.progress) * reloadDuration - Time.time;
                if (untilCue > 0f) yield return new WaitForSeconds(untilCue);
                reloadAudioSource.PlayOneShot(cue.clip, 0.75f);
            }
        }

        float timeRemaining = reloadStartTime + reloadDuration - Time.time;
        yield return new WaitForSeconds(Mathf.Max(0f, timeRemaining));

        // Only move as many rounds as the magazine needs and the reserve has.
        int roundsLoaded = Mathf.Min(magazineSize - roundsInMagazine, reserveAmmo);
        roundsInMagazine += roundsLoaded;
        reserveAmmo -= roundsLoaded;

        isReloading = false;
        reloadRoutine = null;
    }
}
