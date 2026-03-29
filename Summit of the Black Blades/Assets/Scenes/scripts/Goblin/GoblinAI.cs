using UnityEngine;
using UnityEngine.AI;

public class GoblinAI : MonoBehaviour
{
    [Header("Patrol")]
    public Transform[] patrolPoints;
    public float waitTime = 2f;

    [Header("Combat")]
    public Transform player;
    public float attackDistance = 2f;
    public float attackCooldown = 1.5f;

    [Header("Movement")]
    public float walkSpeed = 2f;
    public float runSpeed = 4.5f;

    [Header("Speed Multipliers")]
    public float walkMultiplier = 1f;
    public float runMultiplier = 1f;

    [Header("Refs")]
    public Animator animator;
    public NavMeshAgent agent;

    private int index;
    private float waitTimer;

    private bool chasing = false;
    private bool attacking = false;
    private float lastAttackTime;

    private PlayerHitbox playerHitbox;

    void Start()
    {
        if (player != null)
            playerHitbox = player.GetComponentInChildren<PlayerHitbox>();

        index = Random.Range(0, patrolPoints.Length);

        agent.isStopped = false;
        agent.avoidancePriority = Random.Range(20, 80);

        if (patrolPoints.Length > 0)
            agent.SetDestination(patrolPoints[index].position);
    }

    void Update()
    {
        if (player == null) return;

        if (chasing)
            HandleChase();
        else
            HandlePatrol();

        // 🔥 Stable animation (0 = idle, 0.5 = walk, 1 = run)
        float targetSpeed = 0f;

        if (agent.isStopped)
            targetSpeed = 0f;
        else if (chasing)
            targetSpeed = 1f;
        else if (agent.hasPath)
            targetSpeed = 0.5f;

        animator.SetFloat("speed", targetSpeed, 0.2f, Time.deltaTime);
        animator.SetBool("isAttacking", attacking);

        if (chasing && !attacking && agent.isStopped)
        {
            agent.isStopped = false;
        }
    }

    // ---------------- PATROL ----------------
    void HandlePatrol()
    {
        if (patrolPoints.Length == 0) return;

        agent.speed = walkSpeed * walkMultiplier;
        agent.isStopped = false;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= waitTime)
            {
                index = (index + 1) % patrolPoints.Length;

                Vector3 offset = Random.insideUnitSphere * 1.2f;
                offset.y = 0;

                agent.SetDestination(patrolPoints[index].position + offset);
                waitTimer = 0f;
            }
        }
    }

    // ---------------- CHASE ----------------
    void HandleChase()
    {
        float dist = Vector3.Distance(transform.position, player.position);

        agent.speed = runSpeed * runMultiplier;

        // 🔥 ALWAYS update destination
        agent.SetDestination(player.position);

        if (dist > attackDistance)
        {
            agent.isStopped = false;
        }
        else
        {
            // stop only when actually attacking
            if (!attacking)
                TryAttack();
        }
    }

    // ---------------- ATTACK ----------------
    void TryAttack()
    {
        if (attacking) return;
        if (Time.time < lastAttackTime + attackCooldown) return;

        attacking = true;
        lastAttackTime = Time.time;

        agent.isStopped = true;

        Vector3 lookPos = player.position;
        lookPos.y = transform.position.y;
        transform.LookAt(lookPos);
    }

    public void EndAttack()
    {
        attacking = false;

        // 🔥 FORCE resume
        agent.isStopped = false;
    }

    public void DealDamage()
    {
        if (playerHitbox != null)
            playerHitbox.DealDamage(transform.position, 10f);
    }

    public void SetChasing(bool value)
    {
        chasing = value;
    }
}