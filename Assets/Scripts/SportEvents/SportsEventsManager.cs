using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SportsEventsManager : MonoBehaviour, IGameSystem
{
    [SerializeField] private PavilionsDatabase pavilionsDatabase;

    private List<SportEventPavilionState> pavilions = new();

    public static SportsEventsManager Instance;

    private SportsEventsCalendar calendar;

    private SportEventFactory factory;

    private SportEventPavilionRegistry registry;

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

        calendar = new SportsEventsCalendar();

        registry = new SportEventPavilionRegistry();

        foreach (var pavilion in pavilions)
            registry.Register(pavilion);

        factory = new SportEventFactory(registry);

        CreateSportsEventsForThisWeek();

        yield break;
    }

    public IEnumerator InitializeWorld()
    {
        yield break;
    }

    private bool CreateSportEvent(
        int day,
        int hour,
        SportEventType type,
        SportEventTier tier)
    {
        SportEventData sportEvent =
            factory.Create(day, hour, type, tier);

        if(sportEvent == null)
            return false;

        calendar.Add(sportEvent);
        OnNewSportEventCreation?.Invoke();
        return true;
    }

    private void TryCreateSportEvent(
        int day,
        int hour,
        SportEventType type,
        SportEventTier tier)
    {
        bool createdEvent = false;

        while (!createdEvent)
        {
            createdEvent = CreateSportEvent(day, hour, type, tier);
        }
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