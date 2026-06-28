using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using static UnityEngine.Rendering.RayTracingAccelerationStructure;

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
        yield break;
    }

    void Update()
    {
        HandleTime();
    }

    void HandleTime()
    {
        timeAccumulator += Time.deltaTime;

        if (timeAccumulator >= realSecondsPerGameMinute)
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
            $"Day: {currentTime.Day} - {currentTime.Hour:00}:{currentTime.Minute:00}";
    }

    public int GetCurrentDay()
    {
        return currentTime.Day;
    }

    
}

internal class GameTime
{
    private int dayStartHour = 6;

    private int nightStartHour = 21;

    public int Day { get; internal set; }

    public int Hour { get; internal set; }

    public int Minute { get; internal set; }

    public bool IsNight => Hour >= nightStartHour || Hour < dayStartHour;
    public bool IsDay => !IsNight;
}
