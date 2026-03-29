using UnityEngine;

public class PlayerAnimationRelay : MonoBehaviour
{
    private PlayerHitbox hitbox;

    void Start()
    {
        hitbox = GetComponentInChildren<PlayerHitbox>();
    }

    public void DealDamage()
    {
        // fallback values (you can refine)
        hitbox?.DealDamage(transform.position, 10f);
    }
}