using UnityEngine;
using TMPro;

public class BettingUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI bettingText;

    private void OnEnable()
    {
        BettingManager.Instance.OnNewBetManaged += UpdateUI;
    }

    private void OnDisable()
    {
        BettingManager.Instance.OnNewBetManaged -= UpdateUI;
    }

    private void UpdateUI()
    {
        bettingText.text = BettingManager.Instance.GetManagedBetsDebugString();
    }

    private void Update()
    {
        bettingText.text = BettingManager.Instance.GetManagedBetsDebugString();
    }
}
