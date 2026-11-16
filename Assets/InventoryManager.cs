using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;
    public int collectibleCount;

    private void Start()
    {
        collectibleCount = 0;
    }
}
