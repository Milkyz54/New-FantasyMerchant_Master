using UnityEngine;
using UnityEngine.Events;

public enum GameSeason
{
    Spring = 0,
    Summer = 1,
    Autumn = 2
}

public enum WeatherKind
{
    Clear = 0,
    Cloudy = 1,
    Rain = 2,
    Storm = 3,
    Drought = 4
}

/// <summary>
/// Three seasons (per design doc) and rolling weather. Affects plant growth via <see cref="GetPlantGrowthMultiplier"/>.
/// Optional link to <see cref="SimulationClock"/> on the same GameObject or in scene.
/// </summary>
public class SeasonWeatherSystem : MonoBehaviour
{
    [SerializeField] private SimulationClock clock;
    [SerializeField] private int daysPerSeason = 7;
    [SerializeField] private float weatherChangeGameHours = 4f;

    [Header("Balance")]
    [SerializeField] private float rainGrowthBonus = 1.12f;
    [SerializeField] private float droughtGrowthPenalty = 0.88f;
    [SerializeField] private float stormGrowthPenalty = 0.92f;
    [SerializeField] private float wrongSeasonPenalty = 0.85f;

    [Header("Events")]
    [SerializeField] private UnityEvent<GameSeason> onSeasonChanged;
    [SerializeField] private UnityEvent<WeatherKind> onWeatherChanged;

    private GameSeason currentSeason;
    private WeatherKind currentWeather = WeatherKind.Clear;
    private float gameHoursSinceWeatherRoll;
    private int lastSeasonIndex = int.MinValue;
    private bool warnedMissingClock;

    public GameSeason CurrentSeason => currentSeason;
    public WeatherKind CurrentWeather => currentWeather;

    public UnityEvent<GameSeason> OnSeasonChanged => onSeasonChanged;
    public UnityEvent<WeatherKind> OnWeatherChanged => onWeatherChanged;

    private void Awake()
    {
        if (clock == null)
        {
            clock = GetComponent<SimulationClock>();
            if (clock == null)
            {
                clock = FindFirstObjectByType<SimulationClock>();
            }
        }

        gameHoursSinceWeatherRoll = 0f;
        UpdateSeasonFromClock(forceNotify: true);
        RollWeather(forceNotify: true);
    }

    private void Update()
    {
        if (clock == null)
        {
            if (!warnedMissingClock)
            {
                Debug.LogWarning(
                    $"{nameof(SeasonWeatherSystem)}: ไม่มี {nameof(SimulationClock)} — ฤดูจะไม่เปลี่ยนตามวันในเกม; ใช้เวลาจริงเป็นทางเลือกสำหรับการสุ่มสภาพอากาศเท่านั้น",
                    this);
                warnedMissingClock = true;
            }

            gameHoursSinceWeatherRoll += Time.deltaTime * (24f / 1200f);
            if (gameHoursSinceWeatherRoll >= weatherChangeGameHours)
            {
                gameHoursSinceWeatherRoll = 0f;
                RollWeather(forceNotify: false);
            }

            return;
        }

        if (clock.IsPaused)
        {
            return;
        }

        UpdateSeasonFromClock(forceNotify: false);

        var dayFrac = Time.deltaTime / clock.RealSecondsPerGameDay;
        gameHoursSinceWeatherRoll += dayFrac * 24f;
        if (gameHoursSinceWeatherRoll >= weatherChangeGameHours)
        {
            gameHoursSinceWeatherRoll = 0f;
            RollWeather(forceNotify: false);
        }
    }

    private void UpdateSeasonFromClock(bool forceNotify)
    {
        if (clock == null)
        {
            return;
        }

        var idx = Mathf.Max(0, clock.AbsoluteDay) / Mathf.Max(1, daysPerSeason) % 3;
        var s = (GameSeason)idx;
        if (forceNotify || idx != lastSeasonIndex)
        {
            lastSeasonIndex = idx;
            currentSeason = s;
            onSeasonChanged?.Invoke(currentSeason);
        }
    }

    private void RollWeather(bool forceNotify)
    {
        var roll = Random.Range(0, 100);
        WeatherKind next;
        if (roll < 45)
        {
            next = WeatherKind.Clear;
        }
        else if (roll < 70)
        {
            next = WeatherKind.Cloudy;
        }
        else if (roll < 88)
        {
            next = WeatherKind.Rain;
        }
        else if (roll < 96)
        {
            next = WeatherKind.Storm;
        }
        else
        {
            next = WeatherKind.Drought;
        }

        if (forceNotify || next != currentWeather)
        {
            currentWeather = next;
            onWeatherChanged?.Invoke(currentWeather);
        }
    }

    /// <summary>
    /// Values &gt; 1 shorten grow time on the farming plot (faster growth).
    /// </summary>
    public float GetPlantGrowthMultiplier(PlantData plant)
    {
        if (plant == null)
        {
            return 1f;
        }

        var mult = 1f;
        mult *= WeatherMultiplier();
        mult *= SeasonFitMultiplier(plant);
        return Mathf.Clamp(mult, 0.25f, 2.5f);
    }

    private float WeatherMultiplier()
    {
        return currentWeather switch
        {
            WeatherKind.Rain => rainGrowthBonus,
            WeatherKind.Drought => droughtGrowthPenalty,
            WeatherKind.Storm => stormGrowthPenalty,
            _ => 1f
        };
    }

    /// <summary>
    /// Heuristic match against CSV "ฤดูกาล/สภาพอากาศ" text (e.g. แดดจัด / ทุกสภาพ).
    /// </summary>
    private float SeasonFitMultiplier(PlantData plant)
    {
        var cond = plant.SeasonCondition ?? string.Empty;
        if (cond.Contains("ทุกสภาพ"))
        {
            return 1f;
        }

        if (cond.Contains("แดดจัด") && currentSeason == GameSeason.Summer)
        {
            return 1.08f;
        }

        if (cond.Contains("แดดจัด") && currentSeason != GameSeason.Summer)
        {
            return wrongSeasonPenalty;
        }

        if (cond.Contains("หนาว") || cond.Contains("ฤดูหนาว"))
        {
            return currentSeason == GameSeason.Autumn ? 1.05f : wrongSeasonPenalty;
        }

        return 1f;
    }
}
