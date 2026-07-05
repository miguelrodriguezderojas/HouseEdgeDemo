using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class SportsEventsCalendar
{
    private readonly Dictionary<int, List<SportEventData>> eventsByDay = new();

    public void Add(SportEventData sportEvent)
    {
        if (!eventsByDay.TryGetValue(sportEvent.Day, out var events))
        {
            events = new List<SportEventData>();
            eventsByDay.Add(sportEvent.Day, events);
        }

        events.Add(sportEvent);

        //guardamos en la liga el ultimo dia en el que se ha registrado un partido para empezar a buscar desde ese dia el proximo partido
        if(sportEvent.Day > sportEvent.League.NextSchedulingDay)
        {
            sportEvent.League.NextSchedulingDay = sportEvent.Day;
        }
        
    }

    public IReadOnlyList<SportEventData> GetEventsForDay(int day)
    {
        if (eventsByDay.TryGetValue(day, out var events))
            return events;

        return Array.Empty<SportEventData>();
    }

    public int GetMatchesForLeagueOnDay(int day, LeagueState league)
    {
        return GetEventsForDay(day).Count(e => e.League == league);
    }

    public IEnumerable<SportEventData> GetAllEvents()
    {
        return eventsByDay.Values.SelectMany(x => x);
    }

    public string GetEventsAsString(int startDay, int endDay)
    {
        StringBuilder builder = new();

        for (int day = startDay; day <= endDay; day++)
        {
            var dayEvents = GetEventsForDay(day);

            if (dayEvents.Count == 0)
                continue;

            builder.AppendLine($"{GameCalendarUtility.GetWeekDay(day)} - {day}");

            foreach (var sportEvent in dayEvents)
            {
                builder.AppendLine(
                    $"  {sportEvent.Hour}:00 - {sportEvent.Type} ({sportEvent.Tier}) - {sportEvent.Pavilion.Name}");

                builder.AppendLine(
                    $"{sportEvent.HomeTeam.TeamName} ({sportEvent.MatchOdds.HomeWinProbability * 100f:F1}%) VS ({sportEvent.MatchOdds.AwayWinProbability * 100f:F1}%) {sportEvent.AwayTeam.TeamName} " +
                    $"- Draw: {sportEvent.MatchOdds.DrawProbability * 100:F1}%");
            }

            builder.AppendLine();
        }

        return builder.ToString();
    }
}