using UnityEngine;

public class PlayerHitbox : MonoBehaviour
{
    private PlayerKnockback knockback;

    [Header("Damage")]
    public int playerHealth = 100;   // or hook to your health system

    private float cooldown = 0.5f;
    private float lastHitTime;

    private void Start()
    {
        knockback = GetComponentInParent<PlayerKnockback>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;

        // fallback if enemy uses trigger instead of animation event
        DealDamage(other.transform.position, 10);
    }

    // 🔥 CALLED BY ENEMY (Animation Event or script)
    public void DealDamage(Vector3 enemyPos, float knockbackForce)
    {
        if (Time.time < lastHitTime + cooldown) return;
        lastHitTime = Time.time;

        // reduce health (replace with your system)
        playerHealth -= 10;
        Debug.Log("Player Health: " + playerHealth);

        // knockback
        Vector3 pushDir = (transform.root.position - enemyPos).normalized;
        pushDir.y = 0.3f;

        knockback.ApplyKnockback(pushDir, knockbackForce);
    }
}