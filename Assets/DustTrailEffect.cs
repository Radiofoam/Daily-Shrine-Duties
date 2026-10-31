using UnityEngine;

public class DustTrailEffect : MonoBehaviour
{
    [SerializeField] private PlayerMovement m_playerMovement;
    private ParticleSystem particle;

    private void Awake()
    {
        particle = GetComponent<ParticleSystem>();
    }

    private void Update()
    {
        var emission = particle.emission;
        if (m_playerMovement.moveDir.magnitude >= 0.1f && m_playerMovement.grounded)
        {
            emission.enabled = true;
        }
        else
        {
            emission.enabled = false;
        }
    }
}
