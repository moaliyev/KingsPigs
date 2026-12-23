using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EnemyAnimation : MonoBehaviour, IAttackAnimmations
{
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int HitHash = Animator.StringToHash("Hit");
    private static readonly int IsMovingHash = Animator.StringToHash("isMoving");

    [SerializeField] EnemyAttack enemyAttack;
    Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void SetIsMoving(bool isMoving)
    {
        animator.SetBool(IsMovingHash, isMoving);
    }

    public void SetHitTrigger()
    {
        animator.SetTrigger(HitHash);
    }

    public void SetAttackTrigger()
    {
        animator.SetTrigger(AttackHash);
    }

    public void OnAttack()
    {
        enemyAttack.OnAttack();
    }
}
