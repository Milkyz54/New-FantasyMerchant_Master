using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class SaveSystemTests
    {
        [Test]
        public void CaptureCurrentState_IncludesPlayerHeroId_AndGold()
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
            ledger.RecordIncome("test", 250);
            roster.Initialize();
            roster.SetActiveDungeonHero("HERO_A");
            playerStats.SetPlayerHeroId("HERO_A");

            GameSaveFile file = save.CaptureCurrentState();
            Assert.AreEqual("HERO_A", file.playerHeroId);
            Assert.AreEqual(250, file.gold);
            Assert.Greater(file.savedAtUnixSeconds, 0);

            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(saveGo);
        }

        [Test]
        public void LoadGame_IgnoresTamperedPayloadSignature()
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
            SetFieldValue(save, "ledger", ledger);
            SetFieldValue(save, "heroRoster", roster);
            SetFieldValue(save, "playerStats", playerStats);
            save.SaveGame();

            string saved = PlayerPrefs.GetString("FantasyMerchant.SaveFile", string.Empty);
            Assert.IsNotEmpty(saved);
            string tampered = saved.Replace("\"signature\":\"", "\"signature\":\"tampered_");
            PlayerPrefs.SetString("FantasyMerchant.SaveFile", tampered);
            PlayerPrefs.Save();

            ledger.RecordIncome("test", 500);
            save.LoadGame();

            Assert.AreEqual(500, ledger.Gold);

            PlayerPrefs.DeleteKey("FantasyMerchant.SaveFile");
            Object.DestroyImmediate(hero);
            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(rosterGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(saveGo);
        }

        private static void SetFieldValue(Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }
    }
}
