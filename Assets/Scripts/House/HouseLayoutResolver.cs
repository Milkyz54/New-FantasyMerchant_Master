using System;
using UnityEngine;

namespace FantasyMerchant.House
{
    [Serializable]
    public sealed class HouseInteriorLayoutEntry
    {
        public int tier;
        public float floorScaleX = 12f;
        public float floorScaleY = 8f;
        public float spawnLocalX;
        public float spawnLocalY = 1f;
        public float bedLocalX = 3f;
        public float bedLocalY = 0.5f;
        public float exitLocalX;
        public float exitLocalY = -3.7f;
        public float placementMinWorldX = -6f;
        public float placementMaxWorldX = 6f;
        public float placementMinWorldY = 418f;
        public float placementMaxWorldY = 424.5f;

        /// <summary>Where the hero stands after coming in: just inside a door in the south wall, else beside it.</summary>
        public Vector2 ArrivalLocal => exitLocalY < -floorScaleY * .25f
            ? new Vector2(exitLocalX, exitLocalY + 1.3f)
            : new Vector2(exitLocalX + (exitLocalX < 0f ? 1.5f : -1.5f), exitLocalY);
    }

    [Serializable]
    public sealed class HouseInteriorLayoutRoot
    {
        public int schemaVersion = 1;
        public HouseInteriorLayoutEntry[] layouts = Array.Empty<HouseInteriorLayoutEntry>();
    }

    /// <summary>
    /// Reads <c>Resources/Data/HouseInteriorLayoutData</c> for procedural interior dimensions.
    /// </summary>
    public static class HouseLayoutResolver
    {
        private const string ResourcePath = "Data/HouseInteriorLayoutData";

        private static HouseInteriorLayoutRoot cachedRoot;
        private static bool loaded;

        public static HouseInteriorLayoutEntry GetLayoutEntry(int tier)
        {
            EnsureLoaded();
            int clamped = Mathf.Clamp(tier, HouseTierSystem.MinTier, HouseTierSystem.MaxTier);
            if (cachedRoot?.layouts == null)
            {
                return BuildDefaultTier1();
            }

            for (int i = 0; i < cachedRoot.layouts.Length; i++)
            {
                HouseInteriorLayoutEntry e = cachedRoot.layouts[i];
                if (e != null && e.tier == clamped)
                {
                    return e;
                }
            }

            for (int i = 0; i < cachedRoot.layouts.Length; i++)
            {
                HouseInteriorLayoutEntry e = cachedRoot.layouts[i];
                if (e != null && e.tier == 1)
                {
                    return e;
                }
            }

            return BuildDefaultTier1();
        }

        /// <summary>Axis-aligned bounds in world XY for furniture placement validation.</summary>
        public static Rect GetPlacementBoundsWorld(int tier)
        {
            HouseInteriorLayoutEntry e = GetLayoutEntry(tier);
            float width = Mathf.Max(0.01f, e.placementMaxWorldX - e.placementMinWorldX);
            float height = Mathf.Max(0.01f, e.placementMaxWorldY - e.placementMinWorldY);
            return Rect.MinMaxRect(e.placementMinWorldX, e.placementMinWorldY, e.placementMaxWorldX, e.placementMaxWorldY);
        }

        private static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            loaded = true;
            TextAsset ta = Resources.Load<TextAsset>(ResourcePath);
            if (ta == null || string.IsNullOrWhiteSpace(ta.text))
            {
                cachedRoot = new HouseInteriorLayoutRoot { layouts = new[] { BuildDefaultTier1() } };
                Debug.LogWarning("[HouseLayoutResolver] Missing Resources/" + ResourcePath + " — using built-in tier 1.");
                return;
            }

            try
            {
                cachedRoot = JsonUtility.FromJson<HouseInteriorLayoutRoot>(ta.text);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[HouseLayoutResolver] Parse failed: " + ex.Message);
                cachedRoot = new HouseInteriorLayoutRoot { layouts = new[] { BuildDefaultTier1() } };
            }

            if (cachedRoot == null || cachedRoot.layouts == null || cachedRoot.layouts.Length == 0)
            {
                cachedRoot = new HouseInteriorLayoutRoot { layouts = new[] { BuildDefaultTier1() } };
            }
        }

        private static HouseInteriorLayoutEntry BuildDefaultTier1()
        {
            return new HouseInteriorLayoutEntry { tier = 1 };
        }
    }
}
