using System;
using FantasyMerchant.Core;
using FantasyMerchant.Player;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>A place at which E does something: the pier's end, the wheel, the captain, the rail.</summary>
    public sealed class SeaSpot : MonoBehaviour
    {
        private Func<bool> open;
        private Action use;
        private string label;
        private float reach;
        private int weight;
        private InteractionManager known;
        private Transform sign;

        /// <summary><paramref name="lift"/>: how much higher than usual the prompt hangs, where it would hide somebody's face; lower when it is below 0.</summary>
        public static SeaSpot Put(Transform parent, string name, Vector2 at, string label, float reach, int weight, Func<bool> open, Action use, float lift = 0f)
        {
            var spot = new GameObject(name).AddComponent<SeaSpot>();
            spot.transform.SetParent(parent, false);
            spot.transform.localPosition = at;
            (spot.label, spot.reach, spot.weight, spot.open, spot.use) = (label, reach, weight, open, use);
            spot.sign = spot.transform;
            if (lift != 0f)
            {
                spot.sign = new GameObject("Sign").transform;
                spot.sign.SetParent(spot.transform, false);
                spot.sign.localPosition = Vector3.up * lift;
            }
            return spot;
        }

        private static readonly System.Collections.Generic.List<SeaSpot> All = new();
        private static SeaSpot nearest;
        private static int looked = -1;

        /// <summary>Somebody the story waits for: E is for them rather than for whoever else stands as near.</summary>
        public bool Wanted { get; set; }

        private int Rank => Wanted ? weight + 1 : weight;

        /// <summary>E is for this one now: the weightiest within reach and, among equals, the one whose feet are nearest. The prompts hang at different heights, so their own distance would not tell.</summary>
        public bool Near => isActiveAndEnabled && SeaNow.Free && Nearest() == this && (open == null || open());

        private static SeaSpot Nearest()
        {
            if (looked == Time.frameCount) return nearest;
            looked = Time.frameCount;
            nearest = null;
            var hero = PlayerStats.Instance;
            if (!hero) return null;
            Vector2 at = hero.transform.position;
            float far = 0f;
            foreach (var one in All)
            {
                float away = Vector2.Distance(at, one.transform.position);
                if (away > one.reach || nearest && (one.Rank < nearest.Rank || one.Rank == nearest.Rank && away >= far) || one.open != null && !one.open()) continue;
                (nearest, far) = (one, away);
            }
            return nearest;
        }

        private void OnEnable() => All.Add(this);

        public void Use()
        {
            if (Near) use();
        }

        private void Update()
        {
            var manager = InteractionManager.Instance;
            if (!manager || manager == known) return;
            manager.RegisterCandidate(this, sign ? sign : transform, () => Near, Use, weight, "E", label);
            known = manager;
        }

        private void OnDisable()
        {
            All.Remove(this);
            if (nearest == this) nearest = null;
            if (known) known.UnregisterCandidate(this);
            known = null;
        }
    }
}
