using TMPro;
using UnityEngine;

public class MoneyUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI moneyTest;

    private void Update()
    {
        moneyTest.text = $"{EconomyManager.Instance.GetCurrentPlayerMoney()} $";
    }
}
