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
        private static Font thai;

        private void Start() => next = Time.time + 4f;

        public static string Pick(WeatherType sky, SeasonType month, bool night, int choice)
        {
            string[] lines = sky switch
            {
                WeatherType.Scorching => new[] { "ร้อนจนพัดแทบหักแล้วเนี่ย", "ขอหลบใต้กันสาดหน่อยนะ", "อยากได้น้ำมะนาวเย็น ๆ สักแก้ว", "หินปูถนนยังอุ่นอยู่เลย" },
                WeatherType.Freezing => new[] { "หนาวจนติดกระดุมไม่ไหวแล้ว", "ถ้ามีกองไฟตรงลานก็ดีสิ", "คิดถึงเตาผิงที่บ้านจัง", "เอามืออังถ้วยซุปแล้วค่อยยังชั่ว" },
                WeatherType.Brisk => new[] { "ลมเย็นจนต้องกระชับผ้าพันคอ", "เดินเร็วหน่อย เดี๋ยวก็อุ่น", "ลมแบบนี้เดินตลาดเพลินดีนะ" },
                WeatherType.Drizzle => new[] { "ฝนแค่นี้ กางร่มดีไหมนะ", "ละอองฝนเกาะขนตาหมดเลย", "หอมกลิ่นดินจัง" },
                WeatherType.Rainy or WeatherType.SteadyRain => new[] { "ผ้าที่ตากไว้จะแห้งไหมเนี่ย", "ลืมร่มไว้ร้านไหนอีกล่ะทีนี้", "เสียงฝนบนหลังคาฟังเพลินดี", "กลับถึงบ้านต้องผึ่งรองเท้าแล้ว" },
                WeatherType.HeavyRain => new[] { "ฝนดังจนไม่ได้ยินแม่ค้าเลย", "ชายกางเกงเปียกหมดแล้ว", "หวังว่าที่บ้านจะเก็บผ้าทันนะ" },
                WeatherType.Storm => new[] { "ลมแรงขนาดนี้ รีบเข้าร่มกันเถอะ", "ต้องกลับไปปิดบานหน้าต่างแล้ว", "พายุซาแล้วค่อยซื้อของต่อดีกว่า" },
                WeatherType.Foggy => new[] { "หมอกลงจนเกือบเดินเลยร้าน", "หมอกบาง ๆ สวยเหมือนภาพวาดเลย", "ค่อย ๆ เดินนะ มองทางยากจัง" },
                WeatherType.Cloudy when !night => new[] { "เมฆบังแดดพอดี เดินสบายเลย", "เมฆก้อนนั้นเหมือนขนมปังเลยแฮะ", "ครึ้มแบบนี้ พกร่มมาด้วยก็ดี" },
                _ when night => new[] { "เดินตลาดตอนค่ำก็สงบดีนะ", "ซื้อขนมไปฝากคนที่บ้านดีกว่า", "ดึกแล้ว พรุ่งนี้ค่อยมาใหม่" },
                _ when month == SeasonType.Rainy => new[] { "แดดมาแล้ว รีบเอาผ้าออกตากดีกว่า", "ฟ้าเปิดแบบนี้ค่อยน่าออกมาเดินหน่อย", "วันนี้ได้พักร่มสักที" },
                _ when month == SeasonType.Winter => new[] { "แดดอุ่น ๆ แบบนี้กำลังดีเลย", "ขอยืนรับแดดอีกนิดนะ", "ชอบฟ้าใส ๆ หน้าหนาวจัง" },
                _ => new[] { "วันนี้อากาศดีจัง เดินอีกสักรอบไหม", "ฟ้าใสแบบนี้น่าไปตกปลาจัง", "แดดดีอย่างนี้ ผ้าห่มคงแห้งไว", "วันนี้ผลไม้ในตลาดสีสวยจัง" }
            };
            return lines[choice % lines.Length];
        }

        /// <summary>The same, with something to say about the finer kinds of sky.</summary>
        public static string Pick(WeatherType weather, SkyKind sky, SeasonType month, bool night, int choice)
        {
            string[] lines = sky switch
            {
                SkyKind.Storm => new[] { "ลมแรงขนาดนี้ รีบเข้าร่มกันเถอะ", "ฟ้าแลบอีกแล้ว รีบกลับบ้านดีกว่า", "พายุซาแล้วค่อยซื้อของต่อดีกว่า" },
                SkyKind.ThinFog => new[] { "หมอกบาง ๆ สวยเหมือนภาพวาดเลย", "เดี๋ยวสายหน่อยหมอกก็จางแล้ว", "หมอกแบบนี้เดินเล่นเพลินดีนะ" },
                SkyKind.ThickFog => new[] { "หมอกลงจนเกือบเดินเลยร้าน", "ค่อย ๆ เดินนะ มองทางยากจัง", "หมอกหนาจนมองไม่เห็นปลายถนนเลย" },
                SkyKind.LightSnow => new[] { "หิมะโปรยลงมาแล้ว สวยจัง", "เกล็ดหิมะตกใส่จมูกพอดีเลย", "หิมะเบา ๆ แบบนี้ ชวนเด็ก ๆ ปั้นตุ๊กตาดีกว่า" },
                SkyKind.HeavySnow => new[] { "หิมะหนาจนรองเท้าจมหมดแล้ว", "ต้องกลับไปกวาดหิมะหน้าบ้านก่อนนะ", "หิมะตกหนักขนาดนี้ รีบหาอะไรอุ่น ๆ ดื่มกันเถอะ" },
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
            if (!thai) thai = Font.CreateDynamicFontFromOSFont(new[] { "Thonburi", "Thonburi UI", "Sukhumvit Set", "Tahoma", "Leelawadee UI", "Noto Sans Thai" }, 24);
            caption.font = thai;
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
            while (caption.preferredWidth > Screen.width - 20 && caption.fontSize > 10) caption.fontSize--;
            float half = caption.preferredWidth / 2 + 6;
            Vector3 p = view.WorldToScreenPoint(speaker.position + Vector3.up * .65f);
            caption.rectTransform.position = new Vector3(Mathf.Clamp(p.x, half, Screen.width - half),
                Mathf.Min(p.y + caption.fontSize, Screen.height - caption.fontSize), 0);
        }

        private void OnDisable() { if (caption) caption.gameObject.SetActive(false); }
        private void OnDestroy() { if (canvas) Destroy(canvas.gameObject); }
    }
}
