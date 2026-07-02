using System.Collections.Generic;
using UnityEngine;

public class NewspaperPage
{
    private NewspaperPageTemplate pageTemplate;

    public NewspaperPage(int template)
    {
        pageTemplate = new NewspaperPageTemplate(template);
    }

    public int GetTemplateSlots()
    {
        return pageTemplate.GetTemplateSlotsCount();
    }

    public List<NewspaperSlot> GetAllPageSlots()
    {
        return pageTemplate.GetTemplateSlots();
    }

    public List<NewspaperArticle> GetPageArticles()
    {
        return pageTemplate.GetTemplateArticles();
    }
}
