// ZombieAI.cs
// Folder: Assets/Afterfall/Scripts/AI/
//
// A simple STATE MACHINE: the zombie is always in exactly one state,
// and each state has its own small method.
//
//   Idle <-> Wander  --(sees or hears player)-->  Chase  <->  Attack
//   Chase --(loses player)--> Search (last known position) --> Idle
//
// The NavMeshAgent does the path finding; this script only picks destinations.

using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Health))]
public class ZombieAI : MonoBehaviour
{
    private enum State { Idle, Wander, Chase, Search, Attack, Dead }

    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Type (overrides health, speeds, damage and stagger below)")]
    [SerializeField] private ZombieType type;

    [Header("Senses")]
    [SerializeField] private float viewDistance = 15f;
    [SerializeField] private float viewAngle = 110f;          // total cone, degrees
    [SerializeField] private float eyeHeight = 1.6f;
    [SerializeField] private LayerMask sightBlockers = ~0;    // ~0 means "all layers"

    [Header("Movement (metres per second)")]
    [SerializeField] private float wanderSpeed = 0.8f;
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float wanderRadius = 6f;

    [Header("Attack")]
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackDamage = 15f;
    [SerializeField] private float attackHitDelay = 0.6f;     // match the swing in the clip
    [SerializeField] private float attackDuration = 1.8f;     // time until the next attack
    [SerializeField] private float staggerDuration = 0.5f;    // pause after being hit

    public event Action Attacked;                             // used by ZombieAnimator and ZombieVoice
    public event Action Alerted;                              // just noticed the player

    public ZombieType Type => type;
    public bool IsAttacking => state == State.Attack;
    public bool IsChasing => state == State.Chase || state == State.Attack;

    // The spawner calls this right after creating a zombie, before Start.
    public void SetType(ZombieType newType) => type = newType;

    [SerializeField] private State state;                     // visible for debugging

    private NavMeshAgent agent;
    private Health health;
    private Health playerHealth;
    private PlayerNoise playerNoise;
    private CharacterController playerController;

    private Vector3 home;
    private Vector3 lastKnownPosition;
    private float stateTimer;          // seconds spent in the current state
    private float idleDuration;
    private float staggerTimer;
    private bool hasHit;               // one damage per swing

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();

        // A spawned prefab cannot hold a reference to a scene object,
        // so it looks the player up itself.
        // Empty, or pointing at a prefab in the Project window instead of the
        // player in the scene. A prefab's scripts never run, so it cannot be used.
        if (player == null || !player.gameObject.scene.IsValid())
        {
            player = FindAnyObjectByType<PlayerNoise>().transform;
        }

        playerHealth = player.GetComponent<Health>();
        playerNoise = player.GetComponent<PlayerNoise>();
        playerController = player.GetComponent<CharacterController>();
        home = transform.position;

        health.Damaged += HandleDamaged;
        health.Died += HandleDeath;

        if (!TryGetComponent(out HeadHitbox _))
        {
            gameObject.AddComponent<HeadHitbox>();
        }

        if (!TryGetComponent(out BloodEffects _))
        {
            gameObject.AddComponent<BloodEffects>();
        }

        // Added after our own Damaged and Died listeners, so a hurt or death
        // sound replaces the alert that the same hit may have started.
        if (!TryGetComponent(out ZombieVoice _))
        {
            gameObject.AddComponent<ZombieVoice>();
        }

        ChangeState(State.Idle);
    }

    // Start runs after every Awake, so Health is ready to be changed.
    private void Start()
    {
        if (type == null) return;

        health.SetMaxHealth(type.MaxHealth);
        wanderSpeed = type.WanderSpeed;
        chaseSpeed = type.ChaseSpeed;
        attackDamage = type.AttackDamage;
        staggerDuration = type.StaggerDuration;
        agent.speed = state == State.Chase ? chaseSpeed : wanderSpeed;

        if (type.UseTint && TryGetComponent(out ZombieHitFeedback feedback))
        {
            feedback.SetNormalTint(type.Tint);
        }
    }

    private void OnDestroy()
    {
        health.Damaged -= HandleDamaged;
        health.Died -= HandleDeath;
    }

    private void Update()
    {
        // The agent only works while standing on a baked NavMesh.
        if (state == State.Dead || !agent.isOnNavMesh)
        {
            return;
        }

        // While staggered, do nothing else.
        if (staggerTimer > 0f)
        {
            staggerTimer -= Time.deltaTime;
            agent.isStopped = true;
            return;
        }

        agent.isStopped = false;
        stateTimer += Time.deltaTime;

        switch (state)
        {
            case State.Idle: UpdateIdle(); break;
            case State.Wander: UpdateWander(); break;
            case State.Chase: UpdateChase(); break;
            case State.Search: UpdateSearch(); break;
            case State.Attack: UpdateAttack(); break;
        }
    }

    private void ChangeState(State newState)
    {
        // Chase coming from a calm state means the player was just noticed.
        bool noticed = newState == State.Chase &&
            (state == State.Idle || state == State.Wander || state == State.Search);

        state = newState;
        stateTimer = 0f;

        // Keep a little distance while chasing, so we do not walk into the player.
        agent.stoppingDistance = newState == State.Chase ? 1.2f : 0f;
        agent.speed = newState == State.Chase ? chaseSpeed : wanderSpeed;

        if (newState == State.Idle)
        {
            idleDuration = UnityEngine.Random.Range(2f, 5f);
        }

        if ((newState == State.Idle || newState == State.Attack) && agent.isOnNavMesh)
        {
            agent.ResetPath();     // stop walking
        }

        if (newState == State.Attack)
        {
            hasHit = false;
            Attacked?.Invoke();
        }

        if (noticed) Alerted?.Invoke();
    }

    private void UpdateIdle()
    {
        if (TryNoticePlayer()) return;

        if (stateTimer >= idleDuration)
        {
            // Pick a random spot near home, then snap it onto the NavMesh.
            Vector3 point = home + UnityEngine.Random.insideUnitSphere * wanderRadius;

            if (NavMesh.SamplePosition(point, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                ChangeState(State.Wander);
                agent.SetDestination(hit.position);
            }
        }
    }

    private void UpdateWander()
    {
        if (TryNoticePlayer()) return;

        // The time limit prevents walking forever toward an unreachable spot.
        if (HasArrived() || stateTimer > 10f)
        {
            ChangeState(State.Idle);
        }
    }

    private void UpdateChase()
    {
        if (!CanSensePlayer())
        {
            ChangeState(State.Search);
            agent.SetDestination(lastKnownPosition);
            return;
        }

        lastKnownPosition = player.position;
        agent.SetDestination(lastKnownPosition);

        if (DistanceToPlayer() <= attackRange)
        {
            ChangeState(State.Attack);
        }
    }

    private void UpdateSearch()
    {
        if (TryNoticePlayer()) return;

        if (HasArrived() || stateTimer > 12f)
        {
            ChangeState(State.Idle);
        }
    }

    private void UpdateAttack()
    {
        FacePlayer();

        // Damage lands partway through the swing, only if the player is still close.
        if (!hasHit && stateTimer >= attackHitDelay)
        {
            hasHit = true;

            if (DistanceToPlayer() <= attackRange + 0.3f)
            {
                Vector3 chest = player.position + Vector3.up * 1.2f;
                Vector3 push = (player.position - transform.position).normalized * 30f;
                playerHealth.TakeDamage(attackDamage, chest, push);
            }
        }

        if (stateTimer >= attackDuration)
        {
            lastKnownPosition = player.position;
            ChangeState(playerHealth.IsDead ? State.Idle : State.Chase);
        }
    }

    private bool TryNoticePlayer()
    {
        if (!CanSensePlayer()) return false;

        lastKnownPosition = player.position;
        ChangeState(State.Chase);
        return true;
    }

    private bool CanSensePlayer()
    {
        if (playerHealth.IsDead) return false;

        float distance = DistanceToPlayer();

        // Hearing works in every direction and through walls (simple for now).
        if (distance <= playerNoise.Radius) return true;

        return CanSeePlayer(distance);
    }

    private bool CanSeePlayer(float distance)
    {
        if (distance > viewDistance) return false;

        // Right in front of its nose it keeps sensing you.
        if (distance <= attackRange) return true;

        Vector3 eyes = transform.position + Vector3.up * eyeHeight;

        // The centre of the player's capsule is lower when crouching,
        // so low cover can hide a crouched player.
        Vector3 playerCentre = playerController.bounds.center;

        if (Vector3.Angle(transform.forward, playerCentre - eyes) > viewAngle * 0.5f)
        {
            return false;
        }

        // Linecast = is there a collider between the two points?
        if (Physics.Linecast(eyes, playerCentre, out RaycastHit hit, sightBlockers,
                QueryTriggerInteraction.Ignore))
        {
            return hit.transform.IsChildOf(player);    // true for the player itself too
        }

        return true;
    }

    private float DistanceToPlayer()
    {
        return Vector3.Distance(transform.position, player.position);
    }

    private bool HasArrived()
    {
        return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.2f;
    }

    private void FacePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;                              // never tilt the body

        if (direction.sqrMagnitude < 0.01f) return;

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, Quaternion.LookRotation(direction), 360f * Time.deltaTime);
    }

    private void HandleDamaged()
    {
        // Being hurt reveals where the player is (there are no other attackers yet).
        staggerTimer = staggerDuration;
        lastKnownPosition = player.position;
        ChangeState(State.Chase);
    }

    private void HandleDeath()
    {
        ChangeState(State.Dead);
        agent.enabled = false;

        // Let the player walk over the body.
        if (TryGetComponent(out Collider body))
        {
            body.enabled = false;
        }
    }
}