using TMPro;
using UnityEngine;

public class CollectibleCountDisplay : MonoBehaviour
{
    private TextMeshProUGUI countText;

    private void Start()
    {
        countText = GetComponent<TextMeshProUGUI>();    
    }

    private void FixedUpdate()
    {
        int count = InventoryManager.Instance.collectibleCount;
        countText.text = "Collectible: " + count.ToString() + "m/s";
    }
}
