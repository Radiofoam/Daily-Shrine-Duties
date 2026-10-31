using UnityEngine;

public class FixedThirdPersonCamera : MonoBehaviour
{
    [SerializeField] private GameObject playerObject;
    [Space]
    [SerializeField] private Vector3 camPosition;
    [SerializeField] private Vector3 camRotation;

    void Start()
    {
        camPosition = transform.position - playerObject.transform.position;
    }

    private void Update()
    {
        transform.position = camPosition + playerObject.transform.position;
    }
}
