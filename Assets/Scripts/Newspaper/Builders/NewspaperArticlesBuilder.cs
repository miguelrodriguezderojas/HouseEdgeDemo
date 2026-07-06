using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using UnityEngine;

public class NewspaperArticlesBuilder
{
    private List<IArticlesBuilder> articlesBuilders = new List<IArticlesBuilder>();

    public NewspaperArticlesBuilder()
    {
        articlesBuilders.Add(new EventsResultsArticlesBuilder());
        articlesBuilders.Add(new IncomingEventsArticlesBuilder());
    }

    public List<NewspaperArticle> CreateArticlesForDay(int day)
    {
        List<NewspaperArticle> articles = new();

        foreach (IArticlesBuilder builder in articlesBuilders)
        {
            

            articles.AddRange(builder.GetArticles(day));
        }

        if (articles == null || articles.Count <= 0)
            return null;

        return articles;
    }
}
