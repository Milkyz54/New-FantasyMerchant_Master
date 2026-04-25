using FantasyMerchant.Farm;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class StaminaCostTableTests
    {
        [Test]
        public void Initialize_ReadsActionCostFromCsvTextAsset()
        {
            var go = new GameObject("stamina-table");
            var table = go.AddComponent<StaminaCostTable>();

            var csv = new TextAsset("Action,Cost\nPlant,2\nHarvest,3\n");
            FieldInfo field = typeof(StaminaCostTable).GetField("staminaCostCsv", BindingFlags.Instance | BindingFlags.NonPublic);
            field.SetValue(table, csv);

            table.Initialize();

            Assert.AreEqual(2f, table.GetCost("Plant"));
            Assert.AreEqual(3f, table.GetCost("Harvest"));
            Object.DestroyImmediate(go);
        }
    }
}
