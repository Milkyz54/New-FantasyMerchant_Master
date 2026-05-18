using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class FarmLifecycleTests
    {
        [SetUp]
        public void SetUp()
        {
            DestroyAllDailyCycleHosts();
        }

        [TearDown]
        public void TearDown()
        {
            DestroyAllDailyCycleHosts();
        }

        private static void DestroyAllDailyCycleHosts()
        {
            DailyCycleSystem[] cycles = UnityEngine.Object.FindObjectsByType<DailyCycleSystem>(
                UnityEngine.FindObjectsInactive.Include,
                UnityEngine.FindObjectsSortMode.None);
            for (int i = 0; i < cycles.Length; i++)
            {
                if (cycles[i] != null)
                {
                    UnityEngine.Object.DestroyImmediate(cycles[i].gameObject);
                }
            }
        }

        [Test]
        public void WateredTile_GrowsOnDayAdvance_AndBecomesReady()
        {
            var dailyGo = new GameObject("daily");
            var farmGo = new GameObject("farm");
            var tileGo = new GameObject("tile");
            var tableGo = new GameObject("table");
            var fatigueGo = new GameObject("fatigue");
            var invGo = new GameObject("inv");

            var daily = dailyGo.AddComponent<DailyCycleSystem>();
            var farm = farmGo.AddComponent<FarmSystem>();
            var tile = tileGo.AddComponent<FarmTile>();
            var table = tableGo.AddComponent<StaminaCostTable>();
            var fatigue = fatigueGo.AddComponent<FantasyMerchant.Hero.FatigueSystem>();
            var inventory = invGo.AddComponent<FantasyMerchant.Economy.InventorySystem>();

            daily.Initialize();
            table.Initialize();
            fatigue.Initialize();
            inventory.Initialize();

            InjectPrivateField(farm, "staminaTable", table);
            InjectPrivateField(farm, "fatigue", fatigue);
            InjectPrivateField(farm, "inventory", inventory);
            InjectPrivateField(farm, "dailyCycle", daily);
            farm.Initialize();

            var crop = ScriptableObject.CreateInstance<CropData>();
            InjectPrivateField(crop, "cropId", "Turnip");
            InjectPrivateField(crop, "harvestItemId", "Turnip");
            InjectPrivateField(crop, "growDays", 1);
            InjectPrivateField(crop, "yieldCount", 1);

            Assert.IsTrue(farm.PlantCrop(tile, crop));
            Assert.IsTrue(farm.WaterCrop(tile));

            // Season x weather multipliers can be below 1, so one watered tick may not finish a 1-day crop.
            const int maxDayTicks = 12;
            for (int i = 0; i < maxDayTicks && !tile.IsReady; i++)
            {
                daily.AdvanceDay();
                if (tile.IsReady)
                {
                    break;
                }

                Assert.IsTrue(
                    farm.WaterCrop(tile),
                    "Water failed while waiting for crop ready (stamina may be exhausted).");
            }

            Assert.IsTrue(
                tile.IsReady,
                "Watered crop should become ready within " + maxDayTicks
                + " day ticks (daysGrown=" + tile.DaysGrown + ", growDays=" + crop.GrowDays + ").");

            Object.DestroyImmediate(crop);
            Object.DestroyImmediate(dailyGo);
            Object.DestroyImmediate(farmGo);
            Object.DestroyImmediate(tileGo);
            Object.DestroyImmediate(tableGo);
            Object.DestroyImmediate(fatigueGo);
            Object.DestroyImmediate(invGo);
        }

        private static void InjectPrivateField(Object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            field.SetValue(target, value);
        }
    }
}
