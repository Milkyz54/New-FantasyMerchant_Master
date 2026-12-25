using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>What a hero's arms can be seen doing.</summary>
    public enum WorldToil { Chop, Reap, Pour, Cast, Reach, Sow, Pick, Stroke, Feed, Pat, Strike, Cheer }

    /// <summary>
    /// Moves a hero's arms and what is in their hands. The figure is drawn in seventeen pictures (folk.py: WORK); a tool is its bag picture,
    /// held by the handle and turned with each of them. For work on a plot or an animal the figure steps up to it and back again; the
    /// hero stays where they are. Only to be seen: whatever the work brings has already happened.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldArms : MonoBehaviour
    {
        public const string ToolName = "HandTool", Suffix = "_work";
        public const int Poses = 17;
        private const int Back = 0, Front = 1, Low = 2, Near = 3, Press = 4, Over = 5, There = 6, Here = 7, Offer = 8, Up = 9, PatNear = 10, PatFar = 11, Wind = 12, Out = 13, Through = 14, High = 15, Drawn = 16;
        private const float Pace = 5.5f, Hurry = 9f, WalkedOff = .12f, StepSeconds = .08f;

        // Both counted in pixels of the drawing: the hand in the hero's picture, and the spot of the tool's picture that lies in it.
        private static readonly Vector2 Foot = new(17f, 44f), ToolFoot = new(12f, 21f);
        private static readonly Vector2[] Hands =
        {
            new(29f, 20f), new(28f, 28f), new(28f, 37f), new(19f, 39f), new(29f, 40f), new(28f, 35f), new(31f, 25f), new(28f, 30f), new(30f, 34f), new(17f, 5f),
            new(30f, 21f), new(32f, 18f), new(4f, 15f), new(31f, 29f), new(27f, 40f), new(29f, 14f), new(32f, 27f)
        };
        private static readonly Vector2 Handle = new(5f, 18f), Bail = new(8f, 4f), Spout = new(22f, 9f), Riser = new(13.5f, 10f), Shaft = new(8f, 15f);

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
        // Down beside a small pet: one hand under its chin, the other over its head from the brow to the neck, again and again.
        private static readonly Beat[] Pat =
        {
            new(.12f, Low), new(.36f, PatNear), new(.62f, PatFar), new(.86f, PatNear), new(1.12f, PatFar), new(1.36f, PatNear), new(1.62f, PatFar), new(1.86f, PatNear), new(2.12f, PatFar), new(2.3f, PatNear), new(2.42f, Low)
        };
        private static readonly Beat[] Feed = { new(.1f, Low), new(.42f, Offer), new(.74f, Offer, 0f, Fall.Bite), new(1.06f, Offer, 0f, Fall.Bite), new(1.3f, Offer, 0f, Fall.Bite), new(1.62f, Here) };

        // The blows: a long swing, a hammer from high above, a bow, a staff held up, two quick cuts, a thrust.
        private static readonly Beat[] Swing = { new(.05f, Wind, 58f), new(.08f, High, 18f), new(.17f, Out, -45f), new(.3f, Through, -104f) };
        private static readonly Beat[] Smite = { new(.04f, Wind, 50f), new(.11f, High, 34f), new(.15f, Out, -30f), new(.34f, Through, -88f) };
        private static readonly Beat[] Loose = { new(.12f, Drawn, -45f), new(.3f, Drawn, -41f) };
        private static readonly Beat[] Call = { new(.05f, Front, 10f), new(.32f, High, 40f), new(.38f, Front, 10f) };
        private static readonly Beat[] Cuts = { new(.06f, Out, -45f), new(.11f, Wind, 40f), new(.17f, Out, -40f), new(.28f, Through, -96f) };
        private static readonly Beat[] Thrust = { new(.05f, Wind, -45f), new(.26f, Out, -45f), new(.34f, Front, -30f) };

        // Every second blow comes back the other way, so two of them read as one movement.
        private static readonly Beat[] SwingBack = { new(.05f, Low, -96f), new(.1f, Out, -45f), new(.18f, High, 24f), new(.3f, Wind, 62f) };
        private static readonly Beat[] SmiteBack = { new(.05f, Wind, 74f), new(.1f, Drawn, -10f), new(.18f, Out, -62f), new(.34f, Low, -96f) };
        private static readonly Beat[] LooseAgain = { new(.04f, Front, -20f), new(.11f, Drawn, -45f), new(.3f, Drawn, -38f) };
        private static readonly Beat[] CallAhead = { new(.05f, Wind, 40f), new(.12f, High, 30f), new(.32f, Out, -34f), new(.38f, Front, 4f) };
        private static readonly Beat[] CutsBack = { new(.05f, Low, -80f), new(.1f, High, 30f), new(.16f, Through, -92f), new(.28f, Out, -45f) };
        private static readonly Beat[] ThrustUp = { new(.05f, Low, -70f), new(.1f, Out, -45f), new(.26f, High, -12f), new(.34f, Front, -30f) };

        /// <summary>A blow kept for bosses: the arms, how high and how far the figure leaps, and when it is down again.</summary>
        private readonly struct Feat
        {
            public readonly Beat[] Beats;
            public readonly float High, Ahead, Lands;

            public Feat(float high, float ahead, float lands, params Beat[] beats) => (High, Ahead, Lands, Beats) = (high, ahead, lands, beats);
        }

        private static readonly Feat Merchant = new(.35f, .1f, .2f, new(.06f, Low, -30f), new(.18f, Up, 45f), new(.24f, Out, -40f), new(.38f, Through, -100f));
        private static readonly Feat Warrior = new(.8f, .5f, .2f, new(.05f, Low, 30f), new(.15f, High, 52f), new(.19f, Out, -30f), new(.38f, Through, -104f));
        private static readonly Feat Archer = new(.3f, -.55f, .2f, new(.05f, Front, -20f), new(.31f, Drawn, -45f));
        private static readonly Feat Mage = new(.45f, 0f, .36f, new(.05f, Front, 10f), new(.3f, Up, 45f), new(.38f, Out, -30f));
        private static readonly Feat Paladin = new(.6f, .25f, .22f, new(.06f, Wind, 60f), new(.17f, High, 40f), new(.21f, Out, -30f), new(.38f, Through, -90f));
        private static readonly Feat Assassin = new(.12f, 1.1f, .34f, new(.05f, Out, -45f), new(.1f, Wind, 44f), new(.15f, Through, -96f), new(.2f, High, 30f), new(.26f, Out, -45f), new(.36f, Through, -100f));
        private static readonly Feat Dragon = new(.95f, .45f, .24f, new(.05f, Low, -45f), new(.14f, High, 0f), new(.32f, Out, -58f), new(.38f, Front, -40f));

        /// <summary>What a hero does with a boss's heart: the arms, the hops (when, for how long, how high) and when the figure turns round.</summary>
        private readonly struct Dance
        {
            public readonly Beat[] Beats;
            public readonly Vector3[] Hops;
            public readonly float[] Turns;

            public Dance(Beat[] beats, Vector3[] hops, params float[] turns) => (Beats, Hops, Turns) = (beats, hops, turns);
        }

        /// <summary>How long every dance lasts. The heart is up in the air from <see cref="HeartUp"/> on, for as long as the hero has something to say.</summary>
        public const float CheerSeconds = 4.2f, HeartUp = 1.5f;

        // A jig with a shake of the hips; two chest-high leaps; a spin on the heel; round and round; down in thanks, then not so humble; here, there and
        // everywhere; the highest leap of all and a stamp that shakes the ground.
        private static readonly Dance Jig = new(new Beat[] { new(.16f, Near), new(.62f, Up), new(.76f, Here), new(.9f, There), new(1.04f, Here), new(1.18f, There), new(1.34f, Near), new(CheerSeconds, Up) },
            new Vector3[] { new(.16f, .42f, .5f), new(1.34f, .4f, .55f), new(1.9f, .3f, .22f), new(2.3f, .3f, .22f), new(2.7f, .3f, .22f) }, .76f, .9f, 1.04f, 1.18f, 2.3f, 2.7f);
        private static readonly Dance Leaps = new(new Beat[] { new(.16f, Near), new(.66f, High), new(.8f, Near), new(1.3f, High), new(1.44f, Near), new(CheerSeconds, Up) },
            new Vector3[] { new(.16f, .5f, .8f), new(.8f, .5f, .9f), new(1.44f, .5f, 1f), new(2.3f, .26f, .2f), new(2.6f, .26f, .2f) }, .8f, 1.44f);
        private static readonly Dance Heel = new(new Beat[] { new(.14f, Front), new(.5f, Drawn), new(.62f, Near), new(1.2f, Up), new(1.36f, Near), new(CheerSeconds, Up) },
            new Vector3[] { new(.62f, .5f, .6f), new(1.36f, .4f, .5f), new(2.1f, .28f, .2f), new(2.9f, .28f, .2f) }, .7f, .8f, .9f, 1f, 2.1f, 2.9f);
        private static readonly Dance Whirl = new(new Beat[] { new(.2f, Near), new(CheerSeconds, Up) },
            new Vector3[] { new(.2f, 1.3f, .75f), new(2.2f, .3f, .2f), new(2.8f, .3f, .2f) }, .3f, .42f, .54f, .66f, .78f, .9f, 1.02f, 1.14f, 1.26f, 1.38f);
        private static readonly Dance Thanks = new(new Beat[] { new(.12f, Low), new(.95f, Press), new(1.06f, Near), new(CheerSeconds, Up) },
            new Vector3[] { new(1.06f, .5f, .8f), new(1.8f, .26f, .24f), new(2.1f, .26f, .24f), new(2.4f, .26f, .24f) });
        private static readonly Dance Flicker = new(new Beat[] { new(.1f, Wind), new(.24f, Out), new(.38f, Wind), new(.52f, Out), new(.66f, Wind), new(.8f, Out), new(.98f, Near), new(CheerSeconds, Up) },
            new Vector3[] { new(.1f, .14f, .2f), new(.38f, .14f, .2f), new(.66f, .14f, .2f), new(.98f, .4f, .7f), new(2.5f, .24f, .16f) }, .24f, .52f, .8f, 2.5f);
        private static readonly Dance Stamp = new(new Beat[] { new(.2f, Near), new(.86f, High), new(1.2f, Through), new(1.34f, Near), new(CheerSeconds, Up) },
            new Vector3[] { new(.2f, .66f, 1.35f), new(1.34f, .4f, .5f), new(2.4f, .3f, .24f) }, 2.4f);

        private WorldArtSkin skin;
        private Feat feat;
        private Dance dance;
        private Vector2 leap;
        private SpriteRenderer tool;
        private WorldToil how;
        private Beat[] beats;
        private string held;
        private float started, side, faced;
        private int beat, bites;
        private bool coming, leaving;
        private Vector2 grip, stood, work, shift, goal;
        private Vector3 home;

        /// <summary>Until the work is done and the figure is back where the hero is. Walking off ends the unhurried kinds at once.</summary>
        public bool Busy => beats != null && !(Unhurried(how) && WalkedAway) && (coming || leaving || shift != Vector2.zero || Time.time - started < beats[^1].Until);

        /// <summary>In the middle of a great blow, which is seen through even when the hero is struck during it.</summary>
        public bool Daring => feat.Beats != null && beats == feat.Beats;

        /// <summary>1 while the work lies to the right, -1 to the left.</summary>
        public float Side => side;

        /// <summary>How far the figure has stepped away from the hero towards its work.</summary>
        public Vector2 Stepped => shift;

        private bool WalkedAway => ((Vector2)transform.parent.position - stood).sqrMagnitude > WalkedOff * WalkedOff;

        private static bool Unhurried(WorldToil how) => how is WorldToil.Pour or WorldToil.Sow or WorldToil.Pick or WorldToil.Stroke or WorldToil.Feed or WorldToil.Pat or WorldToil.Cheer;

        // Seconds until the tool meets what it is meant for, or the hands have done what shows.
        private static float BlowAfter(WorldToil how) => how switch
        {
            WorldToil.Chop => .19f, WorldToil.Reap => .14f, WorldToil.Pour => .3f, WorldToil.Sow => .66f, WorldToil.Pick => .3f, WorldToil.Stroke or WorldToil.Pat => .12f, WorldToil.Feed => .42f, _ => 0f
        };

        private static Beat[] BeatsOf(WorldToil how) => how switch
        {
            WorldToil.Reap => Reap, WorldToil.Pour => Pour, WorldToil.Cast => Cast, WorldToil.Reach => Reach, WorldToil.Sow => Sow,
            WorldToil.Pick => Pick, WorldToil.Stroke => Stroke, WorldToil.Pat => Pat, WorldToil.Feed => Feed, WorldToil.Strike => Swing, _ => Chop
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

        /// <summary>
        /// The hero strikes with the weapon of their craft: there, back, there again, and against a boss with a <paramref name="great"/>
        /// blow now and then. Work that is under way is not put down for it.
        /// </summary>
        public static void Strike(GameObject host, string hero, string weapon, Vector2 at, bool back = false, bool great = false)
        {
            if (WorldArtSkin.Of(host) is { } skin && skin.TryGetComponent<WorldArms>(out var arms) && arms.Busy && arms.how is not (WorldToil.Strike or WorldToil.Cheer)) return;
            Work(host, WorldToil.Strike, "i_" + weapon, at);
            if (WorldArtSkin.Of(host) is not { } figure || !figure.TryGetComponent(out arms) || arms.how != WorldToil.Strike || arms.beats == null) return;
            arms.beats = back
                ? hero switch { "HR002" => LooseAgain, "HR003" => CallAhead, "HR004" => SmiteBack, "HR005" => CutsBack, "HR006" => ThrustUp, _ => SwingBack }
                : hero switch { "HR002" => Loose, "HR003" => Call, "HR004" => Smite, "HR005" => Cuts, "HR006" => Thrust, _ => Swing };
            if (great)
            {
                arms.feat = hero switch { "HR001" => Warrior, "HR002" => Archer, "HR003" => Mage, "HR004" => Paladin, "HR005" => Assassin, "HR006" => Dragon, _ => Merchant };
                arms.beats = arms.feat.Beats;
            }
            arms.grip = hero switch { "HR002" => Riser, "HR003" or "HR006" => Shaft, _ => Handle };
        }

        /// <summary>The hero dances with a thing in their hands, each in their own way. False when this figure has no arms, or both are full.</summary>
        public static bool Cheer(GameObject host, string hero, string thing)
        {
            if (WorldArtSkin.Of(host) is not { } skin || WorldArt.Frames(skin.Id + Suffix).Length < Hands.Length) return false;
            if (skin.TryGetComponent<WorldArms>(out var arms) && arms.Busy && arms.how is not (WorldToil.Strike or WorldToil.Cheer)) return false;
            Work(host, WorldToil.Cheer, thing, host.transform.position);
            arms = skin.GetComponent<WorldArms>();
            arms.dance = hero switch { "HR001" => Leaps, "HR002" => Heel, "HR003" => Whirl, "HR004" => Thanks, "HR005" => Flicker, "HR006" => Stamp, _ => Jig };
            arms.beats = arms.dance.Beats;
            arms.faced = arms.side;
            arms.tool.sortingOrder = skin.Picture.sortingOrder + 1;
            return true;
        }

        /// <summary>In the middle of a dance.</summary>
        public static bool Cheering(GameObject host) => WorldArtSkin.Of(host) is { } skin && skin.TryGetComponent<WorldArms>(out var arms) && arms.how == WorldToil.Cheer && arms.Busy;

        /// <summary>Puts a figure that is in the middle of a leap back where the hero stands.</summary>
        public static void Land(GameObject host)
        {
            if (WorldArtSkin.Of(host) is { } figure && figure.TryGetComponent<WorldArms>(out var arms)) arms.Leap(Vector2.zero);
        }

        // Up and forward, and back to where the hero is before the next blow can come.
        private void Leap(Vector2 to)
        {
            if (to == leap) return;
            transform.localPosition += transform.parent.InverseTransformVector(to - leap);
            leap = to;
        }

        // Returns the seconds the figure needs to step up to the work.
        private float Begin(WorldToil toil, string thing, Vector2 at, float front)
        {
            Leap(Vector2.zero);
            feat = default;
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
            grip = how switch { WorldToil.Pour => Bail, WorldToil.Pick => new Vector2(12f, 21f), WorldToil.Feed or WorldToil.Cheer => new Vector2(12f, 21f), _ => Handle };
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
                WorldToil.Pat => (23f, 2f, 1.6f),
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
                Leap(Vector2.zero);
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
                if (!there)
                {
                    if (how == WorldToil.Pour)                                 // nobody puts the can away for one step
                    {
                        Hold(beats[0], poses, 0f);
                        return;
                    }
                    tool.enabled = false;
                    skin.Picture.sprite = skin.Stepping(Time.time, StepSeconds);
                    return;
                }
                if (leaving)
                {
                    leaving = false;
                    beats = null;
                    tool.enabled = false;
                    skin.Picture.sprite = WorldArt.Get(skin.Id);
                    return;
                }
                coming = false;
                started = Time.time;
            }
            float age = Time.time - started;
            if (feat.Beats != null)
            {
                float up = Mathf.Clamp01(age / feat.Lands), away = Mathf.Clamp01(age / feat.Lands) * (1f - Mathf.InverseLerp(feat.Lands, beats[^1].Until, age));
                Leap(new Vector2(Mathf.Round(side * feat.Ahead * away * WorldArt.PixelsPerUnit), Mathf.Round(feat.High * 4f * up * (1f - up) * WorldArt.PixelsPerUnit)) / WorldArt.PixelsPerUnit);
            }
            if (how == WorldToil.Cheer) Dancing(age);
            leaving = age >= beats[^1].Until;                                  // from the next frame on it goes back to where the hero is
            int now = 0;
            while (now < beats.Length - 1 && age >= beats[now].Until) now++;
            while (beat < now) Meet(beats[++beat]);
            Hold(beats[now], poses, age);
        }

        private void Dancing(float age)
        {
            float high = 0f;
            foreach (Vector3 hop in dance.Hops)
            {
                float t = (age - hop.x) / hop.y;
                if (t is > 0f and < 1f) high = hop.z * 4f * t * (1f - t);
            }
            Leap(new Vector2(0f, Mathf.Round(high * WorldArt.PixelsPerUnit) / WorldArt.PixelsPerUnit));
            int turned = 0;
            foreach (float turn in dance.Turns) if (age >= turn) turned++;
            side = turned % 2 == 0 ? faced : -faced;
            skin.Picture.flipX = side < 0f;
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
            else if (how == WorldToil.Cheer) tool.transform.localScale = Vector3.one * (1f + .16f * Mathf.Max(0f, Mathf.Sin(age * 9f)));       // it still beats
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
