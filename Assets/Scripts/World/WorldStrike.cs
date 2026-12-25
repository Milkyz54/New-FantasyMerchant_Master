using System.Collections.Generic;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// The blow of a hero, a different one for each: gold, a burning cleave, a wind arrow, a magic circle, a sword of light, two cuts out of
    /// the dark, a dragon of fire; and the burst on everyone it struck. Every second blow comes back the other way, and against a boss
    /// every third is a great one. Only to be seen: the damage has already been dealt, and it is the same for all of them.
    /// Pictures: Doc/Dev/PixelArt/skills.py.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldStrike : MonoBehaviour
    {
        /// <summary>Above the night and the dark of the dungeon, below their lamps: the blows shine by themselves.</summary>
        public const int Order = WorldMood.Order + 5;
        public const string ObjectName = "HeroStrike", HitName = "HeroStrikeHit";
        public const float FoeNear = 5f;
        private const float Chest = .72f, Fps = 22f, HitFps = 20f, ArrowSpeed = 17f, Turn = 15f;
        private const int MostHits = 8;
        /// <summary>Blows further apart than this do not belong together; the first of them starts anew.</summary>
        public const float Together = 1.3f;
        public const int GreatEvery = 3;
        private static string who;
        private static int blow;
        private static float last;

        /// <summary>Every third blow in a row against a boss.</summary>
        public static bool Great(int inARow, bool boss) => boss && inARow % GreatEvery == GreatEvery - 1;

        /// <summary>Is this a boss, on a dungeon floor or in a raid?</summary>
        public static bool IsBoss(Component foe) => foe is RaidBossEnemy || foe is SimpleEnemy { FloorBoss: not null };

        private SpriteRenderer picture;
        private Sprite[] frames;
        private Vector2 from, to;
        private float starts, fps, flies;

        /// <summary>The letters in the names of a hero's weapons: WP-MC01 belongs to HR000.</summary>
        public static string Craft(string hero) => hero switch
        {
            "HR001" => "WR", "HR002" => "AR", "HR003" => "MG", "HR004" => "PL", "HR005" => "AS", "HR006" => "DK", _ => "MC",
        };

        /// <summary>The weapon in the hero's hand: their own when they carry one of their craft, otherwise the plain one they began with.</summary>
        public static string Weapon(string hero, string equipped)
        {
            string craft = "WP-" + Craft(hero);
            return equipped != null && equipped.StartsWith(craft, System.StringComparison.OrdinalIgnoreCase) && WorldArt.Has("i_" + equipped.ToUpperInvariant()) ? equipped.ToUpperInvariant() : craft + "01";
        }

        /// <summary>
        /// Shows one blow. Without a foe near, only a blow that was <paramref name="meant"/> shows: a click on a door is not a fight.
        /// </summary>
        public static bool Show(GameObject hero, Vector2 facing, IEnumerable<IHittable> struck, float reach, bool meant)
        {
            if (!hero || !Application.isPlaying) return false;
            string id = HeroStatsAndRingsRules.ActiveId;
            if (string.IsNullOrEmpty(id) || !WorldArt.Has("fx_" + id)) id = "HR000";
            if (!WorldArt.Has("fx_" + id)) return false;

            WorldArms.Land(hero);
            Vector2 foot = WorldArtSkin.Of(hero) is { } skin ? skin.transform.position : hero.transform.position, chest = foot + Vector2.up * Chest;
            var hits = new List<Vector2>();
            bool boss = false;
            foreach (IHittable one in struck)
                if (one is Component target && target && hits.Count < MostHits)
                {
                    hits.Add(Middle(target));
                    boss |= IsBoss(target);
                }
            hits.Sort((a, b) => (a - chest).sqrMagnitude.CompareTo((b - chest).sqrMagnitude));
            bool near = Nearest(hero.transform, foot, out Vector2 foe);
            if (hits.Count == 0 && !near && !meant) return false;

            Vector2 aim = hits.Count > 0 ? hits[0] - chest : near ? foe - chest : facing;
            if (aim.sqrMagnitude < .01f) aim = facing.sqrMagnitude > .01f ? facing : Vector2.right;
            aim.Normalize();
            blow = who == id && Time.time - last < Together && Time.time >= last ? blow + 1 : 0;
            (who, last) = (id, Time.time);
            bool great = Great(blow, boss) && WorldArt.Has("fx_big_" + id), back = !great && blow % GreatEvery == 1;
            WorldArms.Strike(hero, id, Weapon(id, EquipmentSystem.Instance ? EquipmentSystem.Instance.EquippedWeaponId : null), foot + aim, back, great);

            Vector2 end = hits.Count > 0 ? hits[0] : chest + aim * reach;
            float lands = .07f;
            if (great)
            {
                lands = GreatBlow(id, chest, aim, end);
                for (int i = 0; i < hits.Count; i++) Play("fx_hit_" + id, hits[i], Vector2.right, lands + i * .03f, HitFps, HitName);
                return true;
            }
            switch (id)
            {
                case "HR002":
                    Play("fx_HR002", chest + aim * .4f, aim, 0f);
                    lands = Mathf.Max(.05f, (end - chest).magnitude / ArrowSpeed);
                    WorldStrike arrow = Play("fx_arrow", chest + aim * .5f, aim, 0f);
                    (arrow.from, arrow.to, arrow.flies) = (chest + aim * .5f, end, lands);
                    break;
                case "HR003":
                    Play("fx_HR003", end, Vector2.right, 0f);
                    lands = .14f;
                    break;
                case "HR004":
                    Play("fx_HR004", end + Vector2.down * (hits.Count > 0 ? .5f : Chest), Vector2.right, 0f);
                    lands = .1f;
                    break;
                default:
                    WorldStrike sweep = Play("fx_" + id, chest, aim, 0f);
                    if (back) sweep.transform.localScale = Vector3.Scale(sweep.transform.localScale, new Vector3(1f, -1f, 1f));
                    break;
            }
            for (int i = 0; i < hits.Count; i++) Play("fx_hit_" + id, hits[i], Vector2.right, lands + i * .03f, HitFps, HitName);
            return true;
        }

        // Tells after how many seconds it lands. What comes from the hero is turned towards the foe, what comes from above stands under it.
        private static float GreatBlow(string id, Vector2 chest, Vector2 aim, Vector2 end)
        {
            switch (id)
            {
                case "HR000":
                case "HR003":
                case "HR004":
                    Play("fx_big_" + id, end + Vector2.down * .75f, Vector2.right, 0f);
                    return id == "HR003" ? .24f : .16f;
                case "HR005":
                    Play("fx_big_HR005", end, Vector2.right, 0f);
                    return .1f;
                case "HR002":
                    Play("fx_big_HR002", chest + aim * .4f, aim, 0f);
                    float far = (end - chest).magnitude, flight = Mathf.Max(.06f, far / ArrowSpeed);
                    for (int i = -1; i <= 1; i++)
                    {
                        Vector2 across = new(-aim.y * i, aim.x * i), start = chest + aim * .3f + across * .45f;
                        WorldStrike arrow = Play("fx_arrow", start, end + across * .2f - start, 0f);
                        (arrow.from, arrow.to, arrow.flies) = (start, end + across * .2f, flight + .02f * (i + 1));
                    }
                    return flight;
                default:                                                       // a cleave and a dragon come from the side the foe is on, never from below
                    Play("fx_big_" + id, chest, new Vector2(aim.x < 0f ? -1f : 1f, 0f), 0f);
                    return .15f;
            }
        }

        /// <summary>Turned towards its aim in steps, so the pixels stay calm; to the left it is mirrored, never upside down.</summary>
        public static (float angle, bool mirrored) Towards(Vector2 aim)
        {
            bool left = aim.x < -.001f;
            float angle = Mathf.Round(Mathf.Atan2(aim.y, Mathf.Abs(aim.x)) * Mathf.Rad2Deg / Turn) * Turn;
            return (left ? -angle : angle, left);
        }

        private static WorldStrike Play(string id, Vector2 at, Vector2 aim, float after, float speed = Fps, string name = ObjectName)
        {
            var strike = new GameObject(name).AddComponent<WorldStrike>();
            strike.transform.position = at;
            (float angle, bool mirrored) = Towards(aim);
            strike.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            strike.transform.localScale = new Vector3(mirrored ? -1f : 1f, 1f, 1f);       // its light is mirrored with it
            strike.picture = strike.gameObject.AddComponent<SpriteRenderer>();
            strike.frames = WorldArt.Frames(id);
            strike.picture.sprite = strike.frames[0];
            strike.picture.sortingOrder = Order;
            strike.picture.enabled = after <= 0f;
            strike.starts = Time.time + after;
            strike.fps = speed;
            WorldGlow.On(strike.picture, id);
            return strike;
        }

        private void Update()
        {
            float age = Time.time - starts;
            if (age < 0f) return;
            int at = (int)(age * fps);
            if (flies > 0f ? age >= flies : at >= frames.Length)
            {
                Destroy(gameObject);
                return;
            }
            picture.enabled = true;
            picture.sprite = frames[at % frames.Length];
            if (flies > 0f) transform.position = Vector2.Lerp(from, to, age / flies);
            else picture.color = new Color(1f, 1f, 1f, Mathf.Clamp01((frames.Length - age * fps) / 3f));
        }

        private static Vector2 Middle(Component target) =>
            WorldArtSkin.Of(target.gameObject) is { } skin && skin.Picture && skin.Picture.sprite ? skin.Picture.bounds.center : (Vector2)target.transform.position + Vector2.up * .5f;

        private static bool Nearest(Component hero, Vector2 foot, out Vector2 foe)
        {
            Vector2 found = default;
            float best = FoeNear * FoeNear;
            foreach (SimpleEnemy one in FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None)) Closer(one);
            foreach (RaidBossEnemy one in FindObjectsByType<RaidBossEnemy>(FindObjectsSortMode.None)) Closer(one);
            foe = found;
            return best < FoeNear * FoeNear;

            void Closer(Component one)
            {
                float far = ((Vector2)one.transform.position - foot).sqrMagnitude;
                if (far >= best || one is SimpleEnemy && DungeonWallBetweenRules.Between(hero, one)) return;
                best = far;
                found = Middle(one);
            }
        }
    }
}
