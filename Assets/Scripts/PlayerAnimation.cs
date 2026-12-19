using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimation : MonoBehaviour, IAttackAnimmations
{
    private static readonly int HitHash = Animator.StringToHash("Hit");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int MoveSpeedHash = Animator.StringToHash("MoveSpeed");

    [SerializeField] PlayerAttack playerAttack;
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void SetMoveSpeed(float moveSpeed)
    {
        animator.SetFloat(MoveSpeedHash, moveSpeed);
    }

    public void SetJumpTrigger()
    {
        animator.SetTrigger(JumpHash);
    }

    public void SetAttackTrigger()
    {
        animator.SetTrigger(AttackHash);
    }

    public void SetHitTrigger()
    {
        animator.SetTrigger(HitHash);
    }

    void OnAttackStart()
    {
        playerAttack.OnAttackStart();
    }
    void OnAttackEnd()
    {
        playerAttack.OnAttackEnd();
    }
    void OnAttack()
    {
        playerAttack.OnAttack();
    }
}
