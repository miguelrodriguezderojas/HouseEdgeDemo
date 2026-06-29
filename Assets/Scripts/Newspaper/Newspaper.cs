using TMPro;
using UnityEngine;

public class Newspaper : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI headerText;

    [SerializeField]
    private TextMeshProUGUI newsText;

    public void Initialize(int day, string news)
    {
        SetHeaderText(day);
        SetNewsText(news);
    }

    private void SetHeaderText(int day)
    {
        headerText.text = $"Noticias - Día {day}";
    }

    private void SetNewsText(string news)
    {
        newsText.text = news;
    }
}
