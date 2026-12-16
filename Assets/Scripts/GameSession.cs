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
    private enum State { Playing, ReadingNote, ViewingMap, Paused, Dead, Won, Transitioning }

    [Header("Player and Lives")]
    [SerializeField, Min(1)] private int startingLives = 3;
    [SerializeField] private Life player;
    [SerializeField] private PlayerHud mapHud;

    [Header("Opening Tutorial")]
    [SerializeField] private OpeningNote openingNote;
    [SerializeField] private GameObject[] openingZombieRoots;
    [SerializeField, Min(0f)] private float openingGraceSeconds = 10f;

    [Header("Main Island Respawn")]
    [SerializeField] private Transform respawnGround;
    [SerializeField] private Bounds mainIslandRespawnArea;

    private const string MenuScenePath = "Assets/Scenes/Menu.unity";
    private const int SpawnAttempts = 64;
    private const float SpawnClearance = 0.08f;
    private const float MinimumDistanceFromDeath = 5f;
    private const float MinimumDistanceFromEnemy = 4f;
    internal const int RequiredGems = 2;

    private readonly HashSet<GemColor> collectedGems = new HashSet<GemColor>();
    private State state = State.Transitioning;
    private DockHouseTravel travel;
    private PlayerInput playerInput;
    private PlayerMovement movement;
    private bool pauseRequested;
    private bool restorePlayerInput;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private SessionScreen screen;
    private AudioSource deathCue;
    private StoryNote readingNote;
    private Coroutine readingNoteRoutine;
    private Canvas hiddenReadingHud;
    private readonly List<GameObject> suspendedZombies = new List<GameObject>();

    internal int GemCount => collectedGems.Count;
    internal bool HasBothGems => GemCount == RequiredGems;
    internal bool IsPlaying => state == State.Playing;
    internal int StartingLives => Mathf.Max(1, startingLives);
    internal int LivesRemaining { get; private set; }
    internal bool BossDefeated { get; private set; }

    private void Awake()
    {
        if (player == null)
        {
            Debug.LogError("Assign the map player to Game Session.", this);
            enabled = false;
            return;
        }

        LivesRemaining = StartingLives;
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
        if (state == State.ReadingNote)
        {
            if (readingNote == null || !readingNote.isActiveAndEnabled)
            {
                StopReadingNote();
                ResumeGameplay();
            }
            return;
        }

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
            SuspendPlayerInput();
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

    internal StoryNote FindReadableStoryNote()
    {
        if (!isActiveAndEnabled || state != State.Playing || Time.timeScale <= 0f || !Application.isFocused ||
            InventoryManager.IsInventoryOpen || movement == null || !player.gameObject.activeInHierarchy ||
            player.currentHealth <= 0f || (travel != null && travel.IsTransitioning))
        {
            return null;
        }

        return StoryNote.FindReachable(player.transform, movement.cameraTransform);
    }

    internal bool TryReadStoryNote()
    {
        StoryNote note = FindReadableStoryNote();
        if (note == null) return false;

        readingNote = note;
        state = State.ReadingNote;
        pauseRequested = false;
        SuspendPlayerInput();
        PauseGameplay(showCursor: false);
        AudioListener.pause = true;

        Canvas hudCanvas = mapHud != null ? mapHud.GetComponent<Canvas>() : null;
        if (hudCanvas != null && hudCanvas.enabled)
        {
            hiddenReadingHud = hudCanvas;
            hiddenReadingHud.enabled = false;
        }

        readingNoteRoutine = StartCoroutine(ReadStoryNote());
        return true;
    }

    private IEnumerator ReadStoryNote()
    {
        yield return readingNote.Read(movement.cameraTransform, transform);
        readingNoteRoutine = null;
        StopReadingNote();
        ResumeGameplay();
    }

    private void StopReadingNote()
    {
        if (readingNoteRoutine != null) StopCoroutine(readingNoteRoutine);
        readingNoteRoutine = null;
        if (readingNote != null) readingNote.EndReading();
        readingNote = null;
        if (hiddenReadingHud != null) hiddenReadingHud.enabled = true;
        hiddenReadingHud = null;
    }

    internal bool HandlePlayerDeath(Life deadPlayer)
    {
        if (!isActiveAndEnabled || deadPlayer != player)
        {
            return false;
        }

        if (state == State.Playing || state == State.Paused || state == State.ViewingMap || state == State.ReadingNote)
        {
            if (state == State.ReadingNote) StopReadingNote();
            pauseRequested = false;
            restorePlayerInput = false;
            SetMapVisible(false);
            AudioListener.pause = false;
            LivesRemaining--;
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
        player.GetComponentInChildren<InventoryManager>(true)?.ResetForRespawn();
        screen.ShowDeath(LivesRemaining > 0);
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
        bool canRespawn = state == State.Dead && LivesRemaining > 0;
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
            startPosition = player.transform.position;
            player.gameObject.SetActive(true);
            Physics.SyncTransforms();
            SuspendPlayerInput();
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

        AsyncOperation unloadInterior = travel != null ? travel.ReturnToMapForRespawn() : null;
        if (unloadInterior != null)
        {
            yield return unloadInterior;
        }

        player.GetComponent<PlayerCrouchSlide>()?.ResetForRespawn();
        movement?.ResetForRespawn();
        player.GetComponent<PlayerDash>()?.ResetForRespawn();
        Physics.SyncTransforms();
        if (!TryFindRespawnPosition(out Vector3 position))
        {
            Debug.LogWarning("No clear spawn on the main island is available.", this);
            state = State.Dead;
            screen.ShowDeath(LivesRemaining > 0);
            yield break;
        }

        player.transform.SetPositionAndRotation(position, startRotation);
        if (player.TryGetComponent(out Rigidbody body))
        {
            body.position = position;
            body.rotation = startRotation;
            body.velocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
        player.RestorePlayerHealth();
        ResumeGameplay();
    }

    private bool TryFindRespawnPosition(out Vector3 position)
    {
        position = default;
        if (respawnGround == null || !player.TryGetComponent(out CapsuleCollider capsule))
        {
            return false;
        }

        NavMeshTriangulation mesh = NavMesh.CalculateTriangulation();
        int triangleCount = mesh.indices.Length / 3;
        int enemyLayers = LayerMask.GetMask("Enemy");
        Vector3 deathPosition = player.transform.position;
        Vector3? clearIslandFallback = null;

        for (int attempt = 0; triangleCount > 0 && attempt < SpawnAttempts; attempt++)
        {
            int index = Random.Range(0, triangleCount) * 3;
            Vector3 first = mesh.vertices[mesh.indices[index]];
            Vector3 second = mesh.vertices[mesh.indices[index + 1]];
            Vector3 third = mesh.vertices[mesh.indices[index + 2]];
            Vector3 point = Vector3.Lerp(first, Vector3.Lerp(second, third, Random.value), Mathf.Sqrt(Random.value));

            if (!TryGroundRespawnPoint(point, capsule, out Vector3 candidate))
            {
                continue;
            }

            clearIslandFallback ??= candidate;
            if ((candidate - deathPosition).sqrMagnitude >= MinimumDistanceFromDeath * MinimumDistanceFromDeath &&
                !Physics.CheckSphere(candidate, MinimumDistanceFromEnemy, enemyLayers, QueryTriggerInteraction.Ignore))
            {
                position = candidate;
                return true;
            }
        }

        // Apply the same terrain, water and clearance checks even when the NavMesh cannot provide a preferred point.
        if (TryGroundRespawnPoint(startPosition, capsule, out position)) return true;
        if (openingNote != null)
        {
            foreach (Vector3 clearing in openingNote.StartingSpots)
            {
                if (TryGroundRespawnPoint(clearing, capsule, out position)) return true;
            }
        }

        if (!clearIslandFallback.HasValue) return false;

        position = clearIslandFallback.Value;
        return true;
    }

    private bool TryGroundRespawnPoint(Vector3 point, CapsuleCollider capsule, out Vector3 position)
    {
        position = default;
        if (!mainIslandRespawnArea.Contains(point) ||
            !Physics.Raycast(point + Vector3.up, Vector3.down, out RaycastHit ground, 2f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) ||
            !ground.collider.transform.IsChildOf(respawnGround) || !mainIslandRespawnArea.Contains(ground.point) ||
            ground.normal.y < 0.5f || LakeWater.IsBelowSurface(ground.point))
        {
            return false;
        }

        Vector3 scale = player.transform.lossyScale;
        float radius = capsule.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
        float halfHeight = Mathf.Max(capsule.height * Mathf.Abs(scale.y) * 0.5f, radius);
        Vector3 bottom = ground.point + Vector3.up * (radius + SpawnClearance);
        Vector3 top = bottom + Vector3.up * ((halfHeight - radius) * 2f);
        if (Physics.CheckCapsule(bottom, top, radius, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        Vector3 capsuleCenter = startRotation * Vector3.Scale(capsule.center, scale);
        position = (bottom + top) * 0.5f - capsuleCenter;
        return true;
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

    private void SuspendPlayerInput()
    {
        restorePlayerInput = playerInput != null && playerInput.inputIsActive;
        if (restorePlayerInput) playerInput.DeactivateInput();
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
        if (state == State.ReadingNote) StopReadingNote();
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
