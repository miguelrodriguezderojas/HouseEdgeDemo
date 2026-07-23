using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class EventsResultsArticlesBuilder : IArticlesBuilder
{
    public List<NewspaperArticle> GetArticles(int day)
    {
        return GetResultsArticles(day);
    }

    private List<NewspaperArticle> GetResultsArticles(int day)
    {
        IEnumerable<SportEventData> events = SportsEventsManager.Instance.GetEventsForDay(day);

        List<NewspaperArticle> articles = new();

        foreach (SportEventData sportEvent in events)
        {
            NewspaperArticle article = new NewspaperArticle()
            {
                Type = NewspaperArticleType.MatchResult,
                Header = GetHeaderForMatchResult(sportEvent),
                Body = GetBodyForMatchResult(sportEvent),
                Priority = 300
            };

            articles.Add(article);
        }

        return articles;
    }

    private string GetHeaderForMatchResult(SportEventData sportEvent)
    {
        StringBuilder builder = new();

        builder.AppendLine($"{sportEvent.HomeTeam.TeamName} {sportEvent.Result.HomeResult} - {sportEvent.Result.AwayResult} {sportEvent.AwayTeam.TeamName}");

        return builder.ToString();
    }

    private string GetBodyForMatchResult(SportEventData sportEvent)
    {
        StringBuilder builder = new();

        SportEventWinner winner = sportEvent.Result.Winner;

        TeamState winnerTeam;
        int winnerResult;

        TeamState loserTeam;
        int loserResult;

        if (sportEvent.Result.Winner == SportEventWinner.Home)
        {
            winnerTeam = sportEvent.HomeTeam;
            winnerResult = sportEvent.Result.HomeResult;

            loserTeam = sportEvent.AwayTeam;
            loserResult = sportEvent.Result.AwayResult;
        }
        else
        {
            winnerTeam = sportEvent.AwayTeam;
            winnerResult = sportEvent.Result.AwayResult;

            loserTeam = sportEvent.HomeTeam;
            loserResult = sportEvent.Result.HomeResult;
        }

        builder.AppendLine($"{winnerTeam.TeamName} se impone ante {loserTeam.TeamName} con un resultado de {winnerResult} - {loserResult}. " +
            $"Esto firma una victoria magistral por parte de {winnerTeam.TeamName}");

        return builder.ToString();
    }
}
