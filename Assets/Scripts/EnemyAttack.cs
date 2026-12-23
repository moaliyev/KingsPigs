using UnityEngine;

public class EnemyAttack : MonoBehaviour
{

    [SerializeField] EnemyAnimation enemyAnimation;
    [SerializeField] Transform attackPoint;
    [SerializeField] float attackRadius;

    LayerMask playerLayer;

    void Start()
    {
        playerLayer = LayerMask.GetMask("Player");
    }

    public void OnAttack()
    {
        var player = Physics2D.OverlapCircle(attackPoint.position, attackRadius, playerLayer);
        if (player != null && player.TryGetComponent<HealthManager>(out var playerHealth))
        {
            print("HITT");
            playerHealth.GetHit(10);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}
