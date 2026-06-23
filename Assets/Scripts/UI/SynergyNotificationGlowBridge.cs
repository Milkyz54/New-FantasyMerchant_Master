using System.Collections.Generic;
using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P4-C golden tint on placed commercial markers while synergy is active.</summary>
    public static class SynergyNotificationGlowBridge
    {
        private static readonly Color GlowTint = new Color(1f, 0.92f, 0.45f, 1f);
        private static readonly Dictionary<string, Color> SavedColors = new Dictionary<string, Color>();
        private static readonly HashSet<string> GlowingGuids = new HashSet<string>();

        public static void ApplyGlow(BuildingSynergyActiveEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            SetGlow(entry.InstanceGuidA, true);
            SetGlow(entry.InstanceGuidB, true);
        }

        public static void RemoveGlow(BuildingSynergyActiveEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            SetGlow(entry.InstanceGuidA, false);
            SetGlow(entry.InstanceGuidB, false);
        }

        public static void ClearForTests()
        {
            foreach (string guid in new List<string>(GlowingGuids))
            {
                SetGlow(guid, false);
            }

            SavedColors.Clear();
            GlowingGuids.Clear();
        }

        private static void SetGlow(string instanceGuid, bool on)
        {
            if (string.IsNullOrWhiteSpace(instanceGuid))
            {
                return;
            }

            string guid = instanceGuid.Trim();
            SpriteRenderer sr = SynergyNotificationGlowMarkerResolveBridge.ResolveByInstanceGuid(instanceGuid);
            if (sr == null)
            {
                return;
            }

            if (on)
            {
                if (!SavedColors.ContainsKey(guid))
                {
                    SavedColors[guid] = sr.color;
                }

                Color baseColor = SavedColors[guid];
                sr.color = Color.Lerp(baseColor, GlowTint, 0.55f);
                GlowingGuids.Add(guid);
                return;
            }

            if (SavedColors.TryGetValue(guid, out Color saved))
            {
                sr.color = saved;
                SavedColors.Remove(guid);
            }

            GlowingGuids.Remove(guid);
        }
    }
}
