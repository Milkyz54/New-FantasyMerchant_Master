using System.Collections.Generic;
using System.Text.RegularExpressions;
using FantasyMerchant.Farm;
using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class ShopHoursRulesTests
    {
        [Test]
        public void Shops_OpenAtNineAndCloseAtNineteen()
        {
            for (int hour = 0; hour < 24; hour++) Assert.AreEqual(hour >= 9 && hour < 19, ShopHoursRules.IsOpen(hour), hour + ":00");
        }

        [Test]
        public void Notice_IsEnglishAndSaysWhenToComeBack()
        {
            StringAssert.Contains("closed", ShopHoursRules.Notice(19));
            StringAssert.Contains("tomorrow", ShopHoursRules.Notice(19));
            StringAssert.Contains("tomorrow", ShopHoursRules.Notice(23));
            // After midnight and before opening the shop opens later the same day.
            StringAssert.DoesNotContain("tomorrow", ShopHoursRules.Notice(6));
            StringAssert.Contains("9:00", ShopHoursRules.Notice(6));
        }

        [Test]
        public void KeepersData_AgreesWithTheDoors()
        {
            string data = Resources.Load<TextAsset>("Data/NPCData").text;
            MatchCollection open = Regex.Matches(data, "\"shopOpenHour\":\\s*(\\d+)"), close = Regex.Matches(data, "\"shopCloseHour\":\\s*(\\d+)");
            Assert.Greater(open.Count, 0);
            foreach (Match m in open) Assert.AreEqual(ShopHoursRules.OpenHour, int.Parse(m.Groups[1].Value));
            foreach (Match m in close) Assert.AreEqual(ShopHoursRules.CloseHour, int.Parse(m.Groups[1].Value));
        }

        [Test]
        public void EveryAnimalProduct_HasItsOwnPictureInTheBarnAndTheBag()
        {
            ItemDatabase.EnsureLoaded();
            var seen = new HashSet<string>();
            foreach (string animal in new[] { "AN001", "AN002", "AN-NEW01", "AN-NEW02" })
            {
                Assert.IsTrue(ItemDatabase.TryGetAnimalDefinition(animal, out AnimalFarmDefJson def), animal);
                Assert.IsTrue(seen.Add(def.productItemId));
                Assert.IsTrue(WorldArt.Has("p_" + def.productItemId), "barn picture of " + def.productItemId);
                Assert.IsNotNull(WorldArtCatalog.Item(def.productItemId), "icon of " + def.productItemId);
            }
        }
    }
}
