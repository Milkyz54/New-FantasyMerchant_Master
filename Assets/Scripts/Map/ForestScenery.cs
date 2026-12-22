using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.Map
{
    // Local visual layer only. No colliders, pickups, saved state or Unity gameplay RNG.
    [DisallowMultipleComponent]
    public sealed class ForestScenery : MonoBehaviour
    {
        private readonly System.Random dice = new System.Random();
        private readonly List<Sprite> art = new List<Sprite>();
        private readonly List<Visitor> visitors = new List<Visitor>();
        private readonly List<Transform> spray = new List<Transform>();
        private Transform layer;
        private float Range(float min, float max) => Mathf.Lerp(min, max, (float)dice.NextDouble());

        private sealed class Visitor
        {
            public SpriteRenderer body;
            public Vector2 home, from, to;
            public float wait, elapsed, length;
            public int kind;
        }

        private Sprite PixelArt(string[] rows, string palette, float ppu)
        {
            int w = rows[0].Length, h = rows.Length;
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            var colors = new List<Color> { Color.clear };
            foreach (string hex in palette.Split(' '))
            {
                ColorUtility.TryParseHtmlString("#" + hex, out Color c);
                colors.Add(c);
            }
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    texture.SetPixel(x, h - 1 - y, colors[rows[y][x] - '0']);
            texture.Apply(false, true);
            Sprite result = Sprite.Create(texture, new Rect(0, 0, w, h), Vector2.one * .5f, ppu, 0, SpriteMeshType.FullRect);
            art.Add(result);
            return result;
        }

        private SpriteRenderer Place(string id, Sprite sprite, Vector2 point, int order, float width = 1, float height = 1)
        {
            var sr = new GameObject(id).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(layer, false);
            sr.transform.localPosition = point;
            sr.transform.localScale = new Vector3(width, height, 1);
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        private void Awake()
        {
            layer = new GameObject("ForestScenery").transform;
            layer.SetParent(transform, false);
            BuildBrook();
            Sprite[] animals = {
                PixelArt(new[] { "00001201000","00001201200","00001221200","00002222210","00111222120","01222222221","22222221100","01222221000","00110111000" }, "b79383 fff2d6", 12),
                PixelArt(new[] { "000011100","000122130","000122113","101444400","112244400","011111000","003030000" }, "243956 599ed1 e7a547 fbe8ac", 12),
                PixelArt(new[] { "01111000000","12222100100","12112101210","01221012231","00110112221","00111224100","01112224100","00112221100","00011011000" }, "934120 ed873a 30251d ffe0a1", 12)
            };
            string[] names = { "WildRabbit", "Songbird", "RedSquirrel" };
            // Stagger habitats outside the central gathering rectangle and portal approaches.
            Vector2[] homes = { new(-19, 1), new(14, 8), new(26, 3), new(18, -2), new(-28, 7), new(-14, 8) };
            int count = dice.Next(3, 7);
            for (int i = 0; i < count; i++)
            {
                int kind = i % 3;
                Vector2 start = homes[i] + new Vector2(Range(-2, 2), Range(-1, 1));
                var sr = Place(names[kind], animals[kind], start, 3);
                visitors.Add(new Visitor { body = sr, kind = kind, home = homes[i], to = start, wait = Range(.1f, 1.8f) });
            }
        }

        private void BuildBrook()
        {
            Sprite rock = PixelArt(new[] { "00011111000","00122222100","01223332210","12233333331","13333444441","01444444410" }, "37494b a7b49a 70877a 485e5b", 9);
            Sprite current = PixelArt(new[] { "12344321" }, "476d67 509fa6 67c8cb 94e4db", 1);
            Sprite glint = PixelArt(new[] { "1" }, "e0ffef", 1);
            // Curving shallows terminate at the existing WaterZone north bank.
            for (int i = 0; i < 36; i++)
            {
                float t = i / 35f;
                float x = -4.5f * Mathf.SmoothStep(0, 1, t) + .65f * Mathf.Sin(6.28f * t);
                Place("Brook", current, new Vector2(x, 4.45f + t * 3.5f), 1, .22f + .06f * t, .12f);
            }
            for (int i = 0; i < 10; i++)
                Place("MossRock", rock, new Vector2(-7.4f + i * .64f, 9.75f - (i % 2) * .45f), 1, 1.6f, 2.6f);
            Place("Falls", current, new Vector2(-4.5f, 9.15f), 2, .33f, 2.9f);
            for (int i = 0; i < 8; i++)
                spray.Add(Place("Cascade", glint, new Vector2(-5.38f + .25f * i, 9), 3, .075f, .42f).transform);
            for (int i = 0; i < 13; i++)
                Place("Foam", glint, new Vector2(-5.62f + .18f * i, 7.8f + .1f * Mathf.Sin(i)), 3, .23f, .14f);
            foreach (Vector2 point in new Vector2[] { new(-6, 7.8f), new(-3, 8), new(-1.9f, 7.6f), new(-3.8f, 5.7f),
                new(1.6f, 5), new(-25, 3), new(22, 8), new(30, 1), new(-17, -9), new(16, -9) })
            {
                Place("MossRock", rock, point, 2, 1.35f, 1.35f);
                Place("Pebble", rock, point + new Vector2(.88f, -.26f), 2, .6f, .6f);
            }
        }

        private void Update()
        {
            for (int i = 0; i < spray.Count; i++)
                spray[i].localPosition = new Vector3(-5.38f + .25f * i, 10.35f - Mathf.Repeat(Time.time * 3 + i * .91f, 2.4f));
            foreach (Visitor v in visitors)
            {
                if (v.wait > 0)
                {
                    v.wait -= Time.deltaTime;
                    if (v.wait > 0) continue;
                    v.from = v.to;
                    v.to = v.home + new Vector2(Range(-3, 3), Range(-1.5f, 1.5f));
                    v.body.flipX = v.to.x < v.from.x;
                    v.length = Mathf.Max(.45f, Vector2.Distance(v.from, v.to) / (v.kind == 1 ? 3.5f : 2f));
                    v.elapsed = 0;
                }
                v.elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(v.elapsed / v.length);
                Vector2 p = Vector2.Lerp(v.from, v.to, t);
                float lift = v.kind == 1 ? .95f * Mathf.Sin(Mathf.PI * t)
                    : (v.kind == 0 ? .28f : .08f) * Mathf.Abs(Mathf.Sin(Mathf.PI * t * Mathf.Ceil(v.length * 3)));
                v.body.transform.localPosition = p + Vector2.up * lift;
                if (t >= 1) v.wait = Range(.8f, 4f);
            }
        }

        private void OnDestroy()
        {
            if (layer) Destroy(layer.gameObject);
            foreach (Sprite sprite in art)
            {
                Destroy(sprite.texture);
                Destroy(sprite);
            }
        }
    }
}
