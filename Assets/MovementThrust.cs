using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class MovementThrust : MonoBehaviour
{
    [Header("References")]
    private Rigidbody rb;
    private PlayerMovement pm;

    [Header("Values")]
    [SerializeField] private float thrustLevel;

    public float thrustValue;
    public float thrustCDTimer = 0;
    [Space]
    public float thrustDuration;

    public Action<float> OnDurationChanged;
    private float maxThrustDuration;
    public float MaxThrustDuration
    {
        get {  return maxThrustDuration; }
        set { maxThrustDuration = value; OnDurationChanged?.Invoke(MaxThrustDuration); }
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        pm = GetComponent<PlayerMovement>();

        MaxThrustDuration = pm.stats.baseMaxThrustDuration * thrustLevel;

    }

    public void OnThrustInput(InputAction.CallbackContext context)
    {
        thrustValue = context.ReadValue<float>();
        if (context.canceled)
        {
            StartThrustCooldown();
        }
    }

    private void FixedUpdate()
    {
        ThrustCharacter();

        if (thrustCDTimer > 0) thrustCDTimer -= Time.deltaTime;

        //Thrust Duration Regen
        if (thrustValue <= 0 && thrustDuration < MaxThrustDuration)
        {
            if (thrustCDTimer <= 0)
            {
                thrustDuration += Time.deltaTime * 2;

            }
        }
    }

    public void StartThrustCooldown()
    {
        thrustCDTimer = pm.stats.thrustCooldown;

    }

    private void ThrustCharacter()
    {
        if (thrustValue <= 0) return;
        if (thrustDuration <= 0) return;

        rb.AddForce(transform.up * pm.stats.thrustForce * thrustValue, ForceMode.Force);
        print(transform.up * pm.stats.thrustForce * thrustValue);

        if (thrustDuration > 0) 
            thrustDuration -= Time.deltaTime;
    }

}
