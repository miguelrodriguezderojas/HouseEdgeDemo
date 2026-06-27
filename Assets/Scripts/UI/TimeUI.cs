using TMPro;
using UnityEngine;

public class TimeUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI timeText;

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
        if (timeText != null)
        {
            timeText.text = TimeManager.Instance.GetFormattedTime();
        }
    }
}
