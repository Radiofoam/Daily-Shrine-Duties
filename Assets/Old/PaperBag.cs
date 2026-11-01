using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.EventSystems;

public class PaperBag : MonoBehaviour, IRightClick, IGrabber, IDraggable
{
    [SerializeField] private Animator animator;
    private bool isClosed = false;
    private bool isFull = false;

    public bool OnDrag(GameObject selectedObject)
    {
        throw new System.NotImplementedException();
    }

    public bool OnGrab(GameObject selectedObject)
    {
        if (isClosed) return false;
        if (selectedObject.CompareTag("Amulet"))
        {
            print("amulet paper bag");
            isFull = true;
            selectedObject.transform.SetParent(transform, false);
            selectedObject.transform.localPosition = Vector3.zero;

            selectedObject.SetActive(false);
            return true;
        }
        print("error");
        return false;
    }

    public bool OnRightClick()
    {
        transform.parent.parent.TryGetComponent<ObjectHoldZone>(out var holdZone);
        if (holdZone != null)
        {
            isClosed = !isClosed;
            animator.SetBool("isClosed", isClosed);
            print(isClosed);
            return true;
        }
        print("no");
        return false;
    }

}
