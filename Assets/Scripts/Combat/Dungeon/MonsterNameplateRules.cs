using System;
using System.Collections.Generic;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// Names for the label under a monster's feet, read from Fixed_Monster_Types.csv rather than
    /// written out again here — the drop table drifting out of sync with the spawn table is exactly
    /// what made floors 3-10 pay nothing (§P3), and a second copy of the names would drift the same way.
    ///
    /// The label carries the id as well as the name ("Slime · MS001") because the id is what the drop
    /// table, the spawn table and the design doc are all keyed by. Reading "Slime" tells you what you
    /// killed; reading "MS001" tells you which row should have paid out.
    /// </summary>
    public static class MonsterNameplateRules
    {
        /// <summary>Shown when the CSV has no row for the id, so an unknown monster is still identifiable.</summary>
        public const string UnknownName = "Unknown";

        public const string IdSeparator = " · ";

        /// <summary>
        /// Reads MonsterID → name from the Fixed_Monster_Types CSV text. Column 0 is the id and
        /// column 1 the name; malformed lines are skipped rather than throwing, because a broken row
        /// should cost one label, not every label.
        /// </summary>
        public static Dictionary<string, string> ParseMonsterNames(string csvText)
        {
            var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(csvText))
            {
                return names;
            }

            string[] lines = csvText.Split('\n');
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                string[] cols = line.Split(',');
                if (cols.Length < 2)
                {
                    continue;
                }

                string id = cols[0].Trim();
                string name = cols[1].Trim();
                if (id.Length == 0 || name.Length == 0)
                {
                    continue;
                }

                names[id] = name;
            }

            return names;
        }

        public static string ResolveDisplayName(string monsterTypeId, IReadOnlyDictionary<string, string> names)
        {
            if (string.IsNullOrWhiteSpace(monsterTypeId))
            {
                return UnknownName;
            }

            string id = monsterTypeId.Trim();
            return names != null && names.TryGetValue(id, out string name) && !string.IsNullOrWhiteSpace(name)
                ? name
                : UnknownName;
        }

        /// <summary>The text that goes under the monster's feet.</summary>
        public static string BuildLabel(string monsterTypeId, IReadOnlyDictionary<string, string> names)
        {
            if (string.IsNullOrWhiteSpace(monsterTypeId))
            {
                return UnknownName;
            }

            string id = monsterTypeId.Trim();
            string name = ResolveDisplayName(id, names);

            // An id with no name still shows the id alone rather than "Unknown · MS099", which would
            // read as two pieces of information when there is only one.
            return string.Equals(name, UnknownName, StringComparison.Ordinal)
                ? id
                : name + IdSeparator + id;
        }
    }
}
