using UnityEngine;
using UnityEngine.InputSystem;

public class MovementClimb : MonoBehaviour
{
    [Header("References")]
    private PlayerInput pi;
    private PlayerMovement pm;
    private Rigidbody rb;

    public float detectRange;
    public bool climbableDetected = false;
    public bool climbableTouched = false;
    public float climbInputted;
    public Vector3 climbDirection;
    private GameObject climbObject;

    private void Start()
    {
        pi = GetComponent<PlayerInput>();
        pm = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        Debug.DrawRay(transform.position, climbDirection.normalized * 10, Color.green);

        DetectClimbable();

        if (climbableTouched && climbableDetected)
        {
            pi.actions.FindAction("Dash").Disable();

            if (climbInputted > 0)
            {
                pm.isClimbing = true;
                ClimbCharacter();
            }
        } 
        else
        {
            pi.actions.FindAction("Dash").Enable();
            pm.isClimbing = false;
        }
    }

    public void ClimbCharacter()
    {
        rb.linearVelocity = climbDirection * pm.stats.climbSpeed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Climbable"))
        {
            climbableTouched = true;
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.collider.CompareTag("Climbable"))
        {
            climbableTouched = false;
        }
    }

    public void OnClimbInput(InputAction.CallbackContext context)
    {
            climbInputted = context.ReadValue<float>();
    }

    private void DetectClimbable()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, detectRange))
        {
            if (hit.collider.CompareTag("Climbable"))
            {
                climbableDetected = true;
                climbObject = hit.transform.gameObject;
                climbDirection = Vector3.ProjectOnPlane(transform.up, hit.normal);
            }
            else
            {
                climbableDetected = false;
                climbObject = null;
                climbDirection = Vector3.zero;
            }
        }
    }
}
