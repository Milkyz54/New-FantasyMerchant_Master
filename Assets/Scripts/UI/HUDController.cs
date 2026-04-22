using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI seasonText;
    public TextMeshProUGUI weatherText;
    public Button pauseButton;
    public Button logoutButton;
    public Button saveButton;
    public LoginUI loginUI;

    private bool _paused;

    void Start()
    {
        if (Inventory.Instance != null)
        {
            Inventory.Instance.OnGoldChanged += HandleGoldChanged;
            HandleGoldChanged(Inventory.Instance.gold);
        }

        if (GameTimeManager.Instance != null)
        {
            GameTimeManager.Instance.OnHourChanged += HandleHourChanged;
            GameTimeManager.Instance.OnDayEnd += HandleDayEnd;
            HandleHourChanged(GameTimeManager.Instance.Now);
            HandleDayEnd(GameTimeManager.Instance.Now);
        }

        if (WeatherManager.Instance != null)
        {
            WeatherManager.Instance.OnWeatherChanged += HandleWeatherChanged;
            HandleWeatherChanged(WeatherManager.Instance.CurrentWeather);
        }

        if (pauseButton != null) pauseButton.onClick.AddListener(TogglePause);
        if (logoutButton != null) logoutButton.onClick.AddListener(HandleLogout);
        if (saveButton != null) saveButton.onClick.AddListener(() => SaveManager.Instance?.SaveGame());
    }

    void OnDestroy()
    {
        if (Inventory.Instance != null) Inventory.Instance.OnGoldChanged -= HandleGoldChanged;
        if (GameTimeManager.Instance != null)
        {
            GameTimeManager.Instance.OnHourChanged -= HandleHourChanged;
            GameTimeManager.Instance.OnDayEnd -= HandleDayEnd;
        }
        if (WeatherManager.Instance != null) WeatherManager.Instance.OnWeatherChanged -= HandleWeatherChanged;

        if (pauseButton != null) pauseButton.onClick.RemoveListener(TogglePause);
        if (logoutButton != null) logoutButton.onClick.RemoveListener(HandleLogout);
        if (saveButton != null) saveButton.onClick.RemoveAllListeners();
    }

    void HandleGoldChanged(int gold)
    {
        if (goldText != null) goldText.text = $"Gold: {gold}";
    }

    void HandleHourChanged(CalendarDate now)
    {
        if (timeText == null || now == null) return;
        int hour = Mathf.FloorToInt(now.timeOfDay);
        int minute = Mathf.FloorToInt((now.timeOfDay - hour) * 60f);
        timeText.text = $"{hour:00}:{minute:00} Day {now.day}";
    }

    void HandleDayEnd(CalendarDate _)
    {
        if (seasonText != null && GameTimeManager.Instance != null)
            seasonText.text = GameTimeManager.Instance.CurrentSeason.ToString();
    }

    void HandleWeatherChanged(WeatherType _)
    {
        if (weatherText != null && WeatherManager.Instance != null)
            weatherText.text = WeatherManager.Instance.GetWeatherNameTH();
    }

    void TogglePause()
    {
        _paused = !_paused;
        Time.timeScale = _paused ? 0f : 1f;
    }

    void HandleLogout()
    {
        LoginManager.Instance?.Logout();
        if (loginUI != null) loginUI.Show();
    }
}
