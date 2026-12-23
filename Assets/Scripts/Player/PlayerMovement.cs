using Mono.Cecil.Cil;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    #region Variables
    [Header("References")]
    [SerializeField] private PlayerMovementData moveStats;
    [SerializeField] private InputManager inputManager;
    private Rigidbody2D rb;

    public bool IsGrounded { get; private set; }
    private RaycastHit2D groundHit;
    #endregion
    #region Built in functions
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        GroundCheck();
        AddGravity();
        if (IsGrounded)
        {
            Move(moveStats.groundAcceleration, moveStats.groundDeceleration, moveStats.maxSpeed);
        }
        else
        {
            Move(moveStats.airAcceleration, moveStats.airDeceleration, moveStats.maxAirSpeed);
        }
    }
    private void Update()
    {
        Jump();
    }
    #endregion
    #region Custom Functions
    private void Move(float acceleration, float deceleration, float maxSpeed)
    {
        if (inputManager.MoveValue.magnitude > 0f)
        {
            rb.linearVelocityX = Mathf.Lerp(rb.linearVelocityX, maxSpeed * inputManager.MoveValue.x, Time.fixedDeltaTime * acceleration);
        }
        else if (inputManager.MoveValue.magnitude == 0f)
        {
            rb.linearVelocityX = Mathf.Lerp(rb.linearVelocityX, 0f, Time.fixedDeltaTime * deceleration);
        }
    }
    private void GroundCheck()
    {
        groundHit = Physics2D.CircleCast(transform.position, moveStats.groundRaycastRadius, Vector2.down, moveStats.groundRaycastLength, 
            moveStats.groundLayer);
        if (groundHit) IsGrounded = true;
        else IsGrounded = false;
    }
    private void AddGravity()
    {
        if (!IsGrounded)
        {
            float deltaVel;
            deltaVel = -(moveStats.gravity * Time.fixedDeltaTime);
            rb.linearVelocityY += deltaVel;
        }
    }
    private void Jump()
    {
        if (IsGrounded && inputManager.JumpWasPressed)
        {
            rb.linearVelocityY = Mathf.Sqrt(2f * moveStats.gravity * moveStats.jumpHeight);
        }
    }
    #endregion
    #region Miscellaneous
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, Vector3.down * moveStats.groundRaycastLength);
        Gizmos.DrawWireSphere((Vector3.down * moveStats.groundRaycastLength) + transform.position, moveStats.groundRaycastRadius);
    }
    #endregion
}
