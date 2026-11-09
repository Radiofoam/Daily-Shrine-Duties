using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InteractionPrompt : MonoBehaviour
{
    [Header("References")]
    private TMP_Text label;
    private Image icon;
    [SerializeField] private Canvas interactCanvas;

    [Header("Others")]
    private Camera cam;
    [SerializeField] private Vector3 posOffset = new(0f, 1f, 0f);

    private void Awake()
    {
        cam = Camera.main;
        label = GetComponentInChildren<TMP_Text>();
        icon = GetComponentInChildren<Image>();

        Hide();
    }

    public void Show(IInteractable interactable)
    {
        if (interactable == null)
        {
            Hide();
            return;
        }

        //Move Canvas inside Interactable
        interactCanvas.transform.position = interactable.transform.position;
        transform.localPosition = posOffset; //Prompt offset

        //Set Label & Icon
        label.text = interactable.DisplayName;
        label.gameObject.SetActive(true);

        icon.gameObject.SetActive(true);
    }

    public void Hide()
    {
        label.gameObject.SetActive(false);
        icon.gameObject.SetActive(false);
    }
}
