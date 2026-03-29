using UnityEngine;
using System.Collections;

public class VultureEnemy : MonoBehaviour
{
    public Transform player;

    [Header("Circling")]
    public Transform centerPoint;
    public float circleRadius = 10f;
    public float circleSpeed = 2f;
    public float height = 15f;

    [Header("Detection")]
    public float detectionRange = 25f;
    public float viewAngle = 60f;
    public LayerMask detectionMask;

    [Header("Attack")]
    public float glideSpeed = 20f;
    public float hitRange = 2.5f;
    public float spinDuration = 0.3f;
    public float spinSpeed = 1200f;
    public float knockbackForce = 12f;
    public float attackCooldown = 3f;

    private float angle;
    private bool isAttacking = false;
    private float lastAttackTime;

    private Transform targetPlayer;

    void Update()
    {
        if (player == null || centerPoint == null) return;

        if (!isAttacking)
        {
            // 🌀 ALWAYS circle when idle
            CircleMovement();

            if (Time.time > lastAttackTime + attackCooldown && CanSeePlayer())
            {
                targetPlayer = player; // 🔥 lock target
                isAttacking = true;    // 🔥 prevent spam
                StartCoroutine(GlideAttack());
            }
        }
    }

    // 🌀 CIRCLING
    void CircleMovement()
    {
        angle += circleSpeed * Time.deltaTime;

        float x = Mathf.Cos(angle) * circleRadius;
        float z = Mathf.Sin(angle) * circleRadius;

        Vector3 targetPos = centerPoint.position + new Vector3(x, height, z);
        transform.position = targetPos;

        Vector3 dir = new Vector3(-Mathf.Sin(angle), 0, Mathf.Cos(angle));
        transform.rotation = Quaternion.LookRotation(dir);
    }

    public void TriggerAttack(Transform target)
    {
        if (isAttacking) return;
        if (Time.time < lastAttackTime + attackCooldown) return;

        targetPlayer = target;
        isAttacking = true;

        StartCoroutine(GlideAttack());
    }

    // 👁️ CONE + RAYCAST DETECTION
    bool CanSeePlayer()
    {
        Vector3 dirToPlayer = player.position - transform.position;
        float distance = dirToPlayer.magnitude;

        // 1. Distance check
        if (distance > detectionRange)
            return false;

        // 2. Downward cone check
        float angle = Vector3.Angle(Vector3.down, dirToPlayer.normalized);
        if (angle > viewAngle / 2f)
            return false;

        // 3. SphereCast (wider detection)
        RaycastHit hit;
        float sphereRadius = 1.5f; // 🔥 tweak this

        if (Physics.SphereCast(transform.position, sphereRadius, dirToPlayer.normalized, out hit, detectionRange))
        {
            if (hit.transform.root == player)
            {
                return true;
            }
        }

        return false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        if (player != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, player.position);
        }

        // show downward direction
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, Vector3.down * detectionRange);
    }

    // 🦅 ATTACK
    IEnumerator GlideAttack()
    {
        if (targetPlayer == null) yield break;

        // 🟢 Start from current circle position (already correct)
        Vector3 startPos = transform.position;

        while (true)
        {
            Vector3 toPlayer = targetPlayer.position - transform.position;

            // 🧠 Separate horizontal + vertical
            Vector3 horizontal = new Vector3(toPlayer.x, 0, toPlayer.z).normalized;

            // 🔥 Controlled glide angle (NOT straight down)
            Vector3 glideDir = (horizontal + Vector3.down * 0.5f).normalized;

            // 🛑 Prevent going underground
            if (transform.position.y <= targetPlayer.position.y + 1.5f)
            {
                break;
            }

            transform.position += glideDir * glideSpeed * Time.deltaTime;

            // face movement direction
            Quaternion lookRot = Quaternion.LookRotation(glideDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, 8f * Time.deltaTime);

            yield return null;
        }

        // 💥 HIT (when close enough horizontally)
        Vector3 flatDist = targetPlayer.position - transform.position;
        flatDist.y = 0;

        if (flatDist.magnitude < hitRange)
        {
            Vector3 pushDir = (targetPlayer.position - transform.position).normalized;
            pushDir.y = 0.3f;

            PlayerKnockback pk = targetPlayer.GetComponent<PlayerKnockback>();
            if (pk != null)
            {
                pk.ApplyKnockback(pushDir, knockbackForce);
            }
        }

        yield return new WaitForSeconds(0.2f);

        // 🔁 PULL UP (important for visibility)
        yield return StartCoroutine(ReturnToCircle());

        lastAttackTime = Time.time;
        isAttacking = false;
    }

    // 🔁 RETURN
    IEnumerator ReturnToCircle()
    {
        Vector3 targetPos = centerPoint.position + Vector3.up * height;

        while (Vector3.Distance(transform.position, targetPos) > 1f)
        {
            Vector3 dir = (targetPos - transform.position).normalized;
            transform.position += dir * glideSpeed * Time.deltaTime;

            yield return null;
        }
    }
}