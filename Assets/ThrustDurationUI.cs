using UnityEngine;
using UnityEngine.UI;

public class ThrustDurationUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MovementThrust m_movementThrust;

    [SerializeField] private Slider leftSlider;
    [SerializeField] private Slider rightSlider;

    [SerializeField] private GameObject HUDObj;

    private void OnEnable()
    {
        m_movementThrust.OnDurationChanged += UpdateDurationBarLength;
    }
    private void OnDisable()
    {
        m_movementThrust.OnDurationChanged -= UpdateDurationBarLength;
    }

    private void UpdateDurationBarLength(float MaxDuration)
    {
        print("update bar");

        var leftRect = leftSlider.GetComponent(typeof(RectTransform)) as RectTransform;
        var rightRect = rightSlider.GetComponent(typeof(RectTransform)) as RectTransform;

        leftRect.sizeDelta = new Vector2(MaxDuration * 20, leftRect.sizeDelta.y);
        rightRect.sizeDelta = leftRect.sizeDelta;

        leftRect.anchoredPosition = new Vector2(leftRect.sizeDelta.x / 2, leftRect.anchoredPosition.y);
        rightRect.anchoredPosition = -leftRect.anchoredPosition;
        
        var HUDRect = HUDObj.GetComponent(typeof(RectTransform)) as RectTransform;
        HUDRect.sizeDelta = new Vector2(leftRect.sizeDelta.x * 2, leftRect.sizeDelta.y);

    }

    private void Update()
    {
        leftSlider.value = m_movementThrust.thrustDuration / m_movementThrust.MaxThrustDuration;
        rightSlider.value = leftSlider.value;

    }
}
