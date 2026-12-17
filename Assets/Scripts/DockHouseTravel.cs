/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-11-06
 * Date Last Updated: 2026-12-16
 * Summary: Moves the player between a dock house and its interior while preserving the outdoor scene.
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DockHouseTravel : MonoBehaviour
{
    private const string BossScenePath = "Assets/Scenes/Boss_Fight.unity";

    [Header("Door Audio")]
    public AudioSource doorSound;
    public AudioClip doorOpenClip;
    public AudioClip doorCloseClip;

    public bool IsTransitioning { get; private set; }
    public bool IsInside { get; private set; }
    internal bool IsInBossRoom => IsInside && interiorScene.path == BossScenePath;
    internal string ExitBlockReason => IsInBossRoom && (gameSession == null || !gameSession.BossDefeated)
        ? "Defeat the Boss to Leave"
        : null;

    private Coroutine doorSoundSequence;
    private Scene exteriorScene;
    private Scene interiorScene;
    private GameSession gameSession;
    private Vector3 returnPosition;
    private Quaternion returnRotation;
    private readonly List<GameObject> suspendedRoots = new List<GameObject>();
    private Rigidbody body;
    private PlayerMovement movement;
    private PlayerDash dash;
    private PlayerInput input;
    private bool bodyWasKinematic;
    private bool movementWasEnabled;
    private bool dashWasEnabled;
    private bool inputWasEnabled;

    private void Awake()
    {
        gameSession = FindFirstObjectByType<GameSession>();
    }

    internal string GetEntryBlockReason(string scenePath)
    {
        if (scenePath != BossScenePath || (gameSession != null && gameSession.HasBothGems)) return null;

        return $"Requires Both Gems ({gameSession?.GemCount ?? 0}/{GameSession.RequiredGems})";
    }

    public void TryEnter(string scenePath, string spawnName)
    {
        if (IsTransitioning || IsInside || GetEntryBlockReason(scenePath) != null)
        {
            return;
        }

        if (transform.parent != null || !Application.CanStreamedLevelBeLoaded(scenePath))
        {
            Debug.LogError("Door travel requires a root player and an enabled destination scene: " + scenePath, this);
            return;
        }

        if (SceneManager.GetSceneByPath(scenePath).isLoaded)
        {
            Debug.LogError("The house interior is already loaded: " + scenePath + ". Start from Map with that interior closed.", this);
            return;
        }

        StartCoroutine(Enter(scenePath, spawnName));
    }

    public void TryExit()
    {
        if (!IsTransitioning && IsInside && ExitBlockReason == null && exteriorScene.IsValid() && exteriorScene.isLoaded)
        {
            StartCoroutine(Exit());
        }
    }

    internal AsyncOperation ReturnToMapForRespawn()
    {
        if (!IsInside)
        {
            return null;
        }

        RestoreExterior();
        return UnloadInterior();
    }

    private IEnumerator Enter(string scenePath, string spawnName)
    {
        IsTransitioning = true;
        exteriorScene = gameObject.scene;
        returnPosition = transform.position;
        returnRotation = transform.rotation;
        FreezePlayer();
        SuspendExterior();

        try
        {
            AsyncOperation load = SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Additive);
            if (load == null)
            {
                yield break;
            }
            yield return load;

            interiorScene = SceneManager.GetSceneByPath(scenePath);
            Transform interiorSpawn = PrepareInterior(spawnName);
            if (interiorSpawn == null)
            {
                Debug.LogError("Interior is missing spawn: " + spawnName, this);
                yield return SceneManager.UnloadSceneAsync(interiorScene);
                yield break;
            }

            SceneManager.SetActiveScene(interiorScene);
            SceneManager.MoveGameObjectToScene(gameObject, interiorScene);
            PlayDoorSounds();
            Teleport(interiorSpawn.position, interiorSpawn.rotation);
            IsInside = true;
            if (IsInBossRoom)
            {
                GetComponent<PlayerBodyAnimation>()?.MountedFlashlight?.SetUseBlocked(true);
            }
        }
        finally
        {
            // A missing spawn or failed load must not leave the outdoor world or player disabled.
            if (!IsInside)
            {
                ResumeExterior();
            }
            UnfreezePlayer();
            IsTransitioning = false;
        }
    }

    private Transform PrepareInterior(string spawnName)
    {
        Transform spawn = null;
        foreach (GameObject root in interiorScene.GetRootGameObjects())
        {
            foreach (Transform candidate in root.GetComponentsInChildren<Transform>(true))
            {
                if (candidate.name == spawnName)
                {
                    spawn = candidate;
                }
            }
            DisableInteriorViews(root);
        }
        return spawn;
    }

    private void DisableInteriorViews(GameObject root)
    {
        // Keep the travelling player's camera and listener as the only active viewpoint.
        foreach (Camera camera in root.GetComponentsInChildren<Camera>(true))
        {
            camera.enabled = false;
        }
        foreach (AudioListener listener in root.GetComponentsInChildren<AudioListener>(true))
        {
            listener.enabled = false;
        }
    }

    private IEnumerator Exit()
    {
        IsTransitioning = true;
        FreezePlayer();

        try
        {
            RestoreExterior();
            PlayDoorSounds();
            Teleport(returnPosition, returnRotation);
            AsyncOperation unload = UnloadInterior();
            if (unload != null)
            {
                yield return unload;
            }
        }
        finally
        {
            UnfreezePlayer();
            IsTransitioning = false;
        }
    }

    private void RestoreExterior()
    {
        bool leavingBossRoom = IsInBossRoom;
        SceneManager.SetActiveScene(exteriorScene);
        SceneManager.MoveGameObjectToScene(gameObject, exteriorScene);
        ResumeExterior();
        IsInside = false;
        if (leavingBossRoom)
        {
            GetComponent<PlayerBodyAnimation>()?.MountedFlashlight?.SetUseBlocked(false);
        }
    }

    private AsyncOperation UnloadInterior()
    {
        return interiorScene.IsValid() && interiorScene.isLoaded ? SceneManager.UnloadSceneAsync(interiorScene) : null;
    }

    private void PlayDoorSounds()
    {
        if (doorSound == null || doorOpenClip == null || doorCloseClip == null)
        {
            return;
        }

        if (doorSoundSequence != null)
        {
            StopCoroutine(doorSoundSequence);
        }
        doorSoundSequence = StartCoroutine(PlayDoorSoundSequence());
    }

    private IEnumerator PlayDoorSoundSequence()
    {
        doorSound.clip = doorOpenClip;
        doorSound.Play();
        yield return new WaitForSecondsRealtime(doorOpenClip.length);
        doorSound.clip = doorCloseClip;
        doorSound.Play();
        doorSoundSequence = null;
    }

    private void SuspendExterior()
    {
        suspendedRoots.Clear();
        foreach (GameObject root in exteriorScene.GetRootGameObjects())
        {
            // Player UI and session controls stay available indoors.
            if (root == gameObject || !root.activeSelf || root.GetComponent<Canvas>() != null ||
                root.GetComponent<GameSession>() != null)
            {
                continue;
            }

            suspendedRoots.Add(root);
            root.SetActive(false);
        }
    }

    private void ResumeExterior()
    {
        foreach (GameObject root in suspendedRoots)
        {
            if (root != null)
            {
                root.SetActive(true);
            }
        }
        suspendedRoots.Clear();
    }

    private void FreezePlayer()
    {
        CachePlayerControlState();
        DisablePlayerControls();
        FreezePlayerBody();
    }

    private void CachePlayerControlState()
    {
        body = GetComponent<Rigidbody>();
        movement = GetComponent<PlayerMovement>();
        dash = GetComponent<PlayerDash>();
        input = GetComponent<PlayerInput>();
        movementWasEnabled = movement != null && movement.enabled;
        dashWasEnabled = dash != null && dash.enabled;
        inputWasEnabled = input != null && input.enabled;
    }

    private void DisablePlayerControls()
    {
        if (input != null)
        {
            input.enabled = false;
        }
        if (movement != null)
        {
            movement.enabled = false;
        }
        if (dash != null)
        {
            dash.enabled = false;
        }
    }

    private void FreezePlayerBody()
    {
        if (body != null)
        {
            bodyWasKinematic = body.isKinematic;
            if (!bodyWasKinematic)
            {
                body.velocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
            body.isKinematic = true;
        }
    }

    private void Teleport(Vector3 position, Quaternion rotation)
    {
        transform.SetPositionAndRotation(position, rotation);
        if (body != null)
        {
            body.position = position;
            body.rotation = rotation;
        }
        Physics.SyncTransforms();
    }

    private void UnfreezePlayer()
    {
        if (body != null)
        {
            body.isKinematic = bodyWasKinematic;
        }
        if (movement != null)
        {
            movement.enabled = movementWasEnabled;
        }
        if (dash != null)
        {
            dash.enabled = dashWasEnabled;
        }
        if (input != null)
        {
            input.enabled = inputWasEnabled;
        }
    }
}

