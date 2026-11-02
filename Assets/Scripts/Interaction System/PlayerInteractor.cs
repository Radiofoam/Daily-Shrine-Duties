using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private InteractionPrompt prompt;

    [Header("Others")]
    [SerializeField] private float radius = 2f;

    private Collider[] buffer = new Collider[2];
    private IInteractable focusTarget;

    private void Update()
    {
        IInteractable nearest = FindNearestInteractable();
        UpdateFocus(nearest);
        if (focusTarget != null && Input.GetKeyDown(KeyCode.E))
        {
            if (focusTarget.CanInteract()) focusTarget.Interact();
        }
    }
    private IInteractable FindNearestInteractable()
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, radius, buffer, interactableLayer, QueryTriggerInteraction.Collide);
        IInteractable nearest = null;

        float bestDistance = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            Collider other = buffer[i];
            if (other == null) continue;

            IInteractable interactable = other.GetComponent<IInteractable>();
            if (interactable == null) continue;
            if (!interactable.CanInteract()) continue;
            float distance = (other.transform.position - transform.position).sqrMagnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = interactable;
            }
        }
        return nearest;
    }

    private void UpdateFocus(IInteractable nearest)
    {
        if (ReferenceEquals(focusTarget, nearest)) return;
        focusTarget?.OnLoseFocus();
        focusTarget = nearest;
        if (focusTarget != null)
        {
            focusTarget.OnFocus();
            prompt.Show(focusTarget);
        }
        else
        {
            prompt.Hide();
        }
        focusTarget.OnFocus();

    }
}
