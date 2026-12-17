/*
 * Authors: Joshua Antonio-Rodriguez, Jacob Krinsky, Qingzhe Song
 * Date Created: 2026-10-06
 * Date Last Updated: 2026-12-07
 * Summary: Investigates player sounds, chases a visible player, and deals timed melee damage.
 */

using UnityEngine;
using UnityEngine.AI;

public class EnemyFSM : MonoBehaviour
{
    private static readonly int MoveSpeedParameter = Animator.StringToHash("MoveSpeed");
    private static readonly int AttackTrigger = Animator.StringToHash("Attack");
    private static readonly int BattleCryTrigger = Animator.StringToHash("BattleCry");
    private static readonly int IdleActionTrigger = Animator.StringToHash("IdleAction");
    private const float HearingRangeMultiplier = 2f;
    private const float StoppingTolerance = 0.05f;

    public enum EnemyState
    {
        Stop,
        MoveToPlayer,
        Attack,
        InvestigateSound,
        BattleCry,
        InvestigateShot
    }

    [Header("Player Detection")]
    public Sight sightSensor;
    [SerializeField] private bool hearsPlayerSounds = true;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField, Min(0f), Tooltip("Seconds to play the battle cry when the player is first spotted. Zero disables it.")]
    private float battleCryDuration;

    [Header("Melee Attack")]
    [Min(0.1f)]
    public float stopDistance = 1.5f;
    [Min(0f)]
    public float attackDamage = 10f;
    [Min(0.01f)]
    public float attackInterval = 1f;
    [SerializeField, Min(0f)] private float attackWindup = 0.3f;

    [Header("Zombie Audio")]
    [SerializeField] private AudioSource battleCrySource;
    public AudioSource voiceSource;
    public AudioSource attackSource;
    public AudioClip[] idleClips;
    public AudioClip[] chaseClips;
    public AudioClip[] attackClips;

    [Header("Current Behavior")]
    public EnemyState currentState = EnemyState.Stop;

    private NavMeshAgent agent;
    private Vector3? requestedDestination;
    private float landSpeed;
    private float nextSplashTime;
    private AudioSource waterStepSound;
    private Life enemyLife;
    private Life pendingAttackTarget;
    private float attackImpactTime;
    private float nextAttackTime;
    private EnemyState previousVoiceState = EnemyState.Stop;
    private float nextVoiceTime;
    private float nextAttackSoundTime;
    private Vector3? investigationPosition;
    private bool investigationPositionChanged;
    private bool investigatingShot;
    private bool sawPlayerLastFrame;
    private float battleCryEndTime;

    private void Awake()
    {
        // The AI child uses the navigation agent on its parent Enemy object.
        agent = GetComponentInParent<NavMeshAgent>();
        if (agent != null)
        {
            landSpeed = agent.speed;
        }
        enemyLife = GetComponentInParent<Life>();
        if (animator == null)
        {
            animator = GetComponentInParent<Animator>();
        }
        if (animator != null && animator.runtimeAnimatorController == null)
        {
            animator = null;
        }

        // Allow an Inspector override while making the usual local sensor work without wiring.
        if (sightSensor == null)
        {
            sightSensor = GetComponent<Sight>();
        }

        // Report setup errors once instead of failing again on every frame.
        if (agent == null || sightSensor == null)
        {
            Debug.LogError("EnemyFSM needs a NavMeshAgent and a Sight component.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        PlayerMovement.WalkingFootstepPlayed += HearSound;
        WeaponAmmo.GunshotFired += HearSound;
        if (enemyLife != null)
        {
            enemyLife.HitByShotFrom += InvestigateShotOrigin;
        }
        nextVoiceTime = Time.time + Random.Range(6f, 16f);
        nextAttackSoundTime = Time.time;
    }

    private void OnDisable()
    {
        requestedDestination = null;
        if (agent != null)
        {
            agent.speed = landSpeed;
        }
        if (waterStepSound != null)
        {
            waterStepSound.Stop();
        }
        nextSplashTime = 0f;
        PlayerMovement.WalkingFootstepPlayed -= HearSound;
        WeaponAmmo.GunshotFired -= HearSound;
        if (enemyLife != null)
        {
            enemyLife.HitByShotFrom -= InvestigateShotOrigin;
        }
        ClearInvestigation();
        pendingAttackTarget = null;
        sawPlayerLastFrame = false;
        battleCryEndTime = 0f;
        StopVocal(voiceSource);
        StopVocal(attackSource);
        StopVocal(battleCrySource);
        previousVoiceState = EnemyState.Stop;
    }

    private void HearSound(Vector3 position)
    {
        if (!hearsPlayerSounds || investigatingShot)
        {
            return;
        }

        float hearingRange = sightSensor.viewDistance * HearingRangeMultiplier;
        if (hearingRange > 0f && (position - sightSensor.transform.position).sqrMagnitude <= hearingRange * hearingRange)
        {
            investigationPosition = position;
            investigationPositionChanged = true;
        }
    }

    private void InvestigateShotOrigin(Vector3 position)
    {
        investigationPosition = position;
        investigationPositionChanged = true;
        investigatingShot = true;
    }

    private void ClearInvestigation()
    {
        investigationPosition = null;
        investigationPositionChanged = false;
        investigatingShot = false;
    }

    private void Update()
    {
        if (Time.timeScale <= 0f)
        {
            return;
        }

        // Navigation calls fail until the agent is on a baked NavMesh.
        if (!agent.isOnNavMesh)
        {
            requestedDestination = null;
            currentState = EnemyState.Stop;
            ClearInvestigation();
            pendingAttackTarget = null;
            sawPlayerLastFrame = false;
            animator?.SetFloat(MoveSpeedParameter, 0f);
            UpdateZombieVoice();
            return;
        }

        bool wading = LakeWater.ContainsFeet(agent.transform.position);
        agent.speed = wading ? landSpeed * LakeWater.ZombieSpeedMultiplier : landSpeed;

        // Match navigation's stopping threshold to the state transition to avoid conflicting distances.
        agent.stoppingDistance = Mathf.Max(0.1f, stopDistance);
        Collider player = sightSensor.detectedTarget;
        Life playerLife = player != null ? player.GetComponentInParent<Life>() : null;

        UpdateState(playerLife);
        if (currentState != EnemyState.Attack)
        {
            pendingAttackTarget = null;
        }
        ExecuteCurrentState(playerLife);
        UpdateWaterSteps(wading);
        UpdateZombieVoice();
        animator?.SetFloat(MoveSpeedParameter, IsPursuingPlayer() ? agent.velocity.magnitude : 0f);
    }

    private void UpdateWaterSteps(bool wading)
    {
        if (!wading || agent.isStopped || agent.velocity.sqrMagnitude < 0.16f || Time.time < nextSplashTime)
        {
            return;
        }

        LakeWater.PlaySplash(agent.gameObject, ref waterStepSound, spatial: true);
        nextSplashTime = Time.time + Random.Range(0.85f, 1.15f);
    }

    private void UpdateState(Life player)
    {
        if (enemyLife != null && enemyLife.currentHealth <= 0f)
        {
            ClearInvestigation();
            currentState = EnemyState.Stop;
            return;
        }

        bool seesPlayer = player != null && player.CompareTag("Player") && player.currentHealth > 0f;
        bool isPlayingBattleCry = currentState == EnemyState.BattleCry && Time.time < battleCryEndTime;
        bool justSpottedPlayer = seesPlayer && !sawPlayerLastFrame;
        sawPlayerLastFrame = seesPlayer;
        if (isPlayingBattleCry)
        {
            return;
        }

        if (!seesPlayer)
        {
            if (investigationPosition.HasValue)
            {
                currentState = investigatingShot ? EnemyState.InvestigateShot : EnemyState.InvestigateSound;
            }
            else
            {
                currentState = EnemyState.Stop;
            }
            return;
        }

        // Seeing the player supersedes the investigation destination.
        ClearInvestigation();
        if (justSpottedPlayer && battleCryDuration > 0f && animator != null && animator.isActiveAndEnabled)
        {
            currentState = EnemyState.BattleCry;
            battleCryEndTime = Time.time + battleCryDuration;
            animator.SetTrigger(BattleCryTrigger);
            if (battleCrySource != null && battleCrySource.isActiveAndEnabled && battleCrySource.clip != null)
            {
                StopVocal(voiceSource);
                StopVocal(attackSource);
                battleCrySource.Play();
            }
            return;
        }

        // A small tolerance accounts for the agent settling just outside its requested stopping distance.
        currentState = Vector3.Distance(agent.transform.position, player.transform.position) <= agent.stoppingDistance + StoppingTolerance
            ? EnemyState.Attack
            : EnemyState.MoveToPlayer;
    }

    private void ExecuteCurrentState(Life player)
    {
        switch (currentState)
        {
            case EnemyState.Stop:
            case EnemyState.BattleCry:
                StopMoving();
                break;

            case EnemyState.MoveToPlayer:
                MoveTo(player.transform.position);
                break;

            case EnemyState.InvestigateSound:
            case EnemyState.InvestigateShot:
                MoveToInvestigationPoint();
                break;

            case EnemyState.Attack:
                StopMoving();
                player.GetComponent<AdaptiveMusic>()?.RecordCombat();
                AttackPlayer(player);
                break;
        }
    }

    private bool IsPursuingPlayer()
    {
        return currentState == EnemyState.MoveToPlayer || currentState == EnemyState.InvestigateSound ||
            currentState == EnemyState.InvestigateShot;
    }

    private void UpdateZombieVoice()
    {
        if (enemyLife != null && enemyLife.currentHealth <= 0f)
        {
            StopVocal(voiceSource);
            StopVocal(battleCrySource);
            return;
        }
        if (voiceSource == null)
        {
            return;
        }

        bool chasing = IsPursuingPlayer();
        if (currentState != previousVoiceState)
        {
            previousVoiceState = currentState;
            nextVoiceTime = Time.time + (chasing ? Random.Range(0.45f, 1.5f) : Random.Range(10f, 20f));
        }

        if (currentState == EnemyState.Attack || currentState == EnemyState.BattleCry ||
            Time.time < nextVoiceTime || voiceSource.isPlaying ||
            (attackSource != null && attackSource.isPlaying))
        {
            return;
        }

        float volume = chasing ? Random.Range(0.18f, 0.28f) : Random.Range(0.075f, 0.115f);
        float duration = PlayRandomVocal(voiceSource, chasing ? chaseClips : idleClips, volume);
        if (!chasing && duration > 0f)
        {
            animator?.SetTrigger(IdleActionTrigger);
        }
        float silence = chasing ? Random.Range(2.5f, 5f) : Random.Range(10f, 20f);
        nextVoiceTime = Time.time + duration + silence;
    }

    private static void StopVocal(AudioSource source)
    {
        // Unity's null check also catches unassigned Inspector references and destroyed sources.
        if (source != null)
        {
            source.Stop();
        }
    }

    private static float PlayRandomVocal(AudioSource source, AudioClip[] clips, float volume)
    {
        if (clips == null || clips.Length == 0)
        {
            return 0f;
        }

        int choice = Random.Range(0, clips.Length);
        if (clips.Length > 1 && clips[choice] == source.clip)
        {
            choice = (choice + Random.Range(1, clips.Length)) % clips.Length;
        }

        AudioClip clip = clips[choice];
        if (clip == null)
        {
            return 0f;
        }

        source.clip = clip;
        source.volume = volume;
        source.pitch = Random.Range(0.94f, 1.06f);
        source.Play();
        return clip.length / source.pitch;
    }

    private void AttackPlayer(Life player)
    {
        if (pendingAttackTarget != null)
        {
            if (Time.time < attackImpactTime) return;
            Life target = pendingAttackTarget;
            pendingAttackTarget = null;
            if (target == player && HasClearAttackPath())
            {
                ApplyAttack(player);
            }
            return;
        }

        // Keep the cooldown when a target leaves reach so moving back in cannot cause rapid extra hits.
        if (Time.time < nextAttackTime || !HasClearAttackPath()) return;
        float cooldown = Mathf.Max(0.01f, attackInterval);
        nextAttackTime = Time.time + cooldown;
        if (animator == null || !animator.isActiveAndEnabled)
        {
            ApplyAttack(player);
            return;
        }

        animator.SetTrigger(AttackTrigger);
        if (attackWindup <= 0f)
        {
            ApplyAttack(player);
            return;
        }
        pendingAttackTarget = player;
        attackImpactTime = Time.time + Mathf.Min(attackWindup, cooldown);
    }

    private bool HasClearAttackPath()
    {
        // Sight may have run before a door closed or a target moved behind cover this frame.
        return !Physics.Linecast(sightSensor.transform.position, sightSensor.detectedTarget.bounds.center,
            sightSensor.obstacleLayers);
    }

    private void ApplyAttack(Life player)
    {
        float healthBeforeHit = player.currentHealth;
        player.TakeDamage(attackDamage);
        if (attackSource != null && player.currentHealth < healthBeforeHit &&
            Time.time >= nextAttackSoundTime && !attackSource.isPlaying)
        {
            StopVocal(voiceSource);
            float duration = PlayRandomVocal(attackSource, attackClips, Random.Range(0.24f, 0.34f));
            nextAttackSoundTime = Time.time + duration + Random.Range(1.1f, 2.4f);
        }
    }

    private void StopMoving()
    {
        // Pausing the agent keeps its existing path available if pursuit resumes.
        agent.isStopped = true;
    }

    private void MoveToInvestigationPoint()
    {
        if (investigationPositionChanged)
        {
            investigationPositionChanged = false;
            Vector3 destination = investigationPosition.Value;
            if (investigatingShot)
            {
                // A shot can start above the floor. Approach the nearest walkable point.
                var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
                if (NavMesh.SamplePosition(destination, out NavMeshHit hit, agent.height * 2f, filter))
                {
                    destination = hit.position;
                }
            }
            if (MoveTo(destination))
            {
                return;
            }
        }
        else if (agent.pathPending || (agent.hasPath && agent.remainingDistance > agent.stoppingDistance + StoppingTolerance))
        {
            return;
        }

        // Stop on arrival, including at the reachable end of a partial path.
        ClearInvestigation();
        currentState = EnemyState.Stop;
        StopMoving();
    }

    private bool MoveTo(Vector3 destination)
    {
        // A previous Stop state may have paused the agent even though it still has a path.
        agent.isStopped = false;
        if (requestedDestination.HasValue && requestedDestination.Value.Equals(destination) && !agent.isPathStale &&
            (agent.pathPending || (agent.hasPath && agent.pathStatus == NavMeshPathStatus.PathComplete)))
        {
            return true;
        }

        bool accepted = agent.SetDestination(destination);
        requestedDestination = accepted ? destination : (Vector3?)null;
        return accepted;
    }
}
