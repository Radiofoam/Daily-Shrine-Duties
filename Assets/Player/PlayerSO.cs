using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSO", menuName = "Scriptable Objects/PlayerSO")]
public class PlayerSO : ScriptableObject
{
    [Header("Base")]
    public float walkSpeed;
    public float sprintSpeed;
    [Space]
    public float jumpForce;
    public float jumpBufferWindow;
    [Space]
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
    public float thrustLevel;
    [Space]
    public float thrustForce;
    public float thrustBurnRate;
    public float thrustRecoverRate;

    public float baseMaxThrustDuration;
    public float thrustCooldown;

    [Header("Thrust")]
    public float climbSpeed;

    [Header("Gravity")]
    public float groundDamp;
    public float airDamp;
}
