using System.IO;
using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// New Game must not inherit the last run's progress (owner decision 2026-12-05, option A).
    ///
    /// <para>The owner started a brand new game and it opened on Merchant Lv.6 with 945 exp and a hero
    /// bag already full. PrepareNewGame builds a fresh GameSaveFile, but every subsystem that keeps
    /// its own PlayerPrefs is outside that file: ApplySaveFile writes three such keys and only when
    /// they are non-empty, so "empty" read as "leave it alone" rather than "clear it".</para>
    ///
    /// <para>Deleting the stored copy is half the job. The merchant and hero hosts load theirs during
    /// startup, before the title screen exists, so these tests check the live systems too.</para>
    /// </summary>
    public sealed class NewGameProfileResetV9Tests
    {
        private const string BridgePath = "Assets/Scripts/UI/OnboardingEntrySaveSlotBridge.cs";

        /// <summary>
        /// NPCRelationshipSaveBridge keeps its key private, and this copy exists only so SetUp can
        /// put the owner's real relationship save back. TheBackedUpMarriageKey_IsStillTheBridgesKey
        /// pins the two together: if the bridge renames its key, that test fails rather than this
        /// fixture quietly backing up the wrong one and leaving the real save deleted.
        /// </summary>
        private const string NpcRelationshipKey = "FantasyMerchant.NPCRelationshipSave.v1";

        private static readonly string[] ProfileKeys =
        {
            MerchantProgressionSaveBridge.PlayerPrefsKey,
            HeroInventorySaveBridge.PlayerPrefsKey,
            HeroProgressionSaveBridge.PlayerPrefsKey,
            NpcRelationshipKey,
            SkillProgressionSaveBridge.PlayerPrefsKey,
            EquipmentUpgradeSaveBridge.PlayerPrefsKey,
            EquipmentDurabilitySaveBridge.PlayerPrefsKey
        };

        private string[] backup;
        private GameObject merchantGo, heroExpGo, heroUnlockGo, heroBagGo, skillGo, gearGo;

        [SetUp]
        public void SetUp()
        {
            // These are the player's real keys in the editor's own registry, so put them back after.
            backup = new string[ProfileKeys.Length];
            for (int i = 0; i < ProfileKeys.Length; i++)
            {
                backup[i] = PlayerPrefs.HasKey(ProfileKeys[i])
                    ? PlayerPrefs.GetString(ProfileKeys[i], string.Empty)
                    : null;
            }
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < ProfileKeys.Length; i++)
            {
                if (backup[i] == null)
                {
                    PlayerPrefs.DeleteKey(ProfileKeys[i]);
                }
                else
                {
                    PlayerPrefs.SetString(ProfileKeys[i], backup[i]);
                }
            }

            PlayerPrefs.Save();

            MerchantProgressionSystem.ClearInstanceForTests();
            HeroProgressionSystem.ClearInstanceForTests();
            HeroUnlockStateSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();
            SkillProgressionSystem.ClearInstanceForTests();
            EquipmentUpgradeTierStore.ClearForTests();
            EquipmentDurabilityStore.ClearForTests();
            EquipmentUpgradeCombatBonusBridge.ResetForTests();
            foreach (GameObject go in new[] { merchantGo, heroExpGo, heroUnlockGo, heroBagGo, skillGo, gearGo })
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }
        }

        [Test]
        public void AFreshProfile_DropsTheMerchantLevelCarriedOverFromTheLastRun()
        {
            MerchantProgressionSystem merchant = BuildLiveSystems();
            merchant.SetTotalExp(945, syncPlayerLevel: false);
            Assert.Greater(merchant.GetLevel(), 1, "Test setup failed to raise the merchant level.");

            ResetProfileScopedProgress();

            Assert.AreEqual(0, merchant.GetTotalExp(), "Merchant exp survived New Game.");
            Assert.AreEqual(1, merchant.GetLevel(), "Merchant level survived New Game.");
            Assert.IsFalse(
                PlayerPrefs.HasKey(MerchantProgressionSaveBridge.PlayerPrefsKey),
                "The stored merchant exp is still there, so the next launch picks it up again.");
        }

        [Test]
        public void AFreshProfile_DropsTheHeroLevelsCarriedOverFromTheLastRun()
        {
            BuildLiveSystems();
            HeroProgressionSystem.Instance.AddExp(HeroProgressionRules.MerchantHeroId, 5000);
            Assert.Greater(
                HeroProgressionSystem.Instance.GetLevel(HeroProgressionRules.MerchantHeroId),
                1,
                "Test setup failed to raise the hero level.");

            ResetProfileScopedProgress();

            Assert.AreEqual(
                1,
                HeroProgressionSystem.Instance.GetLevel(HeroProgressionRules.MerchantHeroId),
                "Hero level survived New Game - the building shop's hero gate reads this.");
            Assert.IsFalse(
                PlayerPrefs.HasKey(HeroProgressionSaveBridge.PlayerPrefsKey),
                "The stored hero progression is still there.");
        }

        [Test]
        public void AFreshProfile_ForgetsTheStoredHeroBag()
        {
            BuildLiveSystems();
            PlayerPrefs.SetString(HeroInventorySaveBridge.PlayerPrefsKey, "{\"rows\":[]}");
            PlayerPrefs.Save();

            ResetProfileScopedProgress();

            Assert.IsFalse(
                PlayerPrefs.HasKey(HeroInventorySaveBridge.PlayerPrefsKey),
                "The last run's hero bag is still stored; ApplySaveFile loads it straight back and the "
                + "new game starts with no room to buy a building.");
        }

        /// <summary>
        /// Playtest 2026-12-06: New Game, open the hero bag, and a Flower Feed bought in the
        /// previous run was still in slot 1. Deleting the key is not enough — the bag the player
        /// opens is the live HeroInventorySystem, which had never been told to let go.
        /// </summary>
        [Test]
        public void AFreshProfile_EmptiesTheBagTheGameIsActuallyShowing()
        {
            BuildLiveSystems();
            string heroId = HeroProgressionRules.MerchantHeroId;
            Assert.IsTrue(
                HeroInventorySystem.Instance.TryAddItem(heroId, "FlowerFeed", 1),
                "Test setup failed to put the previous run's feed in the bag.");

            ResetProfileScopedProgress();

            Assert.AreEqual(
                0,
                HeroInventorySystem.Instance.CountItem(heroId, "FlowerFeed"),
                "The last run's item is still in the bag the player opens on day 1.");
        }

        /// <summary>
        /// Same playtest: the day 1 conclusion read "Spouse gift: ChiliPepper x1" on a profile that
        /// had never married. married = true rode in on the relationship key, and MarriageSystem
        /// resolves its spouse from exactly that.
        /// </summary>
        [Test]
        public void AFreshProfile_ForgetsTheMarriageFromTheLastRun()
        {
            BuildLiveSystems();
            PlayerPrefs.SetString(NpcRelationshipKey, "{\"version\":1,\"states\":[]}");
            PlayerPrefs.Save();

            ResetProfileScopedProgress();

            Assert.IsFalse(
                PlayerPrefs.HasKey(NpcRelationshipKey),
                "The last run's relationships are still stored, so a fresh profile is still married "
                + "and collects a daily gift from a spouse the player never met.");
        }

        [Test]
        public void TheBackedUpMarriageKey_IsStillTheBridgesKey()
        {
            FieldInfo key = typeof(FantasyMerchant.NPC.NPCRelationshipSaveBridge).GetField(
                "PlayerPrefsKey",
                BindingFlags.Static | BindingFlags.NonPublic);
            Assert.IsNotNull(key, "NPCRelationshipSaveBridge.PlayerPrefsKey is gone.");
            Assert.AreEqual(
                NpcRelationshipKey,
                (string)key.GetValue(null),
                "The bridge renamed its key. This fixture backs up and restores the owner's real "
                + "relationship save by that name, so fix the copy above before the next run.");
        }

        [Test]
        public void AFreshProfile_StartsWithTheMerchantAsTheOnlyHero()
        {
            BuildLiveSystems();
            HeroUnlockStateSystem.Instance.UnlockHero("HR001");
            HeroUnlockStateSystem.Instance.SetActiveHero("HR001");

            ResetProfileScopedProgress();

            Assert.AreEqual(
                HeroProgressionRules.MerchantHeroId,
                HeroUnlockStateSystem.Instance.ActiveHeroId,
                "A new game still has the last run's hero selected.");
            Assert.IsFalse(
                HeroUnlockStateSystem.Instance.IsUnlocked("HR001"),
                "A new game still has the last run's heroes unlocked.");
        }

        [Test]
        public void AFreshProfile_ForgetsFarmingAndFishingSkill()
        {
            BuildLiveSystems();
            string heroId = HeroProgressionRules.MerchantHeroId;
            skillGo = new GameObject("__ProfileResetTest_Skills");
            SkillProgressionSystem skills = skillGo.AddComponent<SkillProgressionSystem>();
            skills.RegisterInstanceForEditModeTests();
            skills.AddFarmingExp(heroId, 5000);
            skills.AddFishingExp(heroId, 5000);
            SkillProgressionSaveBridge.CaptureAndSave();

            ResetProfileScopedProgress();

            Assert.AreEqual(0, skills.GetFarmingTotalExp(heroId), "Farming skill survived New Game.");
            Assert.AreEqual(0, skills.GetFishingTotalExp(heroId), "Fishing skill survived New Game.");
            Assert.IsFalse(PlayerPrefs.HasKey(SkillProgressionSaveBridge.PlayerPrefsKey),
                "The stored skill is still there, so the next launch picks it up again.");
        }

        /// <summary>
        /// The bonus of an upgraded weapon is added to the hero when the last run loads behind the title.
        /// Forgetting the upgrade without taking that back leaves a day 1 hero hitting like the old one.
        /// </summary>
        [Test]
        public void AFreshProfile_ForgetsUpgradesAndWear_AndTheAttackTheyGave()
        {
            const string Sword = "WP-MC04";
            BuildLiveSystems();
            gearGo = new GameObject("__ProfileResetTest_Gear");
            PlayerStats player = gearGo.AddComponent<PlayerStats>();
            Publish(typeof(PlayerStats), player);
            EquipmentSystem gear = gearGo.AddComponent<EquipmentSystem>();
            Publish(typeof(EquipmentSystem), gear);
            try
            {
                gear.ApplyPersistenceEquippedState(Sword, null);
                float withoutUpgrade = player.Attack;
                EquipmentUpgradeTierStore.SetTier(Sword, 3);
                EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();
                Assert.Greater(player.Attack, withoutUpgrade, "Test setup failed to give the upgrade's bonus.");
                EquipmentDurabilityStore.ApplyWear(Sword, 60);
                EquipmentUpgradeSaveBridge.CaptureAndSave();
                EquipmentDurabilitySaveBridge.CaptureAndSave();

                ResetProfileScopedProgress();

                Assert.AreEqual(0, EquipmentUpgradeTierStore.GetTier(Sword), "The upgrade survived New Game.");
                Assert.AreEqual(withoutUpgrade, player.Attack, 0.001f, "The upgrade is gone but its attack is not.");
                Assert.AreEqual(
                    EquipmentDurabilityRules.GetMaxDurability(Sword),
                    EquipmentDurabilityStore.GetCurrent(Sword),
                    "A new sword is already worn out.");
                Assert.IsFalse(PlayerPrefs.HasKey(EquipmentUpgradeSaveBridge.PlayerPrefsKey));
                Assert.IsFalse(PlayerPrefs.HasKey(EquipmentDurabilitySaveBridge.PlayerPrefsKey),
                    "ApplySaveFile loads whatever is still stored straight back.");
            }
            finally
            {
                Publish(typeof(PlayerStats), null);
                Publish(typeof(EquipmentSystem), null);
            }
        }

        [Test]
        public void NewGame_RunsTheReset_BeforeItAppliesTheFreshSaveFile()
        {
            string src = File.ReadAllText(BridgePath);
            int start = src.IndexOf("public static void PrepareNewGame", System.StringComparison.Ordinal);
            Assert.Greater(start, -1, $"PrepareNewGame is gone from {BridgePath}.");
            int end = src.IndexOf("ApplySaveFile(fresh)", start, System.StringComparison.Ordinal);
            Assert.Greater(end, start, "PrepareNewGame no longer applies a fresh save file.");

            StringAssert.Contains(
                "ResetProfileScopedProgress()",
                src.Substring(start, end - start),
                "New Game no longer clears the profile-scoped systems before applying the fresh file. "
                + "ApplySaveFile reloads the stored hero bag, so the order matters as much as the call.");
        }

        private static void ResetProfileScopedProgress()
        {
            MethodInfo reset = typeof(OnboardingEntrySaveSlotBridge).GetMethod(
                "ResetProfileScopedProgress",
                BindingFlags.Static | BindingFlags.NonPublic);
            Assert.IsNotNull(reset, "OnboardingEntrySaveSlotBridge.ResetProfileScopedProgress is gone.");
            reset.Invoke(null, null);
        }

        /// <summary>Awake does not run on AddComponent in edit mode, so publish the singletons by hand.</summary>
        private MerchantProgressionSystem BuildLiveSystems()
        {
            MerchantProgressionSystem.ClearInstanceForTests();
            HeroProgressionSystem.ClearInstanceForTests();
            HeroUnlockStateSystem.ClearInstanceForTests();
            HeroInventorySystem.ClearInstanceForTests();

            heroBagGo = new GameObject("__ProfileResetTest_HeroBag");
            heroBagGo.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();

            merchantGo = new GameObject("__ProfileResetTest_Merchant");
            MerchantProgressionSystem merchant = merchantGo.AddComponent<MerchantProgressionSystem>();
            merchant.RegisterInstanceForEditModeTests();

            heroExpGo = new GameObject("__ProfileResetTest_HeroExp");
            Publish(typeof(HeroProgressionSystem), heroExpGo.AddComponent<HeroProgressionSystem>());

            heroUnlockGo = new GameObject("__ProfileResetTest_HeroUnlock");
            HeroUnlockStateSystem unlock = heroUnlockGo.AddComponent<HeroUnlockStateSystem>();
            Publish(typeof(HeroUnlockStateSystem), unlock);
            unlock.ApplyDefaultNewGameState();

            return merchant;
        }

        private static void Publish(System.Type type, Object instance)
        {
            PropertyInfo prop = type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public);
            Assert.IsNotNull(prop, type.Name + ".Instance is gone.");
            prop.GetSetMethod(true).Invoke(null, new object[] { instance });
        }
    }
}
