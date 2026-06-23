using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.NPC
{
    /// <summary>§P5-A — loads Resources/Data/HeroSpeechPool.json (Design §19.2).</summary>
    public static class HeroSpeechPoolCatalog
    {
        private const string ResourcePath = "Data/HeroSpeechPool";

        private static bool loaded;
        private static HeroSpeechPoolRootJson root;
        private static readonly List<HeroSpeechPoolEntryJson> entries = new List<HeroSpeechPoolEntryJson>();
        private static readonly Dictionary<string, List<HeroSpeechPoolEntryJson>> byTrigger =
            new Dictionary<string, List<HeroSpeechPoolEntryJson>>(StringComparer.OrdinalIgnoreCase);

        public static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            loaded = true;
            entries.Clear();
            byTrigger.Clear();
            root = null;

            TextAsset ta = Resources.Load<TextAsset>(ResourcePath);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                Debug.LogWarning("[HeroSpeechPoolCatalog] Missing Resources/" + ResourcePath);
                return;
            }

            try
            {
                root = JsonUtility.FromJson<HeroSpeechPoolRootJson>(ta.text);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[HeroSpeechPoolCatalog] Parse failed: " + ex.Message);
                return;
            }

            if (root?.pools == null)
            {
                return;
            }

            for (int i = 0; i < root.pools.Length; i++)
            {
                HeroSpeechPoolEntryJson row = root.pools[i];
                if (row == null || string.IsNullOrWhiteSpace(row.triggerId))
                {
                    continue;
                }

                entries.Add(row);
                string key = row.triggerId.Trim();
                if (!byTrigger.TryGetValue(key, out List<HeroSpeechPoolEntryJson> list))
                {
                    list = new List<HeroSpeechPoolEntryJson>(2);
                    byTrigger[key] = list;
                }

                list.Add(row);
            }
        }

        public static void ResetForTests()
        {
            loaded = false;
            root = null;
            entries.Clear();
            byTrigger.Clear();
            HeroSpeechPoolPickRules.ResetForTests();
        }

        public static int Version
        {
            get
            {
                EnsureLoaded();
                return root != null ? root.version : 0;
            }
        }

        public static IReadOnlyList<HeroSpeechPoolEntryJson> Entries
        {
            get
            {
                EnsureLoaded();
                return entries;
            }
        }

        public static bool TryGetLines(string triggerId, string heroClass, out string[] lines)
        {
            EnsureLoaded();
            lines = null;
            if (string.IsNullOrWhiteSpace(triggerId))
            {
                return false;
            }

            if (!byTrigger.TryGetValue(triggerId.Trim(), out List<HeroSpeechPoolEntryJson> matches)
                || matches == null
                || matches.Count == 0)
            {
                return false;
            }

            HeroSpeechPoolEntryJson best = null;
            string cls = heroClass ?? string.Empty;
            for (int i = 0; i < matches.Count; i++)
            {
                HeroSpeechPoolEntryJson row = matches[i];
                if (row?.lines == null || row.lines.Length == 0)
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(row.heroClass)
                    && !string.Equals(row.heroClass.Trim(), cls, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(row.heroClass))
                {
                    best = row;
                    break;
                }

                if (best == null)
                {
                    best = row;
                }
            }

            if (best == null || best.lines == null || best.lines.Length == 0)
            {
                return false;
            }

            lines = best.lines;
            return true;
        }

        public static string PickLine(string triggerId, string heroClass, System.Random rng)
        {
            if (!TryGetLines(triggerId, heroClass, out string[] lines))
            {
                return null;
            }

            return HeroSpeechPoolPickRules.PickLine(triggerId, heroClass, lines, rng);
        }
    }
}
