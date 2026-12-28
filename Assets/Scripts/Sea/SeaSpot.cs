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

        public static SeaSpot Put(Transform parent, string name, Vector2 at, string label, float reach, int weight, Func<bool> open, Action use)
        {
            var spot = new GameObject(name).AddComponent<SeaSpot>();
            spot.transform.SetParent(parent, false);
            spot.transform.localPosition = at;
            (spot.label, spot.reach, spot.weight, spot.open, spot.use) = (label, reach, weight, open, use);
            return spot;
        }

        public bool Near
        {
            get
            {
                var hero = PlayerStats.Instance;
                return isActiveAndEnabled && hero && Vector2.Distance(hero.transform.position, transform.position) <= reach && SeaNow.Free && (open == null || open());
            }
        }

        public void Use()
        {
            if (Near) use();
        }

        private void Update()
        {
            var manager = InteractionManager.Instance;
            if (!manager || manager == known) return;
            manager.RegisterCandidate(this, transform, () => Near, Use, weight, "E", label);
            known = manager;
        }

        private void OnDisable()
        {
            if (known) known.UnregisterCandidate(this);
            known = null;
        }
    }
}
