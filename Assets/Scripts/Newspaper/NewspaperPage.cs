using System.Collections.Generic;
using UnityEngine;

public class NewspaperPage
{
    private NewspaperPageTemplate pageTemplate;

    private NewspaperSection pageSection;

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

    public NewspaperSection GetPageSection()
    {
        return pageSection;
    }

    public void SetPageSection(NewspaperSection section)
    {
        pageSection = section;
    }
}
