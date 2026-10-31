using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSO", menuName = "Scriptable Objects/PlayerSO")]
public class PlayerSO : ScriptableObject
{
    [Header("Base")]
    public float walkSpeed;
    public float sprintSpeed;

    public float jumpForce;
    public float rotationSpeed;

    [Header("Dash")]
    public float dashForce;
    public float dashDuration;
    public float dashCD;
    public float dashCost;
    [Space]
    public float dashSpeed;
    public float dashSpeedChangeFactor;

    [Header("Thrust")]
    public float thrustForce;
    public float baseMaxThrustDuration;
    public float thrustCooldown;

    [Header("Gravity")]
    public float groundDamp;
    public float airDamp;
}
