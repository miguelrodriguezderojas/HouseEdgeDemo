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
            sectionName = GetSectionName(group.Key),
            sectionType = group.Key,
            articlesSortByRelevance = group.OrderByDescending(article => article.Priority).ToList()
        })
        .ToList();

        return sections;
    }

    private string GetSectionName(NewspaperArticleType type)
    {
        string sectionName = "";

        switch (type)
        {
            case NewspaperArticleType.MatchResult:
                sectionName = "Resultados Deportivos";
                break;

            case NewspaperArticleType.IncomingEvent:
                sectionName = "Próximos Eventos";
                break;
        }

        return sectionName;
    }
}
