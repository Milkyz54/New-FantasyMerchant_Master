using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using NUnit.Framework;
using System.Collections;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.Editor
{
    public class SleepSaveOrderingTests
    {
        [SetUp]
        public void SetUp()
        {
            SleepEditModeTestIsolationRules.PurgeTransientSleepTestHosts();
            SleepSaveOrdering.Reset();
            SleepSaveOrderingGuard.ResetSleepCycle();
        }

        [TearDown]
        public void TearDown()
        {
            SleepEditModeTestIsolationRules.PurgeTransientSleepTestHosts();
        }

        [Test]
        public void Guard_BlocksSaveUntilDayAdvanced()
        {
            var saveGo = new GameObject("Save");
            var save = saveGo.AddComponent<SaveSystem>();

            Assert.IsFalse(SleepSaveOrderingGuard.TryBeginMainSave(out string reason));
            Assert.IsTrue(reason.Contains("AdvanceDay"));

            SleepSaveOrderingGuard.NotifyDayAdvanced();
            Assert.IsTrue(SleepSaveOrderingGuard.TryBeginMainSave(out _));

            Object.DestroyImmediate(saveGo);
        }

        [Test]
        public void Invoker_BlocksDuplicateSaveInSameSleepCycle()
        {
            var dailyGo = new GameObject("Daily");
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            daily.Initialize();
            daily.AdvanceDay();
            SleepSaveOrderingGuard.NotifyDayAdvanced();

            var ledgerGo = new GameObject("Ledger");
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            ledger.Initialize();
            var rosterGo = new GameObject("Roster");
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var playerGo = new GameObject("Player");
            var playerStats = playerGo.AddComponent<PlayerStats>();
            var saveGo = new GameObject("Save");
            var save = saveGo.AddComponent<SaveSystem>();
            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetFieldValue(hero, "heroId", "HERO_A");
            SetFieldValue(hero, "grade", HeroGrade.C);
            SetFieldValue(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });
            roster.Initialize();
            playerStats.SetPlayerHeroId("HERO_A");
            save.Initialize(ledger, roster, playerStats);

            Assert.IsTrue(SleepMainSaveInvoker.TrySaveAfterSleep(save));
            Assert.IsFalse(SleepMainSaveInvoker.TrySaveAfterSleep(save));

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(saveGo);
        }

        [Test]
        public void CaptureAfterAdvanceDay_PersistsWeatherSeasonAndMushroom()
        {
            var dailyGo = new GameObject("Daily");
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            daily.Initialize();
            daily.ApplyLoadedTotalDaysElapsed(40);
            WeatherSystem weather = GetWiredWeather(daily);
            weather.RestoreSavedWeather(WeatherType.Foggy);

            WildMushroomWorldState.ClearAll();
            WildMushroomWorldState.AddBatch(new[]
            {
                new WildMushroomSpawnEntry
                {
                    entryId = "wm_test_1",
                    itemId = WildMushroomSpawnRules.BrownMushroomId,
                    sceneName = WildMushroomSpawnRules.ForestSceneName,
                    worldX = 1f,
                    worldY = 2f,
                    spawnedOnDay = 41,
                    expiresOnDay = 44
                }
            });

            daily.AdvanceDay();
            WeatherType weatherAfterAdvance = weather.CurrentWeather;
            SleepSaveOrderingGuard.NotifyDayAdvanced();

            var saveGo = new GameObject("Save");
            var save = saveGo.AddComponent<SaveSystem>();
            GameSaveFile captured = save.CaptureCurrentState();

            Assert.AreEqual((int)weatherAfterAdvance, captured.currentWeather);
            Assert.Greater(captured.totalGameDaysElapsed, 0);
            Assert.IsNotNull(captured.wildMushroomSpawns);
            Assert.AreEqual(1, captured.wildMushroomSpawns.Length);

            weather.RestoreSavedWeather(WeatherType.Storm);
            save.ApplySaveFile(captured);
            Assert.AreEqual(weatherAfterAdvance, weather.CurrentWeather);
            Assert.AreEqual(1, WildMushroomWorldState.ActiveEntries.Count);

            WildMushroomWorldState.ClearAll();
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(saveGo);
        }

        [Test]
        public void DeathPenaltyHandler_DoesNotReferenceSleepMainSave()
        {
            MethodInfo[] methods = typeof(DeathPenaltyHandler).GetMethods(
                BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            for (int i = 0; i < methods.Length; i++)
            {
                Assert.IsFalse(
                    methods[i].Name.Contains("SaveGame"),
                    "Death flow must not call SaveGame directly.");
            }
        }
        [UnityTest]
        public IEnumerator SleepSequence_AdvanceDayThenMainSaveThenWakeFade()
        {
            PurgeSleepSequenceInstances();
            float prevFadeScale = SleepSequence.FadeDurationScaleForTests;
            SleepSequence.FadeDurationScaleForTests = 0f;
            try
            {
                var dailyGo = new GameObject("DailyCycle");
                var daily = dailyGo.AddComponent<DailyCycleSystem>();
                daily.Initialize();

                var ledgerGo = new GameObject("Ledger");
                var ledger = ledgerGo.AddComponent<LedgerSystem>();
                ledger.Initialize();

                var rosterGo = new GameObject("Roster");
                var roster = rosterGo.AddComponent<HeroRosterSystem>();
                var playerGo = new GameObject("Player");
                var playerStats = playerGo.AddComponent<PlayerStats>();
                var saveGo = new GameObject("Save");
                var save = saveGo.AddComponent<SaveSystem>();

                var hero = ScriptableObject.CreateInstance<HeroData>();
                SetFieldValue(hero, "heroId", "HERO_A");
                SetFieldValue(hero, "grade", HeroGrade.C);
                SetFieldValue(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

                roster.Initialize();
                ledger.RecordIncome("seed", 10);
                playerStats.SetPlayerHeroId("HERO_A");
                save.Initialize(ledger, roster, playerStats);

                SleepSequence.Begin();

                const int maxTicks = 4000;
                for (int i = 0; i < maxTicks; i++)
                {
                    if (SleepSaveOrdering.Steps.Contains(SleepSaveOrdering.MilestoneAfterWakeFadeOut))
                    {
                        break;
                    }

                    if (SleepSaveOrdering.Steps.Contains(SleepSaveOrdering.MilestoneAfterAdvanceDay) &&
                        !SleepSaveOrdering.Steps.Contains(SleepSaveOrdering.MilestoneBeforeMainSaveGame))
                    {
                        DailySummaryPanel[] summaries = Object.FindObjectsByType<DailySummaryPanel>(
                            FindObjectsInactive.Include,
                            FindObjectsSortMode.None);
                        for (int s = 0; s < summaries.Length; s++)
                        {
                            if (summaries[s] != null && summaries[s].gameObject.activeSelf)
                            {
                                summaries[s].Hide();
                            }
                        }
                    }

                    EditorApplication.QueuePlayerLoopUpdate();
                    yield return null;
                }

                Assert.IsTrue(
                    SleepSaveOrdering.Steps.Contains(SleepSaveOrdering.MilestoneAfterWakeFadeOut),
                    "SleepSequence should complete wake fade; steps=" + string.Join(",", SleepSaveOrdering.Steps));

                int iAdvance = SleepSaveOrdering.Steps.IndexOf(SleepSaveOrdering.MilestoneAfterAdvanceDay);
                int iBeforeSave = SleepSaveOrdering.Steps.IndexOf(SleepSaveOrdering.MilestoneBeforeMainSaveGame);
                int iAfterSave = SleepSaveOrdering.Steps.IndexOf(SleepSaveOrdering.MilestoneAfterMainSaveGame);
                int iBeforeWake = SleepSaveOrdering.Steps.IndexOf(SleepSaveOrdering.MilestoneBeforeWakeFadeOut);
                int iAfterWake = SleepSaveOrdering.Steps.IndexOf(SleepSaveOrdering.MilestoneAfterWakeFadeOut);

                Assert.GreaterOrEqual(iAdvance, 0);
                Assert.Greater(iBeforeSave, iAdvance, "Main save capture must run after day advance.");
                Assert.Greater(iAfterSave, iBeforeSave, "SaveGame must complete after capture begins.");
                Assert.Greater(iBeforeWake, iAfterSave, "Wake fade must start after main save completes.");
                Assert.Greater(iAfterWake, iBeforeWake, "Wake fade must finish after it starts.");

                PurgeSleepSequenceInstances();
                Object.DestroyImmediate(hero);
                Object.DestroyImmediate(dailyGo);
                Object.DestroyImmediate(ledgerGo);
                Object.DestroyImmediate(rosterGo);
                Object.DestroyImmediate(playerGo);
                Object.DestroyImmediate(saveGo);
            }
            finally
            {
                SleepSequence.FadeDurationScaleForTests = prevFadeScale;
            }
        }

        [UnityTest]
        public IEnumerator SleepPanel_MainSaveRunsBeforePanelClose()
        {
            var panelGo = new GameObject("SleepPanelHost");
            var panel = panelGo.AddComponent<SleepPanel>();
            var imgGo = new GameObject("Fade", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            imgGo.transform.SetParent(panelGo.transform, false);
            var fade = imgGo.GetComponent<UnityEngine.UI.Image>();
            fade.color = new Color(0f, 0f, 0f, 0f);

            var dailyGo = new GameObject("Daily");
            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            daily.Initialize();

            var ledgerGo = new GameObject("Ledger");
            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            ledger.Initialize();

            var rosterGo = new GameObject("Roster");
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var playerGo = new GameObject("Player");
            var playerStats = playerGo.AddComponent<PlayerStats>();
            var saveGo = new GameObject("Save");
            var save = saveGo.AddComponent<SaveSystem>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetFieldValue(hero, "heroId", "HERO_A");
            SetFieldValue(hero, "grade", HeroGrade.C);
            SetFieldValue(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            roster.Initialize();
            ledger.RecordIncome("seed", 10);
            playerStats.SetPlayerHeroId("HERO_A");
            save.Initialize(ledger, roster, playerStats);

            SetFieldValue(panel, "dailyCycleSystem", daily);
            SetFieldValue(panel, "playerStats", playerStats);
            SetFieldValue(panel, "fatigueSystem", null);
            SetFieldValue(panel, "saveSystem", save);
            SetFieldValue(panel, "dailySummaryPanelController", null);
            SetFieldValue(panel, "fadeOverlay", fade);
            SetFieldValue(panel, "fadeDurationSeconds", 0.02f);
            SetFieldValue(panel, "fadeHoldSeconds", 0.02f);

            panel.gameObject.SetActive(true);
            MethodInfo routine = typeof(SleepPanel).GetMethod(
                "SleepSequenceRoutine",
                BindingFlags.Instance | BindingFlags.NonPublic);
            IEnumerator sleepEnum = (IEnumerator)routine.Invoke(panel, null);
            panel.StartCoroutine(sleepEnum);

            for (int i = 0; i < 4000; i++)
            {
                if (SleepSaveOrdering.Steps.Contains(SleepSaveOrdering.PanelMilestoneAfterPanelClosed))
                {
                    break;
                }

                EditorApplication.QueuePlayerLoopUpdate();
                yield return null;
            }

            int iSave = SleepSaveOrdering.Steps.IndexOf(SleepSaveOrdering.PanelMilestoneAfterMainSaveGame);
            int iClose = SleepSaveOrdering.Steps.IndexOf(SleepSaveOrdering.PanelMilestoneAfterPanelClosed);
            Assert.IsTrue(SleepSaveOrdering.Steps.Contains(SleepSaveOrdering.PanelMilestoneAfterPanelClosed));
            Assert.GreaterOrEqual(iSave, 0);
            Assert.Greater(iClose, iSave);

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(panelGo);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(saveGo);
        }

        private static void PurgeSleepSequenceInstances()
        {
            SleepSequence[] found = Object.FindObjectsByType<SleepSequence>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                if (found[i] != null && found[i].gameObject != null)
                {
                    Object.DestroyImmediate(found[i].gameObject);
                }
            }
        }

        private static void SetFieldValue(Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(
                fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }

        private static WeatherSystem GetWiredWeather(DailyCycleSystem cycle)
        {
            FieldInfo field = typeof(DailyCycleSystem).GetField(
                "weatherSystem",
                BindingFlags.Instance | BindingFlags.NonPublic);
            return (WeatherSystem)field.GetValue(cycle);
        }
    }
}
