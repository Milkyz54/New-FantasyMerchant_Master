using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>Keeps a picture in step with the object it stands for: hidden, turned, tinted and walking when that is.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class WorldArtSkin : MonoBehaviour
    {
        private const int WalkFrames = 3;      // people: stand, step, step
        private const int CreatureFrames = 4;  // animals and monsters: breathe, breathe, step, step
        private const float HurtSeconds = .32f;
        private const float StepsPerUnit = 4f;
        private const float IdleFps = 2.5f;
        private const float BreathFps = 1.5f;

        private SpriteRenderer host;
        private SpriteRenderer shade;
        private Sprite[] frames = System.Array.Empty<Sprite>();
        private Color rest;
        private float alpha = 1f;
        private float phase;
        private float stride;
        private float standingFor;
        private Vector3 last;
        private float hurtUntil;
        private Sprite hurt, down;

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

        /// <summary>The picture an object wears, if it wears one.</summary>
        public static WorldArtSkin Of(GameObject host)
        {
            Transform art = host ? host.transform.Find(WorldArt.ChildName) : null;
            return art && art.TryGetComponent<WorldArtSkin>(out var skin) ? skin : null;
        }

        /// <summary>Shows for a moment that the object was struck: it reels back with its own face of pain.</summary>
        public static void Strike(GameObject host)
        {
            if (Of(host) is { hurt: not null } skin) skin.hurtUntil = Time.time + HurtSeconds;
        }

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
                Frame = 0;
                Picture.drawMode = SpriteDrawMode.Simple;
                Picture.sprite = frames.Length > 0 ? frames[0] : WorldArt.Get(id);
                phase = Mathf.Repeat(GetInstanceID() * .37f, 1f);
                last = transform.position;
                Turns = frames.Length > 1;
                hurt = WorldArt.Get(id + "_hurt");
                down = WorldArt.Get(id + "_down");
                hurtUntil = 0f;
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
                WorldGlow.On(Picture, id);
                WorldWeather.Touch(Picture, id);
            }
            Match();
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
            if (Fallen && down)
            {
                Picture.sprite = down;
                return;
            }
            if (Turns && Mathf.Abs(delta.x) > .0005f) Picture.flipX = delta.x < 0f;
            if (Hurting && hurt)
            {
                Picture.sprite = hurt;
                return;
            }
            if (frames.Length is WalkFrames or CreatureFrames)
            {
                bool person = frames.Length == WalkFrames;
                // Physics moves the hero on some frames only; do not drop back to standing between them.
                standingFor = delta.sqrMagnitude > 1e-8f ? 0f : standingFor + Time.deltaTime;
                stride += delta.magnitude * StepsPerUnit;
                bool standing = standingFor > .08f;
                if (person) Frame = standing ? 0 : 1 + (int)stride % 2;
                else Frame = standing ? (int)(Time.time * BreathFps + phase * 2f) % 2 : 2 + (int)(stride * .8f) % 2;
            }
            else
            {
                Frame = (int)(Time.time * IdleFps + phase * frames.Length) % frames.Length;
            }
            Picture.sprite = frames[Frame];
        }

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
            Picture.color = tint;
            if (shade) shade.enabled = Picture.enabled && tint.a > .5f && !Fallen;
        }

        private static bool Same(Color a, Color b) =>
            Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) < .01f;
    }
}
