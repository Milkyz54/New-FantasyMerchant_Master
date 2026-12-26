using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>What a boss can be seen doing besides walking.</summary>
    public enum WorldAct { None, Roar, Ready, Strike }

    /// <summary>Keeps a picture in step with the object it stands for: hidden, turned, tinted and walking when that is.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class WorldArtSkin : MonoBehaviour
    {
        private const int WalkFrames = 3;      // people: stand, step, step
        private const int CreatureFrames = 4;  // animals and monsters: breathe, breathe, step, step
        private const float HurtSeconds = .32f;
        private const float StepsPerUnit = 4f;
        /// <summary>What a whole walk is called after whoever walks (Doc/Dev/PixelArt/folk.py and clay.py: GAIT): one step with each leg in eight pictures.</summary>
        public const string WalkSuffix = "_walk";
        /// <summary>The same walk seen from behind, for a hero on the way up the screen; its first picture stands (folk.py: AWAY).</summary>
        public const string BackSuffix = "_back";
        /// <summary>Sitting on the ground to rest, for a hero: breathing in, breathing out, and a blink (folk.py: SIT).</summary>
        public const string SitSuffix = "_sit";
        private const float BreathSeconds = 3.4f, BlinksAt = 2.5f, BlinkSeconds = .16f;
        private const float Rounds = 1.1f;     // of that walk in a second, at one unit a second; twice as many at four, as people do
        private const float TopSpeed = 9f;     // anything faster is a warp
        private const int StepsOut = 2;        // the picture with one foot passing the other comes first after standing
        private const float IdleFps = 2.5f;
        private const float BreathFps = 1.5f;

        private SpriteRenderer host;
        private SpriteRenderer shade;
        private Sprite[] frames = System.Array.Empty<Sprite>();
        private Sprite[] walk = System.Array.Empty<Sprite>();
        private Sprite[] back = System.Array.Empty<Sprite>();
        private Sprite[] sit = System.Array.Empty<Sprite>();
        private Player.PlayerController walker;
        private bool seated;
        private float speed;
        private Color rest;
        private float alpha = 1f;
        private float phase;
        private float stride;
        private float standingFor;
        private Vector3 last;
        private float hurtUntil;
        private Sprite hurt, down, roar, ready, strike;
        private WorldAct act;
        private float actUntil;
        private float lovedFrom, lovedUntil;
        private bool eats, bent;

        public SpriteRenderer Picture { get; private set; }
        public string Id { get; private set; }
        public int Frame { get; private set; }

        /// <summary>Turned off for pictures that must not mirror, such as signs.</summary>
        public bool Turns { get; set; }

        /// <summary>Off while the thing is out of the way, such as an opened door.</summary>
        public bool Shown { get; set; } = true;

        /// <summary>Lying on the ground, beaten.</summary>
        public bool Fallen { get; set; }

        public bool Hurting => Time.time < hurtUntil;

        /// <summary>Turned away from us: the hero went up last, or tried to.</summary>
        public bool Away { get; private set; }

        /// <summary>The hero rests on the ground (Z, Hero/HeroSitRestSystem.cs).</summary>
        public bool Seated => walker && sit.Length > 2 && Hero.HeroSitRestSystem.Instance is { IsSitting: true };

        /// <summary>The arms of a hero who has worked with them.</summary>
        internal WorldArms Arms { private get; set; }

        /// <summary>What it is seen doing now; None while it only walks, breathes or has no such picture.</summary>
        public WorldAct Acting => Time.time < actUntil ? act : WorldAct.None;

        /// <summary>How far the standing picture reaches above the object, in world units.</summary>
        public float Height => frames.Length == 0 || !Picture ? 0f
            : Picture.transform.position.y - transform.parent.position.y + frames[0].bounds.max.y * Mathf.Abs(Picture.transform.lossyScale.y);

        /// <summary>How far the picture reaches above the object just now: the highest of its steps, or the blow or roar it is seen in. A flinch is too short to count.</summary>
        public float Headroom
        {
            get
            {
                if (frames.Length == 0 || !Picture) return 0f;
                float top = 0f;
                foreach (Sprite frame in frames) top = Mathf.Max(top, frame.bounds.max.y);
                foreach (Sprite step in walk) top = Mathf.Max(top, step.bounds.max.y); // the slime king stretches as it goes
                if (Acting != WorldAct.None) top = Mathf.Max(top, PictureOf(act).bounds.max.y);
                return Feet + top * Mathf.Abs(Picture.transform.lossyScale.y);
            }
        }

        /// <summary>The highest it ever reaches, with its weapon up.</summary>
        public float Tallest
        {
            get
            {
                if (!Picture) return 0f;
                float top = Headroom - Feet, size = Mathf.Abs(Picture.transform.lossyScale.y);
                foreach (Sprite pose in new[] { ready, roar, strike }) if (pose) top = Mathf.Max(top, pose.bounds.max.y * size);
                return Feet + top;
            }
        }

        /// <summary>Where the picture stands, measured from the object's own position.</summary>
        public float Feet => Picture ? Picture.transform.position.y - transform.parent.position.y : 0f;

        /// <summary>How much of it has come out of the dark: 0 unseen, 1 plain to see.</summary>
        public float Emerged { get; set; } = 1f;

        /// <summary>The picture an object wears, if it wears one.</summary>
        public static WorldArtSkin Of(GameObject host)
        {
            Transform art = host ? host.transform.Find(WorldArt.ChildName) : null;
            return art && art.TryGetComponent<WorldArtSkin>(out var skin) ? skin : null;
        }

        /// <summary>How far the picture reaches forward from where it stands, in world units, without the empty edge around it.</summary>
        public float Front => frames.Length == 0 ? 0f : frames[0].bounds.max.x - 3f / WorldArt.PixelsPerUnit;

        /// <summary>How wide the standing picture is, in world units.</summary>
        public float Width => frames.Length == 0 || !Picture ? 0f : frames[0].bounds.size.x * Mathf.Abs(Picture.transform.lossyScale.x);

        /// <summary>An animal turns to somebody kind; it nestles up to each stroke or bends down for each bite.</summary>
        public static void Enjoy(GameObject host, float towards, float wait, float seconds, bool eats)
        {
            if (Of(host) is not { } skin) return;
            skin.Picture.flipX = towards < host.transform.position.x;
            skin.lovedFrom = Time.time + wait;
            skin.lovedUntil = skin.lovedFrom + seconds;
            skin.eats = eats;
        }

        /// <summary>It stands still for somebody kind.</summary>
        public bool Loved => Time.time < lovedUntil;

        /// <summary>Shows for a moment that the object was struck: it reels back with its own face of pain.</summary>
        public static void Strike(GameObject host)
        {
            if (Of(host) is not { hurt: not null } skin) return;
            skin.hurtUntil = Time.time + HurtSeconds;
            Sounds.SoundDeeds.Struck(skin.Id, host.transform.position);
        }

        /// <summary>Shows the object roaring, winding up or striking for a while, facing where the blow goes.</summary>
        public static void Perform(GameObject host, WorldAct what, float seconds, float? towards = null)
        {
            if (Of(host) is not { } skin || !skin.PictureOf(what)) return;
            if (towards is { } x && Mathf.Abs(x - host.transform.position.x) > .05f) skin.Picture.flipX = x < host.transform.position.x;
            if (skin.Acting != what)
            {
                WorldGlow.On(skin.Picture, skin.Id + "_" + what.ToString().ToLowerInvariant());
                Sounds.SoundDeeds.Acts(skin.Id, what, host.transform.position);
            }
            skin.act = what;
            skin.actUntil = Time.time + seconds;
        }

        private Sprite PictureOf(WorldAct what) =>
            what switch { WorldAct.Roar => roar, WorldAct.Ready => ready, WorldAct.Strike => strike, _ => null };

        public void Wear(SpriteRenderer owner, string id, int order, float opacity)
        {
            if (!Picture) Picture = GetComponent<SpriteRenderer>();
            bool changed = Id != id;
            Id = id;
            host = owner;
            alpha = opacity;
            if (changed)
            {
                frames = WorldArt.Frames(id);
                walk = WorldArt.Has(id + WalkSuffix) ? WorldArt.Frames(id + WalkSuffix) : System.Array.Empty<Sprite>();
                back = WorldArt.Has(id + BackSuffix) ? WorldArt.Frames(id + BackSuffix) : System.Array.Empty<Sprite>();
                sit = WorldArt.Has(id + SitSuffix) ? WorldArt.Frames(id + SitSuffix) : System.Array.Empty<Sprite>();
                walker = back.Length > 0 && owner ? owner.GetComponent<Player.PlayerController>() : null;
                seated = Seated;
                Away = !seated && back.Length > 0 && Faces();               // changing heroes on the way up does not turn anybody round
                speed = 0f;
                Frame = 0;
                Picture.drawMode = SpriteDrawMode.Simple;
                Picture.sprite = frames.Length > 0 ? frames[0] : WorldArt.Get(id);
                phase = Mathf.Repeat(GetInstanceID() * .37f, 1f);
                last = transform.position;
                Turns = frames.Length > 1;
                hurt = WorldArt.Get(id + "_hurt");
                down = WorldArt.Get(id + "_down");
                roar = WorldArt.Get(id + "_roar");
                ready = WorldArt.Get(id + "_ready");
                strike = WorldArt.Get(id + "_strike");
                hurtUntil = actUntil = 0f;
                act = WorldAct.None;
            }
            bool moved = Picture.sortingOrder != order;
            Picture.sortingOrder = order;
            Picture.spriteSortPoint = SpriteSortPoint.Pivot;
            if (host)
            {
                rest = host.color;
                host.forceRenderingOff = true;
                Picture.sortingLayerID = host.sortingLayerID;
            }
            if (changed || moved)
            {
                shade = WorldShade.Under(Picture, id);
                Light();
                WorldWeather.Touch(Picture, id);
                WorldBody.On(gameObject, id, Picture.sprite ? Picture.sprite.bounds.size.x : 0f, this);
            }
            Match();
        }

        /// <summary>Puts another picture of the same thing in its place, such as the building with a hole in its roof.</summary>
        public void Change(string id)
        {
            if (Id != id && WorldArt.Has(id)) Wear(host, id, Picture.sortingOrder, alpha);
        }

        /// <summary>Takes the object's present colour as its normal one, so it is not shown as a tint.</summary>
        public void Settle()
        {
            if (host) rest = host.color;
            Match();
        }

        private void LateUpdate()
        {
            Match();
            if (frames.Length < 2 || Time.deltaTime <= 0f) return;
            Vector3 delta = transform.position - last;
            last = transform.position;
            bool working = Arms && Arms.Busy && (!Hurting || Arms.Daring) && !(Fallen && down) && Acting == WorldAct.None;
            if (Arms) Arms.Show(working);
            if (working) return;
            if (Fallen && down)
            {
                Picture.sprite = down;
                return;
            }
            if (Acting != WorldAct.None)
            {
                Picture.sprite = PictureOf(act); // a blow is seen through, even when the boss is struck in the middle of it
                return;
            }
            if (act != WorldAct.None)
            {
                act = WorldAct.None;
                Light();
            }
            // Somebody who comes almost straight up or down does not turn left and right all the time.
            if (Turns && !Loved && Mathf.Abs(delta.x) > .0005f && Mathf.Abs(delta.x) > .15f * Mathf.Abs(delta.y)) Picture.flipX = delta.x < 0f;
            Sit(Seated);
            Turn(!seated && back.Length > 0 && Faces());
            if (Hurting && hurt)
            {
                Picture.sprite = hurt;
                return;
            }
            if (seated)
            {
                float breath = Mathf.Repeat(Time.time, BreathSeconds);
                Picture.sprite = sit[breath >= BlinksAt && breath < BlinksAt + BlinkSeconds ? 2 : breath < BreathSeconds * .5f ? 0 : 1];
                standingFor = BreathSeconds;                                 // on the feet again they stand and do not step out
                return;
            }
            if (frames.Length is WalkFrames or CreatureFrames)
            {
                bool person = frames.Length == WalkFrames;
                // Physics moves the hero on some frames only; do not drop back to standing between them.
                standingFor = delta.sqrMagnitude > 1e-8f ? 0f : standingFor + Time.deltaTime;
                bool standing = standingFor > .08f;
                if (walk.Length > 0 && (person || !standing))
                {
                    Walk(delta.magnitude / Time.deltaTime, standing);
                    return;
                }
                if (walk.Length > 0)
                {
                    speed = 0f;
                    stride = StepsOut;
                }
                stride += delta.magnitude * StepsPerUnit;
                if (person) Frame = standing ? 0 : 1 + (int)stride % 2;
                else Frame = standing ? (int)(Time.time * BreathFps + phase * 2f) % 2 : 2 + (int)(stride * .8f) % 2;
            }
            else
            {
                Frame = (int)(Time.time * IdleFps + phase * frames.Length) % frames.Length;
            }
            Picture.sprite = frames[Frame];
        }

        // Straight up is away from us. Up and to a side at once still shows the side, where the face is.
        private bool Faces() => walker && walker.CanMove ? walker.FacingDir.y > Mathf.Abs(walker.FacingDir.x) + .1f : Away;

        private void Turn(bool away)
        {
            if (Away == away) return;
            Away = away;
            Light();
        }

        private void Sit(bool down)
        {
            if (seated == down) return;
            seated = down;
            Light();
        }

        // Seen from behind, a staff is on the other side, and so is its light.
        private void Light() => WorldGlow.On(Picture, seated ? Id + SitSuffix + "-0" : Away ? Id + BackSuffix + "-0" : Id);

        // The legs keep their own even time, so a frame in which physics moved the hero less does not make them stumble.
        private void Walk(float now, bool standing)
        {
            if (standing)
            {
                Frame = 0;
                stride = StepsOut;
                speed = 0f;
                Picture.sprite = Away ? back[0] : frames[0];
                return;
            }
            now = Mathf.Min(now, TopSpeed);
            speed = speed <= 0f ? now : Mathf.Lerp(speed, now, 1f - Mathf.Exp(-12f * Time.deltaTime));
            stride = Mathf.Repeat(stride + walk.Length * Rounds * Mathf.Sqrt(speed) * Time.deltaTime, walk.Length);
            Frame = 1 + Mathf.Min((int)stride, walk.Length - 1);
            Picture.sprite = Away ? back[Frame] : walk[Frame - 1];
        }

        /// <summary>A step on the way to work, by the clock.</summary>
        internal Sprite Stepping(float seconds, float stepSeconds) =>
            walk.Length > 0 ? walk[(int)(seconds / stepSeconds * walk.Length * .5f) % walk.Length]
            : frames[Mathf.Min(frames.Length - 1, 1 + (int)(seconds / stepSeconds) % 2)];

        private void Match()
        {
            if (!Picture) return;
            Color tint = Color.white;
            if (host)
            {
                Picture.enabled = Shown && host.enabled;
                Color now = host.color;
                // Hurt flashes, damaged buildings and similar tints still show; the plain colour does not.
                if (!Same(now, rest)) tint = new Color(now.r, now.g, now.b, 1f);
            }
            // Residents fade in and out at the edge of town through their own colour's alpha.
            tint.a = alpha * (host && rest.a > .01f ? Mathf.Clamp01(host.color.a / rest.a) : 1f);
            if (Hurting && hurt) tint *= Color.Lerp(new Color(1f, .5f, .46f), Color.white, 1f - (hurtUntil - Time.time) / HurtSeconds);
            if (Emerged < 1f)
            {
                tint *= Color.Lerp(new Color(.18f, .06f, .32f), Color.white, Emerged * 2f - 1f);
                tint.a *= Mathf.Clamp01(Emerged * 2f);
            }
            Picture.color = tint;
            Bend();
            if (shade) shade.enabled = Picture.enabled && tint.a > .5f && !Fallen;
        }

        // Down to the food three times, or up and down under the hand. The feet stay where they are.
        private void Bend()
        {
            if (!Loved && !bent) return;
            float age = Time.time - lovedFrom, tall = 1f;
            bent = Loved;
            if (bent && age >= 0f) tall = eats ? Mathf.Repeat(age, .32f) < .2f ? .86f : .95f : Mathf.Repeat(age, .34f) < .17f ? .94f : 1.02f;
            Vector3 size = transform.parent.lossyScale;
            transform.localScale = new Vector3(One(size.x) * (1f + (1f - tall) * .5f), One(size.y) * tall, 1f);

            static float One(float scale) => Mathf.Abs(scale) < 1e-4f ? 1f : 1f / scale;
        }

        private static bool Same(Color a, Color b) =>
            Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) < .01f;
    }
}
