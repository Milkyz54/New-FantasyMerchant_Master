#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using FantasyMerchant.Pawprint;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.Sea;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The switch "Reduce motion" as it is pressed and as it is seen: everything once without it and once with it.</summary>
    public sealed class ReduceMotionPlayModeTests
    {
        private const int Elapsed = 13, Purse = 1000;
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private SaveSystem save;
        private GameSaveFile original;
        private WeatherType sky;
        private int kept;
        private readonly List<GameObject> made = new();

        private static object Of(object whom, string field) => whom.GetType().GetField(field, Any).GetValue(whom);
        private static void Set(object whom, string field, object what) => whom.GetType().GetField(field, Any).SetValue(whom, what);
        private static void Do(object whom, string method, params object[] with) => whom.GetType().GetMethod(method, Any).Invoke(whom, with);
        private static bool Here(string scene) => SceneManager.GetActiveScene().name == scene && !SceneCurtain.Covers && !SeaCrossing.Busy;

        // ---- how a test begins and ends ----------------------------------------------------------------------------------------------------

        private static void Quiet()
        {
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.MarkWelcomeSeen();
            OnboardingSaveBridge.MarkCoachMarkComplete();
            WelcomeModal.Hide();
            OnboardingTitleScreenModal.Hide();
        }

        private IEnumerator Begin(WeatherType weather = WeatherType.Sunny, int hour = 12)
        {
            kept = PlayerPrefs.GetInt(ReduceMotion.Key, -1);
            PlayerPrefs.DeleteKey(ReduceMotion.Key);
            OnboardingSaveBridge.ResetForTests();
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            Quiet();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingTitleScreenModal.Hide();
            for (int i = 0; i < 40; i++) yield return null;
            save = Object.FindFirstObjectByType<SaveSystem>();
            original = save.CaptureCurrentState();
            save.ApplySaveFile(new GameSaveFile { currentDay = Elapsed + 1, totalGameDaysElapsed = Elapsed, gold = Purse });
            Quiet();
            sky = Object.FindFirstObjectByType<WeatherSystem>().CurrentWeather;
            DailyCycleSystem.Instance.ApplyLoadedTotalDaysElapsed(Elapsed);
            foreach (var hours in Object.FindObjectsByType<TimeSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None)) hours.SetHourSilently(hour);
            foreach (var clock in Object.FindObjectsByType<GameClock>(FindObjectsInactive.Include, FindObjectsSortMode.None)) clock.SetTime(hour, 0, clock.Day, clock.Month, clock.Year);
            WeatherSystem.DebugForceWeatherGlobally(weather);
            var log = SeaSaveBridge.Now;
            while (!log.Comes(SeaSaveBridge.Day)) log.seed++;
            (log.sunsetDay, log.guestDay, log.metWake) = (SeaSaveBridge.Day, SeaSaveBridge.Day, true);
            Time.captureDeltaTime = 1f / 60f;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            foreach (var one in made) if (one) Object.Destroy(one);
            made.Clear();
            SettingsWindow.Close();
            DelinquencyLoanAlertPanel.HidePanel();
            if (Object.FindFirstObjectByType<SummonScene>() is { } summon && summon) Object.Destroy(summon.gameObject);
            PearlStage.Close();
            PearlTalk.Close();
            Time.captureDeltaTime = 0f;
            Time.timeScale = 1f;
            if (save && original != null)
            {
                WeatherSystem.DebugForceWeatherGlobally(sky);
                save.ApplySaveFile(original);
            }
            original = null;
            if (kept < 0) PlayerPrefs.DeleteKey(ReduceMotion.Key);
            else PlayerPrefs.SetInt(ReduceMotion.Key, kept);
            yield return null;
        }

        private static IEnumerator Until(Func<bool> done, string what, float patience = 60f)
        {
            float from = Time.realtimeSinceStartup;
            while (!done())
            {
                Assert.Less(Time.realtimeSinceStartup - from, patience, $"waited for {what} in {SceneManager.GetActiveScene().name}");
                yield return null;
            }
        }

        private GameObject Make(string name)
        {
            made.Add(new GameObject(name));
            return made[^1];
        }

        /// <summary>A click in the middle of the button, which whatever lies over it would take instead.</summary>
        private static void Click(Button button)
        {
            Canvas.ForceUpdateCanvases();
            var place = (RectTransform)button.transform;
            var click = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left, position = place.TransformPoint(place.rect.center) };
            var under = new List<RaycastResult>();
            EventSystem.current.RaycastAll(click, under);
            Assert.IsNotEmpty(under, "nothing at all lies at " + button.name);
            GameObject taker = ExecuteEvents.GetEventHandler<IPointerClickHandler>(under[0].gameObject);
            Assert.AreSame(button.gameObject, taker, button.name + " is covered by " + under[0].gameObject.name);
            ExecuteEvents.Execute(taker, click, ExecuteEvents.pointerClickHandler);
        }

        // ---- the page ----------------------------------------------------------------------------------------------------------------------

        private static RectTransform Sheet => (RectTransform)GameObject.Find(SettingsWindow.CanvasName).transform.Find("Sheet");

        private static Rect On(RectTransform one)
        {
            var corners = new Vector3[4];
            one.GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }

        [UnityTest]
        public IEnumerator TheSwitch_IsPressed_AndIsStillThereTheNextTime()
        {
            yield return Begin();
            SettingsWindow.Open();
            yield return null;
            yield return null;
            Button Press() => Sheet.Find("Reduce motionSwitch").GetComponent<Button>();
            Assert.AreEqual("Off", Press().GetComponentInChildren<Text>().text);
            Click(Press());
            Assert.IsTrue(ReduceMotion.On, "pressing the switch does nothing");
            Assert.AreEqual("On", Press().GetComponentInChildren<Text>().text);
            SettingsWindow.Close();
            SettingsWindow.Open();
            yield return null;
            Assert.AreEqual("On", Press().GetComponentInChildren<Text>().text, "the page forgot what was chosen");
            Assert.AreEqual(1, PlayerPrefs.GetInt(ReduceMotion.Key), "it is gone when the game starts again");

            // Seven rows have room, one under the other.
            Canvas.ForceUpdateCanvases();
            var rows = Sheet.Cast<RectTransform>().Where(one => one.GetComponent<Selectable>()).OrderByDescending(one => On(one).center.y).ToArray();
            Assert.AreEqual(8, rows.Length, string.Join(", ", rows.Select(one => one.name)));
            foreach (var row in rows) Assert.IsTrue(On(Sheet).Contains(On(row).min) && On(Sheet).Contains(On(row).max), row.name + " hangs out of the page");
            for (int i = 1; i < rows.Length; i++) Assert.Less(On(rows[i]).yMax, On(rows[i - 1]).yMin, rows[i - 1].name + " lies on " + rows[i].name);
            Click(Press());
            Assert.IsFalse(ReduceMotion.On);
            SettingsWindow.Close();
        }

        // ---- at home -----------------------------------------------------------------------------------------------------------------------

        [UnityTest]
        public IEnumerator AtHome_NothingShakes_AndNothingIsGlaring()
        {
            yield return Begin();
            var warning = Object.FindFirstObjectByType<RaidAlertUI>(FindObjectsInactive.Include);
            for (Transform t = warning.transform; t; t = t.parent) t.gameObject.SetActive(true);
            var weather = Make("Weather").AddComponent<WorldWeather>();
            weather.Step(new Rect(-4f, -3f, 8f, 6f), true, 1f, true);
            foreach (bool calm in new[] { false, true })
            {
                ReduceMotion.On = calm;

                // A boss is on its way.
                float most = 0f, lasted = 0f;
                warning.ShowRaidStartFlash();
                for (int i = 0; i < 30; i++)
                {
                    float now = ((Image)Of(warning, "flashOverlay")).color.a;
                    most = Mathf.Max(most, now);
                    if (now > 0f) lasted += 1f / 60f;
                    yield return null;
                }
                Assert.AreEqual(calm ? .045f : .18f, most, .001f, "the raid's flash");
                Assert.Greater(lasted, 0f);

                // Lightning on a stormy day.
                var look = WorldWeather.Of(SkyKind.Storm);
                Set(weather, "now", look);
                Set(weather, "nextFlash", 0f);
                Set(weather, "flash", 0f);
                (most, lasted) = (0f, 0f);
                for (int i = 0; i < 90; i++)
                {
                    Do(weather, "Lightning");
                    float now = (weather.Tint.r - look.tint.r) / ((1.15f - look.tint.r) * .7f);
                    if (i == 0)
                    {
                        ReduceMotion.On = !calm;
                        Assert.AreEqual(calm ? 1f : .25f, (weather.Tint.r - look.tint.r) / ((1.15f - look.tint.r) * .7f), .001f,
                            "changing the setting during a strike should immediately change its brightness");
                        ReduceMotion.On = calm;
                    }
                    most = Mathf.Max(most, now);
                    if (now > 0f) lasted += 1f / 60f;
                    yield return null;
                }
                Assert.AreEqual(calm ? .25f : 1f, most, .001f, "lightning");
                Assert.AreEqual(.625f, lasted, .05f, "the lightning fades at another pace");

                // The ape's letter falls on the desk.
                DelinquencyLoanAlertPanel.ShowLoanDelinquencyAlert(1, 500);
                var letter = Object.FindFirstObjectByType<DelinquencyLoanAlertPanel>(FindObjectsInactive.Include);
                most = 0f;
                for (int i = 0; i < 90; i++)
                {
                    yield return null;
                    most = Mathf.Max(most, (((RectTransform)Of(letter, "page")).anchoredPosition - ((PixelUiDrag)Of(letter, "hand")).Place).magnitude);
                }
                if (calm) Assert.AreEqual(0f, most, "the letter shakes");
                else Assert.Greater(most, 1f);
                DelinquencyLoanAlertPanel.HidePanel();
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator AHeroAnswers_InAsManySeconds_WithoutShakingOrGlaring()
        {
            yield return Begin();
            float usual = 0f;
            foreach (bool calm in new[] { false, true })
            {
                ReduceMotion.On = calm;
                Assert.IsTrue(SummonScene.ShowUnlock("HR005", 2));
                var summon = Object.FindFirstObjectByType<SummonScene>();
                summon.enabled = false;
                var veil = (Image)Of(summon, "veil");
                var stage = (RectTransform)Of(summon, "scene");
                float shaken = 0f, white = 0f, took = 0f, answered = 0f;
                while (answered < 2f && took < 40f)
                {
                    Do(summon, "Step", 1f / 60f);
                    took += 1f / 60f;
                    if (SummonScene.Now == SummonScene.Part.Answer) answered += 1f / 60f;
                    shaken = Mathf.Max(shaken, stage.anchoredPosition.magnitude);
                    if (veil.color.r > .5f) white = Mathf.Max(white, veil.color.a);
                }
                Assert.AreEqual(SummonScene.Part.Answer, SummonScene.Now);
                if (calm)
                {
                    Assert.AreEqual(0f, shaken, "the stage shakes");
                    Assert.That(white, Is.InRange(.1f, .25f));
                    Assert.AreEqual(usual, took, .001f, "the scene takes longer or shorter");
                }
                else
                {
                    Assert.Greater(shaken, 1f);
                    Assert.Greater(white, .9f);
                    usual = took;
                }
                Object.Destroy(summon.gameObject);
                yield return null;
                yield return null;
            }
        }

        // ---- the view that moves by itself ---------------------------------------------------------------------------------------------------

        [UnityTest]
        public IEnumerator InPlumhollowAndThePawprintHarbor_TheViewIsThereAtOnce()
        {
            yield return Begin();
            var view = Camera.main;
            foreach (bool calm in new[] { false, true })
            {
                ReduceMotion.On = calm;
                var plum = Make("PlumEye").AddComponent<PlumEye>();
                yield return null;
                yield return null;
                plum.LookUp(true);
                int frames = 0;
                // Use the same capped unscaled clock as PlumEye, independent of captureDeltaTime.
                float elapsed = 0f;
                while (!plum.Arrived && elapsed < 3f)
                {
                    yield return null;
                    elapsed += Mathf.Min(Time.unscaledDeltaTime, .05f);
                    frames++;
                }
                Assert.IsFalse(!plum.Arrived);
                if (calm) Assert.LessOrEqual(frames, 1, "the view glides up to the rock");
                else Assert.AreEqual(2.4f, elapsed, .05f, "the usual way to the rock takes another time");
                plum.LookUp(false);
                frames = 0;
                elapsed = 0f;
                while (plum.Away && elapsed < 3f)
                {
                    yield return null;
                    elapsed += Mathf.Min(Time.unscaledDeltaTime, .05f);
                    frames++;
                }
                Assert.IsFalse(plum.Away);
                if (calm) Assert.LessOrEqual(frames, 2);
                else Assert.AreEqual(2.4f, elapsed, .05f);
                Object.Destroy(plum.gameObject);
                yield return null;

                var paw = Make("PawEye").AddComponent<PawEye>();
                Vector2 first = PawMap.Plaza, then = PawMap.Plaza + Vector2.right * 9f;
                paw.Look = first;
                for (int i = 0; i < 120; i++) yield return null;
                Vector2 from = view.transform.position;
                paw.Look = then;
                yield return null;
                float gone = Vector2.Distance(from, view.transform.position);
                for (int i = 0; i < 120; i++) yield return null;
                float whole = Vector2.Distance(from, view.transform.position);
                Assert.Greater(whole, 5f, "what is to be looked at is not seen");
                if (calm) Assert.AreEqual(whole, gone, .01f, "the view glides");
                else Assert.Less(gone, whole * .2f);
                Object.Destroy(paw.gameObject);
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator BehindNightpaw_TheSkyGoesBySlowly()
        {
            yield return Begin();
            var canvas = PixelUi.Overlay(null, "Flight", 30500);
            made.Add(canvas.gameObject);
            var flight = canvas.gameObject.AddComponent<FarlightScene>();
            flight.enabled = false;
            Do(flight, "Build");
            float usual = 0f, wagon = 0f;
            foreach (bool calm in new[] { false, true })
            {
                ReduceMotion.On = calm;
                var deck = ((Image)Of(flight, "deck")).rectTransform;
                var team = (RectTransform)((Image)Of(flight, "ride")).transform.parent;
                var veil = (Image)Of(flight, "veil");
                Do(flight, "Voyage", 2f);
                float from = deck.anchoredPosition.x;
                Do(flight, "Voyage", 3f);
                float went = deck.anchoredPosition.x - from, at = team.anchoredPosition.x;
                Do(flight, "Voyage", 0f);
                float pale = veil.color.a;
                if (calm)
                {
                    Assert.AreEqual(usual * .25f, went, 1f);
                    Assert.AreEqual(wagon, at, "the wagon itself flies another way");
                    Assert.AreEqual(.25f, pale, .001f);
                }
                else
                {
                    Assert.AreEqual(264f, went, 1f);
                    Assert.AreEqual(1f, pale, .001f);
                    (usual, wagon) = (went, at);
                }
            }
            yield return null;
        }

        // ---- out at sea and under it -----------------------------------------------------------------------------------------------------------

        [UnityTest]
        public IEnumerator OutAtSea_TheBoatRocksHalfAsFar_AndTheViewDoesNotGlide()
        {
            yield return Begin();
            // Two boats lie in the same storm.
            foreach (bool calm in new[] { false, true })
            {
                ReduceMotion.On = calm;
                var boat = SeaBoat.Build(Make("Mooring").transform, new Vector2(300f, 300f), false);
                boat.Sea = 4f;
                var sway = (Transform)Of(boat, "sway");
                float Lean() => Mathf.Abs(Mathf.DeltaAngle(0f, sway.localEulerAngles.z));
                float heave = 0f, roll = 0f;
                for (int i = 0; i < 420; i++)
                {
                    yield return null;
                    heave = Mathf.Max(heave, Mathf.Abs(sway.localPosition.y));
                    roll = Mathf.Max(roll, Lean());
                }
                Assert.AreEqual(calm ? .08f : .16f, heave, .03f);
                Assert.AreEqual(calm ? 1.3f : 2.6f, roll, .1f);
                // Something big bumps into it.
                boat.Sea = 0f;
                float knocked = 0f;
                boat.Shake(1f);
                for (int i = 0; i < 90; i++)
                {
                    yield return null;
                    knocked = Mathf.Max(knocked, Lean());
                }
                if (calm) Assert.Less(knocked, .01f, "the blow still shakes the boat");
                else Assert.Greater(knocked, 1f);
            }

            SeaSaveBridge.Now.trips = 4;
            Assert.IsTrue(SeaSaveBridge.Now.Board(SeaSaveBridge.Day, 10, fare => true));
            SeaCrossing.Departing = false;
            ZoneSceneTeleport.LoadSceneWithSpawn(SeaNow.Scene, SeaBoat.HelmAt);
            yield return Until(() => Here(SeaNow.Scene) && SeaVoyage.Live && !SeaVoyage.Live.Touring, "the sea");
            for (int i = 0; i < 60; i++) yield return null;
            var voyage = SeaVoyage.Live;
            foreach (bool calm in new[] { false, true })
            {
                ReduceMotion.On = calm;
                voyage.Glance = voyage.At + new Vector2(9f, 2f);
                yield return null;
                yield return null;
                float there = (float)Of(voyage, "gazing");
                if (calm) Assert.AreEqual(1f, there, "the view glides to what has come up");
                else Assert.Less(there, .2f);
                for (int i = 0; i < 120; i++) yield return null;
                Assert.AreEqual(1f, (float)Of(voyage, "gazing"));
                voyage.Glance = null;
                for (int i = 0; i < 120; i++) yield return null;

                // The Overdue Fleet has caught the boat.
                var fleet = Object.FindFirstObjectByType<SeaFleet>(FindObjectsInactive.Include);
                Set(fleet, "white", 1f);
                Do(fleet, "Whiten");
                Assert.AreEqual(calm ? .25f : 1f, ((Image)Of(fleet, "flash")).color.a, .001f);
                Set(fleet, "white", 0f);
                Do(fleet, "Whiten");
            }
        }

        [UnityTest]
        public IEnumerator UnderPearlmere_TheFloorMovesWithoutTheView()
        {
            yield return Begin();
            (SeaSaveBridge.Now.Pearl.trips, SeaSaveBridge.Now.Pearl.inside) = (1, true);
            ZoneSceneTeleport.LoadSceneWithSpawn(PearlCity.Scene, PearlMap.Landing);
            yield return Until(() => Here(PearlCity.Scene) && PearlCity.Live, "the city");
            for (int i = 0; i < 90; i++) yield return null;
            var view = Camera.main.transform;
            float usual = 0f;
            foreach (bool calm in new[] { false, true })
            {
                ReduceMotion.On = calm;
                yield return null;
                Vector2 still = view.position;
                bool over = false;
                float moved = 0f, took = 0f;
                PearlCity.Live.Quake(() => over = true);
                while (!over && took < 6f)
                {
                    yield return null;
                    took += Mathf.Min(Time.unscaledDeltaTime, .05f);
                    moved = Mathf.Max(moved, Vector2.Distance(still, view.position));
                }
                Assert.IsTrue(over);
                Assert.AreEqual(2.6f, took, .05f, "quake duration");
                if (calm)
                {
                    Assert.Less(moved, .01f, "the view shakes");
                    Assert.AreEqual(usual, took, .05f, "it takes longer or shorter");
                }
                else
                {
                    Assert.Greater(moved, .1f);
                    usual = took;
                }
            }
        }
    }
}
#endif
