using FantasyMerchant.Hero;
using FantasyMerchant.UI;
using NUnit.Framework;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class HeroSwapPanelTests
    {
        [Test]
        public void FormatCooldownMessage_ZeroDays_Ready()
        {
            var rosterGo = new GameObject("roster");
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var heroA = ScriptableObject.CreateInstance<HeroData>();
            var heroB = ScriptableObject.CreateInstance<HeroData>();
            SetField(heroA, "heroId", "HERO_A");
            SetField(heroB, "heroId", "HERO_B");
            SetField(roster, "starterHeroes", new List<HeroData> { heroA, heroB });
            roster.Initialize();

            Assert.AreEqual("Ready to switch hero.", HeroSwapUiRules.FormatCooldownMessage(roster));

            Object.DestroyImmediate(heroA);
            Object.DestroyImmediate(heroB);
            Object.DestroyImmediate(rosterGo);
        }

        [Test]
        public void FormatHeroDisplayName_FallbackReadable()
        {
            Assert.AreEqual("Default Hero", HeroSwapUiRules.FormatHeroDisplayName("HERO_FALLBACK"));
            Assert.AreEqual("HR001", HeroSwapUiRules.FormatHeroDisplayName("HR001"));
        }

        [Test]
        public void CanAttemptSwitch_BlockedWhenCooldownActive()
        {
            var rosterGo = new GameObject("roster");
            var roster = rosterGo.AddComponent<HeroRosterSystem>();
            var heroA = ScriptableObject.CreateInstance<HeroData>();
            var heroB = ScriptableObject.CreateInstance<HeroData>();
            SetField(heroA, "heroId", "HERO_A");
            SetField(heroB, "heroId", "HERO_B");
            SetField(roster, "starterHeroes", new List<HeroData> { heroA, heroB });
            SetField(roster, "switchCooldownDays", 1);
            roster.Initialize();
            roster.SetActiveDungeonHero("HERO_B");

            Assert.IsFalse(HeroSwapUiRules.CanAttemptSwitch(roster, "HERO_A"));
            Assert.IsTrue(HeroSwapUiRules.FormatCooldownMessage(roster).Contains("day"));

            Object.DestroyImmediate(heroA);
            Object.DestroyImmediate(heroB);
            Object.DestroyImmediate(rosterGo);
        }

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.IsNotNull(field, "Missing field: " + fieldName);
            field.SetValue(target, value);
        }
    }
}
