using Unity.VisualScripting;
using UnityEngine;

public class ThrustUpgrade : MonoBehaviour
{
    [SerializeField] private PlayerSO stats;
    public void UpgradeThrust()
    {
        stats.thrustLevel += 1;
        Destroy(gameObject);
    }
}
