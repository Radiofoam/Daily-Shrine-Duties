using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Dependencies")]
    private Rigidbody rb;
    [SerializeField] private PlayerSO stats;

    [Header("Dependencies")]
    [SerializeField] private Vector2 inputDir;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        Move();
    }

    public void OnMoveInput(InputAction.CallbackContext context)
    {
        inputDir = context.ReadValue<Vector2>();
    }

    private void Move()
    {
        if (inputDir == Vector2.zero) { return; }

        //Movement
        Vector3 moveDir = new Vector3(inputDir.x, 0, inputDir.y);
        rb.linearVelocity = moveDir * stats.moveSpeed;

        //Rotation
        Quaternion targetRotation = Quaternion.LookRotation(moveDir.normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * stats.rotationSpeed);
    }
}
