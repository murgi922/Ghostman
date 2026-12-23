using UnityEditor.ShaderGraph.Drawing;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerMovementData", menuName = "Scriptable Objects/PlayerMovementData")]
public class PlayerMovementData : ScriptableObject
{
    [Header("Kinematic Variables")]
    [Range(0f, 20f)]public float maxSpeed;
    [Range(0f, 50f)] public float groundAcceleration;
    [Range(0f, 50f)] public float groundDeceleration;
    [Range(0f, 20f)] public float maxAirSpeed;
    [Range(0f, 50f)] public float airAcceleration;
    [Range(0f, 50f)] public float airDeceleration;
    [Range(0f, 70f)] public float gravity;

    [Header("Jump")]
    [Range(0f, 6f)] public float jumpHeight;
    [Header("Backend Variables")]
    public LayerMask groundLayer;
    [Range(0f, 2f)] public float groundRaycastLength;
    [Range(0f, 2f)] public float groundRaycastRadius;
}
