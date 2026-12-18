using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Рух гравця для 2D-платформера: ходьба, біг, стрибок
/// (з coyote time, буфером стрибка та змінною висотою стрибка).
/// Використовує нову Input System (дії Move, Jump, Sprint з InputSystem_Actions).
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Input (необов'язково — інакше беруться project-wide дії)")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference sprintAction;

    [Header("Рух")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float sprintMultiplier = 1.6f;
    [SerializeField] private float acceleration = 60f;
    [SerializeField] private float deceleration = 70f;
    [SerializeField, Range(0f, 1f)] private float airControl = 0.8f;

    [Header("Стрибок")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.12f;
    [SerializeField, Range(0f, 1f)] private float jumpCutMultiplier = 0.5f;
    [SerializeField] private float fallGravityMultiplier = 1.8f;
    [SerializeField] private float maxFallSpeed = 20f;

    [Header("Перевірка землі")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.5f, 0.1f);
    [SerializeField] private LayerMask groundLayer = ~0;

    [Header("Візуал")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Rigidbody2D rb;
    private InputAction move, jump, sprint;
    private float baseGravity;
    private float moveInput;
    private bool isGrounded;
    private float coyoteCounter;
    private float jumpBufferCounter;
    private bool jumpReleased;

    public bool IsGrounded => isGrounded;
    public Vector2 Velocity => rb.linearVelocity;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        baseGravity = rb.gravityScale;

        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        move = ResolveAction(moveAction, "Player/Move");
        jump = ResolveAction(jumpAction, "Player/Jump");
        sprint = ResolveAction(sprintAction, "Player/Sprint");

        if (move == null || jump == null)
            Debug.LogError("PlayerMovement: не знайдено дії Move/Jump. Призначте InputActionReference в інспекторі.", this);
    }

    private static InputAction ResolveAction(InputActionReference reference, string path)
    {
        if (reference != null && reference.action != null) return reference.action;
        return InputSystem.actions != null ? InputSystem.actions.FindAction(path) : null;
    }

    private void OnEnable()
    {
        move?.Enable();
        jump?.Enable();
        sprint?.Enable();
    }

    private void OnDisable()
    {
        move?.Disable();
        jump?.Disable();
        sprint?.Disable();
    }

    private void Update()
    {
        moveInput = move != null ? move.ReadValue<Vector2>().x : 0f;

        if (jump != null && jump.WasPressedThisFrame())
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        if (jump != null && jump.WasReleasedThisFrame())
            jumpReleased = true;

        if (spriteRenderer != null && Mathf.Abs(moveInput) > 0.01f)
            spriteRenderer.flipX = moveInput < 0f;
    }

    private void FixedUpdate()
    {
        CheckGround();
        HandleHorizontal();
        HandleJump();
        HandleGravity();
    }

    private void CheckGround()
    {
        Vector2 origin = groundCheck != null
            ? (Vector2)groundCheck.position
            : (Vector2)transform.position + Vector2.down * 0.5f;

        isGrounded = Physics2D.OverlapBox(origin, groundCheckSize, 0f, groundLayer & ~(1 << gameObject.layer));

        if (isGrounded) coyoteCounter = coyoteTime;
        else coyoteCounter -= Time.fixedDeltaTime;
    }

    private void HandleHorizontal()
    {
        bool sprinting = sprint != null && sprint.IsPressed();
        float targetSpeed = moveInput * moveSpeed * (sprinting ? sprintMultiplier : 1f);

        float rate = Mathf.Abs(targetSpeed) > 0.01f ? acceleration : deceleration;
        if (!isGrounded) rate *= airControl;

        Vector2 v = rb.linearVelocity;
        v.x = Mathf.MoveTowards(v.x, targetSpeed, rate * Time.fixedDeltaTime);
        rb.linearVelocity = v;
    }

    private void HandleJump()
    {
        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
            jumpReleased = false;
        }

        // Змінна висота стрибка: відпустили кнопку — обрізаємо швидкість підйому
        if (jumpReleased)
        {
            if (rb.linearVelocity.y > 0f)
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
            jumpReleased = false;
        }
    }

    private void HandleGravity()
    {
        rb.gravityScale = rb.linearVelocity.y < 0f ? baseGravity * fallGravityMultiplier : baseGravity;

        if (rb.linearVelocity.y < -maxFallSpeed)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -maxFallSpeed);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = groundCheck != null ? groundCheck.position : transform.position + Vector3.down * 0.5f;
        Gizmos.color = Application.isPlaying && isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireCube(origin, groundCheckSize);
    }
}
