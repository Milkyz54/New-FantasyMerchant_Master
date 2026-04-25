using UnityEngine;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using System;

namespace FantasyMerchant.Core
{
    public class SaveSystem : MonoBehaviour
    {
        private const string SaveKey = "FantasyMerchant.SaveFile";

        [SerializeField] private LedgerSystem ledger;
        [SerializeField] private HeroRosterSystem heroRoster;
        [SerializeField] private PlayerStats playerStats;

        public void Initialize()
        {
            ResolveReferences();
        }

        public void SaveGame()
        {
            ResolveReferences();
            GameSaveFile file = CaptureCurrentState();
            string json = JsonUtility.ToJson(file);
            PlayerPrefs.SetString(SaveKey, json);
            PlayerPrefs.Save();
        }

        public void LoadGame()
        {
            ResolveReferences();
            if (!PlayerPrefs.HasKey(SaveKey))
            {
                return;
            }

            string json = PlayerPrefs.GetString(SaveKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
            {
                return;
            }

            GameSaveFile file = JsonUtility.FromJson<GameSaveFile>(json);
            ApplySaveFile(file);
        }

        public GameSaveFile CaptureCurrentState()
        {
            ResolveReferences();
            return new GameSaveFile
            {
                gold = ledger != null ? Mathf.Max(0, ledger.Gold) : 0,
                playerHeroId = ResolvePlayerHeroId(),
                savedAtUnixSeconds = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };
        }

        public void ApplySaveFile(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            ResolveReferences();
            ApplyGold(file.gold);
            ApplyPlayerHeroId(file.playerHeroId);
        }

        private void ResolveReferences()
        {
            ledger ??= FindAnyObjectByType<LedgerSystem>();
            heroRoster ??= FindAnyObjectByType<HeroRosterSystem>();
            playerStats ??= FindAnyObjectByType<PlayerStats>();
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

            int clampedGold = Mathf.Max(0, targetGold);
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
            if (playerStats != null)
            {
                playerStats.SetPlayerHeroId(normalized);
            }

            if (heroRoster != null && heroRoster.ContainsHero(normalized))
            {
                heroRoster.SetActiveDungeonHero(normalized);
            }
        }
    }
}
