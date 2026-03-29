using UnityEngine;

public class PlayerKnockback : MonoBehaviour
{
    private CharacterController controller;

    private Vector3 velocity;
    private float timer;

    public float duration = 0.3f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    public void ApplyKnockback(Vector3 dir, float force)
    {
        dir.y = 0.3f; // small lift
        velocity = dir.normalized * force;
        timer = duration;
    }

    void Update()
    {
        if (timer > 0)
        {
            controller.Move(velocity * Time.deltaTime);
            timer -= Time.deltaTime;
        }
    }
}