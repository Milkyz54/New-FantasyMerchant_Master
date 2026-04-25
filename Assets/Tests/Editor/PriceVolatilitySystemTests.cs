using FantasyMerchant.Economy;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class PriceVolatilitySystemTests
    {
        [Test]
        public void Apply_UsesCsvMultiplier()
        {
            var go = new GameObject("volatility");
            var system = go.AddComponent<PriceVolatilitySystem>();
            SetField(system, "volatilityCsv", new TextAsset("ItemID,Multiplier\nTurnip,1.5\n"));
            system.Initialize();

            int priced = system.Apply("Turnip", 10);
            Assert.AreEqual(15, priced);
            Object.DestroyImmediate(go);
        }

        private static void SetField(Object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
            field.SetValue(target, value);
        }
    }
}
