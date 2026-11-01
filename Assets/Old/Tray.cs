using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class Tray : MonoBehaviour, IGrabber
{
    [SerializeField] private Transform slot;
    public bool OnGrab(GameObject selectedObject)
    {
        //if (selectedObject.CompareTag("Amulet"))
        //{
        //    print("has amulet");
        //    if (slot.childCount <= 0)
        //    {
        //        selectedObject.transform.SetParent(slot, false);
        //        selectedObject.transform.localPosition = Vector3.zero;
        //        return true;
        //    }
        //}

        if (slot.childCount <= 0)
        {
            selectedObject.transform.SetParent(slot, false);
            selectedObject.transform.localPosition = Vector3.zero;
            return true;
        }

        return false;
    }
}
