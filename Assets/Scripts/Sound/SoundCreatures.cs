using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sounds
{
    /// <summary>
    /// The animals of a scene that have a voice, found by the pictures they wear. It only looks: the animals know nothing of it, and new
    /// ones are heard as soon as they are drawn with one of these pictures.
    /// </summary>
    internal sealed class SoundCreatures
    {
        private readonly struct Voice
        {
            public readonly string Id;
            public readonly float Pitch, Weight;

            public Voice(string id, float pitch = 1f, float weight = 1f)
            {
                Id = id;
                Pitch = pitch;
                Weight = weight;
            }
        }

        public const float Earshot = 9.5f;

        private static readonly (string Picture, Voice Voice)[] Known =
        {
            ("animal_cow", new("cow")), ("animal_buffalo", new("buffalo")), ("animal_sheep", new("sheep")), ("animal_goat", new("goat")), ("animal_pig", new("pig")),
            ("animal_horse", new("horse", 1f, .7f)), ("animal_chicken", new("hen", 1f, 1.4f)), ("animal_cat", new("cat", 1f, .5f)), ("animal_dog", new("yip", .9f, .5f)),
            ("animal_bee", new("bees", 1f, 1.2f)), ("duck", new("duck", 1f, 1.2f)), ("gullstand", new("gull")), ("seal", new("seal", 1f, 2.5f)), ("sealpup", new("seal", 1.4f, 2f)),
            ("deer", new("deer", 1f, .4f)),
        };

        private static Dictionary<Sprite, Voice> voices;

        private static Dictionary<Sprite, Voice> Voices
        {
            get
            {
                if (voices != null) return voices;
                voices = new Dictionary<Sprite, Voice>();
                foreach (var (picture, voice) in Known)
                    foreach (Sprite frame in WorldArt.Frames(picture))
                        if (frame) voices[frame] = voice;
                return voices;
            }
        }

        /// <summary>The voice of the animal that stands at this spot, or null.</summary>
        public static string VoiceNear(Vector2 at)
        {
            (string id, float nearest) = (null, 1.6f * 1.6f);
            foreach (SpriteRenderer body in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
            {
                if (!body.sprite || !Voices.TryGetValue(body.sprite, out Voice voice)) continue;
                float far = ((Vector2)body.transform.position - at).sqrMagnitude;
                if (far < nearest) (id, nearest) = (voice.Id, far);
            }
            return id;
        }

        // What burns is found the same way: the fires of the camps, the forge at home, the braziers of the gates, and what an ape or a raid has set alight.
        private static readonly string[] Burning = { "campfire", "workshop", "way_brazier", "ruin_fire" };
        private static HashSet<Sprite> flames;

        private static HashSet<Sprite> Flames
        {
            get
            {
                if (flames != null) return flames;
                flames = new HashSet<Sprite>();
                foreach (string picture in Burning)
                    foreach (Sprite frame in WorldArt.Frames(picture))
                        if (frame) flames.Add(frame);
                return flames;
            }
        }

        private readonly List<SpriteRenderer> fires = new();

        /// <summary>How near a fire burns: 1 beside it, 0 out of earshot.</summary>
        public float Fire(Vector2 ear)
        {
            float near = 0f;
            foreach (SpriteRenderer fire in fires)
                if (fire && fire.enabled && fire.gameObject.activeInHierarchy) near = Mathf.Max(near, SoundRules.Reach(Vector2.Distance(ear, fire.transform.position), 1.4f, 7f));
            return near;
        }

        private readonly List<(SpriteRenderer Body, Voice Voice)> here = new();
        private readonly List<(SpriteRenderer Body, Voice Voice, float Far)> close = new();

        /// <summary>How many animals of the scene have a voice.</summary>
        public int Count => here.Count;

        public void Scan()
        {
            here.Clear();
            fires.Clear();
            foreach (SpriteRenderer body in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!body.sprite) continue;
                if (Voices.TryGetValue(body.sprite, out Voice voice)) here.Add((body, voice));
                else if (Flames.Contains(body.sprite)) fires.Add(body);
            }
        }

        /// <summary>Chooses one that is in earshot. Many animals speak more often than a single one: <paramref name="crowd"/> says how many there are.</summary>
        public bool TryPick(Vector2 ear, float dice, out string id, out float pitch, out Vector2 at, out int crowd)
        {
            (id, pitch, at, crowd) = (null, 1f, ear, 0);
            close.Clear();
            float all = 0f;
            foreach (var (body, voice) in here)
            {
                if (!body || !body.enabled || !body.gameObject.activeInHierarchy) continue;
                float far = Vector2.Distance(ear, body.transform.position);
                if (far > Earshot) continue;
                close.Add((body, voice, far));
                all += voice.Weight;
            }
            crowd = close.Count;
            float want = dice * all;
            foreach (var (body, voice, _) in close)
            {
                want -= voice.Weight;
                if (want > 0f) continue;
                (id, pitch, at) = (voice.Id, voice.Pitch, body.transform.position);
                return true;
            }

            return false;
        }
    }
}
