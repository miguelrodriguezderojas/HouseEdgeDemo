using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SportsEventsManager : MonoBehaviour, IGameSystem
{
    [SerializeField] private TeamsDatabase teamsDatabase;

    [SerializeField] private SportsEventsConfig oddsConfig;

    [SerializeField] private LeaguesDatabase leaguesDatabase;

    private List<SportsVenueState> pavilions = new();

    public static SportsEventsManager Instance;

    private SportsEventsCalendar calendar;

    private TeamsPool teamsPool;

    private MatchProbabilitiesCalculator oddsCalculator;

    private LeagueManager leagueManager;

    private SportEventResolver eventResolver;

    public event Action OnNewSportEventCreation;

    public event Action<SportEventData> OnSportEventResolved;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public IEnumerator Initialize()
    {
        //TimeManager.Instance.OnNewDay += CreateSportsEventsForThisWeek;

        teamsPool = new TeamsPool(teamsDatabase);

        oddsCalculator = new MatchProbabilitiesCalculator(oddsConfig);

        calendar = new SportsEventsCalendar();

        leagueManager = new LeagueManager();

        eventResolver = new SportEventResolver();

        yield break;
    }

    public IEnumerator InitializeWorld()
    {
        leagueManager.Initialize(leaguesDatabase, teamsPool);
        //CreateSportsEventsForThisWeek();
        RegisterLeaguesMatchesInCalendar();
        OnNewSportEventCreation?.Invoke();
        eventResolver.Initialize();
        TimeManager.Instance.OnTimeChanged += HandleTimeChanged;

        yield break;
    }

    private void RegisterLeaguesMatchesInCalendar()
    {
        foreach(LeagueState league in leagueManager.Leagues)
        {
            foreach(LeagueMatchday matchday in league.Schedule.Matchdays)
            {
                foreach(MatchFixture matchFixture in matchday.Matches)
                {
                    var matchOdds = oddsCalculator.Calculate(matchFixture.Home, matchFixture.Away);

                    int day = GetNextEventDayForLeague(league);

                    SportEventData sportEvent = new SportEventData()
                    {
                        Day = day,
                        Hour = 22,
                        Type = league.Definition.sport,
                        Tier = league.Definition.tier,
                        Pavilion = matchFixture.Home.Definition.Venue,
                        HomeTeam = matchFixture.Home,
                        AwayTeam = matchFixture.Away,
                        MatchProbabilities = matchOdds,
                        League = league,
                    };

                    calendar.Add(sportEvent);
                }          
            }
        }
    }

    private int GetNextEventDayForLeague(LeagueState league)
    {
        int day = league.NextSchedulingDay;

        while (true)
        {
            WeekDay weekDay = (WeekDay)(day % 7);

            // ¿La liga juega este día de la semana?
            if (league.Definition.playDays.Contains(weekDay))
            {
                int matches = calendar.GetMatchesForLeagueOnDay(day, league);

                // ¿Todavía queda hueco para otro partido?
                if (matches < league.Definition.matchesPerDay)
                {
                    return day;
                }
                    
            }

            day++;
        }
    }

    public string GetUpcomingEvents()
    {
        int currentDay = TimeManager.Instance.GetCurrentDay();

        return calendar.GetEventsAsString(currentDay, currentDay + 6);
    }

    public IEnumerable<SportEventData> GetEventsForDay(int day)
    {
        return calendar.GetEventsForDay(day);
    }

    private void HandleTimeChanged()
    {
        CheckFinishedEvents(TimeManager.Instance.GetCurrentDay(), TimeManager.Instance.GetCurrentHour());
    }

    private void CheckFinishedEvents(int currentDay, int currentHour)
    {
        foreach (SportEventData sportEvent in calendar.GetAllEvents())
        {
            if (sportEvent.Result != null)
                continue;

            if (!HasEventFinished(sportEvent,currentDay,currentHour))
                continue;

            ResolveEvent(sportEvent);
        }
    }

    private void ResolveEvent(SportEventData sportEvent)
    {
        sportEvent.Result = eventResolver.Resolve(sportEvent);

        OnSportEventResolved?.Invoke(sportEvent);
    }

    private bool HasEventFinished(SportEventData sportEvent, int currentDay, int currentHour)
    {
        int eventStart = GameCalendarUtility.GetAbsoluteHour(sportEvent.Day,sportEvent.Hour);

        int eventEnd = eventStart + sportEvent.Duration;

        int currentTime = GameCalendarUtility.GetAbsoluteHour(currentDay, currentHour);

        return currentTime >= eventEnd;
    }
}