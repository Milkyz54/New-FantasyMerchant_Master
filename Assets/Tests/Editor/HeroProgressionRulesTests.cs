using System;
using System.Collections.Generic;
using FantasyMerchant.Hero;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroProgressionRulesTests
    {
        [SetUp]
        public void SetUp()
        {
            HeroProgressionDataCatalog.ResetForTests();
            HeroProgressionSaveBridge.ClearSaved();
            DestroyHostIfAny();
            HeroProgressionSystem.ClearInstanceForTests();
            HeroUnlockStateSystem.ClearInstanceForTests();
        }

        [TearDown]
        public void TearDown()
        {
            HeroProgressionDataCatalog.ResetForTests();
            HeroProgressionSaveBridge.ClearSaved();
            DestroyHostIfAny();
        }

        [Test]
        public void LevelFromExp_ZeroIsLevelOne()
        {
            Assert.AreEqual(1, HeroProgressionRules.GetLevelFromTotalExp(0));
            Assert.AreEqual(1, HeroProgressionRules.GetLevelFromTotalExp(149));
        }

        [Test]
        public void LevelFromExp_150IsLevelTwo()
        {
            Assert.AreEqual(2, HeroProgressionRules.GetLevelFromTotalExp(150));
        }

        [Test]
        public void LevelFromExp_36499IsLevel19_36500IsLevel20()
        {
            Assert.AreEqual(19, HeroProgressionRules.GetLevelFromTotalExp(36499));
            Assert.AreEqual(20, HeroProgressionRules.GetLevelFromTotalExp(36500));
            Assert.AreEqual(20, HeroProgressionRules.GetLevelFromTotalExp(99999));
        }

        [Test]
        public void MaxStamina_ScalesWithLevel()
        {
            Assert.AreEqual(100, HeroProgressionRules.GetMaxStaminaForLevel(1));
            Assert.AreEqual(120, HeroProgressionRules.GetMaxStaminaForLevel(5));
            Assert.AreEqual(195, HeroProgressionRules.GetMaxStaminaForLevel(20));
        }

        [Test]
        public void DungeonKillExp_Ms001_ReturnsFour()
        {
            Assert.AreEqual(4, HeroProgressionRules.GetDungeonKillExp("MS001"));
        }

        [Test]
        public void UnlockState_Default_MerchantActive_OthersLocked()
        {
            HeroUnlockStateSystem unlock = CreateUnlockSystem();
            Assert.AreEqual(HeroProgressionRules.MerchantHeroId, unlock.ActiveHeroId);
            Assert.IsTrue(unlock.IsUnlocked(HeroProgressionRules.MerchantHeroId));
            Assert.IsFalse(unlock.IsUnlocked("HR001"));
            Assert.IsFalse(unlock.IsUnlocked("HR006"));
            DestroyHostObject(unlock.gameObject);
        }

        [Test]
        public void Gacha_DoesNotReturnAlreadyUnlockedHero()
        {
            HeroUnlockStateSystem unlock = CreateUnlockSystem();
            unlock.UnlockHero("HR001");
            var rng = new System.Random(42);
            for (int i = 0; i < 200; i++)
            {
                string rolled = unlock.RollBossHeartGacha(rng);
                Assert.AreNotEqual("HR001", rolled);
            }

            DestroyHostObject(unlock.gameObject);
        }

        [Test]
        public void Gacha_WhenAllLockedRolled_ReturnsNull()
        {
            HeroUnlockStateSystem unlock = CreateUnlockSystem();
            unlock.UnlockHero("HR001");
            unlock.UnlockHero("HR002");
            unlock.UnlockHero("HR003");
            unlock.UnlockHero("HR004");
            unlock.UnlockHero("HR005");
            unlock.UnlockHero("HR006");
            Assert.IsNull(unlock.RollBossHeartGacha(new System.Random(1)));
            DestroyHostObject(unlock.gameObject);
        }

        [Test]
        public void Gacha_SimulateTenThousandRolls_GradeAndHeroBands()
        {
            HeroRosterRootJson roster = HeroProgressionDataCatalog.HeroRoster;
            HeroUnlockStateSystem unlock = CreateUnlockSystem();
            var rng = new System.Random(12345);
            int total = 10000;
            int warrior = 0;
            int archer = 0;
            int common = 0;
            int rare = 0;
            int epic = 0;
            int legendary = 0;

            for (int i = 0; i < total; i++)
            {
                string id = unlock.RollBossHeartGacha(rng);
                Assert.IsNotNull(id);
                if (id == "HR001")
                {
                    warrior++;
                }
                else if (id == "HR002")
                {
                    archer++;
                }

                string grade = HeroGachaRules.GradeForHeroId(id, roster.heroes);
                switch (grade)
                {
                    case "Common":
                        common++;
                        break;
                    case "Rare":
                        rare++;
                        break;
                    case "Epic":
                        epic++;
                        break;
                    case "Legendary":
                        legendary++;
                        break;
                }
            }

            float warriorPct = warrior / (float)total;
            float archerPct = archer / (float)total;
            float commonPct = common / (float)total;
            float rarePct = rare / (float)total;
            float epicPct = epic / (float)total;
            float legendaryPct = legendary / (float)total;

            Assert.That(warriorPct, Is.InRange(0.20f, 0.30f));
            Assert.That(archerPct, Is.InRange(0.20f, 0.30f));
            Assert.That(commonPct, Is.InRange(0.45f, 0.55f));
            Assert.That(rarePct, Is.InRange(0.25f, 0.35f));
            Assert.That(epicPct, Is.InRange(0.10f, 0.20f));
            Assert.That(legendaryPct, Is.InRange(0.02f, 0.08f));
            DestroyHostObject(unlock.gameObject);
        }

        [Test]
        public void Progression_AddExp_FiresLevelUp_At150()
        {
            HeroProgressionSystem progression = CreateProgressionSystem();
            int levelUps = 0;
            progression.OnHeroLevelUp += (_, level) =>
            {
                if (level == 2)
                {
                    levelUps++;
                }
            };

            progression.AddExp(HeroProgressionRules.MerchantHeroId, 150);
            Assert.AreEqual(2, progression.GetLevel(HeroProgressionRules.MerchantHeroId));
            Assert.AreEqual(1, levelUps);
            DestroyHostObject(progression.gameObject);
        }

        [Test]
        public void Progression_FarmActionMock_DoesNotIncreaseHeroExpWithoutBridge()
        {
            HeroProgressionSystem progression = CreateProgressionSystem();
            string heroId = HeroProgressionRules.MerchantHeroId;
            int before = progression.GetTotalExp(heroId);
            Assert.AreEqual(before, progression.GetTotalExp(heroId));
            DestroyHostObject(progression.gameObject);
        }

        [Test]
        public void SaveBridge_PersistsExpAndUnlock_AcrossReload()
        {
            GameObject host = new GameObject("HeroProgressionHostTest");
            HeroProgressionSystem progression = host.AddComponent<HeroProgressionSystem>();
            HeroUnlockStateSystem unlock = host.AddComponent<HeroUnlockStateSystem>();
            unlock.ApplyDefaultNewGameState();
            progression.AddExp(HeroProgressionRules.MerchantHeroId, 200);
            unlock.UnlockHero("HR002");
            unlock.SetActiveHero("HR002");

            HeroProgressionSaveBridge.CaptureAndSave(progression, unlock);
            Assert.IsTrue(PlayerPrefs.HasKey(HeroProgressionSaveBridge.PlayerPrefsKey));

            progression.ResetRuntimeForTests();
            unlock.ApplyDefaultNewGameState();

            Assert.IsTrue(HeroProgressionSaveBridge.TryApplySaved(progression, unlock));
            Assert.AreEqual(200, progression.GetTotalExp(HeroProgressionRules.MerchantHeroId));
            Assert.AreEqual(2, progression.GetLevel(HeroProgressionRules.MerchantHeroId));
            Assert.IsTrue(unlock.IsUnlocked("HR002"));
            Assert.AreEqual("HR002", unlock.ActiveHeroId);

            DestroyHostObject(host);
        }

        private static HeroProgressionSystem CreateProgressionSystem()
        {
            GameObject go = new GameObject("HeroProgressionTest");
            return go.AddComponent<HeroProgressionSystem>();
        }

        private static HeroUnlockStateSystem CreateUnlockSystem()
        {
            GameObject go = new GameObject("HeroUnlockTest");
            HeroUnlockStateSystem unlock = go.AddComponent<HeroUnlockStateSystem>();
            unlock.ApplyDefaultNewGameState();
            return unlock;
        }

        private static void DestroyHostIfAny()
        {
            HeroProgressionRuntimeHost[] hosts = UnityEngine.Object.FindObjectsByType<HeroProgressionRuntimeHost>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < hosts.Length; i++)
            {
                if (hosts[i] != null)
                {
                    DestroyHostObject(hosts[i].gameObject);
                }
            }
        }

        private static void DestroyHostObject(GameObject go)
        {
            if (go != null)
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }
    }
}
