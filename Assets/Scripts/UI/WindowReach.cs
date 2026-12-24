using System;
using System.Collections.Generic;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Closes a window that belongs to something in the world (a shop, a neighbour, a bench, a bed) once the hero has walked out of its
    /// reach (owner, 2026-12-25). Whoever opens such a window calls <see cref="Keep(Component, Func{bool}, Action)"/>; windows opened
    /// with a key or a button of the screen are not watched and stay until the player closes them.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WindowReach : MonoBehaviour
    {
        /// <summary>The hero's own width: a trigger lets go when the hero's edge has left it, not the hero's middle.</summary>
        public const float Slack = .75f;
        public const float Further = 1.25f, LeastReach = 2.5f;

        private sealed class Watch
        {
            public Component thing;
            public Collider2D[] areas;
            public float reach;
            public Func<bool> isOpen;
            public Action close;
        }

        private static readonly List<Watch> watches = new();
        private static WindowReach host;

        public static int Watched => watches.Count;

        /// <summary>Call right after opening. Nothing happens when the window did not open, because it is still locked for example.</summary>
        public static void Keep(Component thing, Func<bool> isOpen, Action close)
        {
            if (!thing || isOpen == null || close == null || !Application.isPlaying || !isOpen()) return;
            if (!host)
            {
                host = new GameObject("__WindowReach").AddComponent<WindowReach>();
                DontDestroyOnLoad(host.gameObject);
            }
            Transform hero = Hero();
            float from = hero ? Vector2.Distance(hero.position, thing.transform.position) : 0f;
            watches.RemoveAll(w => w.close.Method == close.Method && w.close.Target == close.Target);
            watches.Add(new Watch { thing = thing, areas = thing.GetComponents<Collider2D>(), reach = ReachFor(from), isOpen = isOpen, close = close });
        }

        /// <inheritdoc cref="Keep(Component, Func{bool}, Action)"/>
        public static void Keep(Component thing, GameObject window)
        {
            if (window) Keep(thing, () => window && window.activeInHierarchy, () => window.SetActive(false));
        }

        /// <summary>How far away a window opened from this distance stays open.</summary>
        public static float ReachFor(float openedFrom) => Mathf.Max(LeastReach, openedFrom + Further);

        private void LateUpdate()
        {
            if (watches.Count == 0) return;
            Transform hero = Hero();
            if (!hero) return;
            for (int i = watches.Count - 1; i >= 0; i--)
            {
                if (i >= watches.Count) continue;                    // closing one window may have closed another
                Watch w = watches[i];
                if (w.isOpen() && Within(w, hero.position)) continue;
                if (w.isOpen()) w.close();
                if (!w.isOpen()) watches.Remove(w);                  // a window that may not close now, like the bed while asleep, is asked again
            }
        }

        private static bool Within(Watch w, Vector2 hero)
        {
            if (!w.thing || !w.thing.gameObject.activeInHierarchy) return false;
            if (Vector2.Distance(hero, w.thing.transform.position) <= w.reach) return true;
            foreach (Collider2D area in w.areas)
                if (area && area.enabled && area.isTrigger && Vector2.Distance(area.ClosestPoint(hero), hero) <= Slack) return true;
            return false;
        }

        private static Transform Hero()
        {
            PlayerStats stats = PlayerStats.Instance;
            return stats ? stats.transform : null;
        }
    }
}
