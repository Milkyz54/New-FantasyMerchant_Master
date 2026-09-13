using System;
using System.Collections.Generic;
using FantasyMerchant.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    /// <summary>§D-6 — mirror placed farm decorations + Tab inventory into <see cref="GameSaveFile"/>.</summary>
    public static class FarmDecorationSaveBridge
    {
        public static void PopulateCaptureFields(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            FarmDecorationSystem.EnsureHost();
            FarmDecorationSystem system = FarmDecorationSystem.Instance;
            file.farmDecorations = system == null
                ? Array.Empty<FarmDecorationPlacedEntry>()
                : CopyPlacedEntries(system.GetPlacedEntries());
            file.farmDecorationTabInventory = BuildTabInventorySnapshots();
        }

        public static void ApplyFromSaveFile(GameSaveFile file)
        {
            if (file == null)
            {
                return;
            }

            RestoreTabInventory(file.farmDecorationTabInventory);
            FarmDecorationSystem.EnsureHost();
            FarmDecorationSystem system = FarmDecorationSystem.Instance;
            if (system == null)
            {
                return;
            }

            FarmDecorationPlacedEntry[] rows = file.farmDecorations ?? Array.Empty<FarmDecorationPlacedEntry>();
            system.ReplacePlacedEntriesForTests(rows);
            Scene active = SceneManager.GetActiveScene();
            if (active.IsValid())
            {
                system.RefreshSceneVisuals(active);
            }
        }

        private static FarmDecorationPlacedEntry[] CopyPlacedEntries(
            IReadOnlyList<FarmDecorationPlacedEntry> source)
        {
            if (source == null || source.Count == 0)
            {
                return Array.Empty<FarmDecorationPlacedEntry>();
            }

            var copy = new FarmDecorationPlacedEntry[source.Count];
            for (int i = 0; i < source.Count; i++)
            {
                FarmDecorationPlacedEntry src = source[i];
                if (src == null)
                {
                    continue;
                }

                copy[i] = new FarmDecorationPlacedEntry
                {
                    instanceGuid = src.instanceGuid,
                    itemId = src.itemId,
                    cellX = src.cellX,
                    cellY = src.cellY,
                    rotation = src.rotation
                };
            }

            return copy;
        }

        private static InventoryItemSnapshot[] BuildTabInventorySnapshots()
        {
            var raw = new List<(string itemId, int count)>();
            FarmDecorationTabInventoryRules.CollectNonZeroEntries(raw);
            if (raw.Count == 0)
            {
                return Array.Empty<InventoryItemSnapshot>();
            }

            var rows = new InventoryItemSnapshot[raw.Count];
            for (int i = 0; i < raw.Count; i++)
            {
                (string itemId, int count) row = raw[i];
                rows[i] = new InventoryItemSnapshot
                {
                    itemId = row.itemId,
                    quantity = row.count
                };
            }

            return rows;
        }

        private static void RestoreTabInventory(InventoryItemSnapshot[] rows)
        {
            FarmDecorationTabInventoryBridge.ResetForTests();
            if (rows == null || rows.Length == 0)
            {
                return;
            }

            for (int i = 0; i < rows.Length; i++)
            {
                InventoryItemSnapshot row = rows[i];
                if (row == null || string.IsNullOrWhiteSpace(row.itemId) || row.quantity <= 0)
                {
                    continue;
                }

                FarmDecorationTabInventoryBridge.GrantPurchased(row.itemId.Trim(), row.quantity);
            }
        }
    }
}
