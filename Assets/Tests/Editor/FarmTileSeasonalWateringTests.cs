using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class FarmTileSeasonalWateringTests
    {
        [Test]
        public void AdvanceDaySeasonal_RainAutoWaters_GrowsWithoutManualWater()
        {
            var go = new GameObject("tile");
            var tile = go.AddComponent<FarmTile>();
            var crop = ScriptableObject.CreateInstance<CropData>();
            SetField(crop, "cropId", "Turnip");
            SetField(crop, "growDays", 1);

            tile.Plant(crop);
            tile.AdvanceDaySeasonal(1f, SeasonType.Rainy, WeatherType.SteadyRain);

            Assert.IsTrue(tile.IsReady);
            Object.DestroyImmediate(crop);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void AdvanceDaySeasonal_SummerTwoDryDays_EntersWilt()
        {
            var go = new GameObject("tile");
            var tile = go.AddComponent<FarmTile>();
            var crop = ScriptableObject.CreateInstance<CropData>();
            SetField(crop, "cropId", "Turnip");
            SetField(crop, "growDays", 5);

            tile.Plant(crop);
            tile.Water();
            tile.AdvanceDaySeasonal(1f, SeasonType.Summer, WeatherType.Sunny);
            tile.AdvanceDaySeasonal(1f, SeasonType.Summer, WeatherType.Sunny);
            tile.AdvanceDaySeasonal(1f, SeasonType.Summer, WeatherType.Sunny);

            Assert.IsTrue(tile.IsWilted);
            Object.DestroyImmediate(crop);
            Object.DestroyImmediate(go);
        }

        private static void SetField(Object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            field.SetValue(target, value);
        }
    }
}
