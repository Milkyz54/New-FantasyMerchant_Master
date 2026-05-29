using System;
using System.Collections.Generic;
using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.Fishing;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class FishingSystemTests
    {
        private const int RollSamples = 10000;

        [SetUp]
        public void SetUp()
        {
            ResetStaticSingletonProperty(typeof(InventorySystem), "Instance");
        }

        [TearDown]
        public void TearDown()
        {
            ResetStaticSingletonProperty(typeof(InventorySystem), "Instance");
        }

        [Test]
        public void RollFish_CommonRate_IsCorrectDistribution()
        {
            UnityEngine.Random.InitState(20260520);
            RunWithFishing(fishing =>
            {
                int common = 0;
                for (int i = 0; i < RollSamples; i++)
                {
                    string id = fishing.RollFishItemId();
                    if (IsCommonFish(id))
                    {
                        common++;
                    }
                }

                float ratio = common / (float)RollSamples;
                Assert.GreaterOrEqual(ratio, 0.78f, "Common share too low: " + ratio);
                Assert.LessOrEqual(ratio, 0.82f, "Common share too high: " + ratio);
            });
        }

        [Test]
        public void RollFish_RareRate_IsCorrectDistribution()
        {
            UnityEngine.Random.InitState(20260521);
            RunWithFishing(fishing =>
            {
                int rare = 0;
                for (int i = 0; i < RollSamples; i++)
                {
                    string id = fishing.RollFishItemId();
                    if (IsRareFish(id))
                    {
                        rare++;
                    }
                }

                float ratio = rare / (float)RollSamples;
                Assert.GreaterOrEqual(ratio, 0.16f, "Rare share too low: " + ratio);
                Assert.LessOrEqual(ratio, 0.20f, "Rare share too high: " + ratio);
            });
        }

        [Test]
        public void RollFish_LegendaryRate_IsCorrectDistribution()
        {
            UnityEngine.Random.InitState(20260522);
            RunWithFishing(fishing =>
            {
                int legendary = 0;
                for (int i = 0; i < RollSamples; i++)
                {
                    string id = fishing.RollFishItemId();
                    if (IsLegendaryFish(id))
                    {
                        legendary++;
                    }
                }

                float ratio = legendary / (float)RollSamples;
                Assert.GreaterOrEqual(ratio, 0.01f, "Legendary share too low: " + ratio);
                Assert.LessOrEqual(ratio, 0.03f, "Legendary share too high: " + ratio);
            });
        }

        [Test]
        public void RollFish_ReturnsValidItemId()
        {
            UnityEngine.Random.InitState(42);
            RunWithFishing(fishing =>
            {
                ItemDatabase.EnsureLoaded();
                var seen = new HashSet<string>();
                for (int i = 0; i < 500; i++)
                {
                    string id = fishing.RollFishItemId();
                    seen.Add(id);
                    Assert.IsTrue(ItemDatabase.TryGetItem(id, out ItemDbEntry entry), id);
                    Assert.IsNotNull(entry);
                }

                Assert.GreaterOrEqual(seen.Count, 4, "expected variety across rolls");
            });
        }

        [Test]
        public void GrantFish_AddsItemToInventory()
        {
            var invGo = new GameObject("inv_fishing_test");
            var fishGo = new GameObject("fishing_test");
            try
            {
                InventorySystem inventory = invGo.AddComponent<InventorySystem>();
                inventory.Initialize();
                FishingSystem fishing = fishGo.AddComponent<FishingSystem>();

                Assert.AreEqual(0, inventory.GetCount("fish_red"));
                fishing.GrantFishToInventory("fish_red");
                Assert.AreEqual(1, inventory.GetCount("fish_red"));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(fishGo);
                UnityEngine.Object.DestroyImmediate(invGo);
            }
        }

        private static void RunWithFishing(Action<FishingSystem> body)
        {
            var go = new GameObject("FishingSystemTests_temp");
            FishingSystem fishing = go.AddComponent<FishingSystem>();
            try
            {
                body(fishing);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        private static bool IsCommonFish(string id)
        {
            return id == "fish_red" || id == "fish_carp";
        }

        private static bool IsRareFish(string id)
        {
            return id == "fish_gold" || id == "fish_marlin";
        }

        private static bool IsLegendaryFish(string id)
        {
            return id == "fish_dragon" || id == "fish_sword";
        }

        private static void ResetStaticSingletonProperty(System.Type type, string propertyName)
        {
            PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { null });
        }
    }
}
