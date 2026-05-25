using UnityEngine;

public class FixedThirdPersonCamera : MonoBehaviour
{
    [SerializeField] private GameObject playerObject;
    [Space]
    [SerializeField] private Vector3 posOffset;
    [SerializeField] private Vector3 rotation;

    void Start()
    {
        transform.rotation = Quaternion.Euler(rotation);
    }

    void Update()
    {
        transform.position = posOffset + playerObject.transform.position;

    }
}
