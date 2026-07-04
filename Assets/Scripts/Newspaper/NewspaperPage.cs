using System.Collections.Generic;
using UnityEngine;

public class NewspaperPage
{
    private NewspaperPageTemplate pageTemplate;

    public NewspaperPage(int template)
    {
        pageTemplate = new NewspaperPageTemplate(template);
    }

    public int GetTemplateSlotsCount()
    {
        return pageTemplate.GetTemplateSlotsCount();
    }

    public List<NewspaperSlot> GetPageSlots()
    {
        return pageTemplate.GetTemplateSlots();
    }

    public List<NewspaperArticle> GetPageArticles()
    {
        return pageTemplate.GetTemplateArticles();
    }
}
