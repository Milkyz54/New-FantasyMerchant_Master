using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>
    /// Pure-C# loader/lookup for <c>Resources/Data/DialogueData.json</c>.
    /// Owns its own 5-stage taxonomy (Stranger/Friend/CloseFriend/Romantic/Married)
    /// from the design doc, computed directly from red + pink heart counts —
    /// independent of <see cref="NPCRelationshipSystem.GetStage"/> so we do not
    /// have to change the existing enum.
    ///
    /// Provides anti-repeat random line selection per <c>(npcId, stage)</c> pair,
    /// plus a fallback rule that walks toward the closest stage with content if
    /// the requested stage is empty.
    /// </summary>
    public sealed class DialogueCatalog
    {
        public enum Stage
        {
            Stranger = 0,
            Friend = 1,
            CloseFriend = 2,
            Romantic = 3,
            Married = 4
        }

        private const string ResourcesPath = "Data/DialogueData";

        private static DialogueCatalog _instance;
        public static DialogueCatalog Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new DialogueCatalog();
                    _instance.LoadFromResources();
                }
                return _instance;
            }
        }

        // ===== JSON DTOs (JsonUtility serializable) =====

        [Serializable]
        private class Root
        {
            public int version;
            public NpcEntry[] npcs;
        }

        [Serializable]
        private class NpcEntry
        {
            public string id;
            public string[] stranger;
            public string[] friend;
            public string[] closeFriend;
            public string[] romantic;
            public string[] married;
        }

        // ===== Internal state =====

        private readonly Dictionary<string, NpcEntry> entriesById =
            new Dictionary<string, NpcEntry>(StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, int> lastShownIndex =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        public bool IsLoaded { get; private set; }
        public int NpcCount => entriesById.Count;

        // ===== Public API =====

        /// <summary>
        /// Map raw heart counts + married flag to the 5-stage taxonomy from the
        /// design doc:
        ///   married → Married
        ///   pink ≥ 1 OR red ≥ 9 → Romantic
        ///   red 6-8 → CloseFriend
        ///   red 3-5 → Friend
        ///   red 0-2 → Stranger
        /// </summary>
        public static Stage StageFromHearts(int redHearts, int pinkHearts, bool married)
        {
            if (married)
            {
                return Stage.Married;
            }

            if (pinkHearts > 0 || redHearts >= 9)
            {
                return Stage.Romantic;
            }

            if (redHearts >= 6)
            {
                return Stage.CloseFriend;
            }

            if (redHearts >= 3)
            {
                return Stage.Friend;
            }

            return Stage.Stranger;
        }

        public bool HasNpc(string npcId)
        {
            return !string.IsNullOrWhiteSpace(npcId) && entriesById.ContainsKey(npcId.Trim());
        }

        /// <summary>
        /// Returns a random line for the given NPC + stage. Uses
        /// <see cref="UnityEngine.Random"/> so callers do not need to seed.
        /// </summary>
        public string GetLine(string npcId, Stage stage)
        {
            string[] lines = ResolveLines(npcId, stage);
            if (lines == null || lines.Length == 0)
            {
                return null;
            }

            string key = MakeKey(npcId, stage);
            int previous = lastShownIndex.TryGetValue(key, out int p) ? p : -1;
            int idx = PickNonRepeatingIndex(lines.Length, previous);
            lastShownIndex[key] = idx;
            return lines[idx];
        }

        /// <summary>
        /// Deterministic variant used by tests so we can assert anti-repeat
        /// behaviour without relying on <see cref="UnityEngine.Random"/>.
        /// </summary>
        public string GetLineWithRng(string npcId, Stage stage, System.Random rng)
        {
            string[] lines = ResolveLines(npcId, stage);
            if (lines == null || lines.Length == 0)
            {
                return null;
            }

            string key = MakeKey(npcId, stage);
            int previous = lastShownIndex.TryGetValue(key, out int p) ? p : -1;
            int idx = PickNonRepeatingIndexDeterministic(lines.Length, previous, rng);
            lastShownIndex[key] = idx;
            return lines[idx];
        }

        public IEnumerable<string> GetAllNpcIds()
        {
            return entriesById.Keys;
        }

        /// <summary>
        /// Returns the full pool of lines registered for the requested NPC +
        /// stage, including fallback resolution for empty buckets. Intended
        /// for diagnostic context-menus, not for normal runtime selection
        /// (use <see cref="GetLine"/> for that, which also applies
        /// anti-repeat tracking).
        /// </summary>
        public string[] GetLinesForStage(string npcId, Stage stage)
        {
            string[] resolved = ResolveLines(npcId, stage);
            return resolved ?? Array.Empty<string>();
        }

        /// <summary>Forces a reload — intended for tests / debug only.</summary>
        public void ReloadFromResources()
        {
            entriesById.Clear();
            lastShownIndex.Clear();
            IsLoaded = false;
            LoadFromResources();
        }

        // ===== Internals =====

        private void LoadFromResources()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcesPath);
            if (asset == null)
            {
                Debug.LogWarning("[DialogueCatalog] Could not load Resources/" + ResourcesPath
                    + " — dialogue lines will be empty.");
                IsLoaded = false;
                return;
            }

            Root root;
            try
            {
                root = JsonUtility.FromJson<Root>(asset.text);
            }
            catch (Exception ex)
            {
                Debug.LogError("[DialogueCatalog] JSON parse failed: " + ex.Message);
                IsLoaded = false;
                return;
            }

            if (root == null || root.npcs == null)
            {
                Debug.LogWarning("[DialogueCatalog] DialogueData root or npcs array missing.");
                IsLoaded = false;
                return;
            }

            for (int i = 0; i < root.npcs.Length; i++)
            {
                NpcEntry e = root.npcs[i];
                if (e == null || string.IsNullOrWhiteSpace(e.id))
                {
                    continue;
                }
                entriesById[e.id.Trim()] = e;
            }

            IsLoaded = entriesById.Count > 0;
            Debug.Log("[DialogueCatalog] Loaded " + entriesById.Count + " NPC dialogue entries.");
        }

        private string[] ResolveLines(string npcId, Stage stage)
        {
            if (string.IsNullOrWhiteSpace(npcId))
            {
                return null;
            }

            if (!entriesById.TryGetValue(npcId.Trim(), out NpcEntry entry) || entry == null)
            {
                return null;
            }

            // Primary stage lookup, plus a fallback chain that walks toward
            // nearby stages so the player never sees an empty line just because
            // the writer skipped one stage for a particular NPC.
            for (int offset = 0; offset < 5; offset++)
            {
                int below = (int)stage - offset;
                int above = (int)stage + offset;

                if (below >= 0)
                {
                    string[] tryLines = StageArray(entry, (Stage)below);
                    if (tryLines != null && tryLines.Length > 0)
                    {
                        return tryLines;
                    }
                }

                if (above != below && above <= (int)Stage.Married)
                {
                    string[] tryLines = StageArray(entry, (Stage)above);
                    if (tryLines != null && tryLines.Length > 0)
                    {
                        return tryLines;
                    }
                }
            }

            return null;
        }

        private static string[] StageArray(NpcEntry entry, Stage stage)
        {
            switch (stage)
            {
                case Stage.Stranger: return entry.stranger;
                case Stage.Friend: return entry.friend;
                case Stage.CloseFriend: return entry.closeFriend;
                case Stage.Romantic: return entry.romantic;
                case Stage.Married: return entry.married;
                default: return null;
            }
        }

        private static string MakeKey(string npcId, Stage stage)
        {
            return (npcId ?? string.Empty).ToLowerInvariant() + "|" + (int)stage;
        }

        private static int PickNonRepeatingIndex(int length, int previous)
        {
            if (length <= 1)
            {
                return 0;
            }

            int idx = UnityEngine.Random.Range(0, length);
            if (idx == previous)
            {
                idx = (idx + 1) % length;
            }
            return idx;
        }

        private static int PickNonRepeatingIndexDeterministic(int length, int previous, System.Random rng)
        {
            if (length <= 1)
            {
                return 0;
            }

            int idx = rng.Next(0, length);
            if (idx == previous)
            {
                idx = (idx + 1) % length;
            }
            return idx;
        }
    }
}
