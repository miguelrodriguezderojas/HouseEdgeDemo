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

    public static SportsEventsManager Instance;

    private SportsEventsCalendar calendar;

    private TeamsPool teamsPool;

    private MatchProbabilitiesCalculator oddsCalculator;

    private LeagueManager leagueManager;

    private SportEventResolver eventResolver;

    public event Action OnNewSportEventCreation;

    public event Action<SportEventData> OnSportEventStarted;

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
                        Hour = 20,
                        Type = league.Definition.sport,
                        Tier = league.Definition.tier,
                        Pavilion = matchFixture.Home.Definition.Venue,
                        HomeTeam = matchFixture.Home,
                        AwayTeam = matchFixture.Away,
                        MatchProbabilities = matchOdds,
                        League = league,
                        Duration = 2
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
        CheckStartedEvents(TimeManager.Instance.GetCurrentDay(), TimeManager.Instance.GetCurrentHour());
        CheckFinishedEvents(TimeManager.Instance.GetCurrentDay(), TimeManager.Instance.GetCurrentHour());
    }

    private void CheckStartedEvents(int currentDay, int currentHour)
    {
        foreach (SportEventData sportEvent in calendar.GetAllEvents())
        {
            if (sportEvent.alreadyStarted)
                continue;

            int eventStart = GameCalendarUtility.GetAbsoluteHour(sportEvent.Day, sportEvent.Hour);

            int currentTime = GameCalendarUtility.GetAbsoluteHour(currentDay, currentHour);

            if(currentTime >= eventStart)
            {
                sportEvent.alreadyStarted = true;
                OnSportEventStarted?.Invoke(sportEvent);
            }
        }
    }

    private void CheckFinishedEvents(int currentDay, int currentHour)
    {
        foreach (SportEventData sportEvent in calendar.GetAllEvents())
        {
            if (sportEvent.Result != null)
                continue;

            if (!sportEvent.HasAlreadyEnd())
                continue;

            ResolveEvent(sportEvent);
        }
    }

    private void ResolveEvent(SportEventData sportEvent)
    {
        sportEvent.Result = eventResolver.Resolve(sportEvent);

        OnSportEventResolved?.Invoke(sportEvent);
    }
}