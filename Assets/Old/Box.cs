using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Box : MonoBehaviour, IGrabber
{
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private List<GameObject> slots;
    [SerializeField] private int maxSlotCount;

    private void Start()
    {
        int currentSlotCount = slots.Count;
        for (int i = 0; i < maxSlotCount - currentSlotCount; i++)
        {
            GameObject newSlot = Instantiate(slotPrefab, transform);
            newSlot.transform.position = slotPrefab.transform.position + new Vector3(0, 0, -0.06f * slots.Count);
            slots.Add(newSlot);
        }
    }

    public bool OnGrab(GameObject selectedObject)
    {
        if (selectedObject.CompareTag("Amulet"))
        {
            for (int i =0; i < slots.Count; i++)
            {
                if (slots[i].transform.childCount > 0)
                {
                    print("has child at slot " + i);
                    continue;
                }

                print("found empty slot at " + i);
                selectedObject.transform.SetParent(slots[i].transform, false);
                selectedObject.transform.localPosition = Vector3.zero;
                selectedObject.transform.localRotation = Quaternion.identity;

                return true;
            }

        }
        else
        {
            print("no amulet");
        }

        print("no empty slots");
        return false;
    }
}
