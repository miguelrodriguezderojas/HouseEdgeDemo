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

        builder.AppendLine($"Day {sportEvent.Day}: {sportEvent.HomeTeam.TeamName} VS {sportEvent.AwayTeam.TeamName}");

        return builder.ToString();
    }

    private string GetBodyForIncomingEvent(SportEventData sportEvent)
    {
        StringBuilder builder = new();

        builder.AppendLine($"Next {GameCalendarUtility.GetWeekDay(sportEvent.Day)}, Day {sportEvent.Day}, fans will witness the highly anticipated clash between {sportEvent.HomeTeam.TeamName} and {sportEvent.AwayTeam.TeamName}. " +
            $"{sportEvent.HomeTeam.TeamName} will have home advantage, with the match taking place at {sportEvent.HomeTeam.Definition.Venue.Name}.");

        if (sportEvent.MatchProbabilities.HomeWinProbability > sportEvent.MatchProbabilities.AwayWinProbability)
        {
            builder.AppendLine($"{sportEvent.HomeTeam.TeamName} head into the match as favorites, but {sportEvent.AwayTeam.TeamName} will be eager to put up a strong fight.");
        }
        else
        {
            builder.AppendLine($"{sportEvent.AwayTeam.TeamName} are the favorites going into this match, but {sportEvent.HomeTeam.TeamName} will be looking to make the most of their home crowd in pursuit of victory.");
        }

        return builder.ToString();
    }
}
