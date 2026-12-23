using System.Collections;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Runtime HUD for season and weather (§12.1). Self-contained; does not modify existing HUD/bootstrap code.</summary>
    [DisallowMultipleComponent]
    public sealed class SeasonWeatherHUD : MonoBehaviour
    {
        private const string DungeonSceneName = "Dungeon";
        private const int CanvasSortingOrder = 100;

        private Canvas rootCanvas;
        private GameObject panelRoot;
        private Image sky;
        private TextMeshProUGUI bodyText;
        private TMP_FontAsset fontAsset;

        private DailyCycleSystem dailyCycle;
        private SeasonSystem seasonSystem;
        private WeatherSystem weatherSystem;
        private TimeSystem timeSystem;
        private GameClock gameClock;
        private DayNightSystem dayNightSystem;
        private bool systemsCached;
        private bool initialRefreshDone;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (FindFirstObjectByType<SeasonWeatherHUD>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(SeasonWeatherHUD));
            host.AddComponent<SeasonWeatherHUD>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            BuildUi();
            SetPanelVisible(false);
            BindDailyCycle();
            StartCoroutine(RefreshAfterBootstrapLoad());
        }

        private void OnDestroy()
        {
            UnbindDailyCycle();
        }

        private void Update()
        {
            if (!initialRefreshDone)
            {
                return;
            }

            bool inDungeon = IsDungeonScene();

            if (!inDungeon)
            {
                if (dailyCycle == null || dailyCycle != DailyCycleSystem.Instance)
                {
                    BindDailyCycle();
                }

                if (dailyCycle == null)
                {
                    SetPanelVisible(false);
                    return;
                }
            }

            if (!systemsCached)
            {
                CacheEnvironmentSystems();
            }

            if (gameClock == null || dayNightSystem == null)
            {
                gameClock = SeasonWeatherHudDayNightAuthority.ResolveGameClock();
                dayNightSystem = SeasonWeatherHudDayNightAuthority.ResolveDayNightSystem();
            }

            if (inDungeon && !CanShowDungeonHud())
            {
                SetPanelVisible(false);
                return;
            }

            SetPanelVisible(true);
            RefreshDisplay();
        }

        private IEnumerator RefreshAfterBootstrapLoad()
        {
            yield return null;
            systemsCached = false;
            CacheEnvironmentSystems();
            initialRefreshDone = true;
            RefreshDisplay();
        }

        private void BindDailyCycle()
        {
            UnbindDailyCycle();
            dailyCycle = DailyCycleSystem.Instance ??
                FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced += HandleDayAdvanced;
            }
        }

        private void UnbindDailyCycle()
        {
            if (dailyCycle != null)
            {
                dailyCycle.OnDayAdvanced -= HandleDayAdvanced;
            }
        }

        private void HandleDayAdvanced(int _)
        {
            systemsCached = false;
        }

        private void CacheEnvironmentSystems()
        {
            systemsCached = true;
            DailyCycleSystem cycle = dailyCycle ?? DailyCycleSystem.Instance ??
                FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            seasonSystem = ResolveSeasonSystem(cycle);
            weatherSystem = ResolveWeatherSystem(cycle);
            TimeSystem[] times = FindObjectsByType<TimeSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            timeSystem = times.Length > 0 ? times[0] : null;
            gameClock = SeasonWeatherHudDayNightAuthority.ResolveGameClock();
            dayNightSystem = SeasonWeatherHudDayNightAuthority.ResolveDayNightSystem();
        }

        private static SeasonSystem ResolveSeasonSystem(DailyCycleSystem cycle)
        {
            if (cycle == null)
            {
                return FindFirstObjectByType<SeasonSystem>(FindObjectsInactive.Include);
            }

            if (GetDailyCycleField<SeasonSystem>(cycle, "seasonSystem") is SeasonSystem wired)
            {
                return wired;
            }

            SeasonSystem fromHierarchy = cycle.GetComponentInChildren<SeasonSystem>(true);
            if (fromHierarchy != null)
            {
                return fromHierarchy;
            }

            return FindFirstObjectByType<SeasonSystem>(FindObjectsInactive.Include);
        }

        private static WeatherSystem ResolveWeatherSystem(DailyCycleSystem cycle)
        {
            if (cycle == null)
            {
                return FindFirstObjectByType<WeatherSystem>(FindObjectsInactive.Include);
            }

            if (GetDailyCycleField<WeatherSystem>(cycle, "weatherSystem") is WeatherSystem wired)
            {
                return wired;
            }

            WeatherSystem fromHierarchy = cycle.GetComponentInChildren<WeatherSystem>(true);
            if (fromHierarchy != null)
            {
                return fromHierarchy;
            }

            return FindFirstObjectByType<WeatherSystem>(FindObjectsInactive.Include);
        }

        private static T GetDailyCycleField<T>(DailyCycleSystem cycle, string fieldName) where T : class
        {
            FieldInfo field = typeof(DailyCycleSystem).GetField(
                fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            return field?.GetValue(cycle) as T;
        }

        /// <summary>The little picture beside the weather's name.</summary>
        public static string PictureOf(SkyKind kind) => kind switch
        {
            SkyKind.Hot => "sky-hot",
            SkyKind.Cloudy => "sky-cloud",
            SkyKind.Drizzle => "sky-drizzle",
            SkyKind.Rain => "sky-rain",
            SkyKind.HeavyRain => "sky-pour",
            SkyKind.Storm => "sky-storm",
            SkyKind.ThinFog => "sky-mist",
            SkyKind.ThickFog => "sky-fog",
            SkyKind.Cool => "sky-wind",
            SkyKind.Cold => "sky-cold",
            SkyKind.LightSnow => "sky-flurry",
            SkyKind.HeavySnow => "sky-snow",
            _ => "sky-sun"
        };

        private void ShowSky(WeatherSystem weather)
        {
            if (sky == null) return;
            string picture = weather == null ? "sky-sun" : PictureOf(WeatherSkyRules.Today(weather));
            if (picture is "sky-sun" or "sky-hot" && dayNightSystem != null && dayNightSystem.IsNight) picture = "sky-moon";
            sky.sprite = PixelUi.Picture(picture);
            sky.enabled = sky.sprite && !IsDungeonScene();
        }

        private void RefreshDisplay()
        {
            if (bodyText == null)
            {
                return;
            }

            DailyCycleSystem cycle = dailyCycle ?? DailyCycleSystem.Instance ??
                FindFirstObjectByType<DailyCycleSystem>(FindObjectsInactive.Include);
            SeasonSystem season = ResolveSeasonSystem(cycle);
            WeatherSystem weather = ResolveWeatherSystem(cycle);
            ShowSky(weather);

            if (IsDungeonScene())
            {
                string zoneLine = "Dungeon";
                string dayNightLine = FormatDayNightLine(dayNightSystem);
                string timeLine = FormatTimeLine(gameClock, timeSystem);
                bodyText.text = zoneLine + "\n" + dayNightLine + "\n" + timeLine;
                return;
            }

            string seasonLine = FormatSeasonLine(season);
            string dayLine = FormatDayLine(cycle, season);
            string weatherLine = FormatWeatherLine(weather);
            string dayNightLineCity = FormatDayNightLine(dayNightSystem);
            string timeLineCity = FormatTimeLine(gameClock, timeSystem);
            bodyText.text = seasonLine + "\n" + dayLine + "\n" + weatherLine + "\n" + dayNightLineCity + "\n" + timeLineCity;
        }

        private bool CanShowDungeonHud()
        {
            return gameClock != null || dayNightSystem != null;
        }

        private static string FormatDayNightLine(DayNightSystem dayNight)
        {
            return DayNightHudLabelRules.FormatLine(dayNight);
        }

        private static string FormatTimeLine(GameClock clock, TimeSystem legacyTime)
        {
            if (clock != null)
            {
                return clock.TimeString;
            }

            return legacyTime != null ? $"{legacyTime.CurrentHour:00}:00" : "--:--";
        }

        private static string FormatSeasonLine(SeasonSystem season)
        {
            if (season == null)
            {
                return "-- Season";
            }

            return season.CurrentSeason switch
            {
                SeasonType.Summer => "Summer",
                SeasonType.Rainy => "Rainy",
                SeasonType.Winter => "Winter",
                _ => "-- Season"
            };
        }

        private static string FormatDayLine(DailyCycleSystem cycle, SeasonSystem season)
        {
            if (season != null)
            {
                return $"Day {Mathf.Max(1, season.DayInSeason)}/40";
            }

            if (cycle != null)
            {
                int currentDay = Mathf.Max(1, cycle.TotalDaysElapsed + 1);
                int cycleDay = Mathf.Max(0, currentDay - 1) % 120;
                return $"Day {cycleDay % 40 + 1}/40";
            }

            return "Day 1/40";
        }

        private static string FormatWeatherLine(WeatherSystem weather)
        {
            if (weather == null)
            {
                return WeatherHudLabelRules.UnknownLabel;
            }

            return WeatherHudLabelRules.Format(WeatherSkyRules.Today(weather));
        }

        private static bool IsDungeonScene()
        {
            Scene active = SceneManager.GetActiveScene();
            return active.IsValid()
                   && string.Equals(active.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase);
        }

        private void SetPanelVisible(bool visible)
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(visible);
            }
        }

        private void BuildUi()
        {
            GameObject canvasGo = new GameObject("SeasonWeatherHUD_Canvas");
            canvasGo.transform.SetParent(transform, false);
            DontDestroyOnLoad(canvasGo);

            rootCanvas = canvasGo.AddComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = CanvasSortingOrder;
            canvasGo.AddComponent<GraphicRaycaster>();

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            panelRoot = new GameObject("Panel");
            panelRoot.transform.SetParent(canvasGo.transform, false);

            RectTransform panelRt = panelRoot.AddComponent<RectTransform>();
            panelRt.anchorMin = new Vector2(1f, 0f);
            panelRt.anchorMax = new Vector2(1f, 0f);
            panelRt.pivot = new Vector2(1f, 0f);
            panelRt.sizeDelta = new Vector2(280f, 156f);
            panelRt.anchoredPosition = new Vector2(-16f, 120f);

            Image panelBg = panelRoot.AddComponent<Image>();
            panelBg.color = new Color(0f, 0f, 0f, 0.6f);

            sky = PixelUi.Icon(panelRoot.transform, "Sky", PixelUi.Picture("sky-sun"));
            PixelUi.At(sky, 188f, 46f, 64f, 64f);

            GameObject textGo = new GameObject("Text");
            textGo.transform.SetParent(panelRoot.transform, false);
            RectTransform textRt = textGo.AddComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = new Vector2(24f, 16f);
            textRt.offsetMax = new Vector2(-96f, -16f);

            bodyText = textGo.AddComponent<TextMeshProUGUI>();
            bodyText.fontSize = 20f;
            bodyText.color = Color.white;
            bodyText.alignment = TextAlignmentOptions.TopLeft;
            bodyText.enableWordWrapping = true;
            bodyText.raycastTarget = false;

            fontAsset = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (fontAsset != null)
            {
                bodyText.font = fontAsset;
            }
        }
    }
}
