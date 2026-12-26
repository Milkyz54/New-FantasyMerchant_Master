using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// Somebody fishing, to be seen from the throw to the fish in their hands (owner 2026-12-26: look over the fishing and its pose). The rod goes back
    /// and whips forward, the float flies out on its line and lies on the water, goes under when something bites and comes in with the catch. Only to
    /// be seen: whether there is a bite and what is caught is told by Fishing/FishingLakePlaySession.cs. The arms are moved by <see cref="WorldArms"/>;
    /// the pictures come from Doc/Dev/PixelArt/chores.py (make_tackle).
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(100)]                                    // the end of the rod is known once the hero's picture has been put in its place
    public sealed class WorldAngling : MonoBehaviour
    {
        /// <summary>Seconds from the throw until the float lies on the water, until a lost fish is gone and the rod at rest, and until a catch is in the hands.</summary>
        public const float InWater = .8f, Gone = .8f, Hauled = .5f;

        private const float LetsGo = .35f, Forward = .4f, FishJump = .7f, SplashSeconds = .45f, RingSeconds = .9f, Bob = 7f;

        private enum Does { Throw, Wait, Fight, Lose, Haul }

        // Until when, and where the rod points by then: 0 is ahead, -90 up.
        private static readonly Vector2[] Throwing = { new(.22f, -131f), new(.28f, -135f), new(Forward, -6f), new(.64f, Rest) };
        private static readonly Vector2[] Losing = { new(.13f, -66f), new(.36f, -10f), new(.6f, Rest) };
        private static readonly Vector2[] Hauling = { new(.08f, -8f), new(.4f, -102f), new(Hauled, -96f) };
        private const float Rest = -28f;

        // The end of the rod in its three pictures, straight, bent and bent hard, counted in pixels from the top left.
        private static readonly Vector2[] Tips = { new(33f, 10.5f), new(37.8f, 15.5f), new(42f, 19.5f) };

        private static WorldAngling now;

        private readonly List<Vector3> corners = new();
        private readonly List<Color32> shades = new();
        private readonly List<int> faces = new();
        private readonly List<(SpriteRenderer art, Sprite[] frames, float since, float seconds)> rings = new();
        private GameObject angler;
        private WorldArms arms;
        private SpriteRenderer lure, fish;
        private Mesh line;
        private Does does;
        private Vector2 water, thrown, prey;
        private float since, side, ringAt;
        private int bend;
        private bool splashed, fine;
        private string caught;

        /// <summary>True while a line is out.</summary>
        public static bool Out => now;

        /// <summary>Where the float lies or will lie.</summary>
        public static Vector2 At => now ? now.water : default;

        private float Age => Time.time - since;

        /// <summary>Throws the line out to a spot in the water. False when this figure cannot be seen doing it.</summary>
        public static bool Cast(GameObject angler, string rodId, Vector2 water)
        {
            Stop();
            if (WorldArms.Angle(angler, rodId, water) is not { } arms) return false;
            now = new GameObject("WorldAngling").AddComponent<WorldAngling>();
            now.Begin(angler, arms, water);
            Sounds.SoundDeeds.Fishes("cast", angler.transform.position, LetsGo - .08f);
            return true;
        }

        /// <summary>Something pulls at the line.</summary>
        public static void Bite()
        {
            Turn(Does.Fight);
            if (now) Sounds.SoundDeeds.Fishes("bite", now.water);
        }

        /// <summary>It gets away with a leap; the float stays in the water.</summary>
        public static void Lose()
        {
            Turn(Does.Lose);
            if (!now) return;
            now.Ring("splash", now.water, SplashSeconds);
            Sounds.SoundDeeds.Fishes("lost", now.water);
            Sounds.SoundDeeds.Fishes("splash", now.water, FishJump);
        }

        /// <summary>The catch flies into the hands and is held up high.</summary>
        public static void Haul(string itemId, bool fine)
        {
            if (!now) return;
            (now.caught, now.fine) = (itemId, fine);
            Turn(Does.Haul);
            Sounds.SoundDeeds.Fishes("splash", now.water, .06f);
        }

        /// <summary>The rod is put away.</summary>
        public static void Stop()
        {
            if (!now) return;
            if (now.arms) now.arms.LetGo();
            Destroy(now.gameObject);
            now = null;
        }

        private static void Turn(Does to)
        {
            if (!now) return;
            (now.does, now.since, now.splashed, now.ringAt) = (to, Time.time, false, 0f);
        }

        private void Begin(GameObject who, WorldArms with, Vector2 at)
        {
            (angler, arms, water, since) = (who, with, at, Time.time);
            side = arms.Side;
            lure = Part("Float", "bob_air", 2);
            fish = Part("Fish", "leapfish", 2);
            fish.enabled = false;
            var thread = new GameObject("Line");
            thread.transform.SetParent(transform, false);
            line = new Mesh { name = "FishingLine" };
            line.MarkDynamic();
            thread.AddComponent<MeshFilter>().sharedMesh = line;
            var drawn = thread.AddComponent<MeshRenderer>();
            drawn.sharedMaterial = lure.sharedMaterial;
            drawn.sortingOrder = WorldArt.Standing + 1;
            var plain = new MaterialPropertyBlock();
            plain.SetTexture("_MainTex", Texture2D.whiteTexture);
            drawn.SetPropertyBlock(plain);
        }

        private SpriteRenderer Part(string name, string id, int above)
        {
            var part = new GameObject(name).AddComponent<SpriteRenderer>();
            part.transform.SetParent(transform, false);
            part.sprite = WorldArt.Get(id);
            part.sortingOrder = WorldArt.Standing + above;
            return part;
        }

        private void OnDestroy()
        {
            if (line) Destroy(line);
            if (now == this) now = null;
        }

        // Where the rod points at this moment; the hero's picture follows in LateUpdate, and after it the line.
        private void Update()
        {
            if (!angler || !arms || !arms.Busy)
            {
                Stop();
                return;
            }
            float t = Age;
            switch (does)
            {
                case Does.Throw:
                    arms.Point(Along(Throwing, -45f, t), t >= Forward, bend = 0);
                    if (t < InWater) break;
                    Turn(Does.Wait);
                    Ring("w_splash", water, SplashSeconds);
                    Sounds.SoundDeeds.Fishes("plop", water);
                    break;
                case Does.Wait:
                    arms.Point(Rest + 1.5f * Mathf.Sin(t * 1.6f), true, bend = 0);
                    break;
                case Does.Fight:
                    Sounds.SoundDeeds.Reels(water);
                    arms.Point(-17f + 2.4f * Mathf.Sin(t * 23f), true, bend = Mathf.Sin(t * 7f) > .2f ? 2 : 1);
                    break;
                case Does.Lose:
                    arms.Point(Along(Losing, -17f, t), t >= Losing[1].x, bend = 0);
                    if (t >= Gone) Turn(Does.Wait);
                    break;
                default:
                    arms.Point(Along(Hauling, -17f, t), false, bend = t < .3f ? 2 : t < .4f ? 1 : 0);
                    if (t >= Hauled) HoldUp();
                    break;
            }
        }

        private void HoldUp()
        {
            Vector2 top = arms.Overhead;
            WorldArms.Work(angler, WorldToil.Catch, "i_" + caught, water);
            if (fine) Sounds.SoundHost.Piece("found");
            if (fine)
                for (int i = 0; i < 9; i++)
                {
                    float turn = (i * 40f + 20f) * Mathf.Deg2Rad;
                    Vector2 way = new(Mathf.Cos(turn), Mathf.Sin(turn));
                    WorldBit.Fly("w_star-" + i % 3, top + new Vector2(0f, .45f) + way * .3f, top + new Vector2(0f, .4f) + way * (.75f + i % 3 * .15f), .45f + i % 3 * .12f, .12f);
                }
            Stop();
        }

        private void LateUpdate()
        {
            if (now != this || !arms) return;
            float t = Age, px = WorldArt.PixelsPerUnit;
            Vector2 tip = arms.OnRod(Tips[bend]), end;
            float slack = 0f;
            fish.enabled = false;
            switch (does)
            {
                case Does.Throw when t < LetsGo:
                    end = thrown = tip + Vector2.down * (5f / px);
                    Show("bob_air", end);
                    break;
                case Does.Throw:
                    float far = Mathf.InverseLerp(LetsGo, InWater, t);
                    end = Vector2.Lerp(thrown, water + Vector2.up * (Bob / px), far) + Vector2.up * (4f * far * (1f - far) * .9f);
                    slack = .25f * Mathf.Sin(far * Mathf.PI);
                    Show("bob_air", end);
                    break;
                case Does.Fight:
                    float tug = Mathf.Abs(Mathf.Sin(t * 7f)) * 2f;
                    Show("bob-1", water + new Vector2(Mathf.Round(Mathf.Sin(t * 5f) * 2f), -Mathf.Round(tug)) / px);
                    end = (Vector2)lure.transform.position + Vector2.up * (4f / px);
                    Ripple(.5f);
                    if (tug > 1.9f) Splash("w_splash");
                    else splashed = false;
                    break;
                case Does.Haul:
                    lure.enabled = false;
                    float up = Mathf.Clamp01((t - .06f) / (Hauled - .06f));
                    prey = Vector2.Lerp(water, arms.Overhead, up * up * (3f - 2f * up)) + Vector2.up * (4f * up * (1f - up) * .7f);
                    fish.enabled = true;
                    fish.sprite = WorldArt.Get("i_" + caught);
                    fish.flipX = side < 0f;
                    fish.transform.SetPositionAndRotation(prey, Quaternion.Euler(0f, 0f, side * Mathf.Lerp(75f, 0f, up)));
                    end = prey + Vector2.up * (12f / px);
                    Splash("splash");
                    break;
                default:
                    float hop = does == Does.Lose ? Mathf.Max(0f, Mathf.Sin(Mathf.Min(t / .3f, 1f) * Mathf.PI)) * 6f : 0f;
                    Show("bob-0", water + Vector2.up * ((hop > 0f ? Mathf.Round(hop) : Mathf.Round(Mathf.Sin(t * 2.3f))) / px));
                    end = (Vector2)lure.transform.position + Vector2.up * (Bob / px);
                    slack = .3f;
                    Ripple(1.7f);
                    if (does == Does.Lose) Flee(t);
                    break;
            }
            for (int i = rings.Count - 1; i >= 0; i--)
            {
                var (art, frames, from, seconds) = rings[i];
                int frame = (int)((Time.time - from) / seconds * frames.Length);
                if (frame < frames.Length) art.sprite = frames[frame];
                else
                {
                    Destroy(art.gameObject);
                    rings.RemoveAt(i);
                }
            }
            Draw(tip, end, slack);
        }

        private void Show(string id, Vector2 at)
        {
            lure.enabled = true;
            lure.sprite = WorldArt.Get(id);
            lure.transform.position = at;
        }

        // A bow away from the float, and back into the water.
        private void Flee(float t)
        {
            float u = t / FishJump, x = side * 1.2f;
            if (u >= 1f)
            {
                Splash("splash", water + Vector2.right * x);
                return;
            }
            fish.enabled = true;
            fish.sprite = WorldArt.Get("leapfish");
            fish.flipX = side < 0f;
            float slope = Mathf.Atan2(4f * (1f - 2f * u), x * side) * Mathf.Rad2Deg;
            fish.transform.SetPositionAndRotation(water + new Vector2(x * u, 4f * u * (1f - u)), Quaternion.Euler(0f, 0f, Mathf.Round(side * slope / 15f) * 15f));
        }

        private void Splash(string id, Vector2? at = null)
        {
            if (splashed) return;
            splashed = true;
            Ring(id, at ?? water, SplashSeconds);
        }

        private void Ripple(float every)
        {
            if (Age < ringAt) return;
            ringAt = Age + every;
            Ring("ripple", water, RingSeconds);
        }

        private void Ring(string id, Vector2 at, float seconds)
        {
            Sprite[] frames = WorldArt.Frames(id);
            if (frames.Length == 0) return;
            SpriteRenderer ring = Part("Ring", id + "-0", 0);
            ring.sortingOrder = WorldArt.Flat;
            ring.transform.position = at;
            rings.Add((ring, frames, Time.time, seconds));
        }

        /// <summary>The line in dots of the drawing, one after the other, hanging through when nobody pulls at it.</summary>
        private void Draw(Vector2 from, Vector2 to, float slack)
        {
            corners.Clear();
            shades.Clear();
            faces.Clear();
            float px = WorldArt.PixelsPerUnit, dot = 1f / px;
            Vector2 middle = (from + to) * .5f + Vector2.down * slack;
            int steps = Mathf.Max(1, Mathf.CeilToInt(Mathf.Max(Mathf.Abs(to.x - from.x), Mathf.Abs(to.y - from.y) + 2f * slack) * px));
            Vector2Int last = new(int.MinValue, int.MinValue);
            for (int i = 0; i <= steps; i++)
            {
                float t = (float)i / steps;
                Vector2 at = Vector2.Lerp(Vector2.Lerp(from, middle, t), Vector2.Lerp(middle, to, t), t);
                Vector2Int cell = new(Mathf.FloorToInt(at.x * px), Mathf.FloorToInt(at.y * px));
                if (cell == last) continue;
                last = cell;
                int first = corners.Count;
                for (int k = 0; k < 4; k++)
                {
                    corners.Add(new Vector3((cell.x + k % 2) * dot, (cell.y + k / 2) * dot));
                    shades.Add(new Color32(238, 244, 248, 205));
                }
                faces.Add(first); faces.Add(first + 2); faces.Add(first + 1);
                faces.Add(first + 1); faces.Add(first + 2); faces.Add(first + 3);
            }
            line.Clear();
            line.SetVertices(corners);
            line.SetColors(shades);
            line.SetTriangles(faces, 0);
        }

        private static float Along(Vector2[] way, float from, float t)
        {
            float since = 0f;
            foreach (Vector2 stop in way)
            {
                if (t < stop.x)
                {
                    float k = (t - since) / (stop.x - since);
                    return Mathf.Lerp(from, stop.y, k * k * (3f - 2f * k));
                }
                (since, from) = (stop.x, stop.y);
            }
            return from;
        }
    }
}
