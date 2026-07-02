using UnityEngine;

public class NewspaperArticle
{
    public NewspaperArticleType Type;

    public string Title;

    public string Body;

    public int Priority;
}

public enum NewspaperArticleType
{
    PlayerTransfer,
    MatchResult,
    StadiumRenovation
}