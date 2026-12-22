using System.Collections.Generic;
using UnityEngine;
using FantasyMerchant.World;

namespace FantasyMerchant.Map
{
    // Only the banks, falls and large rocks block movement. Wildlife is decorative.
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

        public static readonly Vector2 BridgeCenter = new Vector2(-2.25f, 6.2f);
        public const float DeckWidth = 6.5f;
        public const float DeckDepth = 1.6f;

        public static bool KeepClear(Vector2 point)
        {
            Vector2 d = point - BridgeCenter;
            if (Mathf.Abs(d.x) <= DeckWidth / 2 + 2f && Mathf.Abs(d.y) <= DeckDepth / 2 + 1f) return true;
            // Leave the lake approach, east/west route and existing pool clear.
            Vector3 pool = ForestZoneExpandedLayoutRules.WaterZoneLocalPosition;
            Vector3 size = ForestZoneExpandedLayoutRules.WaterZoneScale;
            return point.y <= -5f || (Mathf.Abs(point.x - pool.x) < size.x / 2 + .8f
                && Mathf.Abs(point.y - pool.y) < size.y / 2 + .9f);
        }

        private static void Solid(SpriteRenderer sr)
        {
            sr.gameObject.tag = WorldMovementTagDefinitions.Solid;
            var box = sr.gameObject.AddComponent<BoxCollider2D>();
            box.size = sr.sprite.bounds.size;
            box.isTrigger = false;
        }

        private void BuildBridge()
        {
            Sprite plank = PixelArt(new[] { "11111", "12221", "23332", "23432", "23442",
                "23332", "24332", "23332", "12221", "11111" }, "573625 915632 c78448 e5a967", 1);
            Sprite rail = PixelArt(new[] { "222", "111" }, "67412a e9b66e", 1);
            const int boards = 16;
            float pitch = DeckWidth / boards;
            for (int i = 0; i < boards; i++)
            {
                var sr = Place("TimberDeck", plank, BridgeCenter + Vector2.right * ((i + .5f) * pitch - DeckWidth / 2),
                    2, pitch / 5, DeckDepth / 10);
                sr.gameObject.tag = WorldMovementTagDefinitions.Bridge;
                sr.flipX = i % 2 == 0;
            }
            for (int side = -1; side <= 1; side += 2)
            {
                Vector2 edge = BridgeCenter + Vector2.up * (side * DeckDepth / 2);
                Solid(Place("TimberRail", rail, edge, 3, DeckWidth / 3, .065f));
                for (int i = 0; i <= 4; i++)
                    Place("TimberPost", rail, edge + Vector2.right * ((i - 2) * DeckWidth / 4), 4, .075f, .18f);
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
                var strip = Place("Brook", current, new Vector2(x, 4.45f + t * 3.5f), 1, .22f + .06f * t, .12f);
                if (Mathf.Abs(strip.transform.localPosition.y - BridgeCenter.y) > DeckDepth / 2)
                    Solid(strip);
            }
            for (int i = 0; i < 10; i++)
                Solid(Place("MossRock", rock, new Vector2(-7.4f + i * .64f, 9.75f - (i % 2) * .45f), 1, 1.6f, 2.6f));
            Solid(Place("Falls", current, new Vector2(-4.5f, 9.15f), 2, .33f, 2.9f));
            BuildBridge();
            for (int i = 0; i < 8; i++)
                spray.Add(Place("Cascade", glint, new Vector2(-5.38f + .25f * i, 9), 3, .075f, .42f).transform);
            for (int i = 0; i < 13; i++)
                Place("Foam", glint, new Vector2(-5.62f + .18f * i, 7.8f + .1f * Mathf.Sin(i)), 3, .23f, .14f);
            foreach (Vector2 point in new Vector2[] { new(-6, 7.8f), new(-3, 8), new(-1.9f, 7.6f), new(-6.5f, 4),
                new(4.8f, 3.8f), new(-25, 3), new(22, 8), new(31.5f, 1), new(-17, -9), new(16, -9) })
            {
                Solid(Place("MossRock", rock, point, 2, 1.35f, 1.35f));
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
