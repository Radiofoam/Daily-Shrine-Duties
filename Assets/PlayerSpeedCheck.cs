using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PlayerSpeedCheck : MonoBehaviour
{
    [SerializeField] private Rigidbody playerRb;
    [SerializeField] private TextMeshProUGUI speedText;

    private void FixedUpdate()
    {
        float f = new Vector3(playerRb.linearVelocity.x, 0f, playerRb.linearVelocity.z).magnitude;
        f = Mathf.Round(f * 100.0f) * 0.01f;
        speedText.text = "Velocity: " + f.ToString() + "m/s";
    }
}
