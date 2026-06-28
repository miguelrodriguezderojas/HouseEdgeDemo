using System.Collections.Generic;
using System.Text;

public class SportsEventsCalendar
{
    private readonly List<SportEventData> events = new();

    public void Add(SportEventData sportEvent)
    {
        events.Add(sportEvent);
    }

    public List<SportEventData> GetEventsForDay(int day)
    {
        return events.FindAll(x => x.Day == day);
    }

    public string GetEventsAsString(int startDay, int endDay)
    {
        StringBuilder builder = new();

        for (int day = startDay; day <= endDay; day++)
        {
            var dayEvents = GetEventsForDay(day);

            if (dayEvents.Count == 0)
                continue;

            builder.AppendLine($"Day {day}");

            foreach (var sportEvent in dayEvents)
            {
                builder.AppendLine(
                    $"  {sportEvent.Hour}:00 - {sportEvent.Type} ({sportEvent.Tier}) - {sportEvent.Pavilion.Name}");
            }

            builder.AppendLine();
        }

        return builder.ToString();
    }
}