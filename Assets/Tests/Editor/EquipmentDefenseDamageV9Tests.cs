using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// DEF was shown, upgraded and worn out, and never used: the hero took full damage in any armor.
    /// Owner decision 2026-12-19: damage × 100 / (100 + DEF); helmets count; broken gear protects nothing.
    /// </summary>
    public sealed class EquipmentDefenseDamageV9Tests
    {
        private const string Shield = "MagicShield";   // DEF 25
        private const string ThinArmor = "AR-MC02";    // DEF 5
        private const string Robe = "AR-MC03";         // DEF 12
        private const string BestArmor = "AR-PL04";    // DEF 70
        private const string Helmet = "AR-MC01";       // DEF 3

        private GameObject host;
        private PlayerStats hero;
        private PlayerStats previousHero;
        private EquipmentSystem gear;
        private string heroId;
        private string headKey;
        private string storedHead;
        private string storedDurability;

        [SetUp]
        public void SetUp()
        {
            heroId = HeroFiveSlotEquipmentStore.ResolveActiveHeroId();
            headKey = "fm.hero5slot." + heroId;
            storedHead = Stored(headKey);
            storedDurability = Stored(EquipmentDurabilitySaveBridge.PlayerPrefsKey);
            PlayerPrefs.DeleteKey(headKey);
            HeroFiveSlotEquipmentStore.ClearForTests();

            previousHero = PlayerStats.Instance;
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();
            EquipmentUpgradeTierStore.ClearForTests();
            EquipmentDurabilityStore.ClearForTests();
            FoodBuffRuntimeBridge.ClearForTests();
            EquipmentDefenseDamageBridge.ResetForTests();

            host = new GameObject("__ArmorTest");
            EquipmentIntegrationTestHost.AddEquipmentSystem(host);
            gear = EquipmentSystem.Instance;
            hero = host.AddComponent<PlayerStats>();
            hero.ApplyBaseVitals(1000f, 125f);
            PlayerStats.SetRuntimeInstance(hero);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (TextMesh number in Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None))
            {
                if (number.name == "PlayerDamageText")
                {
                    Object.DestroyImmediate(number.gameObject);
                }
            }

            EquipmentDefenseDamageBridge.ResetForTests();
            EquipmentUpgradeTierStore.ClearForTests();
            EquipmentDurabilityStore.ClearForTests();
            EquipmentIntegrationTestHost.ResetEquipmentAndInventorySingletons();
            Object.DestroyImmediate(host);
            typeof(PlayerStats).GetProperty("Instance", BindingFlags.Static | BindingFlags.Public)
                .SetValue(null, previousHero);
            Restore(headKey, storedHead);
            Restore(EquipmentDurabilitySaveBridge.PlayerPrefsKey, storedDurability);
            HeroFiveSlotEquipmentStore.ClearForTests();
        }

        [TestCase(0, 25f)]
        [TestCase(12, 22.321f)]
        [TestCase(25, 20f)]
        [TestCase(70, 14.706f)]
        [TestCase(100, 12.5f)]
        public void Formula_IsTheOneTheOwnerChose(int defense, float left)
        {
            Assert.AreEqual(left, EquipmentDefenseDamageBridge.ReduceDamage(25f, defense), 0.001f);
        }

        [Test]
        public void Formula_IsTunedInTheUpgradeData()
        {
            HeroProgressionDataCatalog.EnsureLoaded();
            Assert.AreEqual(100, HeroProgressionDataCatalog.EquipmentUpgrade.defenseHalfDamageAt);
        }

        [Test]
        public void NoArmor_TakesTheWholeHit()
        {
            Assert.AreEqual(25f, DamageTaken(25, 1), 0.001f);
        }

        [Test]
        public void WornArmor_LowersTheHit()
        {
            gear.ApplyPersistenceEquippedState(null, Shield);
            Assert.AreEqual(20f, DamageTaken(25, 1), 0.001f);
        }

        [Test]
        public void ThinArmor_StillHelpsAgainstASlime()
        {
            gear.ApplyPersistenceEquippedState(null, ThinArmor);
            Assert.AreEqual(95f, DamageTaken(5, 20), 0.001f, "Rounding each hit of 5 back up leaves the armor worthless.");
        }

        [Test]
        public void Helmet_CountsToo_AndTheQPanelShowsIt()
        {
            HeroFiveSlotEquipmentStore.SetEquipped(heroId, EquipmentFiveSlotKind.Head, Helmet);
            Assert.That(EquipmentCharacterPanelStatsBridge.BuildSummaryBlock(), Does.Contain("DEF 3"));
            Assert.AreEqual("DEF +3", EquipmentPanelUiRules.FormatBonusLine(Helmet));

            gear.ApplyPersistenceEquippedState(null, Robe);
            Assert.AreEqual(15, EquipmentDefenseDamageBridge.GetWornDefense());
            Assert.That(EquipmentCharacterPanelStatsBridge.BuildSummaryBlock(), Does.Contain("DEF 15"));
            Assert.AreEqual(2173f, DamageTaken(25, 100), 1.01f, "25 x 100 / 115, a hundred times.");
        }

        [Test]
        public void Upgrades_RaiseTheProtection()
        {
            gear.ApplyPersistenceEquippedState(null, Robe);
            EquipmentUpgradeTierStore.SetTier(Robe, 2);
            Assert.AreEqual(14, EquipmentDefenseDamageBridge.GetWornDefense());
        }

        [Test]
        public void BrokenArmor_ProtectsNothing_UntilRepaired()
        {
            gear.ApplyPersistenceEquippedState(null, Shield);
            EquipmentDurabilityStore.SetCurrent(Shield, 1);
            Assert.AreEqual(20f, DamageTaken(25, 1), 0.001f, "One point left still protects, and is used up.");
            Assert.AreEqual(0, EquipmentDurabilityStore.GetCurrent(Shield));

            Assert.AreEqual(25f, DamageTaken(25, 1), 0.001f, "Broken armor still protects.");
            Assert.That(EquipmentCharacterPanelStatsBridge.BuildSummaryBlock(), Does.Contain("DEF 0"));

            EquipmentDurabilityStore.RestoreToMax(Shield);
            Assert.AreEqual(20f, DamageTaken(25, 1), 0.001f, "Repaired armor does not protect again.");
        }

        /// <summary>The number was drawn at order 0, under the dungeon floor: nobody had ever seen it.</summary>
        [Test]
        public void TheRedNumber_SaysWhatWasTaken_AndIsDrawnAboveMonstersAndBars()
        {
            gear.ApplyPersistenceEquippedState(null, Shield);
            hero.TakeDamage(25);

            TextMesh number = null;
            foreach (TextMesh text in Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None))
            {
                number = text.name == "PlayerDamageText" ? text : number;
            }

            Assert.IsNotNull(number, "No number appeared.");
            Assert.AreEqual("-20", number.text);
            Assert.Greater(number.GetComponent<MeshRenderer>().sortingOrder, 200, "Hidden behind the HP bars.");
        }

        /// <summary>Owner's playtest 2026-12-19: armor went from 100 to 6 in one visit, most of it after dying.</summary>
        [Test]
        public void ADeadHero_DoesNotWearOutHisArmor()
        {
            gear.ApplyPersistenceEquippedState(null, Shield);
            HeroFiveSlotEquipmentStore.SetEquipped(heroId, EquipmentFiveSlotKind.Head, Helmet);
            hero.TakeDamage(5000);
            Assert.AreEqual(0, hero.CurrentHp, "Test setup failed to kill the hero.");
            Assert.AreEqual(99, EquipmentDurabilityStore.GetCurrent(Shield), "The killing blow still counts.");

            for (int i = 0; i < 30; i++)
            {
                hero.TakeDamage(5);
            }

            Assert.AreEqual(99, EquipmentDurabilityStore.GetCurrent(Shield));
            Assert.AreEqual(99, EquipmentDurabilityStore.GetCurrent(Helmet));
        }

        [Test]
        public void TheBestArmorFullyUpgraded_IsNotImmunity()
        {
            gear.ApplyPersistenceEquippedState(null, BestArmor);
            EquipmentUpgradeTierStore.SetTier(BestArmor, 10);
            Assert.AreEqual(153, EquipmentDefenseDamageBridge.GetWornDefense());
            Assert.AreEqual(9f, DamageTaken(25, 1), 0.001f);
            float lava = DamageTaken(1, 100);
            Assert.That(lava, Is.InRange(38f, 41f), "A floor that burns 1 at a time must still burn.");
        }

        private float DamageTaken(int hit, int times)
        {
            float total = 0f;
            for (int i = 0; i < times; i++)
            {
                int before = hero.CurrentHp;
                hero.TakeDamage(hit);
                total += before - hero.CurrentHp;
                hero.Heal(1000);
                if (times > 1)
                {
                    string worn = gear.EquippedArmorId;
                    if (!string.IsNullOrEmpty(worn))
                    {
                        EquipmentDurabilityStore.RestoreToMax(worn);
                    }

                    EquipmentDurabilityStore.RestoreToMax(Helmet);
                }
            }

            return total;
        }

        private static string Stored(string key)
        {
            return PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null;
        }

        private static void Restore(string key, string value)
        {
            if (value == null)
            {
                PlayerPrefs.DeleteKey(key);
            }
            else
            {
                PlayerPrefs.SetString(key, value);
            }

            PlayerPrefs.Save();
        }
    }
}
