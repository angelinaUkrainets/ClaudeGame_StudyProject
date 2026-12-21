using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    private const string MoveActionName = "Player/Move";
    private const string JumpActionName = "Player/Jump";
    private const string SprintActionName = "Player/Sprint";
    private const float InputDeadZone = 0.01f;

    [Header("Movement")]
    [SerializeField] private float _moveSpeed = 7f;
    [SerializeField] private float _sprintMultiplier = 1.5f;
    [SerializeField] private float _acceleration = 60f;
    [SerializeField] private float _deceleration = 70f;

    [Header("Jump")]
    [SerializeField] private float _jumpForce = 14f;
    [Tooltip("Upward velocity multiplier applied when the jump button is released early (shorter jump)")]
    [SerializeField, Range(0f, 1f)] private float _jumpCutMultiplier = 0.5f;
    [Tooltip("Time after walking off a ledge during which a jump is still allowed")]
    [SerializeField] private float _coyoteTime = 0.1f;
    [Tooltip("Time a jump press is remembered before landing")]
    [SerializeField] private float _jumpBufferTime = 0.1f;

    [Header("Ground Check")]
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private Vector2 _groundCheckSize = new Vector2(0.5f, 0.1f);
    [SerializeField] private LayerMask _groundLayer;

    private Rigidbody2D _rb;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _sprintAction;

    private float _moveInput;
    private bool _isGrounded;
    private bool _isFacingRight = true;
    private float _coyoteTimer;
    private float _jumpBufferTimer;
    private bool _jumpCutRequested;
    private Vector2 _startPosition;

    public bool IsGrounded => _isGrounded;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.freezeRotation = true;
        _startPosition = _rb.position;

        _moveAction = InputSystem.actions.FindAction(MoveActionName);
        _jumpAction = InputSystem.actions.FindAction(JumpActionName);
        _sprintAction = InputSystem.actions.FindAction(SprintActionName); // optional

        if (_moveAction == null || _jumpAction == null)
        {
            Debug.LogError($"Actions '{MoveActionName}' and '{JumpActionName}' are required in the project-wide input actions.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        _moveInput = _moveAction.ReadValue<Vector2>().x;

        // Coyote time and jump buffer timers
        _coyoteTimer = _isGrounded ? _coyoteTime : _coyoteTimer - Time.deltaTime;

        if (_jumpAction.WasPressedThisFrame())
            _jumpBufferTimer = _jumpBufferTime;
        else
            _jumpBufferTimer -= Time.deltaTime;

        if (_jumpAction.WasReleasedThisFrame())
            _jumpCutRequested = true;

        UpdateFacing();
    }

    private void FixedUpdate()
    {
        _isGrounded = CheckGround();

        Move();
        HandleJump();
    }

    private void OnDisable()
    {
        // Stop immediately and forget pending input when movement is turned off (e.g. on Game Over)
        if (_rb != null)
            _rb.linearVelocity = Vector2.zero;
        ClearInputState();
    }

    // Moves the player back to the start position in a clean state (used on restart)
    [ContextMenu("Reset State")]
    public void ResetState()
    {
        _rb.position = _startPosition;
        transform.position = _startPosition;
        _rb.linearVelocity = Vector2.zero;
        _isGrounded = false;
        ClearInputState();
        SetFacing(true);
    }

    private void Move()
    {
        float speed = _moveSpeed;
        if (_sprintAction != null && _sprintAction.IsPressed())
            speed *= _sprintMultiplier;

        float targetSpeed = _moveInput * speed;
        float rate = Mathf.Abs(targetSpeed) > InputDeadZone ? _acceleration : _deceleration;

        Vector2 velocity = _rb.linearVelocity;
        velocity.x = Mathf.MoveTowards(velocity.x, targetSpeed, rate * Time.fixedDeltaTime);
        _rb.linearVelocity = velocity;
    }

    private void HandleJump()
    {
        if (_jumpBufferTimer > 0f && _coyoteTimer > 0f)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _jumpForce);
            _jumpBufferTimer = 0f;
            _coyoteTimer = 0f;
            _jumpCutRequested = false;
        }

        // Variable jump height: releasing the button cuts upward velocity
        if (_jumpCutRequested)
        {
            if (_rb.linearVelocity.y > 0f)
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.y * _jumpCutMultiplier);
            _jumpCutRequested = false;
        }
    }

    private bool CheckGround()
    {
        Vector2 origin = _groundCheck != null ? (Vector2)_groundCheck.position : (Vector2)transform.position;
        return Physics2D.OverlapBox(origin, _groundCheckSize, 0f, _groundLayer) != null;
    }

    private void UpdateFacing()
    {
        if (_moveInput > InputDeadZone && !_isFacingRight)
            SetFacing(true);
        else if (_moveInput < -InputDeadZone && _isFacingRight)
            SetFacing(false);
    }

    // Flips the sprite through localScale.x
    private void SetFacing(bool faceRight)
    {
        _isFacingRight = faceRight;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (faceRight ? 1f : -1f);
        transform.localScale = scale;
    }

    private void ClearInputState()
    {
        _moveInput = 0f;
        _jumpBufferTimer = 0f;
        _coyoteTimer = 0f;
        _jumpCutRequested = false;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = _groundCheck != null ? _groundCheck.position : transform.position;
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(origin, _groundCheckSize);
    }
}
