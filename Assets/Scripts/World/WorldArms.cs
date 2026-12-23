using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>What a hero's arms can be seen doing.</summary>
    public enum WorldToil { Chop, Reap, Pour, Cast, Reach, Sow, Pick, Stroke, Feed }

    /// <summary>
    /// Moves a hero's arms and what is in their hands. The figure is drawn in ten pictures (folk.py: WORK); a tool is its bag picture,
    /// held by the handle and turned with each of them. For work on a plot or an animal the figure steps up to it and back again; the
    /// hero stays where they are. Only to be seen: whatever the work brings has already happened.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldArms : MonoBehaviour
    {
        public const string ToolName = "HandTool", Suffix = "_work";
        public const int Poses = 10;
        private const int Back = 0, Front = 1, Low = 2, Near = 3, Press = 4, Over = 5, There = 6, Here = 7, Offer = 8, Up = 9;
        private const float Pace = 5.5f, Hurry = 9f, WalkedOff = .12f, StepSeconds = .08f;

        // Both counted in pixels of the drawing: the hand in the hero's picture, and the spot of the tool's picture that lies in it.
        private static readonly Vector2 Foot = new(17f, 44f), ToolFoot = new(12f, 21f);
        private static readonly Vector2[] Hands =
        {
            new(29f, 20f), new(28f, 28f), new(28f, 37f), new(19f, 39f), new(29f, 40f), new(28f, 35f), new(31f, 25f), new(28f, 30f), new(30f, 34f), new(17f, 5f)
        };
        private static readonly Vector2 Handle = new(5f, 18f), Bail = new(8f, 4f), Spout = new(22f, 9f);

        private enum Fall { Nothing, Soil, Seed, Water, Leaves, Bite }

        // Until when, which picture, how far the tool is turned from the way it lies in the bag (handle down left, head up right), and what falls.
        private readonly struct Beat
        {
            public readonly float Until, Turn;
            public readonly int Pose;
            public readonly Fall Falls;

            public Beat(float until, int pose, float turn = 0f, Fall falls = Fall.Nothing) => (Until, Pose, Turn, Falls) = (until, pose, turn, falls);
        }

        private static readonly Beat[] Chop = { new(.06f, Front, 20f), new(.15f, Back, 68f), new(.19f, Front, -8f), new(.33f, Low, -72f), new(.4f, Front, -36f) };
        private static readonly Beat[] Reap = { new(.09f, Front, 12f), new(.14f, Low, -48f), new(.29f, Near, -84f), new(.36f, Low, -48f) };
        private static readonly Beat[] Cast = { new(.06f, Front, 20f), new(.2f, Back, 64f), new(.24f, Front, 12f), new(.7f, Front, -24f) };
        private static readonly Beat[] Reach = { new(.07f, Front), new(.3f, Low), new(.37f, Front) };
        // The can is tipped and swayed over the plant.
        private static readonly Beat[] Pour =
        {
            new(.1f, Front), new(.18f, Front, -16f), new(.27f, Front, -28f, Fall.Water), new(.36f, Front, -32f, Fall.Water), new(.45f, Front, -36f, Fall.Water), new(.54f, Front, -32f, Fall.Water),
            new(.63f, Front, -28f, Fall.Water), new(.72f, Front, -32f, Fall.Water), new(.81f, Front, -36f, Fall.Water), new(.89f, Front, -16f), new(.96f, Front)
        };
        // Down on one knee: a hole, the seeds, the soil patted down twice.
        private static readonly Beat[] Sow =
        {
            new(.09f, Low), new(.23f, Press, 0f, Fall.Soil), new(.33f, Over, 0f, Fall.Seed), new(.43f, Over, 0f, Fall.Seed), new(.52f, Over, 0f, Fall.Seed), new(.66f, Press, 0f, Fall.Soil),
            new(.75f, Over), new(.89f, Press, 0f, Fall.Soil), new(.97f, Low)
        };
        // Down on one knee, a good pull, and up with it over the head before it goes into the bag.
        private static readonly Beat[] Pick = { new(.09f, Low), new(.3f, Press), new(.4f, Over, 0f, Fall.Leaves), new(1.05f, Up), new(1.22f, Front) };
        private static readonly Beat[] Stroke = { new(.12f, Here), new(.3f, There), new(.46f, Here), new(.64f, There), new(.8f, Here), new(.98f, There), new(1.14f, Here), new(1.32f, There), new(1.46f, Here) };
        private static readonly Beat[] Feed = { new(.1f, Low), new(.42f, Offer), new(.74f, Offer, 0f, Fall.Bite), new(1.06f, Offer, 0f, Fall.Bite), new(1.3f, Offer, 0f, Fall.Bite), new(1.62f, Here) };

        private WorldArtSkin skin;
        private SpriteRenderer tool;
        private WorldToil how;
        private Beat[] beats;
        private string held;
        private float started, side;
        private int beat, bites;
        private bool coming, leaving;
        private Vector2 grip, stood, work, shift, goal;
        private Vector3 home;

        /// <summary>Until the work is done and the figure is back where the hero is. Walking off ends the unhurried kinds at once.</summary>
        public bool Busy => beats != null && !(Unhurried(how) && WalkedAway) && (coming || leaving || shift != Vector2.zero || Time.time - started < beats[^1].Until);

        /// <summary>1 while the work lies to the right, -1 to the left.</summary>
        public float Side => side;

        /// <summary>How far the figure has stepped away from the hero towards its work.</summary>
        public Vector2 Stepped => shift;

        private bool WalkedAway => ((Vector2)transform.parent.position - stood).sqrMagnitude > WalkedOff * WalkedOff;

        private static bool Unhurried(WorldToil how) => how is WorldToil.Pour or WorldToil.Sow or WorldToil.Pick or WorldToil.Stroke or WorldToil.Feed;

        // Seconds until the tool meets what it is meant for, or the hands have done what shows.
        private static float BlowAfter(WorldToil how) => how switch
        {
            WorldToil.Chop => .19f, WorldToil.Reap => .14f, WorldToil.Pour => .3f, WorldToil.Sow => .66f, WorldToil.Pick => .3f, WorldToil.Stroke => .12f, WorldToil.Feed => .42f, _ => 0f
        };

        private static Beat[] BeatsOf(WorldToil how) => how switch
        {
            WorldToil.Reap => Reap, WorldToil.Pour => Pour, WorldToil.Cast => Cast, WorldToil.Reach => Reach, WorldToil.Sow => Sow,
            WorldToil.Pick => Pick, WorldToil.Stroke => Stroke, WorldToil.Feed => Feed, _ => Chop
        };

        /// <summary>
        /// The hero turns to the work and does it. The work is a spot, a plant's foot or an animal's; <paramref name="front"/> is how far the
        /// animal reaches towards the hero. Tells after how many seconds it takes effect: 0 when this figure has no arms to move.
        /// </summary>
        public static float Work(GameObject host, WorldToil how, string thing, Vector2 at, float front = 0f)
        {
            if (WorldArtSkin.Of(host) is not { } skin || WorldArt.Frames(skin.Id + Suffix).Length < Hands.Length) return 0f;
            if (!skin.TryGetComponent<WorldArms>(out var arms)) arms = skin.gameObject.AddComponent<WorldArms>();
            arms.skin = skin;
            return arms.Begin(how, thing, at, front) + BlowAfter(how);
        }

        // Returns the seconds the figure needs to step up to the work.
        private float Begin(WorldToil toil, string thing, Vector2 at, float front)
        {
            how = toil;
            beats = BeatsOf(how);
            held = thing;
            beat = -1;
            bites = 0;
            if (shift == Vector2.zero) home = transform.localPosition;
            stood = transform.parent.position;
            work = at;
            float across = at.x - stood.x;
            side = Mathf.Abs(across) > .05f ? Mathf.Sign(across) : skin.Picture.flipX ? -1f : 1f;
            grip = how switch { WorldToil.Pour => Bail, WorldToil.Pick => new Vector2(12f, 21f), WorldToil.Feed => new Vector2(12f, 21f), _ => Handle };
            if (!tool)
            {
                tool = new GameObject(ToolName).AddComponent<SpriteRenderer>();
                tool.transform.SetParent(transform, false);
            }
            tool.transform.localScale = Vector3.one;
            tool.sprite = how == WorldToil.Feed ? Food(0) : WorldArt.Get(thing);
            tool.sortingLayerID = skin.Picture.sortingLayerID;
            // Behind the hands, so they close round the handle; what is held up high is in front of any hat.
            tool.sortingOrder = skin.Picture.sortingOrder + (how == WorldToil.Pick ? 1 : -1);
            skin.Arms = this;

            // Where the figure stands best for this work, in pixels beside and in front of it, and how far it may go for that.
            (float beside, float before, float most) = how switch
            {
                WorldToil.Pour => (24f, 1f, .7f),
                WorldToil.Sow or WorldToil.Pick => (12f, 3f, .8f),
                WorldToil.Stroke => (8f + front * WorldArt.PixelsPerUnit, 2f, 1.3f),
                WorldToil.Feed => (12f + front * WorldArt.PixelsPerUnit, 2f, 1.3f),
                _ => (0f, 0f, 0f)
            };
            Vector2 foot = (Vector2)transform.position - shift;
            goal = most > 0f ? Vector2.ClampMagnitude(at - new Vector2(side * beside, before) / WorldArt.PixelsPerUnit - foot, most) : Vector2.zero;
            leaving = false;
            coming = goal != shift;
            started = Time.time;
            return (goal - shift).magnitude / Pace;
        }

        private Sprite Food(int bitten)
        {
            string handful = "hand_" + held + "-";
            return WorldArt.Has(handful + "0") ? bitten < 3 ? WorldArt.Get(handful + bitten) : null : bitten < 3 ? WorldArt.Get("i_" + held) : null;
        }

        /// <summary>Shows the arms at this moment, or puts everything away.</summary>
        internal void Show(bool working)
        {
            if (!working)
            {
                if (tool) tool.enabled = false;
                beats = null;
                coming = leaving = false;
                if (shift != Vector2.zero) Step(Vector2.zero, Hurry);
                return;
            }
            Sprite[] poses = WorldArt.Frames(skin.Id + Suffix);
            if (poses.Length < Hands.Length) return;
            skin.Picture.flipX = side < 0f;
            if (coming || leaving)
            {
                bool there = Step(coming ? goal : Vector2.zero, Pace);
                Sprite[] walk = WorldArt.Frames(skin.Id);
                if (!there)
                {
                    if (how == WorldToil.Pour)                                 // nobody puts the can away for one step
                    {
                        Hold(beats[0], poses, 0f);
                        return;
                    }
                    tool.enabled = false;
                    skin.Picture.sprite = walk[Mathf.Min(walk.Length - 1, 1 + (int)(Time.time / StepSeconds) % 2)];
                    return;
                }
                if (leaving)
                {
                    leaving = false;
                    beats = null;
                    tool.enabled = false;
                    skin.Picture.sprite = walk[0];
                    return;
                }
                coming = false;
                started = Time.time;
            }
            float age = Time.time - started;
            leaving = age >= beats[^1].Until;                                  // from the next frame on it goes back to where the hero is
            int now = 0;
            while (now < beats.Length - 1 && age >= beats[now].Until) now++;
            while (beat < now) Meet(beats[++beat]);
            Hold(beats[now], poses, age);
        }

        // One step on the way; true once there.
        private bool Step(Vector2 to, float pace)
        {
            shift = Vector2.MoveTowards(shift, to, pace * Time.deltaTime);
            transform.localPosition = home + transform.parent.InverseTransformVector(shift);
            return shift == to;
        }

        private void Hold(Beat at, Sprite[] poses, float age)
        {
            skin.Picture.sprite = poses[at.Pose];
            bool stowing = how == WorldToil.Pick && at.Pose == Front;
            tool.enabled = tool.sprite && how switch { WorldToil.Pick => at.Pose == Up || stowing, WorldToil.Feed => at.Pose == Offer, _ => true };
            if (!tool.enabled) return;
            Vector2 hand = Hands[at.Pose], held = grip;
            if (how == WorldToil.Pick)
            {
                // Held up with a little bounce, then into the bag.
                float down = stowing ? Mathf.InverseLerp(beats[^2].Until, beats[^1].Until, age) : 0f;
                hand = Vector2.Lerp(Hands[Up] - new Vector2(0f, (int)(age * 7f) % 2), new Vector2(17f, 34f), down * down);
                tool.transform.localScale = Vector3.one * Mathf.Lerp(1f, .4f, down * down);
                held = Vector2.Lerp(grip, new Vector2(12f, 14f), down);
                if (stowing) tool.sortingOrder = skin.Picture.sortingOrder - 1; // down behind the head
            }
            else if (how == WorldToil.Feed) hand.y -= 1f;
            Vector2 place = (hand - Foot) / WorldArt.PixelsPerUnit, inHand = (held - ToolFoot) / WorldArt.PixelsPerUnit;
            if (how == WorldToil.Feed) inHand = Vector2.zero;                  // a handful stands on its own lower edge
            Quaternion turn = Quaternion.Euler(0f, 0f, at.Turn * side);
            tool.flipX = side < 0f;
            // Pictures count downwards, the world upwards.
            tool.transform.localRotation = turn;
            tool.transform.localPosition = new Vector3(place.x * side, -place.y) - turn * new Vector3(inHand.x * side, -inHand.y);
        }

        // Something leaves the hands at the start of a beat.
        private void Meet(Beat at)
        {
            Vector2 foot = transform.position, hand = (Hands[at.Pose] - Foot) / WorldArt.PixelsPerUnit;
            hand = foot + new Vector2(hand.x * side, -hand.y);
            switch (at.Falls)
            {
                case Fall.Soil:
                    for (int i = 0; i < 4; i++) WorldBit.Fly("w_soil", hand, hand + new Vector2((i - 1.5f) * .16f, Random.Range(-.1f, .04f)), .26f, .16f + i % 2 * .1f);
                    break;
                case Fall.Seed:
                    for (int i = 0; i < 2; i++) WorldBit.Fly("w_seed", hand + Vector2.down * .06f, hand + new Vector2(Random.Range(-.16f, .16f), -.24f), .2f + i * .06f, .04f);
                    break;
                case Fall.Leaves:
                    for (int i = 0; i < 5; i++) WorldBit.Fly("w_leaf2-" + i % 2, hand + Vector2.down * .1f, hand + new Vector2((i - 2f) * .22f, Random.Range(-.3f, -.12f)), .45f, .35f);
                    break;
                case Fall.Water:
                    Hold(at, WorldArt.Frames(skin.Id + Suffix), 0f);
                    Vector2 spout = (Spout - ToolFoot) / WorldArt.PixelsPerUnit;
                    spout = tool.transform.TransformPoint(new Vector3(spout.x * side, -spout.y));
                    for (int i = 0; i < 3; i++)
                        WorldBit.Fly("w_drop", spout, new Vector2(spout.x + side * Random.Range(.02f, .3f), work.y + Random.Range(-.08f, .14f)), .22f + i * .05f, .05f, i == 0 && beat % 2 == 0 ? "w_splash" : null);
                    break;
                case Fall.Bite:
                    tool.sprite = Food(++bites);
                    for (int i = 0; i < 3; i++) WorldBit.Fly("w_crumb", hand + Vector2.up * .1f, hand + new Vector2(Random.Range(-.2f, .25f) * side, -.38f), .24f + i * .05f, .1f);
                    break;
            }
        }
    }
}
