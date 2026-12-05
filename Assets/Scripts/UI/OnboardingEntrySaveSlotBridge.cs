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

