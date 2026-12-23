using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>What a tree, rock, log or tuft of grass that was planted as scenery counts as when a tool is used on it.</summary>
    public enum SceneryKind
    {
        Tree = 0,
        Log = 1,
        Rock = 2,
        Grass = 3
    }

    public readonly struct SceneryGatherSpec
    {
        public readonly int Presses, Items, RespawnDays;
        public readonly float StaminaPerPress;

        public SceneryGatherSpec(int presses, int items, float staminaPerPress, int respawnDays)
        {
            Presses = Mathf.Max(1, presses);
            Items = Mathf.Max(1, items);
            StaminaPerPress = Mathf.Max(0f, staminaPerPress);
            RespawnDays = Mathf.Max(1, respawnDays);
        }
    }

    /// <summary>
    /// The landscape's own trees, rocks, logs and grass, gathered with the same tools and for the same materials as the gather
    /// nodes (<see cref="FarmGatherRules"/>). There are hundreds of them, so each gives less than a node and costs stamina;
    /// the numbers are in Resources/Data/SceneryGather.csv.
    /// </summary>
    public static class SceneryGatherRules
    {
        public const string TablePath = "Data/SceneryGather";

        /// <summary>From the hero to the nearest edge of the thing's foot.</summary>
        public const float Reach = .95f;

        /// <summary>Below everything else that answers to [E], tilling included: a tree never gets in the way of a door or a field.</summary>
        public const int Priority = -60;

        // Pictures by how their names begin. Landmarks (the elder tree, the shrine stone, the rim of the hot spring) are left out.
        private static readonly (string Start, SceneryKind Kind)[] Pictures =
        {
            ("grand", SceneryKind.Tree), ("fir", SceneryKind.Tree), ("birch", SceneryKind.Tree), ("tree", SceneryKind.Tree), ("pine", SceneryKind.Tree),
            ("willow", SceneryKind.Tree), ("palm", SceneryKind.Tree), ("appletree", SceneryKind.Tree), ("orangetree", SceneryKind.Tree),
            ("hollowlog", SceneryKind.Log), ("logpile", SceneryKind.Log), ("driftwood", SceneryKind.Log), ("stump", SceneryKind.Log),
            ("rock", SceneryKind.Rock), ("boulder", SceneryKind.Rock),
            ("tallgrass", SceneryKind.Grass), ("dunegrass", SceneryKind.Grass), ("bush", SceneryKind.Grass), ("hydrangea", SceneryKind.Grass), ("hibiscus", SceneryKind.Grass),
        };

        private static readonly SceneryGatherSpec[] Fallback = { new(3, 2, 1f, 3), new(2, 2, 1f, 3), new(3, 2, 1f, 4), new(1, 1, 1f, 2) };
        private static Dictionary<SceneryKind, SceneryGatherSpec> table;

        public static bool TryKind(string picture, out SceneryKind kind)
        {
            kind = default;
            if (string.IsNullOrEmpty(picture)) return false;
            foreach (var (start, own) in Pictures)
            {
                if (!picture.StartsWith(start, StringComparison.Ordinal)) continue;
                // "fir0" is a tree and "fireplace" is not: only a number, a frame or a season may follow.
                if (picture.Length > start.Length && !char.IsDigit(picture[start.Length]) && picture[start.Length] != '-' && picture[start.Length] != '_') continue;
                kind = own;
                return true;
            }
            return false;
        }

        /// <summary>The gather node this counts as: same tool, same material, same word on the button.</summary>
        public static FarmGatherKind NodeKind(SceneryKind kind) => kind switch
        {
            SceneryKind.Rock => FarmGatherKind.Rock,
            SceneryKind.Grass => FarmGatherKind.GrassBush,
            _ => FarmGatherKind.Tree,
        };

        public static SceneryGatherSpec Spec(SceneryKind kind)
        {
            table ??= Parse(Resources.Load<TextAsset>(TablePath)?.text);
            return table.TryGetValue(kind, out SceneryGatherSpec spec) ? spec : Fallback[(int)kind];
        }

        public static Dictionary<SceneryKind, SceneryGatherSpec> Parse(string text)
        {
            var rows = new Dictionary<SceneryKind, SceneryGatherSpec>();
            foreach (string line in (text ?? string.Empty).Split('\n'))
            {
                string[] part = line.Trim().Split(',');
                if (part.Length < 5 || !Enum.TryParse(part[0].Trim(), out SceneryKind kind)) continue;
                if (int.TryParse(part[1], out int presses) && int.TryParse(part[2], out int items)
                    && float.TryParse(part[3], NumberStyles.Float, CultureInfo.InvariantCulture, out float stamina) && int.TryParse(part[4], out int days))
                    rows[kind] = new SceneryGatherSpec(presses, items, stamina, days);
            }
            return rows;
        }
    }
}
