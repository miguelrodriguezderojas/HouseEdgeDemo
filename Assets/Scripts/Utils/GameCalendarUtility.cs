using System;

public static class GameCalendarUtility
{
    public const int DaysPerWeek = 7;

    public static WeekDay FirstGameDay { get; set; } = WeekDay.Monday;

    /// <summary>
    /// Convierte un número de día del juego (comenzando en 1)
    /// al día de la semana correspondiente.
    /// </summary>
    public static WeekDay GetWeekDay(int dayNumber)
    {
        if (dayNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(dayNumber));

        int index = ((int)FirstGameDay + dayNumber - 1) % DaysPerWeek;

        return (WeekDay)index;
    }

    /// <summary>
    /// Indica si un día del juego corresponde al día de la semana indicado.
    /// </summary>
    public static bool IsWeekDay(int dayNumber, WeekDay weekDay)
    {
        return GetWeekDay(dayNumber) == weekDay;
    }

    /// <summary>
    /// Devuelve el primer día del juego igual o posterior a startDay
    /// que corresponde al día de la semana indicado.
    /// </summary>
    public static int GetNextWeekDay(int startDay, WeekDay weekDay)
    {
        int day = startDay;

        while (GetWeekDay(day) != weekDay)
            day++;

        return day;
    }

    public static int GetAbsoluteHour(int day, int hour)
    {
        return ((day - 1) * 24) + hour;
    }

    public static int GetDaysDifference(int firstDay, int lastDay)
    {
        return lastDay - firstDay;
    }

    public static string GetFormattedHour(int hour)
    {
        return $"{hour:D2}:00";
    }
}