using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class NewspaperSectionBuilder
{
    public List<NewspaperSection> CreateSectionsFromArticles(List<NewspaperArticle> articles)
    {
        List<NewspaperSection> sections = articles
        .GroupBy(article => article.Type)
        .Select(group => new NewspaperSection
        {
            sectionType = group.Key,
            articlesSortByRelevance = group.OrderByDescending(article => article.Priority).ToList()
        })
        .ToList();

        return sections;
    }    
}
