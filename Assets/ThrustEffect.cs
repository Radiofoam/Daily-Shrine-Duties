using UnityEngine;

public class ThrustEffect : MonoBehaviour
{
    [SerializeField] private MovementThrust m_movementThrust;
    private ParticleSystem particle;

    private void Awake()
    {
        particle = GetComponent<ParticleSystem>();
    }

    private void Update()
    {
        var emission = particle.emission;
        if (m_movementThrust.thrustValue >= 0.1f && m_movementThrust.thrustDuration >= 0)
        {
            emission.enabled = true;
        }
        else
        {
            emission.enabled = false;
        }
    }
}
