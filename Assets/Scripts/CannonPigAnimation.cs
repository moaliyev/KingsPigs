using System.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public partial class CannonPigAnimation : MonoBehaviour, IAttackAnimmations
{
    private static readonly int HitHash = Animator.StringToHash("Hit");
    private static readonly int AlertHash = Animator.StringToHash("Alert");
    Animator animator;
    LayerMask playerLayer;
    [SerializeField] Transform raycastPoint;
    [SerializeField] float raycastDistance;
    [SerializeField] CannonController cannonController;
    bool canShoot = true;
    Coroutine cooldownCoroutine;

    void Awake()
    {
        animator = GetComponent<Animator>();
        playerLayer = LayerMask.GetMask("Player");
    }

    void FixedUpdate()
    {
        CheckPlayer();
    }

    public void CannonShoot()
    {
        cannonController.Shoot();
    }

    void CheckPlayer()
    {
        if (!canShoot) return;
        if (cooldownCoroutine is not null)
            StopCoroutine(cooldownCoroutine);
        var hit = Physics2D.Raycast(raycastPoint.position, Vector3.right * transform.localScale.x, raycastDistance, playerLayer);
        if (hit.collider != null && hit.collider.CompareTag("Player"))
        {
            animator.SetTrigger(AlertHash);
            canShoot = false;
            cooldownCoroutine = StartCoroutine(Cooldown());
        }
    }

    IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(2);
        canShoot = true;
    }

    void OnDrawGizmosSelected()
    {
        var hit = Physics2D.Raycast(raycastPoint.position, Vector3.right * transform.localScale.x, raycastDistance, playerLayer);
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(raycastPoint.position, hit.point);
    }

    public void SetHitTrigger()
    {
        animator.SetTrigger(HitHash);
    }
}
