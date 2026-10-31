using UnityEngine;

public class Grabber : MonoBehaviour
{
    [SerializeField] private GameObject selectedObject;
    [SerializeField] private Vector3 selectedOGPos;
    [SerializeField] private Quaternion selectedOGRot;

    private Transform selectedOGParent;
    [Space]
    [SerializeField] private LayerMask dragLayer;
    [SerializeField] private LayerMask grabLayer;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (selectedObject == null)
            {
                RaycastHit hit = CastRay(dragLayer);
                if (hit.collider == null) return;

                hit.collider.gameObject.TryGetComponent<IDraggable>(out IDraggable drag);
                if (drag == null)
                {
                    print("no drag obj");
                    return;
                }

                selectedObject = hit.collider.gameObject;

                selectedOGPos = selectedObject.transform.position;
                selectedOGRot = selectedObject.transform.rotation;
                selectedOGParent = selectedObject.transform.parent;

                selectedObject.transform.rotation = Camera.main.transform.rotation;

                selectedObject.transform.parent = null;

                int MidLayer = LayerMask.NameToLayer("Middle Layer");
                selectedObject.layer = MidLayer;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (TryGetGrabber() == false)
            {
                UnselectObject();
            }

            if (selectedObject == null) return;
            int InteractableLayer = LayerMask.NameToLayer("Interactable");
            selectedObject.layer = InteractableLayer;
            selectedObject = null;
        }

        if (Input.GetMouseButtonUp (1))
        {
            print("try right click");
            RaycastHit hit = CastRay(dragLayer);
            if (hit.collider != null)
            {
                hit.collider.gameObject.TryGetComponent<IRightClick>(out IRightClick righter);
                if (righter != null)
                {
                    if (righter.OnRightClick() == false)
                    {
                        print("cant right click");
                    }
                }
                else
                {
                    print("no right click");
                }
            }
        }

        if (selectedObject != null)
        {
            Vector3 position = new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.WorldToScreenPoint(selectedObject.transform.position).z);
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(position);
            selectedObject.transform.position = new Vector3(worldPos.x, 1.1f, worldPos.z);
        }
    }
    private bool TryGetGrabber()
    {
        if (selectedObject != null)
        {
            RaycastHit hit = CastRay(dragLayer);
            if (hit.collider != null)
            {
                hit.collider.gameObject.TryGetComponent<IGrabber>(out IGrabber grabber);
                if (grabber != null && grabber.OnGrab(selectedObject) != false)
                {
                    return true;
                }

                ////try raycast on drag layer if grab layer returns none
                //hit = CastRay(dragLayer);
                //if (hit.collider != null)
                //{
                //    hit.collider.gameObject.TryGetComponent<IGrabber>(out grabber);
                //    if (grabber != null && grabber.OnGrab(selectedObject) != false)
                //    {
                //        return true;
                //    }
                //}
            }
        }
        return false;
    }

    private void UnselectObject()
    {
        if (selectedObject == null) return;
        print("unselect");

        selectedObject.transform.position = selectedOGPos;
        selectedObject.transform.rotation = selectedOGRot;
        selectedObject.transform.parent = selectedOGParent;
    }

    private RaycastHit CastRay(LayerMask layer)
    {
        Vector3 screenMousePosFar = new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.farClipPlane);
        Vector3 screenMousePosNear = new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.nearClipPlane);
        Vector3 worldMousePosFar = Camera.main.ScreenToWorldPoint(screenMousePosFar);
        Vector3 worldMousePosNear = Camera.main.ScreenToWorldPoint(screenMousePosNear);

        RaycastHit hit;
        Physics.Raycast(worldMousePosNear, worldMousePosFar - worldMousePosNear, out hit, 10, layer);
        return hit;
    }
}
