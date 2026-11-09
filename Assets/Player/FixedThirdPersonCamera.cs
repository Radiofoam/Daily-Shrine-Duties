using UnityEngine;

public class FixedThirdPersonCamera : MonoBehaviour
{
    [SerializeField] private GameObject playerObject;
    [Space]
    [SerializeField] private float lerpSpeed;
    private Vector3 camPosition;
    private Vector3 camRotation;

    void Start()
    {
        camPosition = transform.position - playerObject.transform.position;
    }

    private void Update()
    {
        transform.position = Vector3.Lerp(transform.position, camPosition + playerObject.transform.position, Time.deltaTime * lerpSpeed);
    }
}
