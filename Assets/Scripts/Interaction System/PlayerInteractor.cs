using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float radius = 2f;
    [SerializeField] private LayerMask interactableLayer;
    private Collider[] buffer = new Collider[2];
    private IInteractable focused;

    private void Update()
    {
        IInteractable nearest = FindNearestInteractable();
        UpdateFocus(nearest);
        if (focused != null && Input.GetKeyDown(KeyCode.E))
        {
            if (focused.CanInteract()) focused.Interact();
        }
    }
    private IInteractable FindNearestInteractable()
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, radius, buffer, interactableLayer, QueryTriggerInteraction.Collide);
        IInteractable nearest = null;

        float bestDistancce = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            Collider other = buffer[i];
            if (other == null) continue;
            IInteractable interactable = other.GetComponent<IInteractable>();
            if (interactable == null) continue;
            if (!interactable.CanInteract()) continue;
            float distance = (other.transform.position - transform.position).sqrMagnitude;
            if (distance < bestDistancce)
            {
                bestDistancce = distance;
                nearest = interactable;
            }
        }
        return nearest;
    }

    private void UpdateFocus(IInteractable nearest)
    {
        if (ReferenceEquals(focused, nearest)) return;
        focused?.OnUnfocus();
        focused = nearest;
        focused?.OnFocus();
    }
}
