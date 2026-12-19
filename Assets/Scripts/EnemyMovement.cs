using System.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
[RequireComponent(typeof(Rigidbody2D))]
public partial class EnemyMovement : MonoBehaviour
{
    private static WaitForSeconds _waitForSeconds4 = new(4);
    private static WaitForSeconds _waitForSeconds2 = new(2);
    [SerializeField] float moveSpeed = 1;
    [SerializeField] EnemyAnimation enemyAnimation;

    int direction = 1;
    Rigidbody2D rigidbody2D;

    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        StartCoroutine(MoveAround());
    }

    IEnumerator MoveAround()
    {
        while (true)
        {
            transform.localScale = new(direction, 1, 1);
            rigidbody2D.linearVelocityX = direction * moveSpeed;
            enemyAnimation.SetIsMoving(true);
            yield return _waitForSeconds2;
            rigidbody2D.linearVelocityX = 0;
            enemyAnimation.SetIsMoving(false);
            direction = -direction;
            yield return _waitForSeconds4;
        }
    }
}
