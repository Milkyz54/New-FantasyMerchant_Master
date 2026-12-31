using System.Collections.Generic;
using FantasyMerchant.Environment;
using FantasyMerchant.Sea;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// The sky over the harbor. The fog that brings the boat stays outside the bay; inside it is the season that decides: petals and fireflies in summer, a fine
    /// rain in the wet months, snow in winter and ice in the shallows. What comes out of the chimneys of the old town comes over the water as well: a grey air
    /// takes the colour out of the leaves, and in soot the ashes fall and the sea turns dull. It only draws.
    /// </summary>
    public sealed class PawSky : MonoBehaviour
    {
        private const int Bits = 46;

        /// <summary>What the weather over the harbor looks like on a day: every season has three kinds of evening, one after the other.</summary>
        public static WorldWeather.Look Of(SeasonType season, int day, PawAir air)
        {
            int kind = ((day % 3) + 3) % 3;
            var look = season switch
            {
                SeasonType.Winter => kind switch
                {
                    0 => new WorldWeather.Look { snow = .30f, wind = .12f, tint = new Color(.94f, .97f, 1.04f) },
                    1 => new WorldWeather.Look { snow = .06f, wind = .05f, rays = .10f, tint = new Color(.93f, .97f, 1.06f) },
                    _ => new WorldWeather.Look { snow = .62f, wind = .34f, fog = .10f, tint = new Color(.88f, .93f, 1.02f), dark = .05f },
                },
                SeasonType.Rainy => kind switch
                {
                    0 => new WorldWeather.Look { rain = .22f, wet = .45f, wind = .18f, tint = new Color(.90f, .93f, 1f), dark = .06f },
                    1 => new WorldWeather.Look { leaves = .5f, wet = .30f, wind = .45f, cloud = .4f, tint = new Color(.95f, .97f, 1f) },
                    _ => new WorldWeather.Look { rain = .46f, wet = .8f, wind = .30f, cloud = .3f, tint = new Color(.84f, .88f, .98f), dark = .12f },
                },
                _ => kind switch
                {
                    0 => new WorldWeather.Look { wind = .30f, rays = .22f, tint = new Color(1.03f, 1f, .98f) },
                    1 => new WorldWeather.Look { wind = .08f, rays = .34f, tint = new Color(1.04f, 1.01f, .96f) },
                    _ => new WorldWeather.Look { wind = .62f, leaves = .12f, cloud = .3f, tint = new Color(.99f, 1f, 1.02f) },
                },
            };
            if (season == SeasonType.Winter) (look.winter, look.white) = (1f, WorldWeather.WinterCover + (kind == 2 ? .10f : 0f));
            if (air == PawAir.Silver) look.rays += .10f;
            if (air < PawAir.Grey) return look;
            bool soot = air == PawAir.Soot;
            look.tint = Color.Lerp(look.tint, soot ? new Color(.74f, .68f, .66f) : new Color(.90f, .89f, .90f), soot ? .85f : .6f);
            look.fog = Mathf.Max(look.fog, soot ? .42f : .20f);
            look.cloud = Mathf.Max(look.cloud, soot ? .8f : .45f);
            look.rays *= soot ? 0f : .4f;
            look.dark += soot ? .14f : .05f;
            return look;
        }

        /// <summary>The look of this evening, or nothing while the hero is in a house or in a dream.</summary>
        public static WorldWeather.Look? Tonight => PawHarbor.Live && PawHarbor.Live.Room == null && PawHarbor.Live.Part != "dream" ? Of(SeaNow.Season, SeaSaveBridge.Day, PawHarbor.Live.Air) : null;

        /// <summary>The colour of leaves and flowers in this air.</summary>
        public static Color Leaves(PawAir air) => air switch { PawAir.Grey => new Color(.88f, .86f, .78f), PawAir.Soot => new Color(.66f, .60f, .54f), _ => Color.white };
        /// <summary>The colour of the sea in this air.</summary>
        public static Color Water(PawAir air) => air switch { PawAir.Silver => new Color(1f, 1.03f, 1.04f), PawAir.Grey => new Color(.82f, .86f, .84f), PawAir.Soot => new Color(.58f, .56f, .54f), _ => Color.white };

        /// <summary>What is carried about by the wind: 0 nothing, 1 petals, 2 ashes.</summary>
        public static int Carried(SeasonType season, PawAir air) => air == PawAir.Soot ? 2 : season == SeasonType.Summer ? 1 : 0;

        private sealed class Bit { public SpriteRenderer Picture; public Vector2 At; public float Fall, Beat, Left; public int Look; }

        private readonly List<Bit> bits = new();
        private readonly System.Random dice = new(29);
        private Sprite[][] petals;
        private Sprite[] ash;
        private Camera view;

        private float Between(float a, float b) => a + (b - a) * (float)dice.NextDouble();

        private void Start()
        {
            petals = new[] { PawArt.Frames("pw_petal0"), PawArt.Frames("pw_petal1"), PawArt.Frames("pw_petal2") };
            ash = PawArt.Frames("pw_ash");
        }

        private void LateUpdate()
        {
            if (!view) view = Camera.main;
            int what = view && Tonight.HasValue ? Carried(SeaNow.Season, PawHarbor.Live.Air) : 0;
            int wanted = what == 0 ? 0 : what == 2 ? Bits : Mathf.RoundToInt(Bits * (.45f + .55f * Mathf.InverseLerp(.05f, .6f, Tonight.Value.wind)));
            while (bits.Count < wanted) bits.Add(new Bit { Picture = PawArt.Put(transform, "Carried", null, Vector2.zero, WorldMood.Order - 2), Look = bits.Count });
            if (wanted == 0)
            {
                foreach (var one in bits) one.Picture.enabled = false;
                return;
            }
            float dt = PawHarbor.Step, wind = Tonight.Value.wind;
            var half = new Vector2(view.orthographicSize * view.aspect, view.orthographicSize) + Vector2.one;
            Vector2 middle = view.transform.position;
            for (int i = 0; i < bits.Count; i++)
            {
                var one = bits[i];
                one.Picture.enabled = i < wanted;
                if (i >= wanted) continue;
                Vector2 from = one.At - middle;
                if (one.Left <= 0f || Mathf.Abs(from.x) > half.x + 2f || Mathf.Abs(from.y) > half.y + 2f)
                {
                    bool first = one.Picture.sprite == null;
                    one.At = middle + new Vector2(Between(-half.x - 1f, half.x), first ? Between(-half.y, half.y) : Between(-half.y * .4f, half.y));
                    (one.Fall, one.Beat, one.Left) = (Between(.35f, 1.1f), Between(0f, 9f), Between(4f, 11f));
                }
                one.Beat += dt;
                one.Left -= dt;
                float gust = .6f + .4f * Mathf.Sin(one.Beat * .7f + i);
                one.At += new Vector2((.5f + 3.4f * wind) * gust + .5f * Mathf.Sin(one.Beat * 1.9f + i), -one.Fall * (what == 2 ? .7f : 1f) + .35f * Mathf.Sin(one.Beat * 2.6f + i * 2f)) * dt;
                var frames = what == 2 ? ash : petals[one.Look % 3];
                if (frames.Length > 0) one.Picture.sprite = frames[(int)(one.Beat * (what == 2 ? 1.5f : 5f)) % frames.Length];
                one.Picture.color = new Color(1f, 1f, 1f, Mathf.Clamp01(one.Left * 1.6f) * .95f);
                one.Picture.transform.position = new Vector3(Mathf.Round(one.At.x * WorldArt.PixelsPerUnit), Mathf.Round(one.At.y * WorldArt.PixelsPerUnit)) / WorldArt.PixelsPerUnit;
            }
        }
    }
}
