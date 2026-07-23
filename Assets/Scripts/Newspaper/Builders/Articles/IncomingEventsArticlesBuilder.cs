using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class IncomingEventsArticlesBuilder : IArticlesBuilder
{
    private int dayAmountForIncomingEvents = 6;

    public List<NewspaperArticle> GetArticles(int day)
    {
        List<SportEventData> incomingEvents = new List<SportEventData>();

        //mas 1 para evitar eventos del dia anterior
        incomingEvents = GetAllIncomingEvents(day + 1);

        List<NewspaperArticle> articles = new List<NewspaperArticle>();

        if (incomingEvents.Count <= 0)
            return articles;

        articles = CreateArticlesFromIncomingEvents(incomingEvents);

        return articles;
    }

    private List<SportEventData> GetAllIncomingEvents(int day)
    {
        List<SportEventData> events = new List<SportEventData>();

        for(int i = day; i < day + dayAmountForIncomingEvents; i++)
        {
            events.AddRange(SportsEventsManager.Instance.GetEventsForDay(i));
        }

        return events;
    }

    private List<NewspaperArticle> CreateArticlesFromIncomingEvents(List<SportEventData> events)
    {
        List<NewspaperArticle> articles = new List<NewspaperArticle>();

        foreach(SportEventData sportEvent in events)
        {
            NewspaperArticle article = new NewspaperArticle()
            {
                Type = NewspaperArticleType.IncomingEvent,
                Header = GetHeaderForIncomingEvent(sportEvent),
                Body = GetBodyForIncomingEvent(sportEvent),
                Priority = CalculateEventPriority(sportEvent),
                RelatedEvent = sportEvent,
            };

            articles.Add(article);
        }

        return articles;
    }

    private int CalculateEventPriority(SportEventData sportEvent)
    {
        int basePriority = 10;

        int proximityPriority = GameCalendarUtility.GetDaysDifference(TimeManager.Instance.GetCurrentDay(), sportEvent.Day);

        switch (sportEvent.League.Definition.tier)
        {
            case SportEventTier.Local:
                basePriority += 10;
                break;

            case SportEventTier.National:
                basePriority += 30;
                break;

            case SportEventTier.International:
                basePriority += 50;
                break;
        }

        int priority = basePriority * (dayAmountForIncomingEvents - proximityPriority);

        return priority;
    }

    private string GetHeaderForIncomingEvent(SportEventData sportEvent)
    {
        StringBuilder builder = new();

        builder.AppendLine($"Día {sportEvent.Day}: {sportEvent.HomeTeam.TeamName} VS {sportEvent.AwayTeam.TeamName}");

        return builder.ToString();
    }

    private string GetBodyForIncomingEvent(SportEventData sportEvent)
    {
        StringBuilder builder = new();

        builder.AppendLine($"El próximo {GameCalendarUtility.GetWeekDay(sportEvent.Day)} día {sportEvent.Day} tendremos el esperado enfrentamiento entre {sportEvent.HomeTeam.TeamName} y {sportEvent.AwayTeam.TeamName}." +
            $"En este enfrentamiento {sportEvent.HomeTeam.TeamName} será el equipo local, por lo que se disputará el encuentro en {sportEvent.HomeTeam.Definition.Venue.Name}.");

        if(sportEvent.MatchProbabilities.HomeWinProbability > sportEvent.MatchProbabilities.AwayWinProbability)
        {
            builder.AppendLine($"Los locales son favoritos para este encuentro, pero seguro que los visitantes vendrán dispuestos a plantar cara");
        }
        else
        {
            builder.AppendLine($"Los visitantes son favoritos para este encuentro, pero seguro que los locales aprovechan los animos de su afición para tratar de lograr la victoria");
        }

        return builder.ToString();
    } 
}
