using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Ambient
{
    // One voice per market. Keep cosmetic choices independent of gameplay RNG.
    public sealed class MarketChatter : MonoBehaviour
    {
        private readonly System.Random random = new System.Random();
        private Transform speaker, previous;
        private WeatherSystem weather;
        private SeasonSystem season;
        private Camera view;
        private Canvas canvas;
        private Text caption;
        private string last;
        private float next, until, check;
        private WeatherType spokenWeather;
        private bool spokenNight;

        private void Start() => next = Time.time + 4f;

        public static string Pick(WeatherType sky, SeasonType month, bool night, int choice)
        {
            string[] lines = sky switch
            {
                WeatherType.Scorching => new[] { "My fan is about to give up in this heat.", "Let me hide under that awning for a bit.", "I'd trade my hat for a cold lemonade.", "The cobbles are still warm. I checked. Barefoot." },
                WeatherType.Freezing => new[] { "My fingers are too cold for buttons.", "A bonfire in the square would be lovely.", "I miss my fireplace. We were so close.", "A bowl of hot soup fixes almost anything." },
                WeatherType.Brisk => new[] { "This breeze calls for a scarf.", "Walk faster, you'll warm up. Probably.", "Perfect weather for a stroll round the stalls." },
                WeatherType.Drizzle => new[] { "Is this umbrella weather? I never know.", "The drizzle keeps landing on my eyelashes.", "I love the smell of wet earth." },
                WeatherType.Rainy or WeatherType.SteadyRain => new[] { "My washing will never dry at this rate.", "Which shop has my umbrella this time?", "Rain on the roof is the best kind of music.", "These shoes will need a day by the fire." },
                WeatherType.HeavyRain => new[] { "I can't hear the shopkeeper over this rain!", "My trousers are soaked up to the knees.", "I hope someone brought the washing in." },
                WeatherType.Storm => new[] { "That wind means business. Get inside!", "I left the shutters open. Oh no.", "Shopping can wait until the storm is over." },
                WeatherType.Foggy => new[] { "I nearly walked straight past the shop in this fog.", "The mist makes everything look like a painting.", "Slowly now. I can't see my own feet." },
                WeatherType.Cloudy when !night => new[] { "Nice of that cloud to give us some shade.", "That cloud looks exactly like a loaf of bread.", "Grey skies. Good thing I packed an umbrella." },
                _ when night => new[] { "The market is so peaceful in the evening.", "I should take something sweet home.", "It's late. I'll come back tomorrow." },
                _ when month == SeasonType.Rainy => new[] { "Sunshine! Quick, hang the washing out!", "Clear skies at last. Hello, world.", "My umbrella finally gets a day off." },
                _ when month == SeasonType.Winter => new[] { "This winter sun is just right.", "Let me stand in the sun a little longer.", "I do love a clear winter sky." },
                _ => new[] { "What a day! One more lap of the market?", "Skies like this were made for fishing.", "The blankets will dry in no time today.", "The fruit looks wonderful today." }
            };
            return lines[choice % lines.Length];
        }

        /// <summary>The same, with something to say about the finer kinds of sky.</summary>
        public static string Pick(WeatherType weather, SkyKind sky, SeasonType month, bool night, int choice)
        {
            string[] lines = sky switch
            {
                SkyKind.Storm => new[] { "That wind means business. Get inside!", "Lightning again! I'm going home.", "Shopping can wait until the storm is over." },
                SkyKind.ThinFog => new[] { "The mist makes everything look like a painting.", "It'll clear up by late morning, you'll see.", "A lovely sort of mist to wander about in." },
                SkyKind.ThickFog => new[] { "I nearly walked straight past the shop in this fog.", "Slowly now. I can't see my own feet.", "I can't even see the end of the street!" },
                SkyKind.LightSnow => new[] { "It's snowing! How pretty.", "A snowflake landed right on my nose!", "Just enough snow to build a very small snowman." },
                SkyKind.HeavySnow => new[] { "The snow is over the top of my boots!", "I have to go and sweep my doorstep. Again.", "Snow like this calls for something hot to drink." },
                _ => null
            };
            return lines == null ? Pick(weather, month, night, choice) : lines[choice % lines.Length];
        }

        private static bool Night() => PedestrianGameTimeAuthority.TryGetTime(out int h, out _) && (h >= 20 || h < 5);

        private bool Visible(Transform person)
        {
            if (!person || !person.gameObject.activeInHierarchy || person.GetComponent<PedestrianWalkInTransition>()
                || person.GetComponent<PedestrianWalkAwayTransition>()) return false;
            Vector3 p = view.WorldToViewportPoint(person.position);
            return p.z > 0 && p.x > .1f && p.x < .9f && p.y > .08f && p.y < .78f;
        }

        private void LateUpdate()
        {
            if (caption && caption.gameObject.activeSelf)
            {
                bool hide = !view || !weather || !Visible(speaker) || Time.timeScale == 0 || Time.time >= until
                    || HeroSpeechBubbleSingleActiveGuardRules.HasActiveBubble || weather.CurrentWeather != spokenWeather;
                if (!hide && Time.time >= check)
                {
                    check = Time.time + .25f;
                    hide = InteractionHintSuppressRules.ShouldSuppressHintsRuntime() || spokenNight != Night();
                }
                if (hide) caption.gameObject.SetActive(false);
                else Position();
                return;
            }
            if (Time.timeScale == 0 || Time.time < next) return;
            next = Time.time + 2f;
            view = Camera.main;
            if (!view || HeroSpeechBubbleSingleActiveGuardRules.HasActiveBubble || InteractionHintSuppressRules.ShouldSuppressHintsRuntime()) return;
            weather = DailyCycleEnvironmentResolver.ResolveWeatherSystem(DailyCycleSystem.Instance);
            season = DailyCycleEnvironmentResolver.ResolveSeasonSystem(DailyCycleSystem.Instance);
            if (!weather || !season) return;

            speaker = null;
            int seen = 0;
            foreach (Transform person in transform)
                if (person != previous && Visible(person) && random.Next(++seen) == 0) speaker = person;
            if (!speaker)
            {
                previous = null;
                return;
            }
            spokenNight = Night();
            spokenWeather = weather.CurrentWeather;
            int choice = random.Next(1200);
            SkyKind sky = WeatherSkyRules.Today(weather);
            string line = Pick(spokenWeather, sky, season.CurrentSeason, spokenNight, choice);
            if (line == last) line = Pick(spokenWeather, sky, season.CurrentSeason, spokenNight, choice + 1);
            if (!caption) CreateCaption();
            caption.text = last = line;
            previous = speaker;
            caption.gameObject.SetActive(true);
            Position();
            until = Time.time + 4f;
            next = until + random.Next(10, 23);
        }

        private void CreateCaption()
        {
            // Keep the canvas out of the population hierarchy (child count drives spawning).
            canvas = new GameObject("MarketSpeech", typeof(Canvas)).GetComponent<Canvas>();
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(canvas.gameObject, gameObject.scene);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1;
            caption = new GameObject("ResidentLine", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            caption.transform.SetParent(canvas.transform, false);
            caption.font = PixelUi.Font ? PixelUi.Font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            caption.alignment = TextAnchor.MiddleCenter;
            caption.horizontalOverflow = HorizontalWrapMode.Overflow;
            caption.verticalOverflow = VerticalWrapMode.Overflow;
            caption.raycastTarget = false;
            var outline = caption.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0, 0, 0, .95f);
            outline.effectDistance = new Vector2(2, -2);
        }

        private void Position()
        {
            caption.fontSize = Mathf.Clamp(Screen.height / 40, 16, 32);
            while (LanguageText.Wide(caption) > Screen.width - 20 && caption.fontSize > 10) caption.fontSize--;
            float half = LanguageText.Wide(caption) / 2 + 6;
            Vector3 p = view.WorldToScreenPoint(speaker.position + Vector3.up * .65f);
            caption.rectTransform.position = new Vector3(Mathf.Clamp(p.x, half, Screen.width - half),
                Mathf.Min(p.y + caption.fontSize, Screen.height - caption.fontSize), 0);
        }

        private void OnDisable() { if (caption) caption.gameObject.SetActive(false); }
        private void OnDestroy() { if (canvas) Destroy(canvas.gameObject); }
    }
}
