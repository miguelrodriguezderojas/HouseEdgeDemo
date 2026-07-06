using System.Collections.Generic;

public interface IArticlesBuilder
{
    List<NewspaperArticle> GetArticles(int day);
}
