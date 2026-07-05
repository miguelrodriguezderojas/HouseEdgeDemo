using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using UnityEngine;

public class NewspaperArticlesBuilder
{
    public List<NewspaperArticle> CreateArticlesForDay(int day)
    {
        List<NewspaperArticle> articles = new();

        articles.AddRange(GetResultsArticles(day));

        if(articles == null || articles.Count <= 0)
            return null;

        return articles;
    }

    private List<NewspaperArticle> GetResultsArticles(int day)
    {
        IReadOnlyList<SportEventData> events = SportsEventsManager.Instance.GetEventsForDay(day);

        List<NewspaperArticle> articles = new();

        foreach (SportEventData sportEvent in events)
        {
            NewspaperArticle article = new NewspaperArticle()
            {
                Type = NewspaperArticleType.MatchResult,
                Title = GetTitleForMatchResult(sportEvent),
                Body = GetBodyForMatchResult(sportEvent),
                Priority = 30
            };

            articles.Add(article);
        }

        return articles;
    }

    private string GetTitleForMatchResult(SportEventData sportEvent)
    {
        StringBuilder builder = new();

        builder.AppendLine($"{sportEvent.HomeTeam.TeamName} {sportEvent.Result.HomeResult} - {sportEvent.Result.AwayResult} {sportEvent.AwayTeam.TeamName}");

        return builder.ToString();
    }

    private string GetBodyForMatchResult(SportEventData sportEvent)
    {
        StringBuilder builder = new();

        SportEventWinner winner = sportEvent.Result.Winner;

        if(winner == SportEventWinner.Draw)
        {
            builder.AppendLine($"Partido super igualado entre {sportEvent.HomeTeam.TeamName} y {sportEvent.AwayTeam.TeamName}. " +
                $"El resultado fue {sportEvent.Result.HomeResult} - {sportEvent.Result.AwayResult}, por lo tanto ambos equipos firman un empate.");
        }
        else
        {
            TeamState winnerTeam;
            int winnerResult;

            TeamState loserTeam;
            int loserResult;

            if(sportEvent.Result.Winner == SportEventWinner.Home)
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
        }

        return builder.ToString();
    }
}
