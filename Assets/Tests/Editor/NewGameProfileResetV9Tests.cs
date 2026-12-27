using System.Collections.Generic;
using System.IO;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.Utilities;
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
            EquipmentDurabilitySaveBridge.PlayerPrefsKey,
            HouseTierSaveBridge.PlayerPrefsKey,
            HouseDecorationSaveBridge.PlayerPrefsKey,
            HouseCorgiRules.PlayerPrefsKey,
            ZincraeFriendshipSaveBridge.PlayerPrefsKey,
            ZincraeNightMarketVisitSaveBridge.PlayerPrefsKey,
            HeroSwapCooldownBridge.PlayerPrefsKey,
            FantasyMerchant.Combat.Dungeon.DungeonChestSaveBridge.PlayerPrefsKey,
            GameClockSaveBridge.PlayerPrefsKey,
            PlayerPositionSaveBridge.PlayerPrefsKey,
            PlayerPositionBarnNavPersistBridge.PlayerPrefsKey,
            UtilityPlacedBuildingSaveBridge.PlayerPrefsKey,
            PrivateKey(typeof(HeartEventSystem), "PlayerPrefsKey"),
            PrivateKey(typeof(MerchantExpMilestoneStore), "BuyKey"),
            PrivateKey(typeof(MerchantExpMilestoneStore), "PlaceKey"),
            "FantasyMerchant.SaveFile.Unreadable",
            PrivateKey(typeof(OnboardingEntrySaveSlotBridge), "MainSaveKey"),
            PrivateKey(typeof(OnboardingEntrySaveSlotBridge), "OldSlotKey"),
            PrivateKey(typeof(OnboardingEntrySaveSlotBridge), "ActiveSlotKey"),
            PrivateKey(typeof(OnboardingEntrySaveSlotBridge), "PendingProfileKey"),
            PrivateKey(typeof(HeroFiveSlotEquipmentStore), "PrefsPrefix") + "HR000",
            PrivateKey(typeof(HeroFiveSlotEquipmentStore), "PrefsPrefix") + "HR003"
        };

        private static string PrivateKey(System.Type owner, string field)
        {
            return (string)owner.GetField(field, BindingFlags.Static | BindingFlags.NonPublic).GetRawConstantValue();
        }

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
            HeroFiveSlotEquipmentStore.ClearForTests();
            HeroSwapCooldownBridge.LoadFromPrefs();
            ZincraeFriendshipSystem.ClearInstanceForTests();
            foreach (GameObject go in new[] { merchantGo, heroExpGo, heroUnlockGo, heroBagGo, skillGo, gearGo })
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void InterruptedNewGame_OnlyRollsBackBeforeFirstSave(bool committed)
        {
            const string main = "FantasyMerchant.SaveFile";
            const string old = main + ".OldSlot";
            const string pending = "FantasyMerchant.PendingNewProfile.v1";
            string[] keys = { HeroInventorySaveBridge.PlayerPrefsKey, MerchantProgressionSaveBridge.PlayerPrefsKey,
                HeroProgressionSaveBridge.PlayerPrefsKey, SkillProgressionSaveBridge.PlayerPrefsKey, NpcRelationshipKey };
            string prior = JsonUtility.ToJson(new GameSaveFile { gold = 711 });
            PlayerPrefs.SetString(old, prior);
            PlayerPrefs.DeleteKey(main);
            foreach (var key in keys) PlayerPrefs.SetString(key, "ก่อนเริ่มเกม");
            PlayerPrefs.DeleteKey(HouseTierSaveBridge.PlayerPrefsKey);
            var flags = BindingFlags.NonPublic | BindingFlags.Static;
            typeof(OnboardingEntrySaveSlotBridge).GetMethod("BackUpProfile", flags).Invoke(null, null);
            foreach (var key in keys) PlayerPrefs.SetString(key, "new");
            PlayerPrefs.SetString(HouseTierSaveBridge.PlayerPrefsKey, "new");
            string saved = JsonUtility.ToJson(new GameSaveFile { gold = 123 });
            if (committed) PlayerPrefs.SetString(main, saved);
            typeof(OnboardingEntrySaveSlotBridge).GetMethod("RecoverInterruptedNewGame", flags).Invoke(null, null);
            foreach (var key in keys) Assert.AreEqual(committed ? "new" : "ก่อนเริ่มเกม", PlayerPrefs.GetString(key));
            Assert.AreEqual(committed, PlayerPrefs.HasKey(HouseTierSaveBridge.PlayerPrefsKey));
            Assert.AreEqual(committed ? saved : prior, PlayerPrefs.GetString(main));
            Assert.IsFalse(PlayerPrefs.HasKey(pending));
        }

        [Test]
        public void StartupRecoversOnlyReadableCommittedRecords()
        {
            const string main = "FantasyMerchant.SaveFile", old = main + ".OldSlot";
            PlayerPrefs.DeleteKey("FantasyMerchant.PendingNewProfile.v1");
            PlayerPrefs.SetString(main + ".ActiveSlot", "old");
            string good = JsonUtility.ToJson(new GameSaveFile { gold = 234 });
            var restore = typeof(OnboardingEntrySaveSlotBridge).GetMethod("RestoreActiveSlotIntoMainBeforeBootstrap", BindingFlags.NonPublic | BindingFlags.Static);
            PlayerPrefs.SetString(main, good);
            PlayerPrefs.SetString(old, "{");
            restore.Invoke(null, null);
            Assert.AreEqual(good, PlayerPrefs.GetString(main));
            PlayerPrefs.SetString(main, "{");
            restore.Invoke(null, null);
            Assert.AreEqual(good, PlayerPrefs.GetString(main));
            PlayerPrefs.SetString(main, "{}");
            PlayerPrefs.SetString(old, "{");
            restore.Invoke(null, null);
            Assert.IsFalse(PlayerPrefs.HasKey(main));
            Assert.AreEqual("{}", PlayerPrefs.GetString(main + ".Unreadable"));
            Assert.IsTrue(SaveSystemSavePayloadParseRules.HasSaveKey());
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
        /// <summary>Found 2026-12-20: three Steel Swords of the last run were still in the home wardrobe on day 1.</summary>
        [Test]
        public void AFreshProfile_EmptiesTheHomeWardrobe()
        {
            BuildLiveSystems();
            gearGo = new GameObject("__ProfileResetTest_Wardrobe");
            WardrobeSystem wardrobe = gearGo.AddComponent<WardrobeSystem>();
            wardrobe.RegisterInstanceForEditModeTests();
            try
            {
                Assert.IsTrue(wardrobe.TryDeposit("SteelSword", 3), "Test setup failed to fill the wardrobe.");

                ResetProfileScopedProgress();

                foreach (HeroItemSlot slot in wardrobe.GetSlotsReadOnly())
                {
                    Assert.IsTrue(slot.IsEmpty, "The last run's " + slot.itemId + " is still in the wardrobe.");
                }
            }
            finally
            {
                WardrobeSystem.ClearInstanceForTests();
            }
        }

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
        public void AFreshProfile_FindsEveryDungeonChestClosed()
        {
            FantasyMerchant.Combat.Dungeon.DungeonChestSaveBridge.MarkOpened(0, 3, 0);

            ResetProfileScopedProgress();

            Assert.IsFalse(FantasyMerchant.Combat.Dungeon.DungeonChestSaveBridge.IsOpened(0, 3, 0),
                "The last run emptied this chest on the same day of its own calendar.");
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
                float bareHands = player.Attack;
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
                Assert.IsTrue(string.IsNullOrEmpty(gear.EquippedWeaponId), "Day 1 begins with the old sword in hand.");
                Assert.AreEqual(bareHands, player.Attack, 0.001f, "The sword and its upgrade are gone but their attack is not.");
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

        /// <summary>Owner decision 2026-12-19: New Game starts over completely, not only the hero.</summary>
        [Test]
        public void AFreshProfile_ForgetsTheHouse_ZincraeAndEverythingElseKeptOnItsOwn()
        {
            BuildLiveSystems();
            gearGo = new GameObject("__ProfileResetTest_World");
            HouseTierSystem house = gearGo.AddComponent<HouseTierSystem>();
            HouseDecorationSystem furniture = gearGo.AddComponent<HouseDecorationSystem>();
            ZincraeFriendshipSystem zincrae = gearGo.AddComponent<ZincraeFriendshipSystem>();
            zincrae.RegisterInstanceForEditModeTests();
            HeartEventSystem hearts = gearGo.AddComponent<HeartEventSystem>();
            var seen = (Dictionary<string, HashSet<int>>)typeof(HeartEventSystem)
                .GetField("triggeredByNpc", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(hearts);
            GameClock clock = gearGo.AddComponent<GameClock>();
            TimeSystem time = gearGo.AddComponent<TimeSystem>();

            house.SetTierSilent(3);
            furniture.AddToVirtualInventory("FLOOR_01", 2);
            Assert.AreEqual(2, furniture.GetVirtualCount("FLOOR_01"), "Test setup failed to own furniture.");
            zincrae.ApplySavedState(7, true, true);
            seen["puri"] = new HashSet<int> { 2, 4 };
            HeroFiveSlotEquipmentStore.SetEquipped("HR000", EquipmentFiveSlotKind.RingLeft, "RG-MC01");
            HeroFiveSlotEquipmentStore.SetEquipped("HR003", EquipmentFiveSlotKind.Head, "HEAD");
            MerchantExpMilestoneStore.TryMarkFirstBuy("EC003");
            HeroSwapCooldownBridge.StartCooldown(3000);
            clock.SetTime(16, 30, 9, 2, 1);
            time.SetHourSilently(16);
            foreach (string key in new[] { HouseTierSaveBridge.PlayerPrefsKey, HouseDecorationSaveBridge.PlayerPrefsKey, GameClockSaveBridge.PlayerPrefsKey, PlayerPositionSaveBridge.PlayerPrefsKey, HouseCorgiRules.PlayerPrefsKey })
            {
                PlayerPrefs.SetString(key, "{}");
            }

            ResetProfileScopedProgress();

            Assert.AreEqual(1, house.CurrentTier, "House");
            Assert.AreEqual(0, furniture.GetVirtualCount("FLOOR_01"), "Furniture");
            Assert.AreEqual(0, zincrae.CurrentHearts, "Zincrae");
            Assert.IsFalse(zincrae.ZincraeFriendshipFull, "Zincrae's friendship");
            Assert.AreEqual(0, seen.Count, "Heart events already seen would never play again.");
            Assert.IsNull(HeroFiveSlotEquipmentStore.GetEquipped("HR000", EquipmentFiveSlotKind.RingLeft), "Ring");
            Assert.IsNull(HeroFiveSlotEquipmentStore.GetEquipped("HR003", EquipmentFiveSlotKind.Head), "A hero not yet unlocked");
            Assert.IsTrue(MerchantExpMilestoneStore.TryMarkFirstBuy("EC003"), "The first building bought gives no exp.");
            Assert.IsFalse(HeroSwapCooldownBridge.IsCooldownActive(), "Swap timer");
            Assert.AreEqual(6, clock.Hour, "The first morning starts in the afternoon.");
            Assert.AreEqual(6, time.CurrentHour);
            Assert.AreEqual(1, clock.Day);
            foreach (string key in new[] { HouseTierSaveBridge.PlayerPrefsKey, HouseDecorationSaveBridge.PlayerPrefsKey, GameClockSaveBridge.PlayerPrefsKey, PlayerPositionSaveBridge.PlayerPrefsKey, HouseCorgiRules.PlayerPrefsKey })
            {
                Assert.IsFalse(PlayerPrefs.HasKey(key), key + " is still stored, so the next launch picks it up again.");
            }
        }

        /// <summary>
        /// Several loaders read "nothing in the file" as "leave it alone", which is right for an old save
        /// and wrong for New Game. Rather than name each one, this plays New Game before and after an
        /// earlier run and expects the same save both times, so a field added later is covered as well.
        /// </summary>
        [Test]
        public void NewGameAfterAnEarlierRun_SavesTheSameAsTheVeryFirstNewGame()
        {
            BuildLiveSystems();
            gearGo = new GameObject("__ProfileResetTest_Save");
            LedgerSystem ledger = gearGo.AddComponent<LedgerSystem>();
            ledger.Initialize();
            DailyCycleSystem daily = gearGo.AddComponent<DailyCycleSystem>();
            daily.Initialize();
            PlayerStats player = gearGo.AddComponent<PlayerStats>();
            Publish(typeof(PlayerStats), player);
            HeroRosterSystem roster = gearGo.AddComponent<HeroRosterSystem>();
            roster.Initialize();
            CityBuildingSystem city = gearGo.AddComponent<CityBuildingSystem>();
            city.Initialize(ledger, null);
            BossHeartManager hearts = gearGo.AddComponent<BossHeartManager>();
            SaveSystem save = gearGo.AddComponent<SaveSystem>();
            save.Initialize(ledger, roster, player);
            try
            {
                OnboardingEntrySaveSlotBridge.PrepareNewGame(save);
                string first = Snapshot(save);
                float attack = player.Attack;

                save.ApplySaveFile(new GameSaveFile
                {
                    saveDataVersion = 1,
                    gold = 44444,
                    totalGameDaysElapsed = 29,
                    playerHeroId = "HERO_FALLBACK",
                    heroRosterSnapshots = new[] { new HeroRosterSnapshot { heroId = "HERO_FALLBACK", heroGrade = 3, level = 20, specialization = 1 } },
                    heroNextAllowedSwitchDay = 35,
                    hasCityBuildingState = true,
                    cityBuildingStates = new[] { new CityBuildingStateSnapshot { buildingId = "CB001", tier = 3 } },
                    apeSabotageLastDayIndex = 28,
                    hasBossHeartState = true,
                    bossHeartPityBossIds = new[] { "BOSS_T1" },
                    bossHeartPityCounts = new[] { 4 },
                    bossHeartFirstGranted = true,
                    bossHeartFirstBoostPercent = 30
                });
                Assert.AreNotEqual(first, Snapshot(save), "Test setup failed to play an earlier run.");
                Assert.Greater(player.Attack, attack, "Test setup failed to give the first heart's boost.");

                OnboardingEntrySaveSlotBridge.PrepareNewGame(save);

                Assert.AreEqual(first, Snapshot(save));
                Assert.AreEqual(attack, player.Attack, 0.001f, "The first heart's +30% attack came along.");
            }
            finally
            {
                Publish(typeof(PlayerStats), null);
            }
        }

        private static string Snapshot(SaveSystem save)
        {
            GameSaveFile file = save.CaptureCurrentState();
            file.savedAtUnixSeconds = 0;
            file.currentWeather = 0; // rolled, not carried
            return JsonUtility.ToJson(file, true);
        }

        /// <summary>
        /// Utility buildings go back up from a key of their own on the next visit to the city, so a new game
        /// had the last run's power station standing there, free - and its service already switched on.
        /// </summary>
        [Test]
        public void AFreshProfile_HasNoPowerOrWaterFromTheLastRun()
        {
            BuildLiveSystems();
            UtilitiesManager utilities = UtilitiesManager.GetOrCreateForTests();
            try
            {
                utilities.GetServiceByBuildingCode("UT001").SetTierForTesting(2);
                UtilityUbServicesRuntimeBridge.GetService("UT003").SetTierForTesting(1);
                PlayerPrefs.SetString(UtilityPlacedBuildingSaveBridge.PlayerPrefsKey, "{}");

                ResetProfileScopedProgress();

                Assert.AreEqual(0, utilities.GetServiceByBuildingCode("UT001").Tier, "Power is on without a power station.");
                Assert.AreEqual(0, UtilityUbServicesRuntimeBridge.GetService("UT003").Tier, "Water");
                Assert.IsFalse(PlayerPrefs.HasKey(UtilityPlacedBuildingSaveBridge.PlayerPrefsKey),
                    "The city puts the old power station back up.");
            }
            finally
            {
                // Left behind, it closes the night market and raises utility alerts in the tests that follow.
                Object.DestroyImmediate(utilities.gameObject);
                UtilityUbServicesRuntimeBridge.ResetForTests();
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
