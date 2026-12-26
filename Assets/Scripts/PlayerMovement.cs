using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody2D))]

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(PlayerAttack))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] PlayerAnimation playerAnimation;
    [SerializeField] float moveSpeed = 5;
    [SerializeField] float jumpForce = 5;
    InputAction moveAction;
    InputAction jumpAction;
    Rigidbody2D rigidbody2D;
    Collider2D collider2D;
    LayerMask groundLayer;
    PlayerAttack playerAttack;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        rigidbody2D = GetComponent<Rigidbody2D>();
        collider2D = GetComponent<Collider2D>();
        playerAttack = GetComponent<PlayerAttack>();
        groundLayer = LayerMask.GetMask("Ground");
    }

    void Update()
    {
        OnMove();
        OnJump();
    }

    void OnMove()
    {
        var inputValue = moveAction.ReadValue<Vector2>();
        rigidbody2D.linearVelocityX = inputValue.x * moveSpeed;
        if (inputValue.x < 0) transform.localScale = new(-1, 1, 1);
        else if (inputValue.x > 0) transform.localScale = new(1, 1, 1);

        // Animation
        playerAnimation.SetMoveSpeed(Mathf.Abs(inputValue.x));
    }

    void OnJump()
    {
        if (jumpAction.triggered && collider2D.IsTouchingLayers(groundLayer) && !playerAttack.isAttacking)
        {
            rigidbody2D.AddForceY(jumpForce);
            playerAnimation.SetJumpTrigger();
        }
    }
}
