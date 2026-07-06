using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NewspaperPageView : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI sectionHeader;

    [SerializeField]
    private List<NewspaperSlotView> pageSlots = new List<NewspaperSlotView>();

    [SerializeField]
    private bool isFrontPage = false;

    [SerializeField]
    private bool isBackCover = false;

    [SerializeField]
    private RectTransform slotLayout;

    [SerializeField] private NewspaperSlotView largeSlotPrefab;
    [SerializeField] private NewspaperSlotView mediumSlotPrefab;
    [SerializeField] private NewspaperSlotView smallSlotPrefab;

    public NewspaperSlotView GetFirstFreeSlotOfSize(NewspaperSlotSize size)
    {
        foreach (var slot in pageSlots)
        {
            if(slot.GetSlotSize() == size)
            {
                if (slot.IsFree())
                {
                    return slot;
                }

            }
        }

        return null;
    }

    public bool IsBackCover()
    {
        return isBackCover;
    }

    public bool IsFrontPage()
    {
        return isFrontPage;
    }

    public void LoadPageContent(NewspaperPage content, Newspaper newspaper)
    {
        sectionHeader.text = content.GetPageSection().sectionName;

        //obtenemos los slots definidos en data
        List<NewspaperSlot> contentSlots = content.GetPageSlots();

        foreach (NewspaperSlot slot in contentSlots)
        {
            //por cada data slot, generamos el view slot, lo añadimos al slot layout y establecemos su contenido

            NewspaperSlotView slotView = GetPrefab(slot.GetSlotSize());

            slotView = Instantiate(slotView);

            slotView.transform.SetParent(slotLayout.transform, false);

            NewspaperArticle article = slot.GetSlotArticle();

            if (article == null)
                continue;

            slotView.newspaper = newspaper;
            slotView.SetArticle(article);

            pageSlots.Add(slotView);
        }
    }

    private NewspaperSlotView GetPrefab(NewspaperSlotSize size)
    {
        return size switch
        {
            NewspaperSlotSize.Large => largeSlotPrefab,
            NewspaperSlotSize.Medium => mediumSlotPrefab,
            _ => smallSlotPrefab
        };
    }
}
