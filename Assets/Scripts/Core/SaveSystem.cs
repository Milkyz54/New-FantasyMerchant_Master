using UnityEngine;
using FantasyMerchant.City;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Core
{
    public class SaveSystem : MonoBehaviour
    {
        [Serializable]
        private class SavePayload
        {
            public int version;
            public string dataJson;
            public string signature;
        }

        private const string SaveKey = "FantasyMerchant.SaveFile";
        private const int SaveVersion = 2;
        private const int MaxAllowedGold = 1_000_000_000;
        private const string SignatureSalt = "FantasyMerchant_Save_Signature_v2";
        private static readonly Regex HeroIdPattern = new Regex("^HERO_[A-Z0-9_]+$");
        private static bool s_wildMushroomVisualResyncHooked;

        [SerializeField] private LedgerSystem ledger;
        [SerializeField] private HeroRosterSystem heroRoster;
        [SerializeField] private PlayerStats playerStats;

        public void Initialize()
        {
            ResolveReferences();
        }

        public void Initialize(LedgerSystem ledgerSystem, HeroRosterSystem rosterSystem, PlayerStats playerStatsSystem)
        {
            ledger = ledgerSystem;
            heroRoster = rosterSystem;
            playerStats = playerStatsSystem;
            ResolveReferences();
        }

        public void SaveGame()
        {
            ResolveReferences();
            GameSaveFile file = CaptureCurrentState();
            string dataJson = JsonUtility.ToJson(file);
            SavePayload payload = new SavePayload
            {
                version = SaveVersion,
                dataJson = dataJson,
                signature = ComputeSignature(dataJson)
            };

            string payloadJson = JsonUtility.ToJson(payload);
            PlayerPrefs.SetString(SaveKey, payloadJson);
            PlayerPrefs.Save();
        }

        public bool HasSaveFile()
        {
            if (!PlayerPrefs.HasKey(SaveKey))
            {
                return false;
            }

            string raw = PlayerPrefs.GetString(SaveKey, string.Empty);
            return !string.IsNullOrWhiteSpace(raw);
        }

        public void LoadGame()
        {
            ResolveReferences();
            if (!PlayerPrefs.HasKey(SaveKey))
            {
                return;
            }

            string raw = PlayerPrefs.GetString(SaveKey, string.Empty);
            if (string.IsNullOrWhiteSpace(raw))
            {
                return;
            }

            // Saved by a newer version of the game: it stays closed (NewerGame).
            GameSaveFile file = NewerGame.Wrote(raw) ? null : TryParsePayload(raw);
            if (file == null)
            {
                return;
            }

            ApplySaveFile(file);
        }

        public GameSaveFile CaptureCurrentState()
        {
            ResolveReferences();
            DailyCycleSystem dailyCycle = DailyCycleSystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<DailyCycleSystem>(UnityEngine.FindObjectsInactive.Include);
            int totalTicks = dailyCycle != null ? dailyCycle.TotalDaysElapsed : 0;
            int currentDay = totalTicks + 1;
            GameSaveFile file = new GameSaveFile
            {
                saveDataVersion = 1,
                gold = ledger != null ? Mathf.Clamp(ledger.Gold, 0, MaxAllowedGold) : 0,
                playerHeroId = ResolvePlayerHeroId(),
                savedAtUnixSeconds = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                currentDay = currentDay,
                totalGameDaysElapsed = totalTicks,
                currentWeather = WeatherSaveBridge.CaptureOrdinalForSave(),
                inventoryItems = CaptureInventorySnapshotsForSave(),
                placedBuildings = CapturePlacedBuildingsForSave(),
                farmPlots = CaptureFarmPlotSnapshotsForSave(),
                wildMushroomSpawns = CaptureWildMushroomSpawnsForSave(),
                wildMushroomLastSpawnDay = WildMushroomPersistenceBridge.LastSpawnDay,
                winterSpawns = CaptureWinterForestSpawnsForSave(),
                winterForestLastSpawnDay = WinterForestPersistenceBridge.LastSpawnDay,
                wateringCanCharge = WateringCanChargeRuntime.CurrentCharge,
                animalFarmPens = CaptureAnimalFarmPensForSave(),
                heroRosterSnapshots = CaptureHeroRosterSnapshotsForSave(),
                heroNextAllowedSwitchDay = CaptureHeroNextAllowedSwitchDayForSave()
            };
            BossRaidManager raidSnap = UnityEngine.Object.FindFirstObjectByType<BossRaidManager>(UnityEngine.FindObjectsInactive.Include);
            file.wasRaidActiveOnSave = raidSnap != null
                && (raidSnap.State == BossRaidManager.RaidState.Warning || raidSnap.State == BossRaidManager.RaidState.Active);
            file.raidTimeRemaining = raidSnap != null ? raidSnap.GetRaidTimeRemainingForPersistence() : 0f;
            CityFinanceSystem finance = UnityEngine.Object.FindFirstObjectByType<CityFinanceSystem>(UnityEngine.FindObjectsInactive.Include);
            finance?.PopulateLoanFieldsForSave(file);
            GameSaveHeroEquipmentWireBridge.PopulateCaptureFields(file);
            CityBuildingSaveBridge.PopulateCaptureFields(file);
            EconomyV9SaveBridge.PopulateCaptureFields(file);
            file.forgottenDebt = FantasyMerchant.Story.DebtSaveBridge.Capture(this);
            file.longBlue = FantasyMerchant.Sea.SeaSaveBridge.Capture(this);
            return file;
        }

        public void ApplySaveFile(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            ResolveReferences();
            if (file.wasRaidActiveOnSave)
            {
                BossRaidManager raid = UnityEngine.Object.FindFirstObjectByType<BossRaidManager>(UnityEngine.FindObjectsInactive.Include);
                raid?.AbortRaidStateForPersistence();
                raid?.ClearRaidTimerAfterPersistenceAbort();
                file.wasRaidActiveOnSave = false;
                file.raidTimeRemaining = 0f;
            }

            ApplyGold(file.gold);

            if (file.saveDataVersion >= 1)
            {
                ApplyInventoryFromSave(file.inventoryItems ?? Array.Empty<InventoryItemSnapshot>());
                WateringCanChargeRuntime.SetCharge(Mathf.Clamp(file.wateringCanCharge, 0, WateringCanChargeRuntime.MaxCharge));

                BuildingSystem buildingSystem = BuildingSystem.Instance ??
                    UnityEngine.Object.FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include);
                if (file.placedBuildings != null)
                {
                    buildingSystem?.RestorePlacementsFromSave(file.placedBuildings, file.farmPlots);
                }
                else
                {
                    buildingSystem?.RestoreFarmPlotsFromSave(file.farmPlots);
                }

                DailyCycleSystem cycle = DailyCycleSystem.Instance ??
                    UnityEngine.Object.FindFirstObjectByType<DailyCycleSystem>(UnityEngine.FindObjectsInactive.Include);
                if (cycle != null)
                {
                    int ticks = file.totalGameDaysElapsed > 0
                        ? file.totalGameDaysElapsed
                        : (file.currentDay > 0 ? Mathf.Max(0, file.currentDay - 1) : 0);
                    cycle.ApplyLoadedTotalDaysElapsed(Mathf.Max(0, ticks));
                    WeatherSaveBridge.ApplyAfterLoad(cycle, file.currentWeather);
                }

                AnimalFarmSystem animalFarm = AnimalFarmSystem.Instance ??
                    UnityEngine.Object.FindFirstObjectByType<AnimalFarmSystem>(FindObjectsInactive.Include);
                animalFarm?.ApplySaveSnapshots(file.animalFarmPens);
                CityBuildingSaveBridge.ApplyFromSaveFile(file);
                EconomyV9SaveBridge.ApplyFromSaveFile(file);

                ApplyHeroRosterFromSave(file);

                CityFinanceSystem finance = UnityEngine.Object.FindFirstObjectByType<CityFinanceSystem>(FindObjectsInactive.Include);
                finance?.ApplyLoanFieldsFromSave(file);

                int wildMushroomDay = cycle != null
                    ? cycle.TotalDaysElapsed + 1
                    : (file.currentDay > 0 ? file.currentDay : 1);
                WildMushroomPersistenceBridge.RestoreLastSpawnDay(file.wildMushroomLastSpawnDay);
                ApplyWildMushroomSpawnsFromSave(file.wildMushroomSpawns, wildMushroomDay);

                int winterSpawnDay = file.currentDay > 0 ? file.currentDay : 1;
                WinterForestPersistenceBridge.RestoreLastSpawnDay(file.winterForestLastSpawnDay);
                ApplyWinterForestSpawnsFromSave(file.winterSpawns, winterSpawnDay);
            }
            else
            {
                ApplyPlayerHeroId(file.playerHeroId);
            }

            GameSaveHeroEquipmentWireBridge.ApplyFromSaveFile(file);
            FantasyMerchant.Story.DebtSaveBridge.Restore(this, file);
            FantasyMerchant.Sea.SeaSaveBridge.Restore(this, file);
        }

        private static InventoryItemSnapshot[] CaptureInventorySnapshotsForSave()
        {
            InventorySystem inv = InventorySystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<InventorySystem>(FindObjectsInactive.Include);
            return inv == null ? null : inv.CaptureInventoryForSave();
        }

        private static PlacedBuildingSnapshot[] CapturePlacedBuildingsForSave()
        {
            BuildingSystem bs = BuildingSystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include);
            return bs == null ? null : bs.CapturePlacementsForSave();
        }

        private static FarmPlotSnapshot[] CaptureFarmPlotSnapshotsForSave()
        {
            BuildingSystem bs = BuildingSystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include);
            return bs == null ? null : bs.CaptureFarmPlotsForSave();
        }

        private static WildMushroomSpawnSnapshot[] CaptureWildMushroomSpawnsForSave()
        {
            WildMushroomSpawnSnapshot[] snapshots = WildMushroomWorldState.CaptureForSave();
            Debug.Log($"[WildMushroom] capture {snapshots.Length} entries for save");
            return snapshots;
        }

        private static void ApplyWildMushroomSpawnsFromSave(WildMushroomSpawnSnapshot[] snapshots, int currentDay)
        {
            int snapshotCount = snapshots != null ? snapshots.Length : 0;
            WildMushroomWorldState.RestoreFromSave(snapshots, currentDay);
            int restored = WildMushroomWorldState.ActiveEntries.Count;
            Debug.Log($"[WildMushroom] restored {restored} entries (snapshots={snapshotCount}, currentDay={currentDay})");
            EnsureWildMushroomVisualResyncOnSceneLoad();
            WildMushroomVisualSync.SyncAllLoadedScenes();
            Debug.Log("[WildMushroom] SyncScene ForestZone (ApplySaveFile)");
        }

        private static void EnsureWildMushroomVisualResyncOnSceneLoad()
        {
            if (s_wildMushroomVisualResyncHooked)
            {
                return;
            }

            s_wildMushroomVisualResyncHooked = true;
            SceneManager.sceneLoaded += ResyncWildMushroomVisualsOnSceneLoaded;
        }

        private static void ResyncWildMushroomVisualsOnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!string.Equals(scene.name, WildMushroomSpawnRules.ForestSceneName, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            Debug.Log($"[WildMushroom] SyncScene {scene.name} (sceneLoaded hook, active={WildMushroomWorldState.ActiveEntries.Count})");
            WildMushroomVisualSync.SyncScene(scene.name);
        }

        private static WinterForestSpawnSnapshot[] CaptureWinterForestSpawnsForSave()
        {
            return WinterForestWorldState.CaptureForSave();
        }

        private static void ApplyWinterForestSpawnsFromSave(WinterForestSpawnSnapshot[] snapshots, int currentDay)
        {
            WinterForestWorldState.RestoreFromSave(snapshots, currentDay);
            WinterForestVisualSync.SyncAllLoadedScenes();
        }

        private static AnimalFarmPenSnapshot[] CaptureAnimalFarmPensForSave()
        {
            AnimalFarmSystem farm = AnimalFarmSystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<AnimalFarmSystem>(FindObjectsInactive.Include);
            return farm == null ? null : farm.BuildSaveSnapshots();
        }

        private HeroRosterSnapshot[] CaptureHeroRosterSnapshotsForSave()
        {
            HeroRosterSystem roster = heroRoster ??
                UnityEngine.Object.FindFirstObjectByType<HeroRosterSystem>(FindObjectsInactive.Include);
            return roster == null ? null : roster.BuildHeroRosterSnapshotsForSave();
        }

        private int CaptureHeroNextAllowedSwitchDayForSave()
        {
            HeroRosterSystem roster = heroRoster ??
                UnityEngine.Object.FindFirstObjectByType<HeroRosterSystem>(FindObjectsInactive.Include);
            return roster != null ? roster.GetNextAllowedSwitchDayForSave() : 0;
        }

        private void ApplyHeroRosterFromSave(GameSaveFile file)
        {
            HeroRosterSystem roster = heroRoster ??
                UnityEngine.Object.FindFirstObjectByType<HeroRosterSystem>(FindObjectsInactive.Include);
            if (roster != null && file.heroRosterSnapshots != null)
            {
                roster.RestoreFromSave(file.heroRosterSnapshots, file.playerHeroId, file.heroNextAllowedSwitchDay);
                if (playerStats != null && !string.IsNullOrWhiteSpace(roster.ActiveDungeonHeroId))
                {
                    playerStats.SetPlayerHeroId(roster.ActiveDungeonHeroId);
                }

                return;
            }

            ApplyPlayerHeroId(file.playerHeroId);
        }

        private static void ApplyInventoryFromSave(InventoryItemSnapshot[] items)
        {
            if (items == null)
            {
                return;
            }

            InventorySystem inv = InventorySystem.Instance ??
                UnityEngine.Object.FindFirstObjectByType<InventorySystem>(FindObjectsInactive.Include);
            inv?.RestoreInventoryFromSave(items);
        }

        private void ResolveReferences()
        {
        }

        private string ResolvePlayerHeroId()
        {
            if (playerStats != null && !string.IsNullOrWhiteSpace(playerStats.PlayerHeroId))
            {
                return playerStats.PlayerHeroId;
            }

            if (heroRoster != null && !string.IsNullOrWhiteSpace(heroRoster.ActiveDungeonHeroId))
            {
                return heroRoster.ActiveDungeonHeroId;
            }

            return "HERO_FALLBACK";
        }

        private void ApplyGold(int targetGold)
        {
            if (ledger == null)
            {
                return;
            }

            int clampedGold = Mathf.Clamp(targetGold, 0, MaxAllowedGold);
            if (ledger.Gold < clampedGold)
            {
                ledger.RecordIncome("SaveLoadSync", clampedGold - ledger.Gold);
                return;
            }

            if (ledger.Gold > clampedGold)
            {
                ledger.TryRecordExpense("SaveLoadSync", ledger.Gold - clampedGold);
            }
        }

        private void ApplyPlayerHeroId(string heroId)
        {
            if (string.IsNullOrWhiteSpace(heroId))
            {
                return;
            }

            string normalized = heroId.Trim();
            if (!HeroIdPattern.IsMatch(normalized))
            {
                normalized = "HERO_FALLBACK";
            }

            if (heroRoster != null && !heroRoster.ContainsHero(normalized))
            {
                normalized = heroRoster.ActiveDungeonHeroId;
            }

            if (playerStats != null)
            {
                playerStats.SetPlayerHeroId(normalized);
            }

            if (heroRoster != null && heroRoster.ContainsHero(normalized))
            {
                heroRoster.SetActiveDungeonHero(normalized);
            }
        }

        private static string ComputeSignature(string dataJson)
        {
            byte[] bytes = Encoding.UTF8.GetBytes($"{SignatureSalt}:{dataJson}");
            byte[] hash;
            using (SHA256 sha = SHA256.Create())
            {
                hash = sha.ComputeHash(bytes);
            }

            return Convert.ToBase64String(hash);
        }

        private static GameSaveFile TryParsePayload(string raw)
        {
            SavePayload payload = JsonUtility.FromJson<SavePayload>(raw);
            if (payload != null &&
                payload.version >= SaveVersion &&
                !string.IsNullOrWhiteSpace(payload.dataJson) &&
                !string.IsNullOrWhiteSpace(payload.signature))
            {
                string expected = ComputeSignature(payload.dataJson);
                if (payload.signature == expected)
                {
                    return JsonUtility.FromJson<GameSaveFile>(payload.dataJson);
                }

                return null;
            }

            // Backward compatibility with legacy v1 raw save format.
            return JsonUtility.FromJson<GameSaveFile>(raw);
        }
    }
}
