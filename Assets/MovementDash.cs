using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovementDash : MonoBehaviour
{
    [Header("References")]
    private Rigidbody rb;
    private PlayerMovement pm;
    private MovementThrust m_movementThrust;

    [Header("Values")]
    public float dashCDTimer;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        pm = GetComponent<PlayerMovement>();
        m_movementThrust = GetComponent<MovementThrust>();
    }
    public void OnDashInput(InputAction.CallbackContext context)
    {
        if (context.performed) { DashCharacter(); }
    }

    private void Update()
    {
        if(dashCDTimer > 0)
            dashCDTimer -= Time.deltaTime;
    }

    private void DashCharacter()
    {
        //Air Dash Cost
        if (pm.currentState == PlayerMovement.MovementState.Air)
        {
            if (m_movementThrust.thrustDuration >= pm.stats.dashCost)
            {
                m_movementThrust.thrustDuration -= pm.stats.dashCost;
                m_movementThrust.StartThrustCooldown();
            }
            else return;
        }

        //Dash Cooldown
        if (dashCDTimer > 0) return;
        else dashCDTimer = pm.stats.dashCD;

        //Dash
        pm.isDashing = true;
        pm.DashSettings();
        rb.linearVelocity = new Vector3 (rb.linearVelocity.x, 0, rb.linearVelocity.z);
        rb.AddForce(transform.forward * pm.stats.dashForce, ForceMode.Impulse);

        Invoke(nameof(ResetDash), pm.stats.dashDuration);
    }
    private void ResetDash()
    {
        pm.isDashing = false;
    }
}
