using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.Map;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class MainFarmPlayAreaRulesTests
    {
        [Test]
        public void IsMainFarmPlayArea_OnlyMainScene()
        {
            Assert.IsTrue(MainFarmPlayAreaRules.IsMainFarmPlayArea("Main"));
            Assert.IsTrue(MainFarmPlayAreaRules.IsMainFarmPlayArea(" main "));
            Assert.IsFalse(MainFarmPlayAreaRules.IsMainFarmPlayArea("ForestZone"));
            Assert.IsFalse(MainFarmPlayAreaRules.IsMainFarmPlayArea(string.Empty));
        }

        [Test]
        public void ApplyFullMainPlayArea_MatchesMainPlayBounds()
        {
            GameObject go = new GameObject("FarmZoneLayoutTest");
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();

            MainSceneFarmZoneLayoutRules.ApplyFullMainPlayArea(col);

            Assert.AreEqual(new Vector2(320f, 200f), col.size);
            Assert.AreEqual(Vector3.zero, go.transform.position);
            Assert.IsTrue(col.isTrigger);

            Object.DestroyImmediate(go);
        }
    }

    public sealed class FarmDecorationPanelZoneRulesTests
    {
        [Test]
        public void CanUseDecorationPanel_AnywhereOnMainScene()
        {
            Assert.IsTrue(FarmDecorationPanelZoneRules.CanUseDecorationPanel(
                ZoneType.Farm,
                FarmDecorationPanelZoneRules.MainSceneName));
            Assert.IsTrue(FarmDecorationPanelZoneRules.CanUseDecorationPanel(
                ZoneType.Path,
                FarmDecorationPanelZoneRules.MainSceneName));
            Assert.IsTrue(FarmDecorationPanelZoneRules.CanUseDecorationPanel(
                ZoneType.City,
                FarmDecorationPanelZoneRules.MainSceneName));
            Assert.IsFalse(FarmDecorationPanelZoneRules.CanUseDecorationPanel(
                ZoneType.Farm,
                "ForestZone"));
            Assert.IsTrue(FarmDecorationPanelZoneRules.CanUseDecorationPanel(
                ZoneType.Farm,
                FarmDecorationPanelZoneRules.MainSceneName,
                isInsideHouseInterior: true));
        }
    }

    public sealed class FarmDecorationPanelToggleRulesTests
    {
        [Test]
        public void ComputeNextOpenState_TogglesWhenAllowed()
        {
            Assert.IsTrue(FarmDecorationPanelToggleRules.ComputeNextOpenState(isOpen: false, canUsePanel: true));
            Assert.IsFalse(FarmDecorationPanelToggleRules.ComputeNextOpenState(isOpen: true, canUsePanel: true));
            Assert.IsFalse(FarmDecorationPanelToggleRules.ComputeNextOpenState(isOpen: true, canUsePanel: false));
        }

        [Test]
        public void ShouldClose_WhenLeftMainFarmPlayArea()
        {
            Assert.IsTrue(FarmDecorationPanelToggleRules.ShouldClose(isOpen: true, canUsePanel: false));
            Assert.IsFalse(FarmDecorationPanelToggleRules.ShouldClose(isOpen: true, canUsePanel: true));
            Assert.IsFalse(FarmDecorationPanelToggleRules.ShouldClose(isOpen: false, canUsePanel: false));
        }
    }

    public sealed class FarmDecorationPanelCandidateRulesTests
    {
        private GameObject heroGo;

        [SetUp]
        public void SetUp()
        {
            ItemDatabase.EnsureLoaded();
            ClearSingleton(typeof(HeroInventorySystem), "Instance");
            heroGo = new GameObject("HeroInventoryTest");
            heroGo.AddComponent<HeroInventorySystem>().RegisterInstanceForEditModeTests();
        }

        [TearDown]
        public void TearDown()
        {
            ClearSingleton(typeof(HeroInventorySystem), "Instance");
            if (heroGo != null)
            {
                Object.DestroyImmediate(heroGo);
            }
        }

        [Test]
        public void CollectHeroBagDecorationCandidates_FindsFarmDecoItems()
        {
            string heroId = HeroProgressionRules.MerchantHeroId;
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(heroId, "FarmDecoSp01", 2));
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(heroId, "Hoe", 1));

            System.Collections.Generic.List<FarmDecorationPanelCandidateRules.DecorationCandidate> list =
                FarmDecorationPanelCandidateRules.CollectHeroBagDecorationCandidates();

            Assert.AreEqual(1, list.Count);
            Assert.AreEqual("FarmDecoSp01", list[0].ItemId);
            Assert.AreEqual(2, list[0].BagCount);
        }

        private static void ClearSingleton(System.Type type, string propertyName)
        {
            System.Reflection.PropertyInfo prop = type.GetProperty(propertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
            prop?.SetValue(null, null);
        }
    }
}
