using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// Nightpaw, a cat as large as a pony, and the wooden wagon with the lanterns, wherever they wait: on the landing of Plumhollow and in front of the house.
    /// The tail goes from side to side and now and then the cat shuts its eyes. It never says anything.
    /// </summary>
    public sealed class NightpawWagon : MonoBehaviour
    {
        public const string Sheet = "PixelArt/Nightpaw";
        /// <summary>Where the wagon stands, seen from the cat.</summary>
        public static readonly Vector2 Behind = new(3.9f, .2f);

        private static readonly TownArt Art = new(() => Time.time, null, ("n_", Sheet));

        private SpriteRenderer cat;
        private Sprite[] poses;
        private float beat;

        public static NightpawWagon Put(Transform parent, Vector2 at)
        {
            var one = new GameObject("Nightpaw").AddComponent<NightpawWagon>();
            one.transform.SetParent(parent, false);
            one.transform.localPosition = at;
            var wagon = Art.Stand(one.transform, "n_wagon", Behind);
            wagon.name = "TheLanterns";
            one.poses = Art.Frames("n_cat");
            one.cat = Art.Stand(one.transform, "n_cat", Vector2.zero);
            return one;
        }

        public static Sprite Picture(string id) => Art.Get(id);
        public static Sprite[] Frames(string id) => Art.Frames(id);

        private void Update()
        {
            if (poses == null || poses.Length < 9) return;
            beat += Time.deltaTime * 5f;
            int pose = (int)Mathf.Repeat(beat, 8f);
            // Every third time it shuts its eyes for a moment.
            cat.sprite = poses[pose == 5 && (int)(beat / 8f) % 3 == 1 ? 8 : pose];
        }
    }
}
