using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// In-game calendar: one full day = <see cref="realSecondsPerGameDay"/> real seconds (default 1200 = 20 min, matches design notes).
/// </summary>
public class SimulationClock : MonoBehaviour
{
    [SerializeField] private float realSecondsPerGameDay = 1200f;
    [SerializeField] private bool pause;

    [Header("Events")]
    [SerializeField] private UnityEvent<int> onNewCalendarDay;
    [SerializeField] private UnityEvent<int, int> onHourChanged;

    private float secondsWithinDay;
    private int absoluteDay;
    private int lastHourEmitted = -1;

    public float RealSecondsPerGameDay => Mathf.Max(1f, realSecondsPerGameDay);
    public int AbsoluteDay => absoluteDay;
    public float TimeOfDay01 => secondsWithinDay / RealSecondsPerGameDay;
    public float TimeOfDayHours => TimeOfDay01 * 24f;
    public bool IsPaused => pause;

    public UnityEvent<int> OnNewCalendarDay => onNewCalendarDay;
    public UnityEvent<int, int> OnHourChanged => onHourChanged;

    private void Update()
    {
        if (pause)
        {
            return;
        }

        Tick(Time.deltaTime);
    }

    public void Tick(float deltaTime)
    {
        secondsWithinDay += deltaTime;
        if (secondsWithinDay < 0f)
        {
            secondsWithinDay = 0f;
        }

        while (secondsWithinDay >= RealSecondsPerGameDay)
        {
            secondsWithinDay -= RealSecondsPerGameDay;
            absoluteDay++;
            lastHourEmitted = -1;
            onNewCalendarDay?.Invoke(absoluteDay);
        }

        var hourNow = Mathf.FloorToInt(TimeOfDayHours);
        if (hourNow != lastHourEmitted)
        {
            lastHourEmitted = hourNow;
            onHourChanged?.Invoke(absoluteDay, hourNow);
        }
    }

    public void SetPaused(bool value)
    {
        pause = value;
    }
}
