using UnityEngine;
using TMPro;

public class NewspaperSlotView : MonoBehaviour
{
    [SerializeField]
    private NewspaperSlotSize slotSize;

    [SerializeField]
    private TextMeshProUGUI headerText;

    [SerializeField]
    private TextMeshProUGUI bodyText;

    private bool isFree = true;

    public void SetSlotContent(string header, string body)
    {
        headerText.text = header;
        bodyText.text = body;
        isFree = false;
    }

    public bool IsFree()
    {
        return isFree;
    }

    public NewspaperSlotSize GetSlotSize()
    {
        return slotSize;
    }
}
