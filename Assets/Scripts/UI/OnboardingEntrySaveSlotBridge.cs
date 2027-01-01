using FantasyMerchant.Core;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-A-ENTRY — lightweight slot selector bridge without editing frozen SaveSystem/GameBootstrapper.</summary>
    public static class OnboardingEntrySaveSlotBridge
    {
        private const string MainSaveKey = "FantasyMerchant.SaveFile";
        private const string OldSlotKey = "FantasyMerchant.SaveFile.OldSlot";
        private const string ActiveSlotKey = "FantasyMerchant.SaveFile.ActiveSlot";
        private const string ActiveOld = "old";
        private const string ActiveNew = "new";

        private const string PendingProfileKey = "FantasyMerchant.PendingNewProfile.v1";
        private const string KeptProfileKey = "FantasyMerchant.SaveFile.Profile.v1";

        [System.Serializable]
        private sealed class PendingProfile
        {
            public string[] keys;
            public string[] values;
            public bool[] present;
            /// <summary>Which main save these belong to. Empty in the copy that New Game makes.</summary>
            public string of;
        }

        // Only the per-profile string keys cleared by ResetProfileScopedProgress. Never
        // snapshot unrelated PlayerPrefs (language, controls, display settings).
        private static System.Collections.Generic.List<string> ProfileKeys()
        {
            var keys = new System.Collections.Generic.List<string>
            {
                FantasyMerchant.Economy.MerchantProgressionSaveBridge.PlayerPrefsKey,
                FantasyMerchant.Inventory.HeroInventorySaveBridge.PlayerPrefsKey,
                FantasyMerchant.Hero.HeroProgressionSaveBridge.PlayerPrefsKey,
                FantasyMerchant.Hero.SkillProgressionSaveBridge.PlayerPrefsKey,
                FantasyMerchant.Equipment.EquipmentUpgradeSaveBridge.PlayerPrefsKey,
                FantasyMerchant.Equipment.EquipmentDurabilitySaveBridge.PlayerPrefsKey,
                FantasyMerchant.House.HouseTierSaveBridge.PlayerPrefsKey,
                FantasyMerchant.House.HouseDecorationSaveBridge.PlayerPrefsKey,
                FantasyMerchant.House.HouseCorgiRules.PlayerPrefsKey,
                FantasyMerchant.NPC.ZincraeFriendshipSaveBridge.PlayerPrefsKey,
                FantasyMerchant.NPC.ZincraeNightMarketVisitSaveBridge.PlayerPrefsKey,
                FantasyMerchant.Hero.HeroSwapCooldownBridge.PlayerPrefsKey,
                FantasyMerchant.Combat.Dungeon.DungeonChestSaveBridge.PlayerPrefsKey,
                FantasyMerchant.Utilities.UtilityPlacedBuildingSaveBridge.PlayerPrefsKey,
                GameClockSaveBridge.PlayerPrefsKey, PlayerPositionSaveBridge.PlayerPrefsKey,
                PlayerPositionBarnNavPersistBridge.PlayerPrefsKey,
                "FantasyMerchant.NPCRelationshipSave.v1", "FantasyMerchant.HeartEventSave.v1",
                "FantasyMerchant.MerchantExpMilestones.Buy.v1", "FantasyMerchant.MerchantExpMilestones.Place.v1",
                "fm.activeSeed", "fm.activeFarmTool", "fm.activeAnimalFeed"
            };
            foreach (var hero in FantasyMerchant.Hero.HeroProgressionDataCatalog.HeroRoster?.heroes
                     ?? new FantasyMerchant.Hero.HeroRosterEntryJson[0])
            {
                keys.Add("fm.hero5slot." + hero.id);
                keys.Add(FantasyMerchant.World.HeroOutfit.Key(hero.id));
            }
            return keys;
        }

        private static void BackUpProfile()
        {
            PlayerPrefs.SetString(PendingProfileKey, JsonUtility.ToJson(ProfileNow()));
            PlayerPrefs.Save();
        }

        private static PendingProfile ProfileNow()
        {
            var keys = ProfileKeys();
            var pending = new PendingProfile
            {
                keys = keys.ToArray(), values = new string[keys.Count], present = new bool[keys.Count]
            };
            for (int i = 0; i < keys.Count; i++)
            {
                pending.present[i] = PlayerPrefs.HasKey(keys[i]);
                pending.values[i] = PlayerPrefs.GetString(keys[i], string.Empty);
            }
            return pending;
        }

        /// <summary>
        /// Called after every main save that succeeded (plan 11.5: never open half of one state and half of another). Worn rings, furniture, hearts,
        /// experience and the like are written the moment they change, gold and the bag only with the main save. What they held at that save is kept
        /// beside it, so that the next start finds both halves of the same moment even if the window was simply closed.
        /// </summary>
        public static void KeepProfileWithSave()
        {
            try
            {
                // These two also write themselves when the game is closed, and that goes back to the save. What they know now has to be in it: an ending
                // gives hearts without telling anyone, and a blueprint is bought long before the next night.
                FantasyMerchant.NPC.NPCRelationshipSaveBridge.FlushRelationships();
                if (FantasyMerchant.Utilities.UtilitiesManager.Instance) FantasyMerchant.Utilities.UtilityPlacedBuildingSaveBridge.CaptureAndSave();
                PendingProfile kept = ProfileNow();
                kept.of = Seal(PlayerPrefs.GetString(MainSaveKey, string.Empty), kept);
                PlayerPrefs.SetString(KeptProfileKey, JsonUtility.ToJson(kept));
                PlayerPrefs.Save();
            }
            catch (PlayerPrefsException refused)
            {
                // The main save is written and good. The older copy beside it does not match it any more and will be passed over.
                Debug.LogWarning("[SaveSlot] The profile could not be kept beside the save: " + refused.Message);
            }
        }

        /// <summary>Whether these records are whole and were kept beside this very save.</summary>
        internal static bool BelongTogether(string save, string records)
        {
            try { return JsonUtility.FromJson<PendingProfile>(records) is { } kept && Whole(kept) && kept.of == Seal(save, kept); }
            catch (System.ArgumentException) { return false; }
        }

        // One mark for both questions: is the copy whole, and does it belong to this save?
        private static string Seal(string save, PendingProfile kept) =>
            Hash128.Compute(save + "\n" + string.Join("\n", kept.keys) + "\n" + string.Join("\n", kept.values)).ToString();

        // Before anything reads its own key. Saves older than this copy, and copies of another save, are left exactly as they are.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        private static void PutProfileBackBesideItsSave()
        {
            if (NewerGame.Waits || !PlayerPrefs.HasKey(KeptProfileKey)) return;
            string save = PlayerPrefs.GetString(MainSaveKey, string.Empty);
            if (!SaveSystemSavePayloadParseRules.TryParseRaw(save, out _)) save = PlayerPrefs.GetString(OldSlotKey, string.Empty);
            PendingProfile kept;
            try { kept = JsonUtility.FromJson<PendingProfile>(PlayerPrefs.GetString(KeptProfileKey)); }
            catch (System.ArgumentException) { return; }
            if (!Whole(kept) || kept.of != Seal(save, kept)) return;
            int changed = PutBack(kept, true);
            if (changed == 0) return;
            PlayerPrefs.Save();
            Debug.Log("[SaveSlot] " + changed + " record(s) were newer than the last save and went back to it.");
        }

        private static bool Whole(PendingProfile one) => one?.keys != null && one.values != null && one.present != null &&
            one.keys.Length == one.values.Length && one.keys.Length == one.present.Length;

        private static int PutBack(PendingProfile from, bool report = false)
        {
            var allowed = ProfileKeys();
            int changed = 0;
            for (int i = 0; i < from.keys.Length; i++)
            {
                string key = from.keys[i];
                if (!allowed.Contains(key) || PlayerPrefs.HasKey(key) == from.present[i] && PlayerPrefs.GetString(key, string.Empty) == from.values[i]) continue;
                if (report) RecoveryReport.BeforeRestore(key, from.present[i], from.values[i]);
                if (from.present[i]) PlayerPrefs.SetString(key, from.values[i]);
                else PlayerPrefs.DeleteKey(key);
                changed++;
            }
            return changed;
        }

        // Recover before any scene host reads its own key. A successfully written new
        // main save wins even if the process stopped before the old-slot sync.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        private static void RecoverInterruptedNewGame()
        {
            if (!PlayerPrefs.HasKey(PendingProfileKey) || NewerGame.Waits) return;
            if (SaveSystemSavePayloadParseRules.TryParseStoredSave(out _))
            {
                SyncActiveSlotAfterSave();
                return;
            }
            string raw = PlayerPrefs.GetString(OldSlotKey, string.Empty);
            PendingProfile pending;
            try
            {
                if (!SaveSystemSavePayloadParseRules.TryParseRaw(raw, out GameSaveFile previous) || previous == null) return;
                pending = JsonUtility.FromJson<PendingProfile>(PlayerPrefs.GetString(PendingProfileKey));
            }
            catch (System.ArgumentException) { return; }
            if (!Whole(pending)) return;
            PutBack(pending);
            PlayerPrefs.SetString(MainSaveKey, raw);
            PlayerPrefs.SetString(ActiveSlotKey, ActiveOld);
            PlayerPrefs.DeleteKey(PendingProfileKey);
            PlayerPrefs.Save();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RestoreActiveSlotIntoMainBeforeBootstrap()
        {
            if (NewerGame.Waits) return;
            // A save can finish before the mirror is updated. Prefer the valid main record.
            if (SaveSystemSavePayloadParseRules.TryParseStoredSave(out _))
            {
                if (!PlayerPrefs.HasKey(PendingProfileKey) &&
                    PlayerPrefs.GetString(MainSaveKey) != PlayerPrefs.GetString(OldSlotKey))
                    SyncActiveSlotAfterSave();
                return;
            }
            string oldRaw = PlayerPrefs.GetString(OldSlotKey, string.Empty);
            if (!PlayerPrefs.HasKey(PendingProfileKey) &&
                (PlayerPrefs.GetString(ActiveSlotKey, ActiveOld) == ActiveOld || PlayerPrefs.HasKey(MainSaveKey)) &&
                SaveSystemSavePayloadParseRules.TryParseRaw(oldRaw, out _))
            {
                PlayerPrefs.SetString(MainSaveKey, oldRaw);
                PlayerPrefs.Save();
                RecoveryReport.Backup(oldRaw);
            }
            else if (PlayerPrefs.HasKey(MainSaveKey))
            {
                // Keep the bytes and the startup error dialog, but never feed broken JSON to bootstrap.
                PlayerPrefs.SetString(SaveSystemSavePayloadParseRules.UnreadableKey, PlayerPrefs.GetString(MainSaveKey));
                PlayerPrefs.DeleteKey(MainSaveKey);
                PlayerPrefs.Save();
            }
        }

        public static bool HasAnyLegacyProfile()
        {
            return HasCharacterProfileInKey(MainSaveKey) || HasCharacterProfileInKey(OldSlotKey);
        }

        /// <summary>The game that "Play The Old One" opens, and that the first save of a new game replaces.</summary>
        public static bool TryReadOldGame(out GameSaveFile old)
        {
            old = null;
            return HasAnyLegacyProfile() &&
                (SaveSystemSavePayloadParseRules.TryParseRaw(PlayerPrefs.GetString(OldSlotKey), out old) || SaveSystemSavePayloadParseRules.TryParseStoredSave(out old));
        }

        public static bool HasOldSlot()
        {
            return HasCharacterProfileInKey(OldSlotKey);
        }

        public static void PreparePlayOld(SaveSystem save)
        {
            if (save == null)
            {
                return;
            }

            if (!SaveSystemSavePayloadParseRules.TryParseRaw(PlayerPrefs.GetString(OldSlotKey), out _) &&
                SaveSystemSavePayloadParseRules.TryParseStoredSave(out _))
            {
                string fallback = PlayerPrefs.GetString(MainSaveKey, string.Empty);
                if (!string.IsNullOrWhiteSpace(fallback))
                {
                    PlayerPrefs.SetString(OldSlotKey, fallback);
                }
            }

            string oldRaw = string.Empty;
            if (SaveSystemSavePayloadParseRules.TryParseRaw(PlayerPrefs.GetString(OldSlotKey), out _))
            {
                oldRaw = PlayerPrefs.GetString(OldSlotKey, string.Empty);
                PlayerPrefs.SetString(MainSaveKey, oldRaw);
            }

            PlayerPrefs.SetString(ActiveSlotKey, ActiveOld);
            PlayerPrefs.Save();
            SaveSystemErrorNotifyBridge.TryLoadGame(save);

            // Re-assert embedded scene/position restore for old slot continuity (Save&Quit from any zone).
            if (!string.IsNullOrWhiteSpace(oldRaw)
                && SaveSystemSavePayloadParseRules.TryParseRaw(oldRaw, out GameSaveFile parsed)
                && parsed != null)
            {
                PlayerPositionGameSaveWireBridge.ApplyFromSaveFile(parsed);
            }
        }

        public static void PrepareNewGame(SaveSystem save)
        {
            if (save == null)
            {
                return;
            }

            // Preserve the previous run as "old slot" before starting a fresh world.
            if (PlayerPrefs.HasKey(MainSaveKey))
            {
                string existing = PlayerPrefs.GetString(MainSaveKey, string.Empty);
                if (SaveSystemSavePayloadParseRules.TryParseRaw(existing, out _) || NewerGame.Wrote(existing))
                {
                    PlayerPrefs.SetString(OldSlotKey, existing);
                    BackUpProfile();
                }
            }

            PlayerPrefs.SetString(ActiveSlotKey, ActiveNew);
            SaveSystemSavePayloadParseRules.DeleteStoredSave();
            PlayerPrefs.Save();
            OnboardingNewGameSessionResetBridge.ApplyForNewGame();
            ResetProfileScopedProgress();

            // The last run may have loaded asleep in its house, or in another scene altogether.
            FantasyMerchant.House.HouseInteriorManager.Instance?.ExitHouse();

            // ApplySaveFile below pushes this file's gold straight into the ledger, so leaving gold
            // unset handed the player 0 and silently undid the starting gold the bootstrap had just
            // set. Read the bootstrap's own constant, not a second copy of the number.
            var fresh = new GameSaveFile
            {
                saveDataVersion = 1,
                gold = GameBootstrapper.DefaultPlayStartingGold,
                currentDay = 1,
                totalGameDaysElapsed = 0,
                isFirstSession = true,
                completedOnboardingSteps = new string[0],
                unlockedPanels = new string[0],
                inventoryItems = new InventoryItemSnapshot[0],
                placedBuildings = new PlacedBuildingSnapshot[0],
                farmPlots = new FarmPlotSnapshot[0],
                worldFarmTiles = new WorldFarmTileSnapshot[0],
                wildMushroomSpawns = new WildMushroomSpawnSnapshot[0],
                winterSpawns = new WinterForestSpawnSnapshot[0],
                farmDecorations = new FantasyMerchant.Farm.FarmDecorationPlacedEntry[0],
                farmDecorationTabInventory = new InventoryItemSnapshot[0],

                // For these an empty file means "an old save that never knew about it", so it is left as it
                // is. New Game has to say that it does know, and that there is nothing: no pens (one blank
                // row, because no rows are skipped too), no heroes but the first, no city buildings, no
                // boss hearts - and the hero at Main's own starting point, which is its origin.
                animalFarmPens = new[] { new AnimalFarmPenSnapshot() },
                heroRosterSnapshots = new HeroRosterSnapshot[0],
                hasCityBuildingState = true,
                cityBuildingStates = new CityBuildingStateSnapshot[0],
                hasBossHeartState = true,
                playerSceneName = FantasyMerchant.Map.CityNavContext.MainSceneName
            };
            save.ApplySaveFile(fresh);
        }

        /// <summary>
        /// A fresh profile must not inherit the last run's progress. ApplySaveFile writes only the
        /// three keys the save file itself carries, and only when they are non-empty, so every system
        /// that keeps its own PlayerPrefs came through New Game untouched: a brand new game opened on
        /// Merchant Lv.6 with the previous run's hero bag already full.
        ///
        /// <para>Deleting the stored copy is not enough on its own. The merchant and hero hosts load
        /// theirs at startup, before the title screen is ever shown, so the live systems are put back
        /// to their defaults here as well.</para>
        ///
        /// <para>Skills, equipment upgrades and wear joined on 2026-12-19, the owner's choice, through
        /// what their stores already offer: applying an empty snapshot is how each of them empties.</para>
        /// </summary>
        private static void ResetProfileScopedProgress()
        {
            // Fully qualified, like FarmDecorationPlacedEntry above: this file keeps a single using of
            // FantasyMerchant.Core so the save types it names cannot go ambiguous.
            // SetTotalExp(0) also rewrites the stored value, so the delete that follows is the tidy-up.
            FantasyMerchant.Economy.MerchantProgressionSystem.Instance?.SetTotalExp(0);
            FantasyMerchant.Economy.MerchantProgressionSaveBridge.ClearForTests();

            // Live instance first, key second. Clearing only the key left the running
            // HeroInventorySystem holding the last run's slots, and the bag the player opens is the
            // instance - a Flower Feed bought in the previous run survived New Game that way.
            FantasyMerchant.Inventory.HeroInventorySystem.Instance?.ClearAllBags();
            FantasyMerchant.Inventory.HeroInventorySaveBridge.ClearSaved();

            // The home wardrobe is saved with the bag but is a system of its own: three swords of the last run
            // were still in it on day 1 (found 2026-12-20).
            FantasyMerchant.Inventory.WardrobeSystem.Instance?.ApplySnapshot(
                new FantasyMerchant.Inventory.HeroItemSlot[FantasyMerchant.Inventory.WardrobeRules.SlotCount]);

            // Same shape: the key held married = true, so MarriageSystem re-resolved the old spouse
            // and day 1 of a fresh profile reported a gift from them.
            FantasyMerchant.NPC.NPCRelationshipSaveBridge.ClearSavedAndLiveState();

            FantasyMerchant.Hero.HeroProgressionSaveBridge.ClearSaved();
            FantasyMerchant.Hero.HeroProgressionSystem.Instance?.ApplyExpRows(null);
            FantasyMerchant.Hero.HeroUnlockStateSystem.Instance?.ApplyDefaultNewGameState();

            // Farming and fishing skill. Its host writes the live rows back on quit, so both copies go.
            FantasyMerchant.Hero.SkillProgressionSystem.Instance?.ApplyFarmingRows(null);
            FantasyMerchant.Hero.SkillProgressionSystem.Instance?.ApplyFishingRows(null);
            PlayerPrefs.DeleteKey(FantasyMerchant.Hero.SkillProgressionSaveBridge.PlayerPrefsKey);

            FantasyMerchant.Equipment.EquipmentUpgradeTierStore.ApplySnapshot(null, null);
            FantasyMerchant.Equipment.EquipmentUpgradeSaveBridge.ClearSaved();
            FantasyMerchant.Equipment.EquipmentDurabilityStore.ApplySnapshot(null, null);
            FantasyMerchant.Equipment.EquipmentDurabilitySaveBridge.ClearSaved();

            // The last run loaded behind the title and gave the hero its upgrade bonus; take that back.
            FantasyMerchant.Equipment.EquipmentUpgradeCombatBonusBridge.SyncEquippedTierBonuses();

            ResetEverythingElseKeptOutsideTheSave();
        }

        /// <summary>
        /// The rest of what keeps a copy of its own. Owner decision 2026-12-19: New Game starts over
        /// completely. Live state first, key second, as above - several of these save when they change.
        /// </summary>
        private static void ResetEverythingElseKeptOutsideTheSave()
        {
            // What the hero wears. Heroes not unlocked yet too, or they would join already dressed.
            FantasyMerchant.Economy.EquipmentSystem.Instance?.ReleaseEquippedSlot(FantasyMerchant.Economy.EquipmentSlot.Weapon);
            FantasyMerchant.Economy.EquipmentSystem.Instance?.ReleaseEquippedSlot(FantasyMerchant.Economy.EquipmentSlot.Armor);
            foreach (FantasyMerchant.Hero.HeroRosterEntryJson hero in FantasyMerchant.Hero.HeroProgressionDataCatalog.HeroRoster?.heroes
                ?? new FantasyMerchant.Hero.HeroRosterEntryJson[0])
            {
                PlayerPrefs.DeleteKey(FantasyMerchant.World.HeroOutfit.Key(hero.id));
                foreach (FantasyMerchant.Equipment.EquipmentFiveSlotKind slot in System.Enum.GetValues(typeof(FantasyMerchant.Equipment.EquipmentFiveSlotKind)))
                {
                    if (FantasyMerchant.Equipment.HeroFiveSlotEquipmentStore.GetEquipped(hero.id, slot) != null)
                    {
                        FantasyMerchant.Equipment.HeroFiveSlotEquipmentStore.ClearSlot(hero.id, slot);
                    }
                }
            }

            // The first boss heart's +30% sits on the hero, and the loader does nothing when there is none.
            FantasyMerchant.Player.PlayerStats.Instance?.ApplyBossHeartPowerBoostPercent(0);

            FantasyMerchant.House.HouseTierSystem.Instance?.ApplyTierFromSave(FantasyMerchant.House.HouseTierSystem.MinTier);
            PlayerPrefs.DeleteKey(FantasyMerchant.House.HouseTierSaveBridge.PlayerPrefsKey);
            FantasyMerchant.House.HouseDecorationSystem.Instance?.ReplaceVirtualInventoryFromSave(null);
            FantasyMerchant.House.HouseDecorationSystem.Instance?.ReplacePlacementsFromSave(null);
            PlayerPrefs.DeleteKey(FantasyMerchant.House.HouseDecorationSaveBridge.PlayerPrefsKey);
            PlayerPrefs.DeleteKey(FantasyMerchant.House.HouseCorgiRules.PlayerPrefsKey);

            FantasyMerchant.NPC.ZincraeFriendshipSystem.Instance?.ApplySavedState(0, false, false);
            FantasyMerchant.NPC.ZincraeFriendshipSaveBridge.ClearSaved();
            FantasyMerchant.NPC.ZincraeNightMarketVisitSaveBridge.ClearForTests();
            FantasyMerchant.NPC.HeartEventSystem.Instance?.ClearSavedAndLiveState();

            // The city puts utility buildings back up from their own key, and their services stay on in memory.
            FantasyMerchant.Utilities.UtilityPlacedBuildingSaveBridge.ClearForTests();
            foreach (string code in new[] { "UT001", "UT002", "UT003", "UT004" })
            {
                FantasyMerchant.Utilities.UtilityService service =
                    FantasyMerchant.Utilities.UtilitiesManager.Instance?.GetServiceByBuildingCode(code)
                    ?? FantasyMerchant.Utilities.UtilityUbServicesRuntimeBridge.GetService(code);
                service?.SetTierForTesting(0);
            }

            FantasyMerchant.Economy.MerchantExpMilestoneStore.ClearForTests();
            FantasyMerchant.Hero.HeroSwapCooldownBridge.ClearCooldown();
            FantasyMerchant.Farm.FarmGatherDepletionStore.ResetSession();

            // What the last hero held in hand: a seed left chosen told the new hero's first lesson that it was already done.
            FantasyMerchant.Farm.ActiveSeedStore.Clear();
            FantasyMerchant.Farm.ActiveFarmToolStore.Clear();
            FantasyMerchant.Farm.ActiveAnimalFeedStore.Clear();
            FantasyMerchant.Combat.Dungeon.DungeonChestSaveBridge.ClearSaved();

            // Day 1, 06:00. The reset that follows a night's sleep also brings TimeSystem along.
            GameClockSaveBridge.ClearSaved();
            Object.FindFirstObjectByType<FantasyMerchant.Environment.GameClock>(FindObjectsInactive.Include)?.ResetToStart();
            FantasyMerchant.Environment.GameClockSleepBridge.ApplyWakeClockReset();

            PlayerPrefs.DeleteKey(PlayerPositionSaveBridge.PlayerPrefsKey);
            PlayerPositionBarnNavPersistBridge.ClearSaved();
            PlayerPrefs.Save();
        }

        public static void SyncActiveSlotAfterSave()
        {
            if (SaveSystemSavePayloadParseRules.TryParseStoredSave(out _))
            {
                PlayerPrefs.SetString(ActiveSlotKey, ActiveOld);
                PlayerPrefs.DeleteKey(SaveSystemSavePayloadParseRules.UnreadableKey);
                PlayerPrefs.SetString(OldSlotKey, PlayerPrefs.GetString(MainSaveKey, string.Empty));
                PlayerPrefs.DeleteKey(PendingProfileKey);
                PlayerPrefs.Save();
            }
        }

        private static bool HasCharacterProfileInKey(string key)
        {
            if (!PlayerPrefs.HasKey(key))
            {
                return false;
            }

            string raw = PlayerPrefs.GetString(key, string.Empty);
            if (string.IsNullOrWhiteSpace(raw))
            {
                return false;
            }

            if (!SaveSystemSavePayloadParseRules.TryParseRaw(raw, out GameSaveFile file) || file == null)
            {
                return false;
            }

            if (!file.isFirstSession)
            {
                return true;
            }

            string[] steps = file.completedOnboardingSteps;
            if (steps == null)
            {
                return false;
            }

            for (int i = 0; i < steps.Length; i++)
            {
                if (string.Equals(steps[i], OnboardingSaveBridge.EntryCharacterCreateStepId, System.StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}

