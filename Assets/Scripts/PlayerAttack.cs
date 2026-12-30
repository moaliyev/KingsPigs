using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] PlayerAnimation playerAnimation;
    [SerializeField] Transform attackPoint;
    [SerializeField] float attackRadius;
    [SerializeField] int damage = 10;
    [SerializeField] AudioClip attackSFX;
    [HideInInspector] public bool isAttacking;

    LayerMask enemyLayer;
    InputAction attackAction;

    void Start()
    {
        attackAction = InputSystem.actions.FindAction("Attack");
        enemyLayer = LayerMask.GetMask("Enemy");
    }

    void Update()
    {
        OnAttackTrigger();
    }

    void OnAttackTrigger()
    {
        if (attackAction.triggered && !isAttacking)
        {
            playerAnimation.SetAttackTrigger();
        }
    }

    public void OnAttack()
    {
        var enemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, enemyLayer);
        foreach (var enemy in enemies)
        {
            if (!enemy.isTrigger && enemy.TryGetComponent<HealthManager>(out var enemyHealth))
            {
                enemyHealth.GetHit(damage);
            }
        }
        AudioManager.Instance.PlaySfx(attackSFX);
    }

    public void OnAttackStart()
    {
        isAttacking = true;
    }

    public void OnAttackEnd()
    {
        isAttacking = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}
