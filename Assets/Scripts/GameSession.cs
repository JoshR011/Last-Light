/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-12-06
 * Date Last Updated: 2026-12-07
 * Summary: Manages the opening tutorial, pause, lives, respawns, gem collection, and victory.
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-20)]
public class GameSession : MonoBehaviour
{
    private enum State { Playing, ViewingMap, Paused, Dead, Won, Transitioning }

    [Header("Player and Lives")]
    [SerializeField, Min(1)] private int startingLives = 3;
    [SerializeField] private Life player;
    [SerializeField] private PlayerHud mapHud;

    [Header("Opening Tutorial")]
    [SerializeField] private OpeningNote openingNote;
    [SerializeField] private GameObject[] openingZombieRoots;
    [SerializeField, Min(0f)] private float openingGraceSeconds = 10f;

    private const string MenuScenePath = "Assets/Scenes/Menu.unity";
    private const int SpawnAttempts = 64;
    private const float SpawnClearance = 0.08f;
    private const float MinimumDistanceFromDeath = 5f;
    private const float MinimumDistanceFromEnemy = 4f;
    internal const int RequiredGems = 2;

    private readonly HashSet<GemColor> collectedGems = new HashSet<GemColor>();
    private State state = State.Transitioning;
    private int livesRemaining;
    private DockHouseTravel travel;
    private PlayerInput playerInput;
    private PlayerMovement movement;
    private bool pauseRequested;
    private bool restorePlayerInput;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private SessionScreen screen;
    private AudioSource deathCue;
    private readonly List<GameObject> suspendedZombies = new List<GameObject>();

    internal int GemCount => collectedGems.Count;
    internal bool HasBothGems => GemCount == RequiredGems;
    internal bool IsPlaying => state == State.Playing;
    internal bool BossDefeated { get; private set; }

    private void Awake()
    {
        if (player == null)
        {
            Debug.LogError("Assign the map player to Game Session.", this);
            enabled = false;
            return;
        }

        travel = player.GetComponent<DockHouseTravel>();
        playerInput = player.GetComponent<PlayerInput>();
        movement = player.GetComponent<PlayerMovement>();
        startPosition = player.transform.position;
        startRotation = player.transform.rotation;
        screen = new SessionScreen(transform, HandlePrimaryMenuAction, Restart, Quit, Application.platform,
            percent => movement?.SetMouseSensitivity(percent));
    }

    private void Start()
    {
        livesRemaining = Mathf.Max(1, startingLives);
        player.gameObject.SetActive(false);
        if (openingNote != null)
        {
            foreach (GameObject root in openingZombieRoots)
            {
                if (root != null && root.activeSelf)
                {
                    suspendedZombies.Add(root);
                    root.SetActive(false);
                }
            }
        }
        PauseGameplay(showCursor: false);
        StartCoroutine(BeginRun());
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        bool canPause = state == State.Playing && (travel == null || !travel.IsTransitioning);
        if (keyboard != null && keyboard.mKey.wasPressedThisFrame)
        {
            if (state == State.ViewingMap)
            {
                ResumeGameplay();
                return;
            }
            if (canPause && !InventoryManager.IsInventoryOpen && mapHud != null && mapHud.HasMap)
            {
                ShowGameplayPause(State.ViewingMap);
                return;
            }
        }

        if (keyboard != null && keyboard.pKey.wasPressedThisFrame)
        {
            if (state == State.Paused)
            {
                HandlePrimaryMenuAction();
            }
            else if (state == State.ViewingMap)
            {
                ShowGameplayPause(State.Paused);
            }
            else if (state == State.Playing)
            {
                pauseRequested = !pauseRequested;
            }
        }

        if (pauseRequested && canPause)
        {
            ShowGameplayPause(State.Paused);
        }
    }

    private void ShowGameplayPause(State pauseState)
    {
        if (state == State.Playing)
        {
            restorePlayerInput = playerInput != null && playerInput.inputIsActive;
            if (restorePlayerInput)
            {
                playerInput.DeactivateInput();
            }
        }

        pauseRequested = false;
        state = pauseState;
        bool viewingMap = pauseState == State.ViewingMap;
        PauseGameplay(showCursor: !viewingMap);
        AudioListener.pause = true;
        SetMapVisible(viewingMap);
        if (!viewingMap)
        {
            screen.ShowPause(movement?.MouseSensitivityPercent);
        }
    }

    internal bool HandlePlayerDeath(Life deadPlayer)
    {
        if (!isActiveAndEnabled || deadPlayer != player)
        {
            return false;
        }

        if (state == State.Playing || state == State.Paused || state == State.ViewingMap)
        {
            pauseRequested = false;
            restorePlayerInput = false;
            SetMapVisible(false);
            AudioListener.pause = false;
            livesRemaining--;
            state = State.Transitioning;
            StartCoroutine(ShowDeath());
        }
        return true;
    }

    internal bool TryCollectGem(Life collector, GemColor color) =>
        state == State.Playing && collector == player && collectedGems.Add(color);

    internal void HandleBossDefeat()
    {
        if (BossDefeated || travel == null || !travel.IsInBossRoom) return;

        BossDefeated = true;
        state = State.Won;
        pauseRequested = false;
        SetMapVisible(false);
        StopDeathCue();
        player.gameObject.SetActive(false);
        PauseGameplay();
        AudioListener.pause = true;
        screen.ShowVictory();
    }

    private IEnumerator ShowDeath()
    {
        // Door travel must finish moving the player before their root can be disabled.
        while (travel != null && travel.IsTransitioning)
        {
            yield return null;
        }
        if (BossDefeated) yield break;

        deathCue = player.GetComponent<PlayerHealthAudio>()?.PlayDeath(false);
        player.gameObject.SetActive(false);
        screen.ShowDeath(livesRemaining > 0);
        PauseGameplay();
        state = State.Dead;

        if (deathCue != null)
        {
            AudioSource cue = deathCue;
            yield return new WaitForSecondsRealtime(cue.clip.length);
            if (deathCue == cue)
            {
                StopDeathCue();
            }
        }
    }

    private void HandlePrimaryMenuAction()
    {
        bool canRespawn = state == State.Dead && livesRemaining > 0;
        if (state != State.Paused && !canRespawn)
        {
            return;
        }

        BeginTransition();
        StartCoroutine(canRespawn ? Respawn() : ResumeAfterMenu());
    }

    private void Restart()
    {
        if (state != State.Paused && state != State.Dead && state != State.Won)
        {
            return;
        }

        BeginTransition();
        StopDeathCue();
        SceneManager.LoadSceneAsync(MenuScenePath, LoadSceneMode.Single);
    }

    private void BeginTransition()
    {
        if (state == State.Paused)
        {
            PlayerPrefs.Save();
        }
        state = State.Transitioning;
        screen.DisableActions();
    }

    private IEnumerator ResumeAfterMenu()
    {
        // Let the UI click finish before enabling the player's fire input.
        yield return null;
        ResumeGameplay();
    }

    private IEnumerator BeginRun()
    {
        // Give the rest of the map a frame to initialize before placing the opening note.
        yield return null;
        if (openingNote != null)
        {
            Physics.SyncTransforms();
            openingNote.PrepareTutorial(player);
            player.gameObject.SetActive(true);
            Physics.SyncTransforms();
            restorePlayerInput = playerInput != null && playerInput.inputIsActive;
            if (restorePlayerInput)
            {
                playerInput.DeactivateInput();
            }
            yield return openingNote.ShowTutorial();
        }
        ResumeGameplay();
        if (suspendedZombies.Count > 0)
        {
            StartCoroutine(RestoreZombiesAfterOpening());
        }
    }

    private IEnumerator RestoreZombiesAfterOpening()
    {
        yield return new WaitForSeconds(openingGraceSeconds);

        // Outdoor roots must stay suspended during door travel or while the player is inside.
        while (state != State.Playing || player.gameObject.scene != gameObject.scene ||
               (travel != null && travel.IsTransitioning))
        {
            yield return null;
        }

        foreach (GameObject root in suspendedZombies)
        {
            if (root != null)
            {
                root.SetActive(true);
            }
        }
        suspendedZombies.Clear();
    }

    private IEnumerator Respawn()
    {
        yield return null;
        if (BossDefeated) yield break;
        StopDeathCue();

        Transform bossSpawn = travel != null ? travel.BossRespawnPoint : null;
        AsyncOperation unloadInterior = travel != null && bossSpawn == null ? travel.ReturnToMapForRespawn() : null;
        if (unloadInterior != null)
        {
            yield return unloadInterior;
        }

        player.GetComponent<PlayerCrouchSlide>()?.ResetForRespawn();
        movement?.ResetForRespawn();
        player.GetComponent<PlayerDash>()?.ResetForRespawn();
        Vector3 position = bossSpawn != null ? bossSpawn.position : FindRespawnPosition();
        Quaternion rotation = bossSpawn != null ? bossSpawn.rotation : startRotation;
        player.transform.SetPositionAndRotation(position, rotation);
        if (player.TryGetComponent(out Rigidbody body))
        {
            body.position = position;
            body.rotation = rotation;
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
        player.RestorePlayerHealth();
        ResumeGameplay();
    }

    private Vector3 FindRespawnPosition()
    {
        if (!player.TryGetComponent(out CapsuleCollider capsule))
        {
            return startPosition;
        }

        NavMeshTriangulation mesh = NavMesh.CalculateTriangulation();
        if (mesh.indices.Length < 3)
        {
            return startPosition;
        }

        Vector3 scale = player.transform.lossyScale;
        float radius = capsule.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
        float halfHeight = Mathf.Max(capsule.height * Mathf.Abs(scale.y) * 0.5f, radius);
        Vector3 capsuleCenter = startRotation * Vector3.Scale(capsule.center, scale);
        int enemyLayers = LayerMask.GetMask("Enemy");
        Vector3 deathPosition = player.transform.position;

        for (int attempt = 0; attempt < SpawnAttempts; attempt++)
        {
            int index = Random.Range(0, mesh.indices.Length / 3) * 3;
            Vector3 first = mesh.vertices[mesh.indices[index]];
            Vector3 second = mesh.vertices[mesh.indices[index + 1]];
            Vector3 third = mesh.vertices[mesh.indices[index + 2]];
            Vector3 point = Vector3.Lerp(first, Vector3.Lerp(second, third, Random.value), Mathf.Sqrt(Random.value));

            if ((point - deathPosition).sqrMagnitude < MinimumDistanceFromDeath * MinimumDistanceFromDeath ||
                !Physics.Raycast(point + Vector3.up, Vector3.down, out RaycastHit ground,
                    2f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || ground.normal.y < 0.5f ||
                Physics.CheckSphere(ground.point, MinimumDistanceFromEnemy, enemyLayers, QueryTriggerInteraction.Ignore))
            {
                continue;
            }

            Vector3 bottom = ground.point + Vector3.up * (radius + SpawnClearance);
            Vector3 top = bottom + Vector3.up * ((halfHeight - radius) * 2f);
            if (!Physics.CheckCapsule(bottom, top, radius, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                return (bottom + top) * 0.5f - capsuleCenter;
            }
        }

        // The authored starting point remains available if the sampled spots are blocked.
        return startPosition;
    }

    private void SetMapVisible(bool visible)
    {
        if (mapHud != null) mapHud.SetMapVisible(visible);
    }

    private void PauseGameplay(bool showCursor = true)
    {
        Time.timeScale = 0f;
        Cursor.lockState = showCursor ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = showCursor;
    }

    private void ResumeGameplay()
    {
        if (BossDefeated) return;

        SetMapVisible(false);
        screen.Hide();
        player.gameObject.SetActive(true);
        Physics.SyncTransforms();
        if (restorePlayerInput && playerInput.isActiveAndEnabled)
        {
            playerInput.ActivateInput();
        }
        restorePlayerInput = false;
        state = State.Playing;
        bool inventoryOpen = InventoryManager.IsInventoryOpen;
        Time.timeScale = inventoryOpen ? 0f : 1f;
        AudioListener.pause = inventoryOpen;
        Cursor.lockState = inventoryOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = inventoryOpen;
    }

    private void StopDeathCue()
    {
        if (deathCue != null)
        {
            deathCue.Stop();
            Destroy(deathCue.gameObject);
            deathCue = null;
        }
    }

    private void OnDestroy()
    {
        if (screen != null && state != State.Playing)
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
    }

    private void Quit()
    {
        if (state != State.Paused && state != State.Dead && state != State.Won)
        {
            return;
        }

        BeginTransition();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
