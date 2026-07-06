using UnityEngine;

public class NewspaperArticle
{
    public NewspaperArticleType Type;

    public string Header;

    public string Body;

    public int Priority;
}

public enum NewspaperArticleType
{
    MatchResult,
    IncomingEvent
}