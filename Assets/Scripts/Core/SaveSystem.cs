using UnityEngine;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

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

            GameSaveFile file = TryParsePayload(raw);
            ApplySaveFile(file);
        }

        public GameSaveFile CaptureCurrentState()
        {
            ResolveReferences();
            return new GameSaveFile
            {
                gold = ledger != null ? Mathf.Clamp(ledger.Gold, 0, MaxAllowedGold) : 0,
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
            if (ledger == null || heroRoster == null || playerStats == null)
            {
                Debug.LogWarning("[SaveSystem] Missing serialized references. Save/load may be limited until references are wired.");
            }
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

                Debug.LogWarning("[SaveSystem] Save signature mismatch. Ignoring tampered payload.");
                return null;
            }

            // Backward compatibility with legacy v1 raw save format.
            return JsonUtility.FromJson<GameSaveFile>(raw);
        }
    }
}
