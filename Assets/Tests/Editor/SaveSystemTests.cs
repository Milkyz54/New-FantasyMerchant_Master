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

        private static void SetFieldValue(Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(target, value);
        }
    }
}
