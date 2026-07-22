using TMPro;
using UnityEngine;

public class TimeUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI dayText;

    [SerializeField]
    private TextMeshProUGUI hourText;

    private void OnEnable()
    {
        TimeManager.Instance.OnTimeChanged += UpdateHourUI;
    }

    private void OnDisable()
    {
        TimeManager.Instance.OnTimeChanged -= UpdateHourUI;
    }

    private void UpdateHourUI()
    {
        dayText.text = TimeManager.Instance.GetCurrentDay().ToString();

        hourText.text = TimeManager.Instance.GetFormattedHour();
    }
}
