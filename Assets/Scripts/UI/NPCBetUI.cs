using TMPro;
using UnityEngine;

public class NPCBetUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI betText;

    private NPCBettingController controller;

    private void Awake()
    {
        controller = GetComponentInParent<NPCBettingController>();
    }

    private void Update()
    {
        if(controller.ActiveBet == null)
        {
            betText.text = "No active bet";
        }
        else
        {
            betText.text = controller.ActiveBet.ToDebugString() + $"\n State: {controller.State}";
        }
    }
}
