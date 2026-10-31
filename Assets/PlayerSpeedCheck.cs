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
        f = Mathf.Round(f * 10.0f) * 0.1f;
        speedText.text = f.ToString();
    }
}
