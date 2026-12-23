using FantasyMerchant.Player;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    /// <summary>What is seen while gathering: chips and leaves fly, a felled tree goes over, and wood, stone, clay and ore fly to the hero. Each takes itself away.</summary>
    [DisallowMultipleComponent]
    public sealed class SceneryGatherEffect : MonoBehaviour
    {
        private enum Act { Rest, Bits, Leaf, Topple, Dust, Haul }

        public const string FallingName = "FallingTree";
        public const float FallSeconds = .8f;
        public const string HaulName = "FlyingHaul";
        private const float HopSeconds = .34f, LieSeconds = .14f, FlySeconds = .4f;
        private const int MostPieces = 6;
        private static readonly string[] Heavy = { "WoodLog", "GatherStone", "Clay", "IronOre" };
        private const float Flat = 86f, Step = 4f;
        private static readonly string[] Bright = { "grand2", "grand3", "grand5", "tree2", "tree3" };

        private SpriteRenderer art;
        private Sprite[] frames;
        private Act act;
        private float started, side, length, height;
        private Vector2 from, push;

        /// <summary>What the last stroke is taking away stays to be seen until the tool gets there.</summary>
        public static void Rest(Transform parent, SceneryGather.Thing thing, float until)
        {
            if (until > 0f && Make(parent, "LastStroke", null, thing.Foot, Act.Rest, 1f, until, WorldArt.Standing) is { } fx) fx.Like(thing);
        }

        public static void Chips(Transform parent, SceneryGather.Thing thing, float side, float wait = 0f)
        {
            bool stone = thing.Kind == SceneryKind.Rock, grass = thing.Kind == SceneryKind.Grass;
            if (!grass && Make(parent, "Chips", "ruin_bits-0", thing.Foot + new Vector2(-side * .15f, .1f), Act.Bits, side, .4f, WorldArt.Standing + 1) is { } bits)
            {
                bits.art.color = stone ? new Color(.5f, .68f, 1f) : Color.white;
                bits.Wait(wait);
            }
            if (stone) return;
            float top = grass ? .5f : Mathf.Max(1f, thing.Whole.bounds.max.y * .75f), wide = grass ? .4f : thing.Whole.bounds.extents.x * .7f;
            for (int i = 0; i < (grass ? 4 : 6); i++)
                Leaf(parent, thing.Foot + new Vector2(Random.Range(-wide, wide), Random.Range(top * .6f, top)), Random.Range(-.5f, .5f), thing.Id, wait);
        }

        public static void Topple(Transform parent, SceneryGather.Thing thing, float side, float wait = 0f)
        {
            SceneryGatherEffect fx = Make(parent, FallingName, null, thing.Foot + Vector2.up * .12f, Act.Topple, side, FallSeconds + .75f, WorldArt.Standing + 1);
            if (!fx) return;
            fx.Like(thing);
            fx.height = thing.Whole.bounds.max.y;
            fx.started += wait;                                               // it stands until then
        }

        private void Like(SceneryGather.Thing thing)
        {
            art.sprite = thing.Whole;
            art.sharedMaterial = thing.Art.sharedMaterial;
        }

        private void Wait(float seconds)
        {
            started += seconds;
            art.enabled = seconds <= 0f;
        }

        /// <summary>
        /// Pieces hop out of what was chopped or dug, lie there for a moment and fly to the hero. Only to be seen: they are in the bag
        /// already, so none is lost when the hero walks away or leaves the zone. Cut grass does not fly.
        /// </summary>
        public static void Haul(GameObject worked, string itemId, Vector2 at, float side, int pieces, float wait = 0f)
        {
            if (!Flies(itemId)) return;
            for (int i = 0; i < Mathf.Min(pieces, MostPieces); i++)
            {
                Vector2 spot = at + new Vector2(side * (.1f + i * .3f), .25f);
                if (Make(null, HaulName, "i_" + itemId, spot, Act.Haul, i % 2 == 0 ? side : -side, HopSeconds + LieSeconds + FlySeconds, WorldArt.Standing + 3) is not { } fx) return;
                SceneManager.MoveGameObjectToScene(fx.gameObject, worked.scene);
                fx.push = spot + new Vector2(fx.side * (.45f + i / 2 * .35f), -.3f - i % 3 * .15f);
                fx.Wait(wait + i * .1f);
            }
        }

        public static bool Flies(string itemId) => System.Array.IndexOf(Heavy, itemId) >= 0;

        private static void Leaf(Transform parent, Vector2 at, float drift, string plant, float wait = 0f)
        {
            if (Make(parent, "Leaf", "w_leaf" + Random.Range(0, 3), at, Act.Leaf, 1f, Random.Range(.7f, 1.2f), WorldArt.Standing + 1) is not { } fx) return;
            fx.push = new Vector2(drift, -1.3f);
            fx.Wait(wait);
            // The leaves are drawn in autumn colours; only the golden and the pink trees shed them like that.
            if (System.Array.IndexOf(Bright, plant) < 0) fx.art.color = new Color(.55f, 1f, .5f);
        }

        private static SceneryGatherEffect Make(Transform parent, string objectName, string id, Vector2 at, Act act, float side, float length, int order)
        {
            if (id != null && !WorldArt.Has(id)) return null;
            var node = new GameObject(objectName);
            if (parent) node.transform.SetParent(parent, false);
            node.transform.position = new Vector3(at.x, at.y, parent ? parent.position.z : 0f);
            var fx = node.AddComponent<SceneryGatherEffect>();
            fx.art = node.AddComponent<SpriteRenderer>();
            fx.art.sprite = id == null ? null : WorldArt.Get(id);
            fx.art.sortingOrder = order;
            fx.art.spriteSortPoint = SpriteSortPoint.Pivot;
            fx.frames = id == null ? System.Array.Empty<Sprite>() : WorldArt.Frames(id.EndsWith("-0") ? id.Substring(0, id.Length - 2) : id);
            fx.act = act;
            fx.side = side;
            fx.length = length;
            fx.started = Time.time;
            fx.from = at;
            return fx;
        }

        private void Update()
        {
            float age = Time.time - started, t = age / length;
            if (t >= 1f)
            {
                Destroy(gameObject);
                return;
            }
            if (age >= 0f) art.enabled = true;
            else if (!art.enabled) return;
            switch (act)
            {
                case Act.Bits:
                case Act.Dust:
                    art.sprite = frames[Mathf.Min(frames.Length - 1, (int)(t * frames.Length))];
                    break;
                case Act.Leaf:
                    transform.position = from + new Vector2(push.x * age + .18f * Mathf.Sin(age * 7f + from.x * 9f), push.y * age * (.5f + .5f * t));
                    art.sprite = frames[(int)(age * 6f) % frames.Length];
                    Fade(Mathf.Clamp01((1f - t) * 3f));
                    break;
                case Act.Haul:
                    Fly(age);
                    break;
                case Act.Topple:
                    Fall(age);
                    break;
            }
        }

        // A tree hangs for a moment, gathers speed, bounces once and is cleared away.
        private void Fall(float age)
        {
            float t = Mathf.Clamp01(age / FallSeconds), after = age - FallSeconds;
            float bounce = after > 0f && after < .22f ? 6f * Mathf.Sin(after / .22f * Mathf.PI) : 0f;
            Turn(-side * (Flat * t * t * t - bounce));
            if (after > 0f && push == Vector2.zero)
            {
                push = Vector2.right;
                if (Make(transform.parent, "Dust", "boss_dust-0", from + new Vector2(side * height * .62f, -.2f), Act.Dust, 1f, .5f, WorldArt.Standing + 2) is { } dust) dust.art.color = new Color(.86f, .84f, .7f, .5f);
                for (int i = 0; i < 14; i++) Leaf(transform.parent, from + new Vector2(side * height * Random.Range(.35f, 1f), Random.Range(.2f, 1.1f)), Random.Range(-.9f, .9f), art.sprite.name);
            }
            Fade(1f - Mathf.Clamp01((after - .35f) / .35f));
        }

        // From where it was worked loose in an arc to where it lies, then faster and faster into the hero's bag, wherever the hero has gone meanwhile.
        private void Fly(float age)
        {
            float hop = Mathf.Clamp01(age / HopSeconds), fly = Mathf.Clamp01((age - HopSeconds - LieSeconds) / FlySeconds);
            Vector2 at = Vector2.Lerp(from, push, hop) + Vector2.up * (.9f * Mathf.Sin(hop * Mathf.PI));
            Turn(-side * 360f * hop);
            if (fly > 0f && PlayerStats.Instance)
            {
                Vector2 bag = (Vector2)PlayerStats.Instance.transform.position;
                at = Vector2.Lerp(push, bag, fly * fly) + Vector2.up * (.35f * Mathf.Sin(fly * Mathf.PI));
                transform.localScale = Vector3.one * Mathf.Lerp(1f, .45f, fly * fly);
            }
            else if (fly > 0f) Fade(1f - fly);
            transform.position = new Vector3(at.x, at.y, transform.position.z);
        }

        // Turned in small steps, so the picture moves like the rest of the pixels.
        private void Turn(float degrees) => transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Round(degrees / Step) * Step);

        private void Fade(float alpha)
        {
            Color c = art.color;
            c.a = alpha;
            art.color = c;
        }
    }
}
