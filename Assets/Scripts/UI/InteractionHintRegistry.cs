using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>Hint candidates mirrored from <see cref="Core.InteractionManager"/> + standalone F-key zones.</summary>
    public static class InteractionHintRegistry
    {
        private sealed class Entry
        {
            public MonoBehaviour owner;
            public Transform point;
            public Func<bool> canShow;
            public int priority;
            public string interactKey;
            public string label;
            public string npcTitle;
        }

        private static readonly List<Entry> Entries = new List<Entry>();

        public readonly struct HintSnapshot
        {
            public readonly Transform Point;
            public readonly string InteractKey;
            public readonly string Label;
            public readonly string NpcTitle;
            public readonly int Priority;
            public readonly float Distance;

            public HintSnapshot(
                Transform point,
                string interactKey,
                string label,
                string npcTitle,
                int priority,
                float distance)
            {
                Point = point;
                InteractKey = interactKey;
                Label = label;
                NpcTitle = npcTitle;
                Priority = priority;
                Distance = distance;
            }
        }

        public static void Register(
            MonoBehaviour owner,
            Transform point,
            Func<bool> canShow,
            int priority,
            string interactKey = null,
            string label = null)
        {
            if (owner == null || point == null)
            {
                return;
            }

            string key = string.IsNullOrWhiteSpace(interactKey)
                ? InteractionHintLabelRules.ResolveInteractKey(owner)
                : interactKey.Trim();
            string text = string.IsNullOrWhiteSpace(label)
                ? InteractionHintLabelRules.ResolveLabel(owner)
                : label.Trim();
            string npcTitle = InteractionHintNpcNameRules.TryResolveNpcTitle(owner, out string resolved)
                ? resolved
                : string.Empty;

            for (int i = 0; i < Entries.Count; i++)
            {
                if (Entries[i].owner == owner)
                {
                    Entries[i].point = point;
                    Entries[i].canShow = canShow;
                    Entries[i].priority = priority;
                    Entries[i].interactKey = key;
                    Entries[i].label = text;
                    Entries[i].npcTitle = npcTitle;
                    return;
                }
            }

            Entries.Add(new Entry
            {
                owner = owner,
                point = point,
                canShow = canShow,
                priority = priority,
                interactKey = key,
                label = text,
                npcTitle = npcTitle
            });
        }

        public static void Unregister(MonoBehaviour owner)
        {
            if (owner == null)
            {
                return;
            }

            for (int i = Entries.Count - 1; i >= 0; i--)
            {
                if (Entries[i].owner == owner)
                {
                    Entries.RemoveAt(i);
                }
            }
        }

        /// <summary>The prompt of this owner hangs from here now, for somebody whose face it would hide at the usual height. False while there is no such prompt yet.</summary>
        public static bool Hang(MonoBehaviour owner, Transform point)
        {
            Entry entry = Entries.Find(e => e.owner == owner);
            if (entry != null) entry.point = point;
            return entry != null;
        }

        /// <summary>Whether something beside the hero answers to this key right now, as its hint says. The key then means that and nothing else.</summary>
        public static bool Offers(string interactKey)
        {
            foreach (Entry e in Entries)
                if (e.owner != null && e.owner.isActiveAndEnabled && e.interactKey == interactKey && (e.canShow == null || e.canShow.Invoke())) return true;
            return false;
        }

        public static void ClearForTests()
        {
            Entries.Clear();
        }

        public static bool TryGetBest(Vector3 playerPos, float maxDistance, out HintSnapshot snapshot)
        {
            snapshot = default;
            Entry best = null;
            float bestDist = float.MaxValue;
            int bestPriority = int.MinValue;

            for (int i = Entries.Count - 1; i >= 0; i--)
            {
                Entry e = Entries[i];
                if (e == null || e.owner == null || e.point == null || !e.owner.isActiveAndEnabled)
                {
                    Entries.RemoveAt(i);
                    continue;
                }

                if (e.canShow != null && !e.canShow.Invoke())
                {
                    continue;
                }

                float dist = Vector3.Distance(playerPos, e.point.position);
                if (maxDistance > 0f && dist > maxDistance)
                {
                    continue;
                }

                bool higher = e.priority > bestPriority;
                bool sameCloser = e.priority == bestPriority && dist < bestDist;
                if (!higher && !sameCloser)
                {
                    continue;
                }

                bestPriority = e.priority;
                bestDist = dist;
                best = e;
            }

            if (best == null)
            {
                return false;
            }

            snapshot = new HintSnapshot(best.point, best.interactKey, best.label, best.npcTitle, best.priority, bestDist);
            return true;
        }
    }
}
