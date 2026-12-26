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
    /// every third is a great one. What comes from above stands on the foe's feet and goes with it, what the hero does goes with the hero. Only to be
    /// seen: the damage has already been dealt, and it is the same for all of them. Pictures: Doc/Dev/PixelArt/skills.py.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldStrike : MonoBehaviour
    {
        /// <summary>Above the night and the dark of the dungeon, below their lamps: the blows shine by themselves.</summary>
        public const int Order = WorldMood.Order + 5;
        public const string ObjectName = "HeroStrike", HitName = "HeroStrikeHit";
        public const float FoeNear = 5f;
        private const float Chest = .72f, Fps = 60f, ArrowSpeed = 17f, Turn = 15f, FadeIn = .035f, FadeOut = .14f;
        private const int MostHits = 8;
        /// <summary>How far ahead of the hero's chest the two cuts of the assassin cross, in the picture.</summary>
        private const float Crossing = 32f / WorldArt.PixelsPerUnit;
        /// <summary>Blows further apart than this do not belong together; the first of them starts anew.</summary>
        public const float Together = 1.3f;
        public const int GreatEvery = 3;
        private static string who;
        private static int blow;
        private static float last;
        private static bool there;

        /// <summary>Every third blow in a row against a boss.</summary>
        public static bool Great(int inARow, bool boss) => boss && inARow % GreatEvery == GreatEvery - 1;

        /// <summary>Is this a boss, on a dungeon floor or in a raid?</summary>
        public static bool IsBoss(Component foe) => foe is RaidBossEnemy || foe is SimpleEnemy { FloorBoss: not null };

        private SpriteRenderer picture;
        private Sprite[] frames;
        private Transform with;
        private Vector2 stands, apart, from;
        private float starts, flies;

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
            var foes = new List<Component>();
            foreach (IHittable one in struck)
                if (one is Component target && target && foes.Count < MostHits) foes.Add(target);
            foes.Sort((a, b) => (Near(a, chest) - chest).sqrMagnitude.CompareTo((Near(b, chest) - chest).sqrMagnitude));
            Component foe = foes.Count > 0 ? foes[0] : Nearest(hero.transform, foot);
            if (!foe && !meant) return false;

            Vector2 aim = foe ? Near(foe, chest) - chest : facing;
            if (aim.sqrMagnitude < .01f) aim = facing.sqrMagnitude > .01f ? facing : Vector2.right;
            aim.Normalize();
            if (Mathf.Abs(aim.x) < .06f && WorldArtSkin.Of(hero) is { } figure) aim.x = figure.Picture.flipX ? -.002f : .002f;       // straight up or down: the way the hero looks already
            // Every blow goes on where the one before it has left the weapon: one that went there is followed by one that comes back.
            blow = who == id && Time.time - last < Together && Time.time >= last ? blow + 1 : 0;
            (who, last) = (id, Time.time);
            bool great = Great(blow, foes.Exists(IsBoss)) && WorldArt.Has("fx_big_" + id), back = blow > 0 && !great && there;
            there = !back;
            WorldSwing.Blow way = WorldSwing.Of(id, back, great);
            if (foes.Count == 0) foe = null;                                   // out of reach: the blow falls short of it
            (float turned, bool mirrored) = Towards(aim);
            float lower = mirrored ? turned : -turned;
            // What falls from above or strikes to the side falls beside a foe that is above or below the hero; the arms only lean that way.
            if (id is "HR003" or "HR004") lower = Mathf.Clamp(lower, -Turn * 2f, Turn * 2f);
            if (great && id is not "HR002") lower = 0f;
            WorldArms.Strike(hero, id, Weapon(id, EquipmentSystem.Instance ? EquipmentSystem.Instance.EquippedWeaponId : null), foot + aim, way, lower);

            string light = (great ? "fx_big_" : "fx_") + id;
            Vector2 end = foe ? Meets(foe, chest, aim) : chest + aim * reach;
            float lands = way.Lands;
            switch (id)
            {
                case "HR000" when great:                                       // from above: it stands on the ground the foe stands on
                case "HR003" when great:
                case "HR004":
                    Play(light, foe ? Body(foe).feet : foot + aim * reach, Vector2.right, way.Light, foe);
                    break;
                case "HR003":
                case "HR005" when great:
                    Play(light, foe ? Heart(foe) : end, Vector2.right, way.Light, foe);
                    break;
                case "HR002":
                    Play(light, chest + aim * .4f, aim, way.Light, hero.transform);
                    float far = (end - chest).magnitude, flight = Mathf.Max(.05f, far / ArrowSpeed);
                    for (int i = great ? -1 : 0; i <= (great ? 1 : 0); i++)
                    {
                        Vector2 across = new(-aim.y * i, aim.x * i), start = chest + aim * Mathf.Clamp(far - .35f, .2f, .75f) + across * .45f, goal = end + across * .2f;
                        WorldStrike arrow = Play("fx_arrow", goal, goal - start, way.Light, foe);
                        (arrow.from, arrow.flies) = (start, flight + (great ? .02f * (i + 1) : 0f));
                        arrow.transform.position = start;
                    }
                    lands += flight;
                    break;
                case "HR005":                                                  // the two cuts cross on the foe
                    Play(light, foe ? end - Along(aim) * Crossing : chest, aim, way.Light, foe ? foe : hero.transform, back);
                    break;
                default:                                                       // from the weapon; the great ones come from the side the foe is on, never from below
                    Play(light, chest, great ? new Vector2(aim.x < 0f ? -1f : 1f, 0f) : aim, way.Light, hero.transform, back && id != "HR006");
                    break;
            }
            for (int i = 0; i < foes.Count; i++)
                Play("fx_hit_" + id, id is "HR003" or "HR004" || great && id is "HR000" or "HR005" ? Heart(foes[i]) : Meets(foes[i], chest, aim), Vector2.right, lands + i * .03f, foes[i], false, HitName);
            Sounds.SoundDeeds.Blow(id, great, foot, foe ? Near(foe, chest) : end, foes.Count > 0, way.Light, lands);
            return true;
        }

        /// <summary>Turned towards its aim in steps, so the pixels stay calm; to the left it is mirrored, never upside down.</summary>
        public static (float angle, bool mirrored) Towards(Vector2 aim)
        {
            bool left = aim.x < -.001f;
            float angle = Mathf.Round(Mathf.Atan2(aim.y, Mathf.Abs(aim.x)) * Mathf.Rad2Deg / Turn) * Turn;
            return (left ? -angle : angle, left);
        }

        // The way a picture points that is turned towards this aim.
        private static Vector2 Along(Vector2 aim)
        {
            (float angle, bool mirrored) = Towards(aim);
            return Quaternion.Euler(0f, 0f, angle) * (mirrored ? Vector3.left : Vector3.right);
        }

        private static WorldStrike Play(string id, Vector2 at, Vector2 aim, float after, Component goesWith, bool upwards = false, string name = ObjectName)
        {
            var strike = new GameObject(name).AddComponent<WorldStrike>();
            strike.transform.position = at;
            (float angle, bool mirrored) = Towards(aim);
            strike.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            strike.transform.localScale = new Vector3(mirrored ? -1f : 1f, upwards ? -1f : 1f, 1f);       // its light is mirrored with it
            if (goesWith) (strike.with, strike.apart) = (goesWith.transform, at - (Vector2)goesWith.transform.position);
            else strike.apart = at;
            strike.picture = strike.gameObject.AddComponent<SpriteRenderer>();
            strike.frames = WorldArt.Frames(id);
            strike.picture.sprite = strike.frames[0];
            strike.picture.sortingOrder = Order;
            strike.picture.enabled = after <= 0f;
            strike.starts = Time.time + after;
            WorldGlow.On(strike.picture, id);
            return strike;
        }

        private void Update()
        {
            float age = Time.time - starts;
            if (age < 0f) return;
            int at = (int)(age * Fps);
            if (flies > 0f ? age >= flies : at >= frames.Length)
            {
                Destroy(gameObject);
                return;
            }
            // Whoever it goes with may be gone by now: then it ends where it is.
            if (with) stands = (Vector2)with.position;
            Vector2 to = stands + apart;
            transform.position = flies > 0f ? Vector2.Lerp(from, to, age / flies) : to;
            picture.enabled = true;
            picture.sprite = frames[at % frames.Length];
            if (flies <= 0f) picture.color = new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Min(age / FadeIn, (frames.Length / Fps - age) / FadeOut)));
        }

        // Where a foe stands, and how wide and high the picture of it is.
        private static (Vector2 feet, float wide, float high) Body(Component target)
        {
            if (WorldArtSkin.Of(target.gameObject) is not { } skin || skin.Height <= 0f) return (target.transform.position, 1f, 1f);
            Vector2 feet = skin.transform.position;
            return (feet, skin.Width, target.transform.position.y + skin.Height - feet.y);
        }

        // The middle of its body, as far up as a hero can reach.
        private static Vector2 Heart(Component target)
        {
            (Vector2 feet, _, float high) = Body(target);
            return feet + Vector2.up * Mathf.Min(high * .42f, 1.6f);
        }

        // The spot of its body that is nearest to this one: not the empty edge of the picture, not over its head and not at its toes.
        private static Vector2 Near(Component target, Vector2 to)
        {
            (Vector2 feet, float wide, float high) = Body(target);
            return new Vector2(Mathf.Clamp(to.x, feet.x - wide * .22f, feet.x + wide * .22f), Mathf.Clamp(to.y, feet.y + high * .15f, feet.y + high * .6f));
        }

        // Where a blow from the hero's chest meets it. Right in front of it the blow still goes ahead.
        private static Vector2 Meets(Component target, Vector2 chest, Vector2 ahead)
        {
            Vector2 way = Near(target, chest) - chest;
            return Near(target, chest + (way.sqrMagnitude < .01f ? ahead : way.normalized) * .75f);
        }

        private static Component Nearest(Component hero, Vector2 foot)
        {
            Component found = null;
            float best = FoeNear * FoeNear;
            foreach (SimpleEnemy one in FindObjectsByType<SimpleEnemy>(FindObjectsSortMode.None)) Closer(one);
            foreach (RaidBossEnemy one in FindObjectsByType<RaidBossEnemy>(FindObjectsSortMode.None)) Closer(one);
            return found;

            void Closer(Component one)
            {
                float far = ((Vector2)one.transform.position - foot).sqrMagnitude;
                if (far >= best || one is SimpleEnemy && DungeonWallBetweenRules.Between(hero, one)) return;
                best = far;
                found = one;
            }
        }
    }
}
