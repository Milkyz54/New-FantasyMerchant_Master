using UnityEngine;

namespace FantasyMerchant.Environment
{
    [System.Serializable]
    public class ZoneAmbientProfile
    {
        public string zoneId;
        public bool ignoreGlobalLight;
        public Color fixedAmbientColor = Color.black;
        public float fixedAmbientIntensity = 0.35f;
    }

    /// <summary>Global directional light + per-zone ambient overrides (dungeon stays dark).</summary>
    public class DayNightVisuals : MonoBehaviour
    {
        [SerializeField] private GameClock clock;
        [SerializeField] private Light globalDirectionalLight;
        [SerializeField] private Gradient sunColor;
        [SerializeField] private AnimationCurve sunIntensity;
        [SerializeField] private ZoneAmbientProfile[] zoneProfiles;
        [SerializeField] private string activeZoneId = "City";
        [SerializeField] private bool applyCameraBackground = true;

        private int _lastAppliedMinuteKey = -1;

        private GameClock Clock
        {
            get
            {
                if (clock == null)
                {
                    clock = GetComponent<GameClock>();
                }

                return clock;
            }
        }

        private void Awake()
        {
            SubscribeClock();
        }

        private void OnEnable()
        {
            SubscribeClock();
        }

        private void OnDisable()
        {
            var c = Clock;
            if (c != null)
            {
                c.OnHourChanged -= HandleHourChanged;
            }
        }

        private void Update()
        {
            var c = Clock;
            if (c == null)
            {
                return;
            }

            int key = c.Hour * 60 + c.Minute;
            if (key == _lastAppliedMinuteKey)
            {
                return;
            }

            _lastAppliedMinuteKey = key;
            ApplyForTime(c.Hour, c.Minute);
        }

        public void Initialize()
        {
            SubscribeClock();
            var c = Clock;
            ApplyForTime(c != null ? c.Hour : 12, c != null ? c.Minute : 0);
        }

        public void AssignGlobalLight(Light light)
        {
            globalDirectionalLight = light;
        }

        public void SetActiveZone(string zoneId)
        {
            activeZoneId = zoneId ?? string.Empty;
            _lastAppliedMinuteKey = -1;
            var c = Clock;
            ApplyForTime(c != null ? c.Hour : 12, c != null ? c.Minute : 0);
        }

        public void ApplyForTime(int hour, int minute)
        {
            ZoneAmbientProfile zone = GetProfile(activeZoneId);
            if (zone != null && zone.ignoreGlobalLight)
            {
                RenderSettings.ambientLight = zone.fixedAmbientColor;
                RenderSettings.ambientIntensity = zone.fixedAmbientIntensity;
                if (globalDirectionalLight != null)
                {
                    globalDirectionalLight.enabled = false;
                }

                if (applyCameraBackground)
                {
                    ApplyCameraBackground(new Color(0.05f, 0.06f, 0.12f));
                }

                return;
            }

            if (globalDirectionalLight != null)
            {
                globalDirectionalLight.enabled = true;
            }

            float t = Mathf.Clamp01((hour + minute / 60f) / 24f);
            if (sunColor != null && globalDirectionalLight != null)
            {
                globalDirectionalLight.color = sunColor.Evaluate(t);
            }

            if (sunIntensity != null && globalDirectionalLight != null)
            {
                globalDirectionalLight.intensity = sunIntensity.Evaluate(t);
            }

            RenderSettings.ambientLight = sunColor != null ? sunColor.Evaluate(t) : Color.white;
            RenderSettings.ambientIntensity = sunIntensity != null ? sunIntensity.Evaluate(t) : 1f;

            if (applyCameraBackground && sunColor != null)
            {
                ApplyCameraBackground(sunColor.Evaluate(t));
            }
        }

        public bool IsDirectionalLightEnabled => globalDirectionalLight != null && globalDirectionalLight.enabled;

        private void SubscribeClock()
        {
            var c = Clock;
            if (c == null)
            {
                return;
            }

            c.OnHourChanged -= HandleHourChanged;
            c.OnHourChanged += HandleHourChanged;
        }

        private void HandleHourChanged(int hour)
        {
            _lastAppliedMinuteKey = -1;
            var c = Clock;
            ApplyForTime(hour, c != null ? c.Minute : 0);
        }

        private static void ApplyCameraBackground(Color color)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                return;
            }

            float dim = Mathf.Clamp01((color.r + color.g + color.b) / 3f);
            cam.backgroundColor = new Color(dim * 0.35f, dim * 0.45f, dim * 0.65f, 1f);
        }

        public ZoneAmbientProfile GetProfile(string zoneId)
        {
            if (zoneProfiles == null || string.IsNullOrEmpty(zoneId))
            {
                return null;
            }

            for (int i = 0; i < zoneProfiles.Length; i++)
            {
                if (zoneProfiles[i] != null && zoneProfiles[i].zoneId == zoneId)
                {
                    return zoneProfiles[i];
                }
            }

            return null;
        }

        public void ConfigureDefaults()
        {
            if (sunColor == null || sunColor.colorKeys == null || sunColor.colorKeys.Length == 0)
            {
                sunColor = DayNightVisualsDefaults.CreateSunGradient();
            }

            if (sunIntensity == null || sunIntensity.length == 0)
            {
                sunIntensity = DayNightVisualsDefaults.CreateSunIntensityCurve();
            }

            if (zoneProfiles == null || zoneProfiles.Length == 0)
            {
                zoneProfiles = DayNightVisualsDefaults.CreateZoneProfiles();
            }
        }
    }
}
