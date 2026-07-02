using System.Collections.Generic;
using UnityEngine;

public class NewspaperPageTemplate : MonoBehaviour
{
    private List<NewspaperSlot> templateSlots = new();

    public NewspaperPageTemplate(int template)
    {
        switch (template)
        {
            case 0:
                templateSlots.Add(new NewspaperSlot(NewspaperSlotSize.Large));
                templateSlots.Add(new NewspaperSlot(NewspaperSlotSize.Medium));
                templateSlots.Add(new NewspaperSlot(NewspaperSlotSize.Small));
                templateSlots.Add(new NewspaperSlot(NewspaperSlotSize.Small));
                templateSlots.Add(new NewspaperSlot(NewspaperSlotSize.Medium));
                break;

            case 1:
                templateSlots.Add(new NewspaperSlot(NewspaperSlotSize.Medium));
                templateSlots.Add(new NewspaperSlot(NewspaperSlotSize.Large));
                templateSlots.Add(new NewspaperSlot(NewspaperSlotSize.Small));
                templateSlots.Add(new NewspaperSlot(NewspaperSlotSize.Small));
                templateSlots.Add(new NewspaperSlot(NewspaperSlotSize.Medium));
                break;

            case 2:
                templateSlots.Add(new NewspaperSlot(NewspaperSlotSize.Medium));
                templateSlots.Add(new NewspaperSlot(NewspaperSlotSize.Small));
                templateSlots.Add(new NewspaperSlot(NewspaperSlotSize.Small));
                templateSlots.Add(new NewspaperSlot(NewspaperSlotSize.Large));
                templateSlots.Add(new NewspaperSlot(NewspaperSlotSize.Medium));
                break;
        }
    }
     
    public int GetTemplateSlotsCount()
    {
        return templateSlots.Count;
    }

    public List<NewspaperSlot> GetTemplateSlots()
    {
        return templateSlots;
    }

    public List<NewspaperArticle> GetTemplateArticles()
    {
        List<NewspaperArticle> articles = new();

        foreach(NewspaperSlot slot in templateSlots)
        {
            NewspaperArticle article = slot.GetSlotArticle();
            if (article == null)
                continue;

            articles.Add(article);
        }

        return articles;
    }
}
