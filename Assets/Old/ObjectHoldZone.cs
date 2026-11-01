using UnityEngine;

public class ObjectHoldZone : MonoBehaviour, IGrabber
{
    [SerializeField] private Transform slot;
    //[SerializeField] private Transform offsetTransform;
    public void Start()
    {
        //offsetTransform.localPosition = new Vector3 (0, 0, 0);
        //offsetTransform.rotation = new Quaternion(0, 0, 0, 0);

    }
    public bool OnGrab(GameObject selectedObject)
    {
        if (selectedObject.CompareTag("Paper Bag"))
        {
            print("has bag");
            if (slot.childCount <= 1)
            {
                selectedObject.transform.SetParent(slot, false);
                selectedObject.transform.localPosition = Vector3.zero;
                selectedObject.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                return true;
            }
        }

        if (selectedObject.CompareTag("Amulet"))
        {
            print("has amulet");
            for (int i = 0; i < slot.childCount; i++)
            {
                if (slot.GetChild(i).CompareTag("Paper Bag"))
                {
                    print("has bag");

                    selectedObject.transform.SetParent(slot, false);
                    selectedObject.transform.localPosition = Vector3.zero;
                    return true;
                }
            }
        }

        return false;
    }
}
