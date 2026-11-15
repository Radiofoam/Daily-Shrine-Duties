using System;
using System.Collections;
using System.ComponentModel;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    private Rigidbody rb;
    public PlayerSO stats;
    private Vector3 camForward, camRight;
    private PlayerInput pi;

    [Header("Values")]
    public MovementState currentState;
    private MovementState lastState;

    private Vector2 inputDir;
    public Vector3 moveDir;
    [Space]
    public bool canMove = true;
    public bool isDashing = false;
    public bool isSprinting = false;
    public bool isClimbing = false;

    [Header("Jump Buffer")]
    [SerializeField] private float jumpBufferTimer;

    [Header("Momentum Handle")]
    public bool keepMomentum;

    private float moveSpeed;
    private float desiredSpeed;
    private float lastDesiredSpeed;

    [Header("Ground Handle")]
    [SerializeField] private float playerHeight;
    [SerializeField] private LayerMask groundLayerMask;
    public bool grounded;

    [Header("Slope Handle")]
    [SerializeField] private float maxSlopeAngle;
    private RaycastHit slopeHit;

    public enum MovementState
    {
        Walking,
        Sprinting,
        Dashing,
        Air,
        Idle,
        Climbing
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        pi = GetComponent<PlayerInput>();
    }
    private void FixedUpdate()
    {
        //Camera
        camForward = Camera.main.transform.forward;
        camRight = Camera.main.transform.right;
        camForward.y = 0;
        camRight.y = 0;

        MoveCharacter();
        JumpBuffer();
        StateHandler();

        GroundCheck();
        SpeedControl();
    }
    public void OnMoveInput(InputAction.CallbackContext context)
    {
        inputDir = context.ReadValue<Vector2>();
    }
    public void OnJumpInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (grounded || isClimbing) JumpCharacter();
            else jumpBufferTimer = stats.jumpBufferWindow;
        }
    }

    private void JumpBuffer()
    {
        if (grounded && jumpBufferTimer > 0) JumpCharacter();
        if (jumpBufferTimer >= 0) jumpBufferTimer -= Time.deltaTime;
    }

    public void OnSprintInput(InputAction.CallbackContext context)
    {
        isSprinting = true;
    }

    public void DashSettings()
    {
        desiredSpeed = stats.dashSpeed;
        speedChangeFactor = stats.dashSpeedChangeFactor;
        rb.linearDamping = 0f;

        rb.useGravity = false;
    }

    private void StateHandler()
    {
        //Dashing
        if (isDashing)
        {
            currentState = MovementState.Dashing;

            DashSettings();
        }
        else if (isClimbing)
        {
            currentState = MovementState.Climbing;
            desiredSpeed = stats.walkSpeed / 2;
        }
        //Sprinting
        else if (grounded && isSprinting)
        {
            currentState = MovementState.Sprinting;
            desiredSpeed = stats.sprintSpeed;
            rb.linearDamping = stats.groundDamp;

            rb.useGravity = true;
        }
        //Walking
        else if (grounded)
        {
            currentState = MovementState.Walking;
            desiredSpeed = stats.walkSpeed;
            rb.linearDamping = stats.groundDamp;

            rb.useGravity = true;
        }
        //Air
        else
        {
            currentState = MovementState.Air;
            rb.linearDamping = stats.airDamp;

            desiredSpeed = isSprinting ? stats.sprintSpeed : stats.walkSpeed;

            rb.useGravity = true;
        }

        bool changedDesiredSpeed = desiredSpeed !!= lastDesiredSpeed;
        if (lastState == MovementState.Dashing) keepMomentum = true;

        if (changedDesiredSpeed)
        {
            if (keepMomentum)
            {
                StopAllCoroutines();
                StartCoroutine(SmoothlyLerpMoveSpeed());
            }
            else
            {
                StopAllCoroutines();
                moveSpeed = desiredSpeed;
            }
        }

        lastDesiredSpeed = desiredSpeed;
        lastState = currentState;
    }

    private float speedChangeFactor;
    private IEnumerator SmoothlyLerpMoveSpeed()
    {
        float time = 0;
        float diff = Mathf.Abs(desiredSpeed - moveSpeed);
        float startValue = moveSpeed;

        float boostFactor = speedChangeFactor;

        while (time < diff)
        {
            moveSpeed = Mathf.Lerp(startValue, desiredSpeed, time / diff);
            time += Time.deltaTime * boostFactor;

            yield return null;
        }

        moveSpeed = desiredSpeed;
        speedChangeFactor = 1f;
        keepMomentum = false;
    }

    private void SpeedControl()
    {
        //HandleDrag();
        Vector3 flatVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (flatVelocity.magnitude > moveSpeed)
        {
            Vector3 limitedVeloity = flatVelocity.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitedVeloity.x, rb.linearVelocity.y, limitedVeloity.z);
        }
    }
    private void GroundCheck()
    {
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight / 2f + 0.3f, groundLayerMask);
    }
    private bool OnSlope()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out slopeHit, playerHeight / 2f + 0.3f))
        {
            float angle = Vector3.Angle(Vector3.up, slopeHit.normal);
            return angle < maxSlopeAngle && angle != 0;
        }
        return false;
    }
    private Vector3 GetSlopeMoveDirection()
    {
        return Vector3.ProjectOnPlane(moveDir, slopeHit.normal).normalized;
    }

    private void MoveCharacter()
    {
        if (!canMove) return;
        //Movement
        if (inputDir == Vector2.zero)
        {
            moveDir = Vector3.zero;
            if (OnSlope())
            {
                rb.linearVelocity = new Vector3(0, 0, 0);
            }
            else
            {
                rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
            }
            return;
        }

        if (isClimbing)
        {
            return;
        }

        moveDir = (camRight * inputDir.x) + (camForward * inputDir.y);

        var finalMoveDir = OnSlope() ? GetSlopeMoveDirection() : moveDir.normalized;
        rb.AddForce(finalMoveDir * moveSpeed * 10f, ForceMode.Force);

        rb.useGravity = !OnSlope();

        //Rotation
        if (moveDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir.normalized);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * stats.rotationSpeed);
        }
    }

    private void JumpCharacter()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(transform.up * stats.jumpForce, ForceMode.Impulse);
    }

}
