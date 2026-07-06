using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class NewspaperSlotView : MonoBehaviour
{
    [SerializeField]
    private NewspaperSlotSize slotSize;

    [SerializeField]
    private TextMeshProUGUI headerText;

    [SerializeField]
    private TextMeshProUGUI bodyText;

    [SerializeField]
    private GameObject backgroundSlot;

    [HideInInspector]
    public Newspaper newspaper;

    private NewspaperArticle article;

    public Button slotButton;

    private bool isFree = true;

    private void OnEnable()
    {
        slotButton.onClick.AddListener(CutSlot);
    }

    private void OnDisable()
    {
        slotButton.onClick.RemoveListener(CutSlot);
    }

    public void SetArticle(NewspaperArticle article)
    {
        this.article = article;
        headerText.text = article.Header;
        bodyText.text = article.Body;
        isFree = false;
    }

    public NewspaperArticle GetArticle()
    {
        return article;
    }

    public bool IsFree()
    {
        return isFree;
    }

    public NewspaperSlotSize GetSlotSize()
    {
        return slotSize;
    }

    private void CutSlot()
    {
        newspaper.CutArticleSlot(this);
        backgroundSlot.SetActive(false);
    }
}
