using UnityEngine;

public class DualSwordAttack : MonoBehaviour
{
    private Animator animator;

    private bool useFirstAttack = true;
    private bool isGrounded;
    private bool hasAirAttacked = false;

    public static bool isAttacking = false; // 👈 GLOBAL FLAG for movement script

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.3f;
    public LayerMask groundLayer;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        CheckGround();
        animator.SetBool("Grounded", isGrounded);

        // reset air attack when grounded
        if (isGrounded)
            hasAirAttacked = false;

        HandleInput();
    }

    void HandleInput()
    {
        // ❌ Block ALL inputs if attacking
        if (IsAttacking())
        {
            isAttacking = true;
            return;
        }
        else
        {
            isAttacking = false;
        }

        bool shift = Input.GetKey(KeyCode.LeftShift);

        // 🪂 Jump attack (ONLY once per jump)
        if (!isGrounded && Input.GetKey(KeyCode.Space) && Input.GetMouseButtonDown(0) && !hasAirAttacked)
        {
            animator.SetTrigger("JumpAttack");
            hasAirAttacked = true;
            return;
        }

        // ⚡ Shift attack
        if (shift && Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("Attack2");
            return;
        }

        // 🗡️ Normal combo
        if (Input.GetMouseButtonDown(0))
        {
            if (useFirstAttack)
                animator.SetTrigger("Attack1");
            else
                animator.SetTrigger("Attack2");

            useFirstAttack = !useFirstAttack;
        }
    }

    bool IsAttacking()
    {
        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

        return state.IsName("sword1") ||
               state.IsName("sword2") ||
               state.IsName("jumpSword");
    }

    void CheckGround()
    {
        isGrounded = Physics.CheckSphere(
            groundCheck.position,
            groundDistance,
            groundLayer
        );
    }
}