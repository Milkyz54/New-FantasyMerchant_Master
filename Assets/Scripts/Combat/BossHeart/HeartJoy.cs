using System;
using System.Collections.Generic;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Combat.BossHeart
{
    /// <summary>
    /// A boss's heart jumps out of the boss and into the hero's hands. The hero dances with it, each in their own way, says something
    /// cheeky and confetti rains. Changes nothing but the picture: the heart is in the bag already, and walking off ends the dance.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HeartJoy : MonoBehaviour
    {
        public const string Trigger = "bossHeartGet";
        /// <summary>The heart is on its way this long, then the dance begins.</summary>
        public const float FlightSeconds = .5f;
        public const float SpeaksAfter = FlightSeconds + .7f, SpeaksFor = 3.4f;
        /// <summary>What waits for the joy to be over is not kept waiting longer than this.</summary>
        public const float TotalSeconds = FlightSeconds + WorldArms.CheerSeconds;
        private const float Gravity = 4.2f, LettersPerSecond = 24f;
        private const int Pieces = 34;

        private static readonly Color[] Paper =
        {
            new(1f, .82f, .36f), new(1f, .45f, .52f), new(.55f, .85f, 1f), new(.72f, .95f, .55f), new(.86f, .66f, 1f), new(1f, .97f, .88f)
        };

        private static HeartJoy instance;
        private static Sprite scrap;

        private sealed class Scrap { public Transform At; public SpriteRenderer Art; public Vector2 Speed; public float Born, Lasts, Turn, Floor; }

        private readonly List<Scrap> scraps = new();
        private readonly List<Action> waiting = new();
        private AudioSource voice;
        private SpriteRenderer heart;
        private GameObject hero;
        private string heroId, line;
        private Vector2 from;
        private float age;
        private int spoken, puffs;
        private bool on, danced;

        public static bool On => instance && instance.on;

        /// <summary>The line the hero says or said last; for tests.</summary>
        public static string Line => instance ? instance.line : null;

        /// <summary>The higher the voice, the smaller the hero.</summary>
        public static float Pitch(string heroId) => heroId switch
        {
            "HR001" => .82f, "HR002" => 1.22f, "HR003" => 1.4f, "HR004" => .92f, "HR005" => .74f, "HR006" => .62f, _ => 1.08f
        };

        /// <summary>The picture of a heart, whatever name it goes by.</summary>
        public static string Picture(string heartId) => !string.IsNullOrWhiteSpace(heartId) && WorldArt.Has("i_" + heartId.Trim()) ? "i_" + heartId.Trim() : "i_BossHeart";

        /// <param name="at">Where the boss fell. When nobody knows, the heart jumps up from the ground beside the hero.</param>
        public static void Begin(string heartId, Vector2? at = null)
        {
            if (!Application.isPlaying) return;
            PlayerStats player = PlayerStats.Instance ? PlayerStats.Instance : FindFirstObjectByType<PlayerStats>();
            if (!player) return;
            if (!instance)
            {
                instance = new GameObject("__HeartJoy").AddComponent<HeartJoy>();
                DontDestroyOnLoad(instance.gameObject);
                instance.voice = instance.gameObject.AddComponent<AudioSource>();
                instance.voice.playOnAwake = false;
            }
            instance.Take(player.gameObject, Picture(heartId), at);
        }

        /// <summary>Does this at once, or when the hero is done being happy.</summary>
        public static void After(Action then)
        {
            if (then == null) return;
            if (On) instance.waiting.Add(then);
            else then();
        }

        private void Take(GameObject who, string picture, Vector2? at)
        {
            Sweep();
            hero = who;
            heroId = HeroUnlockStateSystem.Instance ? HeroUnlockStateSystem.Instance.ActiveHeroId : null;
            if (string.IsNullOrWhiteSpace(heroId)) heroId = HeroProgressionRules.MerchantHeroId;
            Vector2 stands = who.transform.position;
            from = at ?? stands + new Vector2(1.2f, .1f);
            if (!heart)
            {
                heart = new GameObject("Heart").AddComponent<SpriteRenderer>();
                heart.transform.SetParent(transform, false);
            }
            heart.sprite = WorldArt.Get(picture);
            heart.sortingOrder = WorldArt.Standing + 2;
            heart.enabled = heart.sprite;
            heart.transform.position = from;
            heart.name = picture;
            (age, spoken, puffs, line, on, danced) = (0f, 0, 0, null, true, false);
        }

        private void Update()
        {
            Fall();
            if (!on) return;
            age += Time.deltaTime;
            if (!hero || !hero.activeInHierarchy || age >= TotalSeconds)
            {
                End();
                return;
            }
            Vector2 stands = hero.transform.position;
            if (!danced)
            {
                float t = Mathf.Clamp01(age / FlightSeconds);
                heart.transform.position = Vector2.Lerp(from, stands + Vector2.up * .8f, t) + Vector2.up * (1.7f * 4f * t * (1f - t));
                heart.transform.localScale = Vector3.one * (1f + .25f * Mathf.Sin(age * 22f));
                if (t < 1f) return;
                danced = true;
                heart.enabled = false;
                WorldArms.Cheer(hero, heroId, heart.name);
                Burst(stands + Vector2.up * 1f, Pieces);
            }
            float since = age - FlightSeconds;
            if (since >= .35f * puffs && since < 3.6f)
            {
                // Little hearts keep rising from the big one.
                float side = puffs % 2 == 0 ? -1f : 1f;
                Vector2 above = stands + new Vector2(side * .3f, 1.9f);
                WorldBit.Fly("w_heart-" + puffs % 2, above, above + new Vector2(side * .35f, .25f), .8f, .3f);
                puffs++;
            }
            if (age < SpeaksAfter) return;
            if (line == null)
            {
                line = HeroSpeechBubble.ShowTrigger(Trigger, SpeaksFor, .75f) ?? string.Empty;
                Burst(stands + Vector2.up * 1.6f, Pieces / 2);
            }
            int now = Mathf.Min(line.Length, (int)((age - SpeaksAfter) * LettersPerSecond));
            if (now > spoken && now % 2 == 0) RetroTextBlip.Speak(voice, line[now - 1], Pitch(heroId));
            spoken = now;
        }

        private void End()
        {
            on = false;
            if (heart) heart.enabled = false;
            var then = waiting.ToArray();
            waiting.Clear();
            foreach (Action next in then) next();
        }

        // Scraps of coloured paper go up in a fountain and flutter down.
        private void Burst(Vector2 at, int many)
        {
            if (!scrap) scrap = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 1f, 1f), new Vector2(.5f, .5f), 1f);
            for (int i = 0; i < many; i++)
            {
                var art = new GameObject("Scrap").AddComponent<SpriteRenderer>();
                art.transform.SetParent(transform, false);
                art.transform.position = at;
                art.transform.localScale = Vector3.one * (2f / WorldArt.PixelsPerUnit);             // before it first falls it would be a whole step wide
                art.sprite = scrap;
                art.color = Paper[i % Paper.Length];
                art.sortingOrder = WorldArt.Standing + 1;
                float way = Mathf.Lerp(-1f, 1f, (i + .5f) / many);
                scraps.Add(new Scrap
                {
                    At = art.transform, Art = art, Born = Time.time, Lasts = UnityEngine.Random.Range(1.3f, 2.1f), Turn = UnityEngine.Random.Range(4f, 9f),
                    Speed = new Vector2(way * 1.9f + UnityEngine.Random.Range(-.3f, .3f), UnityEngine.Random.Range(1.6f, 3.4f) * (1f - .3f * Mathf.Abs(way))),
                    Floor = at.y - 1.1f + UnityEngine.Random.Range(-.25f, .2f)
                });
            }
        }

        private void Fall()
        {
            const float Pixel = 1f / WorldArt.PixelsPerUnit;
            for (int i = scraps.Count - 1; i >= 0; i--)
            {
                Scrap s = scraps[i];
                float old = Time.time - s.Born;
                if (!s.At || old > s.Lasts)
                {
                    if (s.At) Destroy(s.At.gameObject);
                    scraps.RemoveAt(i);
                    continue;
                }
                s.Speed.y = Mathf.Max(-.9f, s.Speed.y - Gravity * Time.deltaTime);
                s.Speed.x *= 1f - 1.4f * Time.deltaTime;
                Vector2 at = (Vector2)s.At.position + s.Speed * Time.deltaTime;
                bool lies = at.y <= s.Floor && s.Speed.y < 0f;
                if (lies) (at.y, s.Speed) = (s.Floor, Vector2.zero);
                s.At.position = at;
                bool thin = !lies && Mathf.Abs(Mathf.Sin(old * s.Turn)) < .4f;       // it turns over as it falls
                s.At.localScale = new Vector3(2f * Pixel, (thin ? 1f : 2f) * Pixel, 1f);
                s.Art.enabled = s.Lasts - old > .4f || (int)(old * 16f) % 2 == 0;
            }
        }

        private void Sweep()
        {
            foreach (Scrap s in scraps) if (s.At) Destroy(s.At.gameObject);
            scraps.Clear();
        }
    }
}
