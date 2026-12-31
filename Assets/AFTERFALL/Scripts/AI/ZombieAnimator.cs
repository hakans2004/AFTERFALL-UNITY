// ZombieAnimator.cs
// Folder: Assets/Afterfall/Scripts/AI/
//
// Translates what the zombie does into Animator parameters.
// ZombieAI holds the logic, this script holds the visuals.

using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(ZombieAI))]
public class ZombieAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;       // on the zombie model (child object)

    private static readonly int SpeedId = Animator.StringToHash("Speed");
    private static readonly int AttackId = Animator.StringToHash("Attack");
    private static readonly int HitId = Animator.StringToHash("Hit");
    private static readonly int DieId = Animator.StringToHash("Die");

    private NavMeshAgent agent;
    private ZombieAI ai;
    private Health health;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        ai = GetComponent<ZombieAI>();
        health = GetComponent<Health>();

        // The NavMeshAgent moves the zombie, not the animation.
        animator.applyRootMotion = false;

        ai.Attacked += PlayAttack;
        health.Damaged += PlayHit;
        health.Died += PlayDeath;
    }

    private void OnDestroy()
    {
        ai.Attacked -= PlayAttack;
        health.Damaged -= PlayHit;
        health.Died -= PlayDeath;
    }

    private void Update()
    {
        float speed = agent.enabled ? agent.velocity.magnitude : 0f;
        animator.SetFloat(SpeedId, speed, 0.1f, Time.deltaTime);

        // Fast types play the run faster. Attacks and hits stay at normal speed,
        // so their damage timing still matches.
        bool running = speed > 1.2f && !ai.IsAttacking;
        animator.speed = running && ai.Type != null ? ai.Type.RunAnimationSpeed : 1f;
    }

    // A "trigger" is a one-time signal that the Animator consumes.
    private void PlayAttack() => animator.SetTrigger(AttackId);
    private void PlayHit() => animator.SetTrigger(HitId);
    private void PlayDeath() => animator.SetTrigger(DieId);
}
