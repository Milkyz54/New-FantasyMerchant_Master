using System.Collections.Generic;
using FantasyMerchant.Environment;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Plumhollow
{
    /// <summary>
    /// The evening of the town: the lamps are lit one after the other from the west to the east, a dragon dances round the great lantern, lights of paper rise
    /// over the rock, and the stars come out. Only the hour decides; whoever comes late sees what is left of it.
    /// </summary>
    public sealed class PlumLife : MonoBehaviour
    {
        /// <summary>When the first lamp is lit in the west, how long it takes to the last one in the east, the dance, and the lights of paper.</summary>
        public const float LampsAt = 18.4f, LampsFor = 1.1f, DanceAt = 20f, DanceUntil = 21f, SkyAt = 21f, SkyUntil = 22.6f, KitesUntil = 18.6f;

        private const int Sky = WorldMood.Order - 20, Drums = 25;
        /// <summary>How far one drum of the dragon is from the next, and how fast it dances.</summary>
        private const float Apart = .5f, Pace = 3.1f;

        private PlumTown town;
        private Transform dragon;
        private readonly List<Part> parts = new();
        private readonly List<Light> lights = new();
        private readonly List<(SpriteRenderer Kite, LineRenderer Thread, Vector2 Hand)> kites = new();
        private readonly List<(SpriteRenderer Bank, Vector2 At)> haze = new();
        private readonly List<(SpriteRenderer Halo, SpriteRenderer Heart)> beyond = new();
        private readonly List<Vector2> pushed = new();
        private float dance, waits;

        /// <summary>A piece of the dragon, how far behind the pearl it comes, and whoever carries it.</summary>
        private sealed class Part
        {
            public SpriteRenderer Piece, Pole, Man;
            public float Behind;
            public Vector2 At;
            public Sprite[] Steps;
        }

        private sealed class Light
        {
            public SpriteRenderer Picture;
            public Vector2 From;
            public float Start, Pace, Sway;
        }

        public static PlumLife Build(PlumTown town)
        {
            var life = town.gameObject.AddComponent<PlumLife>();
            life.town = town;
            return life;
        }

        /// <summary>How far the lamp at a place is lit at this hour. By day all of them burn as faintly as everywhere else.</summary>
        public static float Lit(Vector2 at, float hour)
        {
            float dusk = Mathf.InverseLerp(17.4f, LampsAt, hour);
            if (hour < 6f || dusk <= 0f) return 1f;
            float when = LampsAt + LampsFor * Mathf.InverseLerp(-47f, 45f, at.x);
            return Mathf.Lerp(1f - dusk, 1f, Mathf.InverseLerp(when, when + .06f, hour));
        }

        private void Start()
        {
            WorldGlow.Kindled = at => Lit(at, SeaNow.Hour);
            foreach (var _ in town.Built.Afloat) pushed.Add(Vector2.zero);
            Dragon();
            Papers();
            Kites();
            Fog();
        }

        private void OnDestroy() => WorldGlow.Kindled = null;

        private void Update()
        {
            float hour = SeaNow.Hour, dt = PlumTown.Step;
            Heaven(hour);
            Floats(dt);
            Dance(hour, dt);
            Rise(hour);
            Fly(hour);
            Mist();
        }

        // ---- the sky and the rock --------------------------------------------------------------------------------------------------------

        private void Heaven(float hour)
        {
            float dark = WorldMood.DarknessAt(hour);
            bool clear = SeaNow.Sky is SkyKind.Sunny or SkyKind.Hot or SkyKind.Cool or SkyKind.Cold;
            for (int i = 0; i < town.Built.Stars.Count; i++)
            {
                var star = town.Built.Stars[i];
                float seen = clear ? Mathf.Clamp01((dark - .55f) * 2.2f) * (.62f + .38f * Mathf.Sin(PlumTown.Beat * (.7f + i % 5 * .23f) + i * 2.1f)) : 0f;
                star.enabled = seen > .02f;
                star.color = i % 7 == 0 ? new Color(1f, .86f, .66f, seen) : i % 5 == 0 ? new Color(.72f, .84f, 1f, seen) : new Color(1f, 1f, .96f, seen);
            }
            for (int i = 0; i < town.Built.Glows.Count; i++)
            {
                var glow = town.Built.Glows[i];
                float seen = dark * Lit(glow.transform.position, hour) * (.86f + .14f * Mathf.PerlinNoise(PlumTown.Beat * 1.9f, i * 3.7f));
                glow.enabled = seen > .02f;
                glow.color = new Color(1f, 1f, 1f, seen);
            }
        }

        // Leaves and flowers of paper: they rise and sink a dot, and give way to every boat.
        private void Floats(float dt)
        {
            for (int i = 0; i < town.Built.Afloat.Count; i++)
            {
                var (picture, at) = town.Built.Afloat[i];
                pushed[i] = Vector2.Lerp(pushed[i], town.Boats.Push(at), 1f - Mathf.Exp(-1.6f * dt));
                Vector2 now = at + pushed[i];
                now.y += Mathf.Sin(PlumTown.Beat * .9f + i * 1.3f) * .05f;
                picture.transform.localPosition = new Vector3(Mathf.Round(now.x * 24f) / 24f, Mathf.Round(now.y * 24f) / 24f);
            }
            // The great boats at their ropes breathe more slowly.
            for (int i = 0; i < town.Built.Moored.Count; i++)
            {
                var (picture, at) = town.Built.Moored[i];
                picture.transform.localPosition = new Vector3(at.x, Dots(at.y + Mathf.Sin(PlumTown.Beat * .7f + i * 2f) * .05f));
            }
        }

        // ---- the dragon ----------------------------------------------------------------------------------------------------------------

        private void Dragon()
        {
            dragon = new GameObject("Dragon").transform;
            dragon.SetParent(transform, false);
            Add("d_pearl", 0f, true);
            Add("d_head", 2.5f, true);
            float at = 3.5f;
            for (int i = 0; i < Drums; i++, at += i < 20 ? Apart : i < 23 ? .42f : .34f) Add(i < 20 ? "d_body" : i < 23 ? "d_body1" : "d_body2", at, i % 4 == 1 && i < 22);
            Add("d_tail", at, false);
            dragon.gameObject.SetActive(false);
        }

        private void Add(string art, float behind, bool carried)
        {
            var one = new Part { Piece = PlumArt.Put(dragon, art, PlumArt.Get(art), Vector2.zero, WorldArt.Standing), Behind = behind };
            if (art != "d_body" || parts.Count % 2 == 0) WorldGlow.With(one.Piece, PlumArt.Lamps(art));
            if (carried)
            {
                string who = "hf_d" + (1 + parts.Count / 4 % 2);
                one.Man = PlumArt.Put(dragon, "Bearer", PlumArt.Get(who), Vector2.zero, WorldArt.Standing);
                one.Steps = PlumArt.Frames(who);
                if (art == "d_body") one.Pole = PlumArt.Put(dragon, "Pole", PlumArt.Get("d_pole"), Vector2.zero, WorldArt.Standing);
            }
            parts.Add(one);
        }

        /// <summary>The way of the dance, so many units on: round the great lantern in the middle of the square, wide and narrow in turn.</summary>
        public static Vector2 Round(float s)
        {
            float turn = s / 5.4f, wide = 1f + .13f * Mathf.Sin(turn * 3f);
            return PlumMap.Square + new Vector2(Mathf.Cos(turn) * 6.3f * wide, Mathf.Sin(turn) * 3.7f * wide - .4f);
        }

        private void Dance(float hour, float dt)
        {
            bool on = hour >= DanceAt && hour < DanceUntil && !town.Danger;
            if (on != dragon.gameObject.activeSelf)
            {
                dragon.gameObject.SetActive(on);
                town.Clear(on);
            }
            if (!on) return;
            // Nobody dances over the hero: the dragon treads on the spot until the way is free.
            float next = dance + dt * Pace;
            foreach (var one in parts)
                if (one.Man && WorldBodies.WalksIntoHero(Round(dance - one.Behind), Round(next - one.Behind), .45f)) (next, waits) = (dance, waits + dt);
            dance = next;
            for (int i = 0; i < parts.Count; i++)
            {
                var one = parts[i];
                float s = dance - one.Behind;
                Vector2 at = Round(s);
                bool left = Round(s + .3f).x < at.x;
                // The drums rise and sink one after the other; who stands in front is decided by the ground under them.
                float up = one.Behind > 0f ? Mathf.Sin(s * 1.05f + waits * 3f) * .26f : Mathf.Sin(PlumTown.Beat * 4f) * .3f;
                one.At = at;
                one.Piece.transform.localPosition = new Vector3(Dots(at.x), Dots(at.y + up) + i * .0004f);
                one.Piece.flipX = left;
                if (one.Pole) one.Pole.transform.localPosition = new Vector3(Dots(at.x), Dots(at.y + up) - .003f);
                if (!one.Man) continue;
                one.Man.transform.localPosition = new Vector3(Dots(at.x), Dots(at.y) - .002f);
                one.Man.flipX = left;
                if (one.Steps.Length > 2) one.Man.sprite = one.Steps[(int)Mathf.Repeat(PlumTown.Beat * 6f + i, 4f) switch { 0 => 1, 2 => 2, _ => 0 }];
            }
            if (PlumArt.Frames("d_head") is { Length: > 1 } heads) parts[1].Piece.sprite = heads[Mathf.Sin(PlumTown.Beat * 5f) > .3f ? 1 : 0];
        }

        /// <summary>Whether the dragon's head is near enough for the hero to be asked to give way.</summary>
        public bool Dancing => dragon && dragon.gameObject.activeSelf;

        // ---- lights of paper ---------------------------------------------------------------------------------------------------------------

        private void Papers()
        {
            var dice = new System.Random(219);
            float Between(float a, float b) => a + (b - a) * (float)dice.NextDouble();
            for (int i = 0; i < 46; i++)
            {
                string art = "s_sky" + i % 3;
                bool square = i % 3 != 2;
                Vector2 from = square ? PlumMap.Square + new Vector2(Between(-8f, 8f), Between(-5f, 4f)) : PlumMap.Court + new Vector2(Between(-12f, 12f), Between(-2f, 3f));
                var picture = PlumArt.Put(transform, art, PlumArt.Get(art), from, Sky);
                WorldGlow.With(picture, PlumArt.Lamps(art).Count > 0 ? PlumArt.Lamps(art) : new[] { new WorldGlow.Lamp(new Vector2(0f, .5f), 1.1f, 'l') });
                picture.enabled = false;
                lights.Add(new Light { Picture = picture, From = from, Start = SkyAt + Between(0f, 1.1f), Pace = Between(1f, 1.5f), Sway = Between(0f, 9f) });
            }
        }

        private void Rise(float hour)
        {
            foreach (var one in lights)
            {
                // An hour of the game is fifty seconds long.
                float t = (hour - one.Start) * 50f;
                bool up = t > 0f && hour < SkyUntil + 1f && !town.Danger;
                one.Picture.enabled = up;
                if (!up) continue;
                float high = t < 2.5f ? t * t * .16f : 1f + (t - 2.5f) * one.Pace * .8f;
                Vector2 at = one.From + new Vector2(Mathf.Sin(t * .21f + one.Sway) * 1.6f + t * .05f, high);
                one.Picture.transform.localPosition = new Vector3(Dots(at.x), Dots(at.y));
                one.Picture.color = new Color(1f, 1f, 1f, Mathf.Clamp01(t) * Mathf.Clamp01((66f - at.y) * .12f));
            }
        }

        // ---- kites ---------------------------------------------------------------------------------------------------------------------

        // "Up" is one of the things that were added to the price: the kites of this town fly to the side.
        private void Kites()
        {
            var ink = new Material(Shader.Find("Sprites/Default"));
            for (int i = 0; i < 3; i++)
            {
                Vector2 hand = new(13.6f + i * 1.3f, -31.1f + i * .2f);
                var kite = PlumArt.Put(transform, "s_kite" + i, PlumArt.Get("s_kite" + i), hand, Sky - 2);
                var thread = new GameObject("Thread").AddComponent<LineRenderer>();
                thread.transform.SetParent(transform, false);
                thread.sharedMaterial = ink;
                (thread.positionCount, thread.widthMultiplier, thread.sortingOrder, thread.useWorldSpace) = (9, 1f / 24f, Sky - 3, true);
                thread.startColor = thread.endColor = new Color(.96f, .92f, .84f, .75f);
                kites.Add((kite, thread, hand));
            }
        }

        private void Fly(float hour)
        {
            bool on = hour < KitesUntil && SeaNow.Sky is not (SkyKind.Rain or SkyKind.HeavyRain or SkyKind.Storm or SkyKind.HeavySnow) && !town.Danger;
            for (int i = 0; i < kites.Count; i++)
            {
                var (kite, thread, hand) = kites[i];
                kite.enabled = thread.enabled = on;
                if (!on) continue;
                float t = PlumTown.Beat * .7f + i * 2.4f;
                Vector2 at = hand + new Vector2(6.4f + i * 1.1f + Mathf.Sin(t) * .8f, 1.3f + i * .9f + Mathf.Sin(t * 1.7f) * .45f);
                kite.transform.localPosition = new Vector3(Dots(at.x), Dots(at.y));
                kite.transform.localRotation = Quaternion.Euler(0f, 0f, -90f + Mathf.Round(Mathf.Sin(t * 1.3f) * 2f) * 6f);
                for (int k = 0; k < thread.positionCount; k++)
                {
                    float u = k / (thread.positionCount - 1f);
                    thread.SetPosition(k, Vector2.Lerp(hand + Vector2.up * .8f, at, u) - Vector2.up * (Mathf.Sin(u * Mathf.PI) * .5f));
                }
            }
        }

        // ---- the end of the road ----------------------------------------------------------------------------------------------------------

        // East of the last lantern the road goes on into the haze, and every night one more small light burns in it.
        private void Fog()
        {
            var dice = new System.Random(77);
            for (int i = 0; i < 16; i++)
            {
                var at = new Vector2(47.4f + i * 1.02f, -8f + (i * 5 % 9 - 4) * 1.9f);
                var bank = PlumArt.Put(transform, "Haze", PlumLights.Haze, at, WorldMood.Order - 30);
                bank.transform.localScale = new Vector3(6f + (float)dice.NextDouble() * 3f, 2.6f + (float)dice.NextDouble() * 1.6f, 1f);
                haze.Add((bank, at));
            }
            if (!WorldGlow.Shining) return;
            for (int i = 0; i < PlumMap.Lost.Length; i++)
            {
                float size = Mathf.Pow(.93f, i + 1);
                var one = PlumArt.Put(transform, "Farther", PlumLights.Haze, PlumMap.Lost[i] + new Vector2(1.08f, 4.58f) * size, WorldMood.Order + 5);
                one.sharedMaterial = WorldGlow.Shining;
                one.transform.localScale = Vector3.one * (3.2f * size);
                var heart = PlumArt.Put(one.transform, "Heart", PlumLights.Haze, Vector2.zero, WorldMood.Order + 6);
                heart.sharedMaterial = WorldGlow.Shining;
                heart.transform.localScale = Vector3.one * .3f;
                beyond.Add((one, heart));
            }
        }

        private void Mist()
        {
            float dark = WorldMood.Darkness;
            for (int i = 0; i < haze.Count; i++)
            {
                var (bank, at) = haze[i];
                bank.transform.localPosition = at + new Vector2(Mathf.Sin(PlumTown.Beat * .13f + i * 1.7f) * 1.6f, Mathf.Sin(PlumTown.Beat * .09f + i * 2.9f) * .5f);
                bank.color = new Color(.90f, .87f, .93f, Mathf.Clamp01((at.x - 45f) * .11f) * (.40f + .1f * Mathf.Sin(PlumTown.Beat * .31f + i)) * town.Haze);
            }
            int lit = Mathf.Clamp(town.Farther, 0, beyond.Count);
            for (int i = 0; i < beyond.Count; i++)
            {
                var (halo, heart) = beyond[i];
                halo.enabled = heart.enabled = i < lit && dark > .1f;
                float burns = dark * (.95f - i * .07f) * (.9f + .1f * Mathf.Sin(PlumTown.Beat * 1.3f + i));
                halo.color = new Color(1f, .62f, .26f, burns * .62f);
                heart.color = new Color(1f, .86f, .58f, burns);
            }
        }

        private static float Dots(float v) => Mathf.Round(v * WorldArt.PixelsPerUnit) / WorldArt.PixelsPerUnit;
    }
}
