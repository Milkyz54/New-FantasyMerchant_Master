using System.Linq;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using FantasyMerchant.Sounds;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>A hero can eat in a Tavern, sleep in a Hotel and bathe in a Hot Spring: it costs what the button says and does what the card says (owner, 2026-12-27).</summary>
    public sealed class BuildingServicesTests
    {
        private GameObject host;
        private PlayerStats hero;
        private LedgerSystem purse;
        private LedgerSystem previousPurse;
        private static readonly System.Reflection.PropertyInfo LedgerInstance = typeof(LedgerSystem).GetProperty(nameof(LedgerSystem.Instance));

        [SetUp]
        public void SetUp()
        {
            BuildingServices.Forget();
            FoodBuffRuntimeBridge.ClearForTests();
            BuildingCityBuffP2RuntimeStore.ClearForTests();
            host = new GameObject("Services");
            purse = host.AddComponent<LedgerSystem>();
            // In EditMode Awake does not register the ledger used by the service button.
            previousPurse = LedgerSystem.Instance;
            LedgerInstance.SetValue(null, purse);
            purse.SetStartingGold(1000);
            purse.Initialize();
            hero = host.AddComponent<PlayerStats>();
            PlayerStats.SetRuntimeInstance(hero);
            hero.ApplyRuntimeVitals(100f, 100f, 200f, 200f);
        }

        [TearDown]
        public void TearDown()
        {
            FoodBuffRuntimeBridge.ClearForTests();
            BuildingCityBuffP2RuntimeStore.ClearForTests();
            Object.DestroyImmediate(host);
            LedgerInstance.SetValue(null, previousPurse);
        }

        private static BuildingServices.Service The(string id)
        {
            Assert.IsTrue(BuildingServices.TryGet(id, out BuildingServices.Service one), id);
            return one;
        }

        private string Buys(string id)
        {
            Assert.IsTrue(BuildingServices.TryUse(id, out string told), $"{id}: {BuildingServices.Refusal(The(id), hero, purse.Gold)}");
            return told;
        }

        [Test]
        public void EveryHouse_HasAButton_APrice_AndASoundThatIsThere()
        {
            Assert.That(BuildingServices.All.Select(s => s.BuildingId), Is.EquivalentTo(new[] { "SE001", "SE002", "SE003", "SV001", "SV002", "SV003", "SV004" }));
            foreach (BuildingServices.Service one in BuildingServices.All)
            {
                Assert.IsTrue(BuildingDataCatalog.TryGetBuilding(one.BuildingId, out _), one.BuildingId);
                Assert.Greater(one.Cost, 0, one.BuildingId);
                Assert.IsNotNull(SoundTable.Find(one.Sound), $"{one.BuildingId}: no sound '{one.Sound}'");
                Assert.IsTrue(one.Full || one.Stamina > 0, $"{one.BuildingId} gives nothing");
                Assert.AreEqual(one.Buff != null, one.Percent > 0 && one.Minutes > 0f, one.BuildingId);
            }
            Assert.IsFalse(BuildingServices.TryGet("EV001", out _), "the festival is no house");
            Assert.IsFalse(BuildingServices.TryGet("RS001", out _));
        }

        [Test]
        public void AMealAndABed_CostTen_AndGiveThirty()
        {
            Assert.AreEqual("+30 stamina", Buys("SV001"));
            Assert.AreEqual(130f, hero.CurrentStamina, .01f);
            Assert.AreEqual(990, purse.Gold);
            Assert.AreEqual(100, hero.CurrentHp, "a tavern is no doctor");
        }

        [Test]
        public void HotSpring_RestoresFiftyForTwentyFive()
        {
            Assert.AreEqual("+50 stamina", Buys("SE001"));
            Assert.AreEqual(150f, hero.CurrentStamina, .01f);
            Assert.AreEqual(975, purse.Gold);
        }

        [Test]
        public void ItNeverTellsMoreThanItGave()
        {
            hero.ApplyRuntimeVitals(100f, 188f, 200f, 200f);
            Assert.AreEqual("+12 stamina", Buys("SV001"));
        }

        [Test]
        public void WhoeverIsRested_IsNotMadeToPay()
        {
            hero.ApplyRuntimeVitals(100f, 200f, 200f, 200f);
            Assert.AreEqual("stamina is full", BuildingServices.Refusal(The("SV001"), hero, 1000));
            Assert.AreEqual("stamina is full", BuildingServices.Refusal(The("SE001"), hero, 1000));
            Assert.IsNull(BuildingServices.Refusal(The("SV004"), hero, 1000), "a hotel also heals");
            hero.ApplyRuntimeVitals(200f, 200f, 200f, 200f);
            Assert.AreEqual("you are fit and well", BuildingServices.Refusal(The("SV004"), hero, 1000));
            Assert.IsNull(BuildingServices.Refusal(The("SV002"), hero, 1000), "its meal also makes attacks stronger");
            Assert.IsFalse(BuildingServices.TryUse("SV001", out _));
            Assert.AreEqual(1000, purse.Gold);
        }

        [Test]
        public void WithoutTheGold_InRuins_OrDead_ThereIsNothing()
        {
            Assert.AreEqual("need 80G", BuildingServices.Refusal(The("SV004"), hero, 79));
            Assert.AreEqual("repair it first", BuildingServices.Refusal(The("SV004"), hero, 1000, true));
            Assert.AreEqual("not now", BuildingServices.Refusal(The("SV004"), null, 1000));
            hero.ApplyRuntimeVitals(0f, 100f, 200f, 200f);
            Assert.AreEqual("not now", BuildingServices.Refusal(The("SV004"), hero, 1000), "a room does not wake the dead");
        }

        [Test]
        public void ARoom_GivesEverythingBack()
        {
            Assert.AreEqual("Fit and well", Buys("SV004"));
            Assert.AreEqual(200, hero.CurrentHp);
            Assert.AreEqual(200f, hero.CurrentStamina, .01f);
            Assert.AreEqual(920, purse.Gold);
        }

        [Test]
        public void ARestaurant_AlsoMakesTheHeroStronger_ForAWhile()
        {
            float before = hero.Attack;
            Assert.AreEqual("+20 stamina · Buff ATK +8% · 5 min", Buys("SV002"));
            Assert.AreEqual(before * 1.08f, hero.Attack, .01f);
            hero.RestoreStamina(500f);
            Assert.AreEqual("stamina is full", BuildingServices.Refusal(The("SV002"), hero, 1000), "the strength is still there, so a second meal would change nothing");
        }

        [Test]
        public void Coffee_ComesBitByBit_AndOnlyOnce()
        {
            Assert.AreEqual("+90 stamina in 3 min", Buys("SV003"));
            Assert.AreEqual(100f, hero.CurrentStamina, .01f, "not at once");
            Assert.AreEqual("it still works", BuildingServices.Refusal(The("SV003"), hero, 1000));
            var drip = typeof(FoodBuffRuntimeBridge).GetMethod("Drip", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            for (int i = 0; i < 180 * 60; i++) drip.Invoke(null, new object[] { 1f / 60f });
            Assert.AreEqual(190f, hero.CurrentStamina, .01f, "ninety in three minutes, at sixty pictures a second");
            StringAssert.Contains("Food and services:\n+30 stamina a minute (180s)", FoodBuffRuntimeBridge.BuildStatusLineEnglish());
        }

        [Test]
        public void AMassage_MakesRoom_AndThenFillsIt()
        {
            hero.ApplyRuntimeVitals(100f, 150f, 200f, 200f);
            Assert.AreEqual("+90 stamina · Buff Stamina +20% · 5 min", Buys("SE002"));
            Assert.AreEqual(240f, hero.MaxStamina, .01f);
            Assert.AreEqual(240f, hero.CurrentStamina, .01f);
            Assert.AreEqual(200f, hero.PlainMaxStamina, .01f);
            FoodBuffRuntimeBridge.ClearForTests();                                                           // five minutes later
            hero.StretchStamina();
            Assert.AreEqual(200f, hero.MaxStamina, .01f);
            Assert.AreEqual(200f, hero.CurrentStamina, .01f);
        }

        [Test]
        public void ATreatment_HealsAndHardens()
        {
            Assert.AreEqual("Fit and well · Buff DEF +10% · 10 min", Buys("SE003"));
            Assert.AreEqual(200, hero.CurrentHp);
            Assert.AreEqual(90, FoodBuffRuntimeBridge.ApplyDefReduction(100));
        }

        /// <summary>A bowl of soup used to cut a long and strong effect down to its own few minutes, and to lift itself to the other's strength.</summary>
        [Test]
        public void AShortMeal_DoesNotCutALongEffectShort()
        {
            FoodBuffRuntimeBridge.Give(FoodBuffStatKind.DEF, 10, 600f);
            FoodBuffRuntimeBridge.Give(FoodBuffStatKind.DEF, 5, 60f);
            StringAssert.Contains("DEF +10% (600s)", FoodBuffRuntimeBridge.BuildStatusLineEnglish());
        }
    }
}
