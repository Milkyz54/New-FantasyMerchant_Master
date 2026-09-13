using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// PlayMode tests for Phase 4 checkpoints:
    ///   4b — winter planting denial (§6.2)
    ///   4c — MagicFruit sunny-only gate (§4.2)
    ///   4d — per-crop growth speed multiplier (§4–§7)
    ///
    /// Strategy: tests call pure-logic methods directly
    /// (SeasonalCropPlantingRules, SeasonalCropGrowthRules) so they do NOT
    /// need a full scene, player, or InventorySystem — just the logic layer.
    /// This mirrors how SeasonalCropRulesTests (EditMode 8/8) already work,
    /// but runs under [UnityTest] so they appear in the PlayMode tab.
    /// </summary>
    public class SeasonalPlantingPlayModeTests
    {
        // ─────────────────────────────────────────────
        // CHECKPOINT 4b — Winter planting denial (§6.2)
        // ─────────────────────────────────────────────

        /// <summary>Tomato has SeasonSpec "Summer|Rainy" → denied in Winter.</summary>
        [UnityTest]
        public IEnumerator Checkpoint4b_Tomato_Winter_IsDenied()
        {
            bool denied = SeasonalCropPlantingRules.TryGetDenialMessage(
                cropId: "Tomato",
                seasonSpec: "Summer|Rainy",
                season: SeasonType.Winter,
                weather: WeatherType.Sunny,
                cropDisplayName: "Tomato",
                out string msg);

            Assert.IsTrue(denied, "Tomato should be denied in Winter.");
            Assert.IsTrue(msg.Contains("winter") || msg.Contains("Winter"),
                $"Message should mention winter. Got: '{msg}'");
            yield return null;
        }

        /// <summary>Grape denied in Winter.</summary>
        [UnityTest]
        public IEnumerator Checkpoint4b_Grape_Winter_IsDenied()
        {
            bool denied = SeasonalCropPlantingRules.TryGetDenialMessage(
                cropId: "Grape",
                seasonSpec: "Summer|Rainy",
                season: SeasonType.Winter,
                weather: WeatherType.Sunny,
                cropDisplayName: "Grape",
                out string msg);

            Assert.IsTrue(denied, "Grape should be denied in Winter.");
            Assert.IsTrue(msg.Contains("winter") || msg.Contains("Winter"),
                $"Message should mention winter. Got: '{msg}'");
            yield return null;
        }

        /// <summary>Chili denied in Winter.</summary>
        [UnityTest]
        public IEnumerator Checkpoint4b_Chili_Winter_IsDenied()
        {
            bool denied = SeasonalCropPlantingRules.TryGetDenialMessage(
                cropId: "Chili",
                seasonSpec: "Summer|Rainy",
                season: SeasonType.Winter,
                weather: WeatherType.Sunny,
                cropDisplayName: "Chili",
                out string msg);

            Assert.IsTrue(denied, "Chili should be denied in Winter.");
            yield return null;
        }

        /// <summary>BellPepper denied in Winter.</summary>
        [UnityTest]
        public IEnumerator Checkpoint4b_BellPepper_Winter_IsDenied()
        {
            bool denied = SeasonalCropPlantingRules.TryGetDenialMessage(
                cropId: "BellPepper",
                seasonSpec: "Summer|Rainy",
                season: SeasonType.Winter,
                weather: WeatherType.Sunny,
                cropDisplayName: "Bell Pepper",
                out string msg);

            Assert.IsTrue(denied, "BellPepper should be denied in Winter.");
            yield return null;
        }

        /// <summary>Grass (SeasonSpec "Any") is allowed in Winter — no denial.</summary>
        [UnityTest]
        public IEnumerator Checkpoint4b_Grass_Winter_IsAllowed()
        {
            bool denied = SeasonalCropPlantingRules.TryGetDenialMessage(
                cropId: "Grass",
                seasonSpec: "Any",
                season: SeasonType.Winter,
                weather: WeatherType.Sunny,
                cropDisplayName: "Grass",
                out _);

            Assert.IsFalse(denied, "Grass (Any season) should be allowed in Winter.");
            yield return null;
        }

        /// <summary>Cucumber (SeasonSpec "Any") is allowed in Winter — no denial.</summary>
        [UnityTest]
        public IEnumerator Checkpoint4b_Cucumber_Winter_IsAllowed()
        {
            bool denied = SeasonalCropPlantingRules.TryGetDenialMessage(
                cropId: "Cucumber",
                seasonSpec: "Any",
                season: SeasonType.Winter,
                weather: WeatherType.Sunny,
                cropDisplayName: "Cucumber",
                out _);

            Assert.IsFalse(denied, "Cucumber (Any season) should be allowed in Winter.");
            yield return null;
        }

        // ─────────────────────────────────────────────────────
        // CHECKPOINT 4c — MagicFruit sunny-only gate (§4.2)
        // ─────────────────────────────────────────────────────

        /// <summary>MagicFruit in Summer + Sunny → allowed.</summary>
        [UnityTest]
        public IEnumerator Checkpoint4c_MagicFruit_Summer_Sunny_IsAllowed()
        {
            bool denied = SeasonalCropPlantingRules.TryGetDenialMessage(
                cropId: "MagicFruit",
                seasonSpec: "Summer",
                season: SeasonType.Summer,
                weather: WeatherType.Sunny,
                cropDisplayName: "Magic Fruit",
                out _);

            Assert.IsFalse(denied, "MagicFruit should be allowed in Summer + Sunny.");
            yield return null;
        }

        /// <summary>MagicFruit in Summer + Rainy → denied (not sunny).</summary>
        [UnityTest]
        public IEnumerator Checkpoint4c_MagicFruit_Summer_Rainy_IsDenied()
        {
            bool denied = SeasonalCropPlantingRules.TryGetDenialMessage(
                cropId: "MagicFruit",
                seasonSpec: "Summer",
                season: SeasonType.Summer,
                weather: WeatherType.Rainy,
                cropDisplayName: "Magic Fruit",
                out string msg);

            Assert.IsTrue(denied, "MagicFruit should be denied on rainy day.");
            Assert.IsTrue(msg.Contains("sunny") || msg.Contains("Sunny"),
                $"Message should mention sunny. Got: '{msg}'");
            yield return null;
        }

        /// <summary>MagicFruit in Rainy season → denied (wrong season).</summary>
        [UnityTest]
        public IEnumerator Checkpoint4c_MagicFruit_RainySeason_IsDenied()
        {
            bool denied = SeasonalCropPlantingRules.TryGetDenialMessage(
                cropId: "MagicFruit",
                seasonSpec: "Summer",
                season: SeasonType.Rainy,
                weather: WeatherType.Sunny,
                cropDisplayName: "Magic Fruit",
                out string msg);

            Assert.IsTrue(denied, "MagicFruit should be denied outside Summer.");
            Assert.IsTrue(msg.Contains("season") || msg.Contains("Season"),
                $"Message should mention season. Got: '{msg}'");
            yield return null;
        }

        /// <summary>MagicFruit in Winter → denied (wrong season).</summary>
        [UnityTest]
        public IEnumerator Checkpoint4c_MagicFruit_Winter_IsDenied()
        {
            bool denied = SeasonalCropPlantingRules.TryGetDenialMessage(
                cropId: "MagicFruit",
                seasonSpec: "Summer",
                season: SeasonType.Winter,
                weather: WeatherType.Sunny,
                cropDisplayName: "Magic Fruit",
                out _);

            Assert.IsTrue(denied, "MagicFruit should be denied in Winter.");
            yield return null;
        }

        // ──────────────────────────────────────────────────────
        // CHECKPOINT 4d — Growth speed multiplier (§4–§7)
        // ──────────────────────────────────────────────────────

        /// <summary>Tomato in Summer → 1.2x (+20%).</summary>
        [UnityTest]
        public IEnumerator Checkpoint4d_Tomato_Summer_Boost_Is1Point2()
        {
            float mult = SeasonalCropGrowthRules.GetDailyGrowthSpeedMultiplier("Tomato", SeasonType.Summer);
            Assert.AreEqual(1.2f, mult, 0.001f,
                "Tomato Summer growth multiplier should be 1.2.");
            yield return null;
        }

        /// <summary>Cucumber in Rainy → 1.25x (+25%).</summary>
        [UnityTest]
        public IEnumerator Checkpoint4d_Cucumber_Rainy_Boost_Is1Point25()
        {
            float mult = SeasonalCropGrowthRules.GetDailyGrowthSpeedMultiplier("Cucumber", SeasonType.Rainy);
            Assert.AreEqual(1.25f, mult, 0.001f,
                "Cucumber Rainy growth multiplier should be 1.25.");
            yield return null;
        }

        /// <summary>Lettuce in Winter → 1.1x (+10%).</summary>
        [UnityTest]
        public IEnumerator Checkpoint4d_Lettuce_Winter_Boost_Is1Point1()
        {
            float mult = SeasonalCropGrowthRules.GetDailyGrowthSpeedMultiplier("Lettuce", SeasonType.Winter);
            Assert.AreEqual(1.1f, mult, 0.001f,
                "Lettuce Winter growth multiplier should be 1.1.");
            yield return null;
        }

        /// <summary>Tomato in Winter → 1.0x (no boost, wrong season).</summary>
        [UnityTest]
        public IEnumerator Checkpoint4d_Tomato_Winter_NoBoost()
        {
            float mult = SeasonalCropGrowthRules.GetDailyGrowthSpeedMultiplier("Tomato", SeasonType.Winter);
            Assert.AreEqual(1.0f, mult, 0.001f,
                "Tomato in Winter should have no growth boost (1.0).");
            yield return null;
        }

        /// <summary>Grape in Summer → 1.2x.</summary>
        [UnityTest]
        public IEnumerator Checkpoint4d_Grape_Summer_Boost_Is1Point2()
        {
            float mult = SeasonalCropGrowthRules.GetDailyGrowthSpeedMultiplier("Grape", SeasonType.Summer);
            Assert.AreEqual(1.2f, mult, 0.001f,
                "Grape Summer growth multiplier should be 1.2.");
            yield return null;
        }

        /// <summary>Lettuce in Rainy → 1.25x (Rainy boost).</summary>
        [UnityTest]
        public IEnumerator Checkpoint4d_Lettuce_Rainy_Boost_Is1Point25()
        {
            float mult = SeasonalCropGrowthRules.GetDailyGrowthSpeedMultiplier("Lettuce", SeasonType.Rainy);
            Assert.AreEqual(1.25f, mult, 0.001f,
                "Lettuce Rainy growth multiplier should be 1.25.");
            yield return null;
        }

        /// <summary>Apple in Winter → 1.1x.</summary>
        [UnityTest]
        public IEnumerator Checkpoint4d_Apple_Winter_Boost_Is1Point1()
        {
            float mult = SeasonalCropGrowthRules.GetDailyGrowthSpeedMultiplier("Apple", SeasonType.Winter);
            Assert.AreEqual(1.1f, mult, 0.001f,
                "Apple Winter growth multiplier should be 1.1.");
            yield return null;
        }

        /// <summary>Empty cropId → 1.0x (safe fallback).</summary>
        [UnityTest]
        public IEnumerator Checkpoint4d_EmptyCropId_Returns1()
        {
            float mult = SeasonalCropGrowthRules.GetDailyGrowthSpeedMultiplier(string.Empty, SeasonType.Summer);
            Assert.AreEqual(1.0f, mult, 0.001f,
                "Empty cropId should return 1.0 (no crash).");
            yield return null;
        }
    }
}
