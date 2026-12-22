using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    // Lake only. Ambient movement never consumes the fishing or event RNG.
    [DisallowMultipleComponent]
    public sealed class LakeShoreLife : MonoBehaviour
    {
        private readonly System.Random rng = new System.Random();
        private readonly List<Sprite> art = new List<Sprite>();
        private readonly List<Motion> motions = new List<Motion>();
        private Transform layer;
        private enum Kind { Wave, Gull, Fish }
        private sealed class Motion
        {
            public Kind kind;
            public SpriteRenderer body, ripple;
            public Vector2 home;
            public float age, duration, direction;
        }

        private float Range(float a, float b) => Mathf.Lerp(a, b, (float)rng.NextDouble());

        private Sprite Draw(float ppu, string colors, params string[] rows)
        {
            int w = rows[0].Length, h = rows.Length;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            var palette = new List<Color> { Color.clear };
            foreach (string hex in colors.Split(' '))
            {
                ColorUtility.TryParseHtmlString("#" + hex, out var value);
                palette.Add(value);
            }
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    tex.SetPixel(x, h - y - 1, palette[rows[y][x] - '0']);
            tex.Apply(false, true);
            var sprite = Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.one * .5f, ppu, 0, SpriteMeshType.FullRect);
            art.Add(sprite);
            return sprite;
        }

        private SpriteRenderer Place(string id, Sprite sprite, Vector2 point, float scale, int order)
        {
            var sr = new GameObject(id).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(layer, false);
            sr.transform.localPosition = point;
            sr.transform.localScale = Vector3.one * scale;
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        private void Awake()
        {
            layer = new GameObject("LakeShoreLife").transform;
            layer.SetParent(transform, false);
            var palm = Draw(6, "165648 248961 62b854 b7d763 764128 bd783b f3bb55",
                "00033000000033000","00023330000332000","00002233003320000",
                "00333322332233300","03222233233322230","32003332222333023",
                "10032215551223001","00221056560012200","00210005600001200",
                "00100005600000100","00000005600000000","00000056500000000",
                "00000056000000000","00000057000000000","00000565000000000",
                "00000560000000000","00000570000000000","00005665000000000",
                "00005555000000000");
            var stone = Draw(8, "474356 67647a 928995 c1b3a9 e2d2ac",
                "000044440000","004455544000","044443334400","043333322310",
                "133232222210","122222211111","011111111110");
            Vector2[] palms = { new(-30,6),new(-27,7),new(-24,5),new(-21,7),new(-17,6),new(-13,7),
                new(-9,6),new(-5,7),new(-1,6),new(3,7),new(7,6),new(11,7),new(15,6),new(19,7),
                new(23,6),new(27,7),new(30,5),new(-28,1),new(-23,-1),new(-30,-5),new(-25,-7),
                new(-20,-6),new(-15,-8),new(-10,-7),new(-5,-8),new(1,-8),new(5.6f,-9.1f),
                new(10,.4f),new(15,.5f),new(21,.35f),new(26,.5f),new(30.5f,-4) };
            foreach (var p in palms)
            {
                float size = .8f + .28f * Mathf.PerlinNoise(p.x + 32, p.y + 10.5f);
                var tree = Place("CoconutPalm", palm, p + new Vector2(.31f, 1.25f) * size, size, 4);
                tree.tag = WorldMovementTagDefinitions.Solid;
                var trunk = tree.gameObject.AddComponent<BoxCollider2D>();
                trunk.offset = new Vector2(-.31f, -.52f);
                trunk.size = new Vector2(.72f, 1.96f);
            }
            Vector2[] rocks = { new(-30,2.9f),new(-26,5.2f),new(-22,6),new(-19,5),new(-11,7.8f),
                new(-7,5.8f),new(1,7.8f),new(5,6.1f),new(13,6.7f),new(20,5.7f),new(25,7),
                new(30,2),new(-29,-1),new(-24,-3.3f),new(-18,-7.5f),new(-13,-6.8f),
                new(-7,-8.6f),new(-2,-7.8f),new(3,-8.8f),new(9,.55f),new(17,.15f),
                new(23,.3f),new(28,.3f),new(30.6f,-7.7f) };
            foreach (var p in rocks)
                for (int j = 0; j < 2; j++)
                {
                    var rock = Place("ShoreBoulder", stone, p + new Vector2(j * 1.04f, -j * .32f),
                        j == 0 ? 1.06f : .65f, 3);
                    rock.tag = WorldMovementTagDefinitions.Solid;
                    rock.gameObject.AddComponent<BoxCollider2D>().size = stone.bounds.size;
                }

            var wave = Draw(7, "8cdedb e3fff4", "000222000022200","022111222211120","110000011000011");
            var bird = Draw(9, "465369 fff9e6 e5a53d", "10000000001","02100000120","00212221200","00012121000","00000230000");
            var fish = Draw(10, "204564 2c99aa b1f6eb ffd076","0000110000","1001222110","1212333211","0122333332","1001444410","0000011000");
            for (int row = 0; row < 4; row++)
                for (int col = 0; col < 7; col++)
                    Add(Kind.Wave, wave, new Vector2(8.75f + col * 3.02f, -2.5f - row * 2.19f), Range(2.6f, 5), Range(0, 2.5f));
            for (int i = 0; i < 6; i++)
                Add(Kind.Gull, bird, new Vector2(0, i % 2 == 0 ? 4.5f : -2.5f), Range(17, 30), i * 2.7f);
            int index = 0;
            foreach (var p in new Vector2[] { new(11,-3.4f),new(17,-3.6f),new(24,-4),new(13,-8.8f),new(22,-8.7f),new(26,-8) })
            {
                var jump = Add(Kind.Fish, fish, p, 1.05f, -1 - index++ * 1.9f);
                jump.ripple = Place("Splash", wave, p, .6f, 3);
                jump.ripple.enabled = false;
            }
        }

        private Motion Add(Kind kind, Sprite sprite, Vector2 p, float duration, float age)
        {
            var m = new Motion { kind = kind, body = Place(kind.ToString(), sprite, p, 1, kind == Kind.Gull ? 6 : 2),
                home = p, age = age, duration = duration, direction = rng.Next(2) == 0 ? -1 : 1 };
            m.body.enabled = age >= 0;
            motions.Add(m);
            return m;
        }

        private void Update()
        {
            foreach (var m in motions)
            {
                m.age += Time.deltaTime;
                float t = Mathf.Repeat(m.age / m.duration, 1);
                Transform tr = m.body.transform;
                if (m.kind == Kind.Wave)
                {
                    Vector2 p = m.home + new Vector2(.36f * Mathf.Sin(2 * Mathf.PI * t), 1.18f * t);
                    tr.localPosition = p;
                    m.body.color = new Color(1, 1, 1, .64f * Mathf.Sin(Mathf.PI * t));
                    m.body.enabled = p.x > 22 || p.y > -4 || p.y < -7.6f;
                }
                else if (m.kind == Kind.Gull)
                {
                    tr.localPosition = m.home + new Vector2(m.direction * (t - .5f) * 66, .84f * Mathf.Sin(19 * t));
                    tr.localScale = new Vector3(1, .8f + .27f * Mathf.Sin(m.age * 8), 1);
                }
                else
                {
                    m.body.enabled = m.age >= 0 && m.age < m.duration;
                    if (m.body.enabled)
                    {
                        tr.localPosition = m.home + new Vector2(m.direction * (t - .5f) * 2.2f, 4.4f * t * (1 - t));
                        m.body.flipX = m.direction < 0;
                        tr.localRotation = Quaternion.Euler(0, 0, m.direction * (55 - 110 * t));
                    }
                    float after = m.age - m.duration;
                    m.ripple.enabled = after >= 0 && after < .5f;
                    if (m.ripple.enabled)
                    {
                        m.ripple.transform.localPosition = m.home + Vector2.right * (1.1f * m.direction);
                        m.ripple.transform.localScale = Vector3.one * (.45f + after);
                        m.ripple.color = new Color(1, 1, 1, 1 - 2 * after);
                    }
                    if (after >= .5f)
                    {
                        m.age = -Range(7, 15);
                        m.direction = -m.direction;
                    }
                }
            }
        }

        private void OnDestroy()
        {
            if (layer) Destroy(layer.gameObject);
            foreach (var sprite in art) { Destroy(sprite.texture); Destroy(sprite); }
        }
    }
}
