using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class InteractionPrompt : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text label;
    private Transform target;

    [Header("Others")]
    [SerializeField] private string keyHint = "[E]";

    private Camera cam;
    [SerializeField] private Vector3 worldOffset = new(0f, 1f, 0f);
    private Canvas canvas;
    private RectTransform canvasRect;
    private RectTransform labelRect;

    private void Awake()
    {
        cam = Camera.main;
        labelRect = label.GetComponent<RectTransform>();
        canvas = label.GetComponentInParent<Canvas>();
        canvasRect = canvas.GetComponent<RectTransform>();

        Hide();
    }
    private void LateUpdate()
    {
        if (target == null) return;
        //if (!label.gameObject.activeSelf)
        //{
        //    label.gameObject.SetActive(true);
        //}
    }
    public void Show(IInteractable interactable)
    {
        if (interactable == null)
        {
            Hide();
            return;
        }
        target = interactable.transform;
        label.text = $"{keyHint}{interactable.DisplayName}";
        label.gameObject.SetActive(true);
    }

    public void Hide()
    {
        label.gameObject.SetActive(false);
        target = null;
    }
}
