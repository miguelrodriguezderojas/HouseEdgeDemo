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

        builder.AppendLine($"{sportEvent.homeTeam.TeamName} {sportEvent.result.homeResult} - {sportEvent.result.awayResult} {sportEvent.awayTeam.TeamName}");

        return builder.ToString();
    }

    private string GetBodyForMatchResult(SportEventData sportEvent)
    {
        StringBuilder builder = new();

        SportEventWinner winner = sportEvent.result.winner;

        if(winner == SportEventWinner.Draw)
        {
            builder.AppendLine($"Partido super igualado entre {sportEvent.homeTeam.TeamName} y {sportEvent.awayTeam.TeamName}. " +
                $"El resultado fue {sportEvent.result.homeResult} - {sportEvent.result.awayResult}, por lo tanto ambos equipos firman un empate.");
        }
        else
        {
            TeamState winnerTeam;
            int winnerResult;

            TeamState loserTeam;
            int loserResult;

            if(sportEvent.result.winner == SportEventWinner.Home)
            {
                winnerTeam = sportEvent.homeTeam;
                winnerResult = sportEvent.result.homeResult;

                loserTeam = sportEvent.awayTeam;
                loserResult = sportEvent.result.awayResult;
            }
            else
            {
                winnerTeam = sportEvent.awayTeam;
                winnerResult = sportEvent.result.awayResult;

                loserTeam = sportEvent.homeTeam;
                loserResult = sportEvent.result.homeResult;
            }

            builder.AppendLine($"{winnerTeam.TeamName} se impone ante {loserTeam.TeamName} con un resultado de {winnerResult} - {loserResult}. " +
                $"Esto firma una victoria magistral por parte de {winnerTeam.TeamName}");
        }

        return builder.ToString();
    }
}
