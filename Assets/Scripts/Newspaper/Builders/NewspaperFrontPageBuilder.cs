using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class NewspaperFrontPageBuilder
{
    public NewspaperFrontPage CreateFrontPageFromArticles(List<NewspaperArticle> articles)
    {
        int day = TimeManager.Instance.GetCurrentDay();

        string date = $"Day {day} - {GameCalendarUtility.GetWeekDay(day)}";

        NewspaperFrontPage frontPage = new NewspaperFrontPage(date);

        List<NewspaperArticle> topArticles = GetTopArticles(3, articles);

        frontPage.SetFrontArticles(topArticles);

        return frontPage;
    }

    private List<NewspaperArticle> GetTopArticles(int amount, List<NewspaperArticle> articles)
    {
        if (articles == null || articles.Count == 0)
            return null;

        if(articles.Count < amount)
            amount = articles.Count;

        return articles
        .OrderByDescending(article => article.Priority)
        .Take(amount)
        .ToList();
    }
}
