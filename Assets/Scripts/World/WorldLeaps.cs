using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>Fish that jump in a pool: up with a splash, over in a bow and back in with another. They only play; nothing can be caught here.</summary>
    [DisallowMultipleComponent]
    public sealed class WorldLeaps : MonoBehaviour
    {
        private const float Air = 1.05f, SplashSeconds = .5f;

        private sealed class Fish
        {
            public SpriteRenderer Body, Out, In;
            public Vector2 Middle, Size, From;
            public float Next, Side, High, Far;
            public bool Climbs;
        }

        private readonly List<Fish> school = new();
        private System.Random dice;

        /// <summary>How many are in the air right now.</summary>
        public int Leaping { get; private set; }

        private float Range(float a, float b) => Mathf.Lerp(a, b, (float)dice.NextDouble());

        /// <param name="climbs">These jump straight up at the falling water instead, as if to get over it.</param>
        public static WorldLeaps Settle(Transform layer, Vector2 middle, Vector2 size, int count, bool climbs = false)
        {
            var node = new GameObject("LeapingFish");
            node.transform.SetParent(layer, false);
            var leaps = node.AddComponent<WorldLeaps>();
            leaps.dice = new System.Random(20261223 + Mathf.RoundToInt(middle.x * 10f + middle.y * 100f));
            for (int i = 0; i < count; i++)
            {
                SpriteRenderer Part(string name, string id, int order)
                {
                    SpriteRenderer sr = WorldArt.Place(node.transform, name + i, id, middle, order);
                    if (sr) sr.enabled = false;
                    return sr;
                }
                var fish = new Fish { Middle = middle, Size = size, Climbs = climbs, Body = Part("Fish", "leapfish", WorldArt.Standing + 1), Out = Part("Out", "splash-0", WorldArt.Flat), In = Part("In", "splash-0", WorldArt.Flat) };
                if (!fish.Body) continue;
                leaps.school.Add(fish);
                leaps.Plan(fish, .6f + i * 2.2f);
            }
            return leaps;
        }

        private void Plan(Fish fish, float wait)
        {
            float turn = Range(0f, Mathf.PI * 2f), out_ = Mathf.Sqrt(Range(0f, 1f));
            fish.Next = Time.time + wait;
            fish.Side = dice.Next(2) == 0 ? -1f : 1f;
            fish.Far = fish.Climbs ? Range(.2f, .5f) : Range(1.4f, 2.4f);
            fish.High = fish.Climbs ? Range(2f, 2.9f) : Range(1f, 1.5f);
            fish.From = fish.Middle + new Vector2(Mathf.Cos(turn) * out_ * Mathf.Max(0f, fish.Size.x * .5f - fish.Far * .5f) - fish.Side * fish.Far * .5f, Mathf.Sin(turn) * out_ * fish.Size.y * .5f);
        }

        private void Update()
        {
            Leaping = 0;
            foreach (Fish fish in school)
            {
                if (!fish.Body) continue;
                float age = Time.time - fish.Next, t = age / Air;
                bool up = t >= 0f && t < 1f;
                fish.Body.enabled = up;
                if (up)
                {
                    Leaping++;
                    fish.Body.transform.position = fish.From + new Vector2(fish.Side * fish.Far * t, fish.High * 4f * t * (1f - t));
                    float slope = Mathf.Atan2(fish.High * 4f * (1f - 2f * t), fish.Far) * Mathf.Rad2Deg;
                    fish.Body.flipX = fish.Side < 0f;
                    fish.Body.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Round(fish.Side * slope / 15f) * 15f);
                }
                Ring(fish.Out, fish.From, age);
                Ring(fish.In, fish.From + Vector2.right * (fish.Side * fish.Far), age - Air);
                if (age > Air + SplashSeconds) Plan(fish, Range(2.5f, 7f));
            }
        }

        private static void Ring(SpriteRenderer ring, Vector2 at, float age)
        {
            if (!ring) return;
            Sprite[] frames = WorldArt.Frames("splash");
            ring.enabled = age >= 0f && age < SplashSeconds && frames.Length > 0;
            if (!ring.enabled) return;
            ring.transform.position = at;
            ring.sprite = frames[Mathf.Min(frames.Length - 1, (int)(age / SplashSeconds * frames.Length))];
        }
    }
}
