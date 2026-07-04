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
            NewspaperPage page = new NewspaperPage(Random.Range(0, 3));

            pages.Add(page);

            slotsCount += page.GetTemplateSlotsCount();
        }

        return pages;
    }

    private void FillPages(NewspaperSection section, List<NewspaperPage> pages)
    {
        foreach (NewspaperArticle article in section.articlesSortByRelevance)
        {
            NewspaperSlot slot = GetNextFreeSlotForPagesList(pages);

            if (slot == null)
            {
                Debug.LogError("No free slot found.");
                return;
            }

            slot.SetSlotArticle(article);
        }
    }

    private NewspaperSlot GetNextFreeSlotForPagesList(List<NewspaperPage> pages)
    {
        return pages
        .SelectMany(page => page.GetPageSlots())
        .Where(slot => slot.IsFree())
        .OrderByDescending(slot => slot.GetSlotSize())
        .FirstOrDefault();
    }
}
