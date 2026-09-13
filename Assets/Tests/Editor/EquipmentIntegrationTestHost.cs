using System.Reflection;
using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Clears runtime bootstrap singletons before equipment integration EditMode tests.</summary>
    internal static class EquipmentIntegrationTestHost
    {
        internal static void ResetEquipmentAndInventorySingletons()
        {
            DestroyIfExists("__EquipmentSystem");
            SetInstanceNull(typeof(EquipmentSystem));
            SetInstanceNull(typeof(InventorySystem));
        }

        internal static EquipmentSystem AddEquipmentSystem(GameObject host)
        {
            EquipmentSystem eq = host.AddComponent<EquipmentSystem>();
            eq.RegisterInstanceForEditModeTests();
            return eq;
        }

        internal static InventorySystem AddMerchantInventory(GameObject host)
        {
            InventorySystem inv = host.AddComponent<InventorySystem>();
            inv.Initialize();
            return inv;
        }

        internal static LedgerSystem AddLedgerWithGold(GameObject host, int gold)
        {
            LedgerSystem ledger = host.AddComponent<LedgerSystem>();
            SetInstance(ledger);
            ledger.Initialize();
            if (gold > 0)
            {
                ledger.RecordIncome("test", gold);
            }

            return ledger;
        }

        internal static void SetInstance(LedgerSystem ledger)
        {
            SetInstanceNull(typeof(LedgerSystem));
            if (ledger == null)
            {
                return;
            }

            PropertyInfo inst = typeof(LedgerSystem).GetProperty(
                "Instance",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            inst?.SetValue(null, ledger);
        }

        private static void DestroyIfExists(string name)
        {
            GameObject go = GameObject.Find(name);
            if (go != null)
            {
                Object.DestroyImmediate(go);
            }
        }

        internal static void SetInstanceNull(System.Type type)
        {
            PropertyInfo inst = type.GetProperty(
                "Instance",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            inst?.SetValue(null, null);
        }
    }
}
