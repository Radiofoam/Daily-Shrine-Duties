using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class DialogueInteractable : MonoBehaviour ,IInteractable
{
    [SerializeField] private string displayName = "Interact";
    public string DisplayName => displayName;

    [SerializeField] private bool isEnabled = true;
    [SerializeField] private UnityEvent onInteract;

    public bool CanInteract() => isEnabled;

    public void Interact()
    {
        onInteract?.Invoke();
    }

    public void OnFocus()
    {

    }

    public void OnLoseFocus()
    {

    }
}
