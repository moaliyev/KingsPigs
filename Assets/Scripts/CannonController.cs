using UnityEngine;

[RequireComponent(typeof(Animator))]
public class CannonController : MonoBehaviour
{
    [SerializeField] CannonBallController cannonBall;
    private static readonly int ShootHash = Animator.StringToHash("Shoot");
    Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void Shoot()
    {
        animator.SetTrigger(ShootHash);
        var obj = Instantiate(cannonBall, transform.position, transform.rotation, transform);
        obj.transform.localScale = transform.localScale;
    }
}
