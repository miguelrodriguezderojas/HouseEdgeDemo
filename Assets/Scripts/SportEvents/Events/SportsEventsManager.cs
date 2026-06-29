using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SportsEventsManager : MonoBehaviour, IGameSystem
{
    [SerializeField] private PavilionsDatabase pavilionsDatabase;

    [SerializeField] private TeamsDatabase teamsDatabase;

    [SerializeField] private SportsEventsConfig oddsConfig;

    private List<SportEventPavilionState> pavilions = new();

    public static SportsEventsManager Instance;

    private SportsEventsCalendar calendar;

    private SportEventFactory factory;

    private SportEventPavilionRegistry registry;

    private TeamsPool teamsPool;

    private MatchOddsCalculator oddsCalculator;

    public event Action OnNewSportEventCreation;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public IEnumerator Initialize()
    {
        TimeManager.Instance.OnNewDay += CreateSportsEventsForThisWeek;

        pavilions = pavilionsDatabase.CreateInitialState();

        teamsPool = new TeamsPool(teamsDatabase);

        oddsCalculator = new MatchOddsCalculator(oddsConfig);

        calendar = new SportsEventsCalendar();

        registry = new SportEventPavilionRegistry();

        foreach (var pavilion in pavilions)
            registry.Register(pavilion);

        factory = new SportEventFactory(registry);

        //CreateSportsEventsForThisWeek();

        yield break;
    }

    public IEnumerator InitializeWorld()
    {
        CreateSportsEventsForThisWeek();

        yield break;
    }

    private void TryCreateSportEvent(
        int day,
        int hour,
        SportEventType type,
        SportEventTier tier)
    {
        bool availableTeams = teamsPool.TryGetMatchParticipants(type, tier, out TeamState home, out TeamState away);

        var matchOdds = oddsCalculator.Calculate(home, away);

        if (!availableTeams) return;

        bool createdEvent = false;

        while (!createdEvent)
        {
            createdEvent = CreateSportEvent(day, hour, type, tier, home, away, matchOdds);
        }
    }

    private bool CreateSportEvent(
        int day,
        int hour,
        SportEventType type,
        SportEventTier tier,
        TeamState homeTeam,
        TeamState awayTeam,
        MatchOdds odds)
    {
        SportEventData sportEvent = factory.Create(day, hour, type, tier, homeTeam, awayTeam, odds);

        if(sportEvent == null)
            return false;

        calendar.Add(sportEvent);
        OnNewSportEventCreation?.Invoke();
        return true;
    }
    
    private void CreateSportsEventsForThisWeek()
    {
        //one event each day

        int currentDay = TimeManager.Instance.GetCurrentDay();

        //check days without events
        for(int i = currentDay; i < currentDay + 6; i++)
        {
            var events = calendar.GetEventsForDay(i);

            if(events != null && events.Count > 0)
                continue;

            TryCreateSportEvent(i, UnityEngine.Random.Range(16, 23), RandomUtility.RandomEnum<SportEventType>(), SportEventTier.Local);
        }
    }

    public string GetUpcomingEvents()
    {
        int currentDay = TimeManager.Instance.GetCurrentDay();

        return calendar.GetEventsAsString(currentDay, currentDay + 6);
    }
}