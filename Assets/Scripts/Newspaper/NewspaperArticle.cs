public class NewspaperArticle
{
    public NewspaperArticleType Type;

    public string Header;

    public string Body;

    public int Priority;

    public SportEventData RelatedEvent;
}

public enum NewspaperArticleType
{
    MatchResult,
    IncomingEvent
}