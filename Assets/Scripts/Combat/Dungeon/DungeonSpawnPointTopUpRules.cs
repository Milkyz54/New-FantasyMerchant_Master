using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>
    /// §P2 — how many monsters a floor holds is content, not geometry.
    ///
    /// DungeonFloors.csv asks for 12 monsters on every floor (18 on floor 10), but the spawner was
    /// handed one position per 'S' cell in the ASCII layout and MonsterSpawner clamps to
    /// Min(positions, pool). The layouts carry 4-15 of those cells, so the level art silently decided
    /// the monster count and the CSV column did nothing: floors 4, 5 and 7 shipped four monsters out
    /// of twelve. Raising monster_count would have changed nothing at all.
    ///
    /// This tops the marked cells up to the planned count from the floor's own passable tiles, so the
    /// layout keeps saying *where* monsters stand while the CSV decides *how many*. Marked cells come
    /// first and in their authored order: a designer who placed an 'S' still gets a monster there.
    ///
    /// Fill cells are chosen farthest-first, so added monsters spread across the floor instead of
    /// clumping beside the ones already placed, and cells near the player's entry tile are held back
    /// until nothing else is left — arriving inside a mob is not difficulty.
    /// </summary>
    public static class DungeonSpawnPointTopUpRules
    {
        /// <summary>Keep the entry tile clear so the player is not spawned on top of a monster.</summary>
        public const float DefaultKeepClearRadius = 3f;

        /// <summary>Separates monsters that had to share a tile on a floor with too little room.</summary>
        public const float DefaultDuplicateOffset = 0.4f;

        public static Vector3[] BuildSpawnPositions(
            IReadOnlyList<Vector3> markedSpawnCells,
            IReadOnlyList<Vector3> passableFillCells,
            Vector3 playerStart,
            float keepClearRadius,
            float duplicateOffset,
            int requiredCount)
        {
            List<Vector3> marked = Copy(markedSpawnCells);

            // No plan means no CSV row to honour; leave the authored cells exactly as they are.
            if (requiredCount <= 0)
            {
                return marked.ToArray();
            }

            // A marked cell beside the entry is held back like any other: on floor 8 one was the very spot the hero comes in at.
            float clear = Mathf.Max(0f, keepClearRadius);
            List<Vector3> near = marked.FindAll(cell => (cell - playerStart).sqrMagnitude < clear * clear);
            marked.RemoveAll(near.Contains);

            if (marked.Count >= requiredCount)
            {
                return marked.GetRange(0, requiredCount).ToArray();
            }

            List<Vector3> chosen = marked;

            // Far from the entry first, then the held-back cells rather than leave monsters unspawned.
            List<Vector3> far = new List<Vector3>();
            List<Vector3> fill = Copy(passableFillCells);
            for (int i = 0; i < fill.Count; i++)
            {
                if ((fill[i] - playerStart).sqrMagnitude >= clear * clear)
                {
                    far.Add(fill[i]);
                }
                else
                {
                    near.Add(fill[i]);
                }
            }

            TakeFarthestFirst(chosen, far, requiredCount);
            TakeFarthestFirst(chosen, near, requiredCount);

            // A floor with fewer tiles than monsters still gets its monsters: share tiles, nudged
            // apart so they are not one sprite hiding another.
            if (chosen.Count > 0)
            {
                int sourceCount = chosen.Count;
                int duplicate = 0;
                while (chosen.Count < requiredCount)
                {
                    Vector3 basePosition = chosen[duplicate % sourceCount];
                    int ring = (duplicate / sourceCount) + 1;
                    float angle = duplicate * Mathf.PI * 2f / Mathf.Max(1, sourceCount);
                    float radius = Mathf.Max(0f, duplicateOffset) * ring;
                    chosen.Add(basePosition + new Vector3(
                        Mathf.Cos(angle) * radius,
                        Mathf.Sin(angle) * radius,
                        0f));
                    duplicate++;
                }
            }

            return chosen.ToArray();
        }

        /// <summary>Greedy max-min spread: each pick is the candidate farthest from everything chosen.</summary>
        private static void TakeFarthestFirst(List<Vector3> chosen, List<Vector3> candidates, int requiredCount)
        {
            while (chosen.Count < requiredCount && candidates.Count > 0)
            {
                int bestIndex = 0;
                float bestDistance = -1f;

                for (int i = 0; i < candidates.Count; i++)
                {
                    float nearest = float.MaxValue;
                    for (int c = 0; c < chosen.Count; c++)
                    {
                        float d = (candidates[i] - chosen[c]).sqrMagnitude;
                        if (d < nearest)
                        {
                            nearest = d;
                        }
                    }

                    // Strictly greater keeps ties on the lower index, so the result is reproducible.
                    if (nearest > bestDistance)
                    {
                        bestDistance = nearest;
                        bestIndex = i;
                    }
                }

                chosen.Add(candidates[bestIndex]);
                candidates.RemoveAt(bestIndex);
            }
        }

        private static List<Vector3> Copy(IReadOnlyList<Vector3> source)
        {
            List<Vector3> copy = new List<Vector3>(source != null ? source.Count : 0);
            if (source == null)
            {
                return copy;
            }

            for (int i = 0; i < source.Count; i++)
            {
                copy.Add(source[i]);
            }

            return copy;
        }
    }
}
