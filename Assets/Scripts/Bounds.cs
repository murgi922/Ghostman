using UnityEngine;
using UnityEngine.InputSystem;

public class Bounds : MonoBehaviour
{
    #region Bounds Variables
    [SerializeField] private float castRadius;
    [SerializeField] private float castDistance;
    [SerializeField] private float yOffset;
    private RaycastHit2D hit;
    #endregion
    #region Movement Variables
    private InputAction moveAction;
    #endregion
    #region Built in functions
    private void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        if (moveAction != null) moveAction.Enable();
    }
    private void Update()
    {
        CheckBounds();
        MovePlayer();
    }
    #endregion
    #region Bounds Functions
    private void CheckBounds()
    {
        hit = Physics2D.CircleCast(transform.position + new Vector3(0f, yOffset, 0f), castRadius, Vector2.down, castDistance);
        if (hit)
        {
            //Debug.Log(hit.collider.isTrigger);
        }
    }
    #endregion
    #region Movement Functions
    private void MovePlayer()
    {
        Vector3 deltaPos;
        deltaPos = new Vector3(moveAction.ReadValue<Vector2>().x * 10f * Time.deltaTime, 0f, 0f);
        transform.position += deltaPos;
    }
    #endregion
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 origin = transform.position + new Vector3(0f, yOffset, 0f);
        Gizmos.DrawWireSphere(origin, castRadius);
        Vector2 dir = Vector2.down * castDistance;
        Vector3 newPos = origin + new Vector3(dir.x, dir.y, 0f);
        Gizmos.DrawWireSphere(newPos, castRadius);
    }
}
