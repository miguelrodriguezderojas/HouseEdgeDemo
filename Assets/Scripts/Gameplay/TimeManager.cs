using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using UnityEngine;

public class TimeManager : MonoBehaviour, IGameSystem
{
    public static TimeManager Instance;

    private GameTime currentTime { get; } = new();

    [SerializeField]
    TimeConfig config;

    float timeAccumulator = 0f;
    float realSecondsPerGameMinute;

    public event Action OnTimeChanged;
    public event Action OnNewDay;
    public event Action<DayState> OnDayStateChanged;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public IEnumerator Initialize()
    {
        float dayDurationInMinutes = config.dayDurationInMinutes;
        realSecondsPerGameMinute = (dayDurationInMinutes * 60f) / 1440f;

        yield break;
    }

    public IEnumerator InitializeWorld()
    {
        OnNewDay?.Invoke();
        currentTime.Hour = 5;
        CheckDayState();
        yield break;
    }

    void Update()
    {
        HandleTime();
    }

    private void CheckDayState()
    {
        DayState newState = GetCurrentDayState(currentTime.Hour);

        if (newState == currentTime.dayState)
            return;

        currentTime.dayState = newState;

        switch (newState)
        {
            case DayState.Day:
                OnDayStateChanged?.Invoke(DayState.Day);
                break;

            case DayState.Night:
                OnDayStateChanged?.Invoke(DayState.Night);
                break;
        }
    }

    private DayState GetCurrentDayState(int hour)
    {
        if (hour >= config.nightStartHour || hour < config.morningStartHour)
            return DayState.Night;

        return DayState.Day;
    }

    void HandleTime()
    {
        if (realSecondsPerGameMinute <= 0)
            return;

        timeAccumulator += Time.deltaTime;

        while (timeAccumulator >= realSecondsPerGameMinute)
        {
            timeAccumulator -=
                realSecondsPerGameMinute;

            AdvanceMinute();
        }
    }

    void AdvanceMinute()
    {
        currentTime.Minute++;

        if (currentTime.Minute < 60)
        {
            OnTimeChanged?.Invoke();
            return;
        }
            
        currentTime.Minute = 0;
        AdvanceHour();
    }

    void AdvanceHour()
    {
        currentTime.Hour++;

        CheckDayState();

        if (currentTime.Hour < 24)
        {
            OnTimeChanged?.Invoke();
            return;
        }
            
        currentTime.Hour = 0;
        AdvanceDay();
    }

    void AdvanceDay()
    {
        currentTime.Day++;
        OnNewDay?.Invoke();
        OnTimeChanged?.Invoke();
    }

    public string GetFormattedTime()
    {
        return
            $"{currentTime.WeekDay}: {currentTime.Day} - {currentTime.Hour:00}:{currentTime.Minute:00}";
    }

    public string GetFormattedHour()
    {
        return $"{currentTime.Hour:00}:{currentTime.Minute:00}";
    }

    public int GetCurrentDay()
    {
        return currentTime.Day;
    }

    public int GetCurrentHour()
    {
        return currentTime.Hour;
    }

    public DayState GetDayState()
    {
        return currentTime.dayState;
    } 
}

internal class GameTime
{
    public int Day { get; internal set; } = 1;

    public int Hour { get; internal set; }

    public int Minute { get; internal set; }

    public WeekDay WeekDay => (WeekDay)(Day % 7);

    public DayState dayState { get; internal set; }
}

public enum DayState
{
    Day,
    Night
}

public enum WeekDay
{
    Monday = 1,
    Tuesday = 2,
    Wednesday = 3,
    Thursday = 4,
    Friday = 5,
    Saturday = 6,
    Sunday = 0
}
