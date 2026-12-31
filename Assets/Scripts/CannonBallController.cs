using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CannonBallController : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] float rotationSpeed;
    [SerializeField] float lifetime;
    [SerializeField] int damage;
    Rigidbody2D rigidbody2D;

    void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        Destroy(gameObject, lifetime);
    }
    void FixedUpdate()
    {
        rigidbody2D.linearVelocityX = moveSpeed * transform.localScale.x * -1;
        float newAngle = rigidbody2D.rotation + (rotationSpeed * Time.fixedDeltaTime);
        rigidbody2D.MoveRotation(newAngle * transform.localScale.x * -1);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && collision.TryGetComponent<HealthManager>(out var healthManager))
        {
            healthManager.GetHit(damage);
            Destroy(gameObject);
        }
    }
}
