using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// Everybody the hero cannot walk through: people, animals, monsters and bosses, wherever they stand.
    ///
    /// Trees, houses and walls are solid colliders. Somebody who moves is not, on purpose: a collider that walks onto the hero
    /// would hold them fast. A body only refuses steps that lead further into it, so the hero can always step away again, and
    /// a step that brushes past slides round it.
    /// </summary>
    public static class WorldBodies
    {
        /// <summary>The ground is seen from above and in front: a body is this much shallower than it is wide.</summary>
        public const float Depth = .55f;

        /// <summary>People stand upright and close to the eye: a hero who came as near as to a cow would seem to walk through them.</summary>
        public const float PersonDepth = 1f;

        /// <summary>How far off somebody's middle a hero must walk to be led round them, of the way to their side. Nearer, they stop.</summary>
        public const float PersonFirm = .55f;

        /// <summary>How much of the picture's width is body to either side; the rest is arms, tails, hats and weapons.</summary>
        private const float OfPerson = .25f, OfBeast = .3f;

        /// <summary>A blow reaches 1.3 from the hero, so nobody may keep them further off than this.</summary>
        public const float Widest = .95f, Narrowest = .26f;

        private const float HeroHalf = .2f;
        /// <summary>The hero's own solid circle and a hair's breadth.</summary>
        private const float HeroSolid = .43f;
        private static readonly List<WorldBody> Everybody = new();

        public static IReadOnlyList<WorldBody> All => Everybody;

        internal static void Come(WorldBody body)
        {
            if (!Everybody.Contains(body)) Everybody.Add(body);
        }

        internal static void Go(WorldBody body) => Everybody.Remove(body);

        /// <summary>Townsfolk, keepers and everybody else with a name or a home.</summary>
        public static bool Person(string picture) => picture != null && (picture.StartsWith("npc_", System.StringComparison.Ordinal) || picture.StartsWith("person", System.StringComparison.Ordinal));

        /// <summary>
        /// Half the width of the body shown by this picture; 0 for things, for heroes and for the dust and rifts round a boss.
        /// A treasure chest counts as somebody: the dungeon has no solid colliders of its own but its walls.
        /// </summary>
        public static float HalfWidth(string picture, float pictureWidth)
        {
            bool person = Person(picture);
            bool beast = !person && (Is("animal_") || Is("mob_") || Is("corgi") || Is("seal") || Is("d_chest") || (Is("boss_") && picture is not ("boss_dust" or "boss_rift")));
            return person || beast ? Mathf.Clamp(pictureWidth * (person ? OfPerson : OfBeast), Narrowest, Widest) : 0f;

            bool Is(string kind) => picture != null && picture.StartsWith(kind, System.StringComparison.Ordinal);
        }

        /// <summary>
        /// From the hero's own position down to their drawn feet. Bodies stand where feet are, so the hero is measured there too:
        /// by the middle of the figure, half a unit higher, they would walk straight through whoever stands on the same line.
        /// </summary>
        public static Vector2 HeroFeet
        {
            get
            {
                WorldArtSkin figure = Player.PlayerStats.Instance ? WorldArtSkin.Of(Player.PlayerStats.Instance.gameObject) : null;
                return figure ? new Vector2(0f, figure.Feet) : Vector2.zero;
            }
        }

        /// <summary>Where a hero who wants to go from one spot to another ends up between all these bodies.</summary>
        public static Vector2 Keep(Vector2 from, Vector2 to)
        {
            Vector2 feet = HeroFeet;
            return KeepFeet(from + feet, to + feet) - feet;
        }

        private static Vector2 KeepFeet(Vector2 from, Vector2 to)
        {
            Vector2 want = to;
            foreach (WorldBody body in Everybody)
                if (body && body.Stands) to = Round(from, to, body.Feet, body.Room, body.Firm);
            // Pushed aside by one and into another: stand still rather than squeeze between them.
            if (to != want)
                foreach (WorldBody body in Everybody)
                    if (body && body.Stands && Enters(from, to, body.Feet, body.Room)) return from;
            return to;
        }

        /// <summary>Whether a step leads into the hero: for those who walk about by themselves. Both spots are where their feet are.</summary>
        public static bool WalksIntoHero(Vector2 from, Vector2 to, float half) => WalksIntoHero(from, to, Room(half));

        private static bool WalksIntoHero(Vector2 from, Vector2 to, Vector2 room)
        {
            GameObject hero = Player.PlayerStats.Instance ? Player.PlayerStats.Instance.gameObject : null;
            return hero && hero.activeInHierarchy && Enters(from, to, (Vector2)hero.transform.position + HeroFeet, room);
        }

        /// <summary>Whether this one, on its own way, would step into the hero. The spots are the object's own; its feet may be lower.</summary>
        public static bool WalksIntoHero(GameObject somebody, Vector2 from, Vector2 to)
        {
            foreach (WorldBody body in Everybody)
                if (body && body.Stands && (body.gameObject == somebody || body.transform.parent == somebody.transform))
                {
                    Vector2 feet = body.Feet - (Vector2)somebody.transform.position;
                    return WalksIntoHero(from + feet, to + feet, Clear(somebody, body));
                }
            return false;
        }

        /// <summary>The same way led round the hero, on whichever side is shorter: for somebody who has somewhere to go.</summary>
        public static Vector2 RoundHero(float half, Vector2 from, Vector2 step, Vector2 to) => RoundHero(Room(half), from, step, to);

        private static Vector2 RoundHero(Vector2 room, Vector2 from, Vector2 step, Vector2 to)
        {
            if (!WalksIntoHero(from, step, room)) return step;
            Vector2 middle = (Vector2)Player.PlayerStats.Instance.transform.position + HeroFeet;
            return Past(from, (step - from).magnitude, to, middle, room);
        }

        /// <summary>A step of somebody who has somewhere to go, led round the hero. The spots are the object's own.</summary>
        public static Vector3 RoundHero(GameObject somebody, Vector3 from, Vector3 step, Vector3 to)
        {
            foreach (WorldBody body in Everybody)
                if (body && body.Stands && (body.gameObject == somebody || body.transform.parent == somebody.transform))
                {
                    Vector2 feet = body.Feet - (Vector2)somebody.transform.position;
                    Vector2 led = RoundHero(Clear(somebody, body), (Vector2)from + feet, (Vector2)step + feet, (Vector2)to + feet) - feet;
                    return new Vector3(led.x, led.y, step.z);
                }
            return step;
        }

        // Townsfolk may carry a solid circle as well, wider than their body. They stop before it touches the hero: it would shove them aside.
        private static Vector2 Clear(GameObject somebody, WorldBody body)
        {
            Transform solid = body.Firm <= 0f ? null : somebody.transform.Find(WorldMovementActorColliderBridge.ChildName);
            return solid && solid.TryGetComponent(out CircleCollider2D circle) && circle.enabled && !circle.isTrigger
                ? Vector2.Max(body.Room, Vector2.one * (circle.radius * Mathf.Abs(solid.lossyScale.x) + HeroSolid)) : body.Room;
        }

        /// <summary>A step of this length along the edge of the room, towards where the way leads on.</summary>
        public static Vector2 Past(Vector2 from, float length, Vector2 to, Vector2 middle, Vector2 room)
        {
            Vector2 here = Into(from, middle, room), there = Into(to, middle, room);
            float angle = Mathf.Atan2(here.y, here.x), side = here.x * there.y - here.y * there.x < 0f ? -1f : 1f;
            angle += side * length / Mathf.Max(room.y, new Vector2(Mathf.Sin(angle) * room.x, Mathf.Cos(angle) * room.y).magnitude);
            return middle + new Vector2(Mathf.Cos(angle) * room.x, Mathf.Sin(angle) * room.y) * Mathf.Max(1.001f, here.magnitude);
        }

        /// <summary>Half axes of the ground the hero's middle must stay out of.</summary>
        public static Vector2 Room(float half, float depth = Depth) => new(half + HeroHalf, (half + HeroHalf) * depth);

        /// <summary>Whether the step ends inside the room and nearer to its middle than it began.</summary>
        public static bool Enters(Vector2 from, Vector2 to, Vector2 middle, Vector2 room)
        {
            float after = Into(to, middle, room).sqrMagnitude;
            return after < .998f && after < Into(from, middle, room).sqrMagnitude - 1e-6f;
        }

        /// <summary>
        /// The same step, led along the edge of the room where it would have gone in. A step that aims nearer to the middle than
        /// <paramref name="firm"/> of the way to the side is not led round: whoever walks straight at somebody stops in front of them.
        /// </summary>
        public static Vector2 Round(Vector2 from, Vector2 to, Vector2 middle, Vector2 room, float firm = 0f)
        {
            if (!Enters(from, to, middle, room)) return to;
            Vector2 before = Into(from, middle, room), after = Into(to, middle, room);
            if (before.sqrMagnitude < .998f) return from; // somebody walked onto the hero: only the way out is open
            Vector2 way = (after - before).normalized;
            if (Mathf.Abs(before.x * way.y - before.y * way.x) < firm) return from;
            if (after.sqrMagnitude < 1e-6f) return from;
            Vector2 edge = middle + after.normalized * room;
            Vector2 along = Vector2.MoveTowards(from, edge, (to - from).magnitude);
            return Enters(from, along, middle, room) ? from : along;
        }

        private static Vector2 Into(Vector2 spot, Vector2 middle, Vector2 room) => new((spot.x - middle.x) / room.x, (spot.y - middle.y) / room.y);
    }

    /// <summary>Marks somebody as being in the way. Stands with the picture, whose feet are where the body is (WorldArtSkin).</summary>
    [DisallowMultipleComponent]
    public sealed class WorldBody : MonoBehaviour
    {
        private WorldArtSkin skin;
        private SpriteRenderer look;

        public float Half { get; private set; } = WorldBodies.Narrowest;
        public Vector2 Feet => transform.position;

        /// <summary>The ground round these feet that the hero's own must stay out of.</summary>
        public Vector2 Room { get; private set; } = WorldBodies.Room(WorldBodies.Narrowest);

        /// <summary>See <see cref="WorldBodies.PersonFirm"/>; 0 for animals and monsters, which are always gone round.</summary>
        public float Firm { get; private set; }

        /// <summary>Beaten, hidden or still coming out of the dark, it is in nobody's way.</summary>
        public bool Stands => isActiveAndEnabled && look && look.enabled && look.color.a > .5f && (!skin || (!skin.Fallen && skin.Emerged > .5f));

        public static void On(GameObject picture, string id, float width, WorldArtSkin skin = null)
        {
            float half = WorldBodies.HalfWidth(id, width);
            picture.TryGetComponent(out WorldBody body);
            if (half > 0f && !body) body = picture.AddComponent<WorldBody>();
            if (!body) return;
            bool person = WorldBodies.Person(id);
            body.Half = half;
            body.Room = WorldBodies.Room(half, person ? WorldBodies.PersonDepth : WorldBodies.Depth);
            body.Firm = person ? WorldBodies.PersonFirm : 0f;
            body.skin = skin;
            picture.TryGetComponent(out body.look);
            body.enabled = half > 0f;
        }

        private void OnEnable() => WorldBodies.Come(this);
        private void OnDisable() => WorldBodies.Go(this);
    }
}
