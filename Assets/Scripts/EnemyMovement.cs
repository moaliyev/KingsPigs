using System.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
[AutoStaticsCleanup]
[RequireComponent(typeof(Rigidbody2D))]

public partial class EnemyMovement : MonoBehaviour
{
    private static readonly int AlertHash = Animator.StringToHash("Alert");
    private static WaitForSeconds _waitForSeconds0_5 = new(0.5f);
    private static WaitForSeconds _waitForSeconds1 = new(1);
    private static WaitForSeconds _waitForSeconds4 = new(4);
    private static WaitForSeconds _waitForSeconds2 = new(2);
    [SerializeField] float moveSpeed = 1;
    [SerializeField] EnemyAnimation enemyAnimation;
    [SerializeField] Transform raycastPoint;
    [SerializeField] float raycastDistance;
    [SerializeField] Animator alertAnimator;
    int direction = -1;
    LayerMask playerLayer;
    Rigidbody2D rigidbody2D;
    bool hasSeenPlayer;

    Coroutine moveAroundCoroutine;
    Coroutine attackCoroutine;

    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        moveAroundCoroutine = StartCoroutine(MoveAround());
        playerLayer = LayerMask.GetMask("Player");
    }

    void FixedUpdate()
    {
        CheckPlayer();
    }

    void Update()
    {
        if (hasSeenPlayer)
        {
            CancelMovement();
            alertAnimator.SetBool(AlertHash, true);
            attackCoroutine ??= StartCoroutine(Attack());
        }
        else if (!hasSeenPlayer)
        {
            alertAnimator.SetBool(AlertHash, false);
            moveAroundCoroutine ??= StartCoroutine(MoveAround());
            if (attackCoroutine is not null)
            {
                StopCoroutine(attackCoroutine);
                attackCoroutine = null;
            }
        }
    }

    void CheckPlayer()
    {
        var hit = Physics2D.Raycast(raycastPoint.position, Vector3.right * direction, raycastDistance, playerLayer);
        if (hit.collider != null && hit.collider.CompareTag("Player") && attackCoroutine == null)
        {
            hasSeenPlayer = true;
        }
    }

    void OnDrawGizmosSelected()
    {
        var hit = Physics2D.Raycast(raycastPoint.position, Vector3.right * direction, raycastDistance, playerLayer);
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(raycastPoint.position, hit.point);
    }

    IEnumerator Attack()
    {
        yield return _waitForSeconds1;
        enemyAnimation.SetAttackTrigger();
        yield return _waitForSeconds0_5;
        hasSeenPlayer = false;
    }

    void CancelMovement()
    {
        if (moveAroundCoroutine is not null)
            StopCoroutine(moveAroundCoroutine);
        moveAroundCoroutine = null;
        rigidbody2D.linearVelocityX = 0;
        enemyAnimation.SetIsMoving(false);
    }

    IEnumerator MoveAround()
    {
        while (true)
        {
            direction = -direction;
            transform.localScale = new(direction, 1, 1);
            rigidbody2D.linearVelocityX = direction * moveSpeed;
            enemyAnimation.SetIsMoving(true);
            yield return _waitForSeconds2;
            rigidbody2D.linearVelocityX = 0;
            enemyAnimation.SetIsMoving(false);
            yield return _waitForSeconds4;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            CancelMovement();
            moveAroundCoroutine ??= StartCoroutine(MoveAround());
        }
    }
}
