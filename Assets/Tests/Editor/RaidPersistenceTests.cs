using FantasyMerchant.City;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class RaidPersistenceTests
    {
        [SetUp]
        public void SetUp()
        {
            PlayerPrefs.DeleteKey("FantasyMerchant.SaveFile");
            DestroyAllRootsWithComponent<SaveSystem>();
            DestroyAllRootsWithComponent<BossRaidManager>();
            ResetStaticSingletonProperty(typeof(LedgerSystem), "Instance");
            ResetStaticSingletonProperty(typeof(PlayerStats), "Instance");
            ResetStaticSingletonProperty(typeof(InventorySystem), "Instance");
            ResetStaticSingletonProperty(typeof(BuildingSystem), "Instance");
            ResetStaticSingletonProperty(typeof(AnimalFarmSystem), "Instance");
            WateringCanChargeRuntime.RefillToMax();
        }

        [TearDown]
        public void TearDown()
        {
            SetUp();
        }

        [Test]
        public void NoRaidActive_SaveCapture_ThenApply_NoRaidFlag_LeavesIdle()
        {
            var ledgerGo = new GameObject("ledger");
            var rosterGo = new GameObject("roster");
            var playerGo = new GameObject("player");
            var saveGo = new GameObject("save");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var playerStats = playerGo.AddComponent<PlayerStats>();
            var save = saveGo.AddComponent<SaveSystem>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetFieldValue(hero, "heroId", "HERO_A");
            SetFieldValue(hero, "grade", HeroGrade.C);
            SetFieldValue(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            ledger.Initialize();
            roster.Initialize();
            playerStats.SetPlayerHeroId("HERO_A");
            save.Initialize(ledger, roster, playerStats);

            GameSaveFile captured = save.CaptureCurrentState();
            Assert.IsFalse(captured.wasRaidActiveOnSave);
            Assert.DoesNotThrow(() => save.ApplySaveFile(captured));
            Assert.IsFalse(captured.wasRaidActiveOnSave);

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(saveGo);
        }

        [Test]
        public void RaidWarning_CaptureFlagsTrue_ApplyClearsToIdle()
        {
            var ledgerGo = new GameObject("ledger");
            var rosterGo = new GameObject("roster");
            var playerGo = new GameObject("player");
            var saveGo = new GameObject("save");
            var raidGo = new GameObject("raid");
            var cityGo = new GameObject("city");
            var timeGo = new GameObject("time");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var playerStats = playerGo.AddComponent<PlayerStats>();
            var save = saveGo.AddComponent<SaveSystem>();
            var raid = raidGo.AddComponent<BossRaidManager>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var time = timeGo.AddComponent<TimeSystem>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetFieldValue(hero, "heroId", "HERO_A");
            SetFieldValue(hero, "grade", HeroGrade.C);
            SetFieldValue(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            ledger.Initialize();
            city.Initialize(ledger);
            time.Initialize();
            roster.Initialize();
            playerStats.SetPlayerHeroId("HERO_A");
            save.Initialize(ledger, roster, playerStats);

            SetFieldValue(raid, "bossEventTableCsv", new TextAsset("BossID,RaidHour,WarningSeconds,GoldReward\nBOSS_A,7,60,120\n"));
            SetFieldValue(raid, "timeSystem", time);
            SetFieldValue(raid, "phase3Only", false);
            raid.Initialize(ledger, city);
            InvokePrivate(raid, "ActivateRaidSchedule");
            time.AdvanceHour();

            Assert.AreEqual(BossRaidManager.RaidState.Warning, raid.State);

            GameSaveFile captured = save.CaptureCurrentState();
            Assert.IsTrue(captured.wasRaidActiveOnSave);

            save.ApplySaveFile(captured);
            Assert.IsFalse(captured.wasRaidActiveOnSave);
            Assert.AreEqual(BossRaidManager.RaidState.Idle, raid.State);

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(saveGo);
            Object.DestroyImmediate(raidGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(timeGo);
        }

        [Test]
        public void RaidActiveFlagOnLoad_AbortClearsWithoutRaidGold()
        {
            var ledgerGo = new GameObject("ledger");
            var rosterGo = new GameObject("roster");
            var playerGo = new GameObject("player");
            var saveGo = new GameObject("save");
            var raidGo = new GameObject("raid");
            var cityGo = new GameObject("city");
            var timeGo = new GameObject("time");

            var ledger = ledgerGo.AddComponent<LedgerSystem>();
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var playerStats = playerGo.AddComponent<PlayerStats>();
            var save = saveGo.AddComponent<SaveSystem>();
            var raid = raidGo.AddComponent<BossRaidManager>();
            var city = cityGo.AddComponent<CityBuildingSystem>();
            var time = timeGo.AddComponent<TimeSystem>();

            var hero = ScriptableObject.CreateInstance<HeroData>();
            SetFieldValue(hero, "heroId", "HERO_A");
            SetFieldValue(hero, "grade", HeroGrade.C);
            SetFieldValue(roster, "starterHeroes", new System.Collections.Generic.List<HeroData> { hero });

            ledger.Initialize();
            ledger.RecordIncome("seed", 200);
            city.Initialize(ledger);
            time.Initialize();
            roster.Initialize();
            playerStats.SetPlayerHeroId("HERO_A");
            save.Initialize(ledger, roster, playerStats);

            SetFieldValue(raid, "bossEventTableCsv", new TextAsset("BossID,RaidHour,WarningSeconds,GoldReward\nBOSS_A,7,60,500\n"));
            SetFieldValue(raid, "timeSystem", time);
            SetFieldValue(raid, "phase3Only", false);
            raid.Initialize(ledger, city);

            SetRaidStateActiveWithWave(raid, goldReward: 500);

            var file = new GameSaveFile
            {
                saveDataVersion = 1,
                gold = 200,
                playerHeroId = "HERO_A",
                wasRaidActiveOnSave = true
            };

            save.ApplySaveFile(file);
            Assert.IsFalse(file.wasRaidActiveOnSave);
            Assert.AreEqual(BossRaidManager.RaidState.Idle, raid.State);
            Assert.AreEqual(200, ledger.Gold);

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(saveGo);
            Object.DestroyImmediate(raidGo);
            Object.DestroyImmediate(cityGo);
            Object.DestroyImmediate(timeGo);
        }

        private static void SetRaidStateActiveWithWave(BossRaidManager raid, int goldReward)
        {
            PropertyInfo stateProp = typeof(BossRaidManager).GetProperty("State", BindingFlags.Public | BindingFlags.Instance);
            stateProp.GetSetMethod(true).Invoke(raid, new object[] { BossRaidManager.RaidState.Active });
            FieldInfo waveField = typeof(BossRaidManager).GetField("activeWave", BindingFlags.NonPublic | BindingFlags.Instance);
            waveField.SetValue(raid, new BossRaidManager.RaidWaveConfig { bossId = "BOSS_TEST", goldReward = goldReward });
        }

        private static void InvokePrivate(object target, string methodName)
        {
            MethodInfo method = target.GetType().GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Instance);
            method.Invoke(target, null);
        }

        private static void DestroyAllRootsWithComponent<T>() where T : Component
        {
            T[] found = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                T c = found[i];
                if (c != null && c.gameObject != null)
                {
                    Object.DestroyImmediate(c.gameObject);
                }
            }
        }

        private static void SetFieldValue(Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }

        private static void ResetStaticSingletonProperty(System.Type type, string propertyName)
        {
            PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { null });
        }
    }
}
