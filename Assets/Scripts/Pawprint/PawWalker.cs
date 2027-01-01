using System;
using System.Collections.Generic;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// Whoever is walked about with while the clock stands still: the hero's shadow in the shape of a cat, or, in a dream, the hero. It costs no strength, and
    /// one cannot fall. It walks where the cats walk; to a roof and down again it jumps by itself.
    /// </summary>
    [DefaultExecutionOrder(507)]
    public sealed class PawWalker : MonoBehaviour
    {
        /// <summary>A place that glows: E there does something, or holding E for a second does.</summary>
        public sealed class Spot
        {
            public Vector2 At;
            public string Label;
            public float Reach = 1.5f, Hold;
            public Func<bool> Open;
            public Action Use;
            public SpriteRenderer Glow;
        }

        private const float CatPace = 6.2f, HeroPace = 5f, JumpFor = .55f;

        public static PawWalker Live { get; private set; }

        public Vector2 At { get; private set; }
        public bool Dreams { get; private set; }
        public bool Leaves { get; private set; }
        /// <summary>Somebody talks, or a jump is on its way: the feet wait.</summary>
        public bool Waits { get; set; }
        /// <summary>What else may stand in the way, as boxes in a dream do. Gets the place before and the wished one and gives back where one comes to.</summary>
        public Func<Vector2, Vector2, Vector2> Meets { get; set; }

        private readonly List<Spot> spots = new();
        private SpriteRenderer picture;
        private Sprite[] side, back, front, jump;
        private Vector2 way;
        private float beat, still, held, air = -1f;
        private Vector2 from, to;
        private Action landed;
        private int opened;
        private Spot near;

        public Spot Near => near;
        public IReadOnlyList<Spot> Spots => spots;

        public static PawWalker Begin(Vector2 at, bool dreams)
        {
            End();
            var one = new GameObject(dreams ? "Dreamer" : "ShadowOfACat").AddComponent<PawWalker>();
            one.transform.SetParent(PawHarbor.Live.transform, false);
            (Live, one.At, one.Dreams, one.opened) = (one, at, dreams, Time.frameCount);
            if (dreams)
            {
                var hero = PlayerStats.Instance;
                var skin = hero ? WorldArtSkin.Of(hero.gameObject) : null;
                string id = skin ? skin.Id : "hero";
                (one.front, one.back, one.side) = (WorldArt.Frames(id + "_walk"), WorldArt.Frames(id + "_back"), WorldArt.Frames(id + "_side"));
                if (one.front.Length == 0) one.front = new[] { WorldArt.Get(id) };
                if (one.side.Length == 0) one.side = one.front;
                if (one.back.Length == 0) one.back = one.front;
                one.jump = one.front;
            }
            else (one.front, one.back, one.side, one.jump) = (PawArt.Frames("pc_shadow"), PawArt.Frames("pc_shadow_back"), PawArt.Frames("pc_shadow_side"), PawArt.Frames("pc_shadow_jump"));
            one.picture = PawArt.Put(one.transform.parent, "Walker", one.front.Length > 0 ? one.front[0] : null, at, WorldArt.Standing + 1);
            one.picture.transform.SetParent(one.transform, true);
            MenuPause.Hold();
            PawHarbor.Live.Eye.Whom = one.picture.transform;
            PawHarbor.Live.Eye.Snap();
            return one;
        }

        public static void End()
        {
            if (!Live) return;
            var one = Live;
            Live = null;
            MenuPause.Release();
            if (PawHarbor.Live)
            {
                PawHarbor.Live.Eye.Whom = null;
                PawHarbor.Live.Hud.Prompt(null);
            }
            Destroy(one.gameObject);
        }

        private void OnDestroy()
        {
            if (Live != this) return;
            Live = null;
            MenuPause.Release();
        }

        /// <summary>At once to another place, for a room of the dream.</summary>
        public void Bring(Vector2 at)
        {
            At = at;
            picture.transform.localPosition = at;
            PawHarbor.Live.Eye.Snap();
        }

        public Spot Put(Vector2 at, string label, Action use, float hold = 0f, float reach = 1.5f, Func<bool> open = null, bool glows = true)
        {
            var spot = new Spot { At = at, Label = label, Use = use, Hold = hold, Reach = reach, Open = open };
            if (glows)
            {
                spot.Glow = PawArt.Put(transform, "Glow", PawArt.Get("pp_spark"), at, WorldMood.Order + 6);
            }
            spots.Add(spot);
            return spot;
        }

        public void Remove(Spot spot)
        {
            if (spot == null) return;
            if (spot.Glow) Destroy(spot.Glow.gameObject);
            spots.Remove(spot);
            if (near == spot) near = null;
        }

        /// <summary>Up to a roof or down from it. Nobody misses.</summary>
        public void Jump(Vector2 there, Action then)
        {
            (from, to, air, landed) = (At, there, 0f, then);
            SoundHost.Noise("paw_jump", .6f);
        }

        /// <summary>E, for the tests as well.</summary>
        public void Press()
        {
            if (near == null || Waits || air >= 0f) return;
            var spot = near;
            held = 0f;
            spot.Use();
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .05f);
            beat += dt;
            bool talks = PearlTalkOpen;
            if (air >= 0f) Fly(dt);
            else if (!Waits && !talks) Walk(dt, new Vector2(ShortcutKeys.Axis("Horizontal", KeyCode.A, KeyCode.D, "left", "right"), ShortcutKeys.Axis("Vertical", KeyCode.S, KeyCode.W, "down", "up")));
            else way = Vector2.zero;
            Paint();
            Glow();
            Near_(talks || Waits || air >= 0f);
            if (talks || Waits || air >= 0f) return;
            if (Input.GetKeyDown(KeyCode.Escape) && Time.frameCount > opened + 1) Leaves = true;
        }

        private static bool PearlTalkOpen => Pearlmere.PearlTalk.IsOpen || Pearlmere.PearlStage.IsOpen || Pearlmere.PearlPanel.IsOpen || ErrorModalController.IsVisible;

        /// <summary>For the tests: a step into this direction.</summary>
        public void Walk(float dt, Vector2 wish)
        {
            way = Vector2.ClampMagnitude(wish, 1f);
            if (way.sqrMagnitude < .01f)
            {
                way = Vector2.zero;
                if ((still += dt) > 30f && !Dreams)
                {
                    still = 0f;
                    SoundHost.Noise("paw_guide", .7f);
                    PawHarbor.Live.Hud.Sound(PawWords.MeowAbove);
                }
                return;
            }
            still = 0f;
            Vector2 step = way * ((Dreams ? HeroPace : CatPace) * dt), next = At;
            // Along the edge rather than not at all.
            if (Free(next + new Vector2(step.x, 0f))) next.x += step.x;
            if (Free(next + new Vector2(0f, step.y))) next.y += step.y;
            At = Meets?.Invoke(At, next) ?? next;
            picture.transform.localPosition = At;
        }

        private static bool Free(Vector2 at) => PawLand.Own.Open(at, .3f);

        private void Fly(float dt)
        {
            air += dt / JumpFor;
            float k = Mathf.Clamp01(air);
            At = Vector2.Lerp(from, to, k);
            picture.transform.localPosition = At + Vector2.up * (Mathf.Sin(k * Mathf.PI) * 1.6f);
            if (air < 1f) return;
            air = -1f;
            picture.transform.localPosition = At;
            var then = landed;
            landed = null;
            then?.Invoke();
        }

        private void Paint()
        {
            Sprite now;
            if (air >= 0f) now = Of(jump, air * jump.Length);
            else if (way.sqrMagnitude > .01f)
            {
                bool along = Mathf.Abs(way.x) > Mathf.Abs(way.y) * .8f;
                now = Of(along ? side : way.y > 0f ? back : front, beat * 9f);
            }
            else now = Of(front, 0f);
            if (air >= 0f) picture.flipX = to.x < from.x;
            else if (way.x != 0f) picture.flipX = way.x < 0f;
            if (now) picture.sprite = now;
        }

        private static Sprite Of(Sprite[] all, float beat) => all.Length > 0 ? all[(int)Mathf.Repeat(beat, all.Length) % all.Length] : null;

        private void Glow()
        {
            var frames = PawArt.Frames("pp_spark");
            foreach (var spot in spots)
            {
                if (!spot.Glow) continue;
                spot.Glow.enabled = spot.Open == null || spot.Open();
                if (frames.Length > 0) spot.Glow.sprite = frames[(int)(beat * 5f) % frames.Length];
                spot.Glow.transform.localPosition = spot.At + Vector2.up * (.35f + .1f * Mathf.Sin(beat * 2.4f));
            }
        }

        private void Near_(bool busy)
        {
            Spot closest = null;
            float best = float.MaxValue;
            if (!busy)
                foreach (var spot in spots)
                {
                    float far = (spot.At - At).magnitude;
                    if (far > spot.Reach || far >= best || spot.Open != null && !spot.Open()) continue;
                    (closest, best) = (spot, far);
                }
            if (closest != near) held = 0f;
            near = closest;
            var hud = PawHarbor.Live.Hud;
            if (near == null)
            {
                hud.Prompt(null);
                return;
            }
            hud.Prompt(near.Label, near.Hold > 0f ? held / near.Hold : 0f);
            if (near.Hold <= 0f)
            {
                if (ShortcutKeys.Down(KeyCode.E)) Press();
                return;
            }
            held = ShortcutKeys.Listening && Input.GetKey(ShortcutKeys.For(KeyCode.E)) ? held + Mathf.Min(Time.unscaledDeltaTime, .05f) : 0f;
            if (held >= near.Hold) Press();
        }
    }

    /// <summary>The two walks in a borrowed shadow. Whoever gives it back early goes on from the last place next time.</summary>
    public static class PawWalk
    {
        public const string First = "A", Second = "B";

        private static PawHarbor Town => PawHarbor.Live;

        public static System.Collections.IEnumerator Go(string which, string from, Action<bool> done)
        {
            var log = PawHarbor.Log;
            int at = from != null && from.StartsWith(which, StringComparison.Ordinal) && int.TryParse(from.Substring(1), out int known) ? known : 1;
            var hero = PlayerStats.Instance;
            Vector2 feet = hero ? (Vector2)hero.transform.position + WorldBodies.HeroFeet : PawMap.Arrival;
            Vector2 start = at == 1 ? Beside(feet) : Beside(PlaceOf(which, at));
            var walker = PawWalker.Begin(start, false);
            SoundHost.Noise("paw_shadow", .7f);
            Town.Hud.Tell(PawWords.WalkFollow);
            yield return PawTale.Wait(.3f);
            bool whole = true;
            for (; at <= Last(which); at++)
            {
                log.at = which + at;
                bool passed = false;
                yield return which == First ? One(walker, at, () => passed = true) : Two(walker, at, () => passed = true);
                if (passed) continue;
                whole = false;
                break;
            }
            if (whole) log.at = "";
            bool dark = false;
            Town.Through(() =>
            {
                PawWalker.End();
                Town.Eye.Snap();
            }, () => dark = true);
            while (!dark) yield return null;
            done(whole);
        }

        public static int Last(string which) => which == First ? 5 : 4;

        /// <summary>Where the glow of each part is.</summary>
        public static Vector2 PlaceOf(string which, int at) => which == First
            ? at switch { 1 or 2 => PawMap.FishRack + new Vector2(-1.9f, -.6f), 3 => PawMap.Loft + new Vector2(3.6f, -.5f), 4 => PawMap.StampedDoor + new Vector2(-.4f, -.9f), _ => PawPeople.Place(PawPeople.Smudge, 1).At + new Vector2(1.4f, -.4f) }
            : at switch { 1 => PawMap.Stairs + new Vector2(-1.7f, 1.7f), 2 => PawMap.Yard + new Vector2(-1.6f, -.8f), 3 => PawMap.NinthBell + new Vector2(0f, -.7f), _ => PawMap.Steps };

        private static Vector2 Beside(Vector2 at)
        {
            for (int ring = 1; ring < 6; ring++)
                for (int i = 0; i < 12; i++)
                {
                    float turn = i * Mathf.PI / 6f;
                    Vector2 one = at + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * (ring * .7f);
                    if (PawGround.Open(one, .35f)) return one;
                }
            return at;
        }

        /// <summary>Waits until E is pressed at the glow. False when the shadow is given back before.</summary>
        private static System.Collections.IEnumerator Until(PawWalker walker, Vector2 at, string label, float hold, Action<bool> done, float reach = 1.5f)
        {
            bool used = false;
            var spot = walker.Put(at, label, () => used = true, hold, reach);
            while (!used && !walker.Leaves) yield return null;
            walker.Remove(spot);
            done(used);
        }

        private static System.Collections.IEnumerator Fly(PawWalker walker, Vector2 to)
        {
            bool there = false;
            walker.Jump(to, () => there = true);
            while (!there) yield return null;
        }

        private static string Hold => string.Format(PawWords.WalkHold, ShortcutKeys.Label("E"));

        private static System.Collections.IEnumerator One(PawWalker walker, int at, Action passed)
        {
            bool used = false;
            void Did(bool so) => used = so;
            var log = PawHarbor.Log;
            switch (at)
            {
                case 1:                                          // off the pier, into the street
                    Town.Hud.Sound(PawWords.WalkLeave, 5f);
                    passed();
                    break;
                case 2:                                          // behind the fish rack
                    yield return Until(walker, PlaceOf(First, 2), PawWords.Listen, 0f, Did);
                    if (!used) yield break;
                    yield return PawTale.Talk("walk_a2");
                    Town.Drops.Overhear(4);
                    passed();
                    break;
                case 3:                                          // up on the roof of the loft
                    yield return Until(walker, PlaceOf(First, 3), PawWords.WalkJump, 0f, Did);
                    if (!used) yield break;
                    walker.Waits = true;
                    Vector2 down = walker.At;
                    yield return Fly(walker, PawMap.LoftRoof);
                    yield return PawTale.Talk("walk_a3");
                    Town.Tale.Clue(PawClue.SmudgedNet);
                    yield return PawTale.Wait(1f);
                    yield return Fly(walker, down);
                    walker.Waits = false;
                    passed();
                    break;
                case 4:                                          // two prints beside each other
                    var own = PawArt.Put(walker.transform, "Own", PawArt.Get("pp_own"), PlaceOf(First, 4), WorldArt.Path);
                    var ink = PawArt.Put(walker.transform, "Ink", PawArt.Get("pp_ink"), PlaceOf(First, 4) + new Vector2(2.6f, 0f), WorldArt.Path);
                    yield return Until(walker, own.transform.localPosition, Hold, 1f, Did, 1.1f);
                    if (!used) yield break;
                    SoundHost.Noise("paw_purr", .8f);
                    Town.Hud.Sound(PawWords.Purrs);
                    yield return Until(walker, ink.transform.localPosition, Hold, 1f, Did, 1.1f);
                    if (!used) yield break;
                    Town.Hud.Sound(PawWords.Silent);
                    yield return PawTale.Wait(1.2f);
                    yield return PawTale.Talk("walk_a4");
                    Town.Tale.Clue(PawClue.SilentPrint);
                    passed();
                    break;
                default:                                         // back to the pier, with a dry shadow
                    Town.Hud.Tell(PawWords.WalkReturn);
                    yield return Until(walker, PlaceOf(First, 5), PawWords.WalkReturn, 0f, Did, 1.8f);
                    if (used) passed();
                    break;
            }
            if (log.at.Length == 0) log.at = First + at;
        }

        private static System.Collections.IEnumerator Two(PawWalker walker, int at, Action passed)
        {
            bool used = false;
            void Did(bool so) => used = so;
            switch (at)
            {
                case 1:                                          // one's own prints
                    Town.Hud.Sound(PawWords.WalkLeave, 5f);
                    yield return Until(walker, PlaceOf(Second, 1), PawWords.WalkLook, 0f, Did);
                    if (!used) yield break;
                    for (int i = 0; i < 5; i++) PawArt.Put(walker.transform, "Own", PawArt.Get("pp_own"), PlaceOf(Second, 1) + new Vector2(1.1f + i * .8f, i % 2 * .35f + (i == 3 ? .3f : 0f)), WorldArt.Path);
                    yield return PawTale.Talk("walk_b1");
                    passed();
                    break;
                case 2:                                          // seven rows in the sand
                    yield return Until(walker, PlaceOf(Second, 2), PawWords.WalkLook, 0f, Did, 2f);
                    if (!used) yield break;
                    Town.Eye.Look = PawMap.Yard;
                    yield return PawTale.Talk("walk_b2");
                    Town.Eye.Look = null;
                    passed();
                    break;
                case 3:                                          // the ninth post
                    yield return Until(walker, PlaceOf(Second, 3), PawWords.WalkLook, 0f, Did);
                    if (!used) yield break;
                    yield return PawTale.Talk("walk_b3");
                    Town.Tale.Clue(PawClue.OldMark);
                    passed();
                    break;
                default:                                         // three prints by the water
                    Vector2 here = PlaceOf(Second, 4);
                    var own = PawArt.Put(walker.transform, "Own", PawArt.Get("pp_own"), here + new Vector2(-1.4f, .5f), WorldArt.Path);
                    var ink = PawArt.Put(walker.transform, "Ink", PawArt.Get("pp_ink"), here + new Vector2(.8f, .7f), WorldArt.Path);
                    yield return Until(walker, own.transform.localPosition, Hold, 1f, Did, 1.2f);
                    if (!used) yield break;
                    SoundHost.Noise("paw_purr", .8f);
                    Town.Hud.Sound(PawWords.Purrs);
                    yield return Until(walker, ink.transform.localPosition, Hold, 1f, Did, 1.2f);
                    if (!used) yield break;
                    Town.Hud.Sound(PawWords.Silent);
                    yield return Until(walker, here + new Vector2(.6f, -.6f), PawWords.WalkLook, 0f, Did, 1.6f);
                    if (!used) yield break;
                    Town.Eye.Look = Vector2.Lerp(here, PawMap.Drowned, .6f);
                    SoundHost.Noise("paw_water", .7f);
                    yield return PawTale.Talk("walk_b4");
                    SoundHost.Noise("seat_lap", .9f);
                    yield return PawTale.Talk("walk_b4_note");
                    Town.Eye.Look = null;
                    passed();
                    break;
            }
        }
    }
}
