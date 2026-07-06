using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class NewspaperPagesBuilder
{
    public List<NewspaperPage> CreatePagesFromSections(List<NewspaperSection> sections)
    {
        List<NewspaperPage> pages = new();

        foreach (NewspaperSection section in sections)
        {
            pages.AddRange(CreatePagesForSection(section));
        }

        return pages;
    }

    private List<NewspaperPage> CreatePagesForSection(NewspaperSection section)
    {
        List<NewspaperPage> pages = new();

        pages = CreateEmptyPagesForSection(section);

        FillPages(section, pages);

        return pages;
    }

    private List<NewspaperPage> CreateEmptyPagesForSection(NewspaperSection section)
    {
        List<NewspaperPage> pages = new();

        int articlesCount = section.articlesSortByRelevance.Count;

        int slotsCount = 0;

        while (slotsCount < articlesCount)
        {
            //numero random para seleccionar la plantilla
            NewspaperPage page = new NewspaperPage(Random.Range(0, 3));
            page.SetPageSection(section);

            pages.Add(page);

            slotsCount += page.GetTemplateSlotsCount();
        }

        return pages;
    }

    private void FillPages(NewspaperSection section, List<NewspaperPage> pages)
    {
        foreach (NewspaperArticle article in section.articlesSortByRelevance)
        {
            NewspaperSlot slot = GetNextAvailableSlot(pages);

            if (slot == null)
            {
                Debug.LogError("No free slot found.");
                return;
            }

            slot.SetSlotArticle(article);
        }
    }

    private NewspaperSlot GetNextAvailableSlot(List<NewspaperPage> pages)
    {
        foreach (NewspaperPage page in pages)
        {
            NewspaperSlot slot = page
                .GetPageSlots()
                .Where(slot => slot.IsFree())
                .OrderByDescending(slot => slot.GetSlotSize())
                .FirstOrDefault();

            if (slot != null)
                return slot;
        }

        return null;
    }
}
