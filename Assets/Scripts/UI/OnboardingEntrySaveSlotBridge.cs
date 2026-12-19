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

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RestoreActiveSlotIntoMainBeforeBootstrap()
        {
            string active = PlayerPrefs.GetString(ActiveSlotKey, ActiveOld);
            if (active == ActiveOld && PlayerPrefs.HasKey(OldSlotKey))
            {
                string oldRaw = PlayerPrefs.GetString(OldSlotKey, string.Empty);
                if (!string.IsNullOrWhiteSpace(oldRaw))
                {
                    PlayerPrefs.SetString(MainSaveKey, oldRaw);
                    PlayerPrefs.Save();
                }
            }
        }

        public static bool HasAnyLegacyProfile()
        {
            return HasCharacterProfileInKey(MainSaveKey) || HasCharacterProfileInKey(OldSlotKey);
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

            if (!PlayerPrefs.HasKey(OldSlotKey) && PlayerPrefs.HasKey(MainSaveKey))
            {
                string fallback = PlayerPrefs.GetString(MainSaveKey, string.Empty);
                if (!string.IsNullOrWhiteSpace(fallback))
                {
                    PlayerPrefs.SetString(OldSlotKey, fallback);
                }
            }

            string oldRaw = string.Empty;
            if (PlayerPrefs.HasKey(OldSlotKey))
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
                if (!string.IsNullOrWhiteSpace(existing))
                {
                    PlayerPrefs.SetString(OldSlotKey, existing);
                }
            }

            PlayerPrefs.SetString(ActiveSlotKey, ActiveNew);
            SaveSystemSavePayloadParseRules.DeleteStoredSave();
            PlayerPrefs.Save();
            OnboardingNewGameSessionResetBridge.ApplyForNewGame();
            ResetProfileScopedProgress();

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
                animalFarmPens = new AnimalFarmPenSnapshot[0],
                farmDecorations = new FantasyMerchant.Farm.FarmDecorationPlacedEntry[0],
                farmDecorationTabInventory = new InventoryItemSnapshot[0]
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
        }

        public static void SyncActiveSlotAfterSave()
        {
            if (PlayerPrefs.HasKey(MainSaveKey))
            {
                PlayerPrefs.SetString(OldSlotKey, PlayerPrefs.GetString(MainSaveKey, string.Empty));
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

