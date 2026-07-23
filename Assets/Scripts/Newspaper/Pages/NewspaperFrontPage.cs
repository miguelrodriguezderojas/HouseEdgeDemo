using System.Collections.Generic;
using UnityEngine;

public class NewspaperFrontPage
{
    private string date;

    private List<NewspaperArticle> frontArticles;

    public NewspaperFrontPage (string date)
    {
        this.date = date;
    }

    public void SetFrontArticles(List<NewspaperArticle> articles)
    {
        frontArticles = articles;
    }

    public string GetDate()
    {
        return date;
    }

    public NewspaperArticle GetArticle(int index)
    {
        if (index >= frontArticles.Count)
            return null;

        return frontArticles[index];
    }
}
