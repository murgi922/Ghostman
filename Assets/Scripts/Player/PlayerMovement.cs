using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovementData playerMovementData;
    [SerializeField] private InputManager inputManager;
    private Rigidbody2D rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        Move(playerMovementData.groundAcceleration, playerMovementData.groundDeceleration, playerMovementData.maxSpeed);
    }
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
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, Vector3.down * playerMovementData.groundRaycastLength);
        Gizmos.DrawWireSphere((Vector3.down * playerMovementData.groundRaycastLength) + transform.position, playerMovementData.groundRaycastRadius);
    }
}
