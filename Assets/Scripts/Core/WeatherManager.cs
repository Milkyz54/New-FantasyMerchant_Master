using UnityEngine;

public enum WeatherType
{
    Clear,
    Rain,
    Storm,
    Heatwave,
    ColdSnap,
}

public class WeatherManager : MonoBehaviour
{
    public static WeatherManager Instance { get; private set; }

    [SerializeField] private WeatherType _currentWeather = WeatherType.Clear;

    public WeatherType CurrentWeather => _currentWeather;

    public float FarmGrowthMultiplier => _currentWeather switch
    {
        WeatherType.Rain => 1.25f,
        WeatherType.Storm => 0.85f,
        WeatherType.Heatwave => 0.75f,
        WeatherType.ColdSnap => 0.80f,
        _ => 1f
    };

    public float GatheringYieldMultiplier => _currentWeather switch
    {
        WeatherType.Rain => 1.10f,
        WeatherType.Storm => 0.80f,
        WeatherType.Heatwave => 0.90f,
        WeatherType.ColdSnap => 0.95f,
        _ => 1f
    };

    public event System.Action<WeatherType> OnWeatherChanged;
    private bool _weatherLoadedFromSave;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd += HandleDayEnd;

        if (!_weatherLoadedFromSave && _currentWeather == WeatherType.Clear)
            RollWeather(GameTimeManager.Instance?.CurrentSeason ?? Season.Spring);
    }

    void OnDestroy()
    {
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd -= HandleDayEnd;
    }

    void HandleDayEnd(CalendarDate date)
    {
        RollWeather(GameTimeManager.Instance?.CurrentSeason ?? Season.Spring);
    }

    public void ForceWeather(WeatherType weather)
    {
        if (_currentWeather == weather) return;
        _currentWeather = weather;
        OnWeatherChanged?.Invoke(_currentWeather);
    }

    void RollWeather(Season season)
    {
        float roll = Random.value;
        WeatherType next = season switch
        {
            Season.Spring => roll < 0.45f ? WeatherType.Rain
                : roll < 0.65f ? WeatherType.Clear
                : roll < 0.85f ? WeatherType.Storm
                : WeatherType.Heatwave,
            Season.Summer => roll < 0.35f ? WeatherType.Clear
                : roll < 0.60f ? WeatherType.Heatwave
                : roll < 0.80f ? WeatherType.Rain
                : WeatherType.Storm,
            Season.Autumn => roll < 0.40f ? WeatherType.Clear
                : roll < 0.70f ? WeatherType.Rain
                : roll < 0.90f ? WeatherType.Storm
                : WeatherType.ColdSnap,
            _ => roll < 0.45f ? WeatherType.ColdSnap
                : roll < 0.75f ? WeatherType.Clear
                : roll < 0.90f ? WeatherType.Storm
                : WeatherType.Rain
        };

        ForceWeather(next);
    }

    public string GetWeatherNameTH() => _currentWeather switch
    {
        WeatherType.Rain => "ฝนตก",
        WeatherType.Storm => "พายุ",
        WeatherType.Heatwave => "คลื่นความร้อน",
        WeatherType.ColdSnap => "หนาวจัด",
        _ => "อากาศปกติ"
    };

    public void LoadWeather(WeatherType weather)
    {
        _currentWeather = weather;
        _weatherLoadedFromSave = true;
        OnWeatherChanged?.Invoke(_currentWeather);
    }
}
