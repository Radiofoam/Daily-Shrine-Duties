using NUnit.Framework.Constraints;
using System;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    public void OnCollect()
    {
        InventoryManager.Instance.collectibleCount++;
        Destroy(gameObject);
    }
}
