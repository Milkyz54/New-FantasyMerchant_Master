using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>Everything in front of the studio logo that flies or glows: gold dust, stars, the lights on the ring and the two fairies.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class StudioLogoDust : MaskableGraphic
    {
        private struct Speck
        {
            public Vector2 At, Speed;
            public float Age, Life, Size, Phase;
            public bool Star;
            public Color Tint;
        }

        private struct Spark
        {
            public float Time, X, Y;
            public bool Silver;
        }

        private const int Most = 1100;
        private static readonly Color Gold = new Color(1f, .80f, .42f), Hot = new Color(1f, .93f, .72f), Pale = new Color(.72f, 1f, .84f), Green = new Color(.30f, 1f, .60f);

        private readonly List<Speck> specks = new List<Speck>(Most);
        private readonly List<Spark> births = new List<Spark>();
        private readonly UIVertex[] quad = new UIVertex[4];
        private System.Random dice = new System.Random(7);
        private Texture2D sheet;
        private float clock, through, owed, wink;
        private int next;
        private Vector3 eye = new Vector3(490f, 457f, 1f);
        private bool struck, right, low;

        public override Texture mainTexture => sheet ? sheet : base.mainTexture;

        public int Count => specks.Count;

        /// <summary>Reads out of the birth map where and when something of metal appears: each such point throws a spark.</summary>
        public void Fill(Texture2D pieces, Texture2D born)
        {
            sheet = pieces;
            Color32[] map = born.GetPixels32();
            for (int i = 0; i < 9500; i++)
            {
                int at = dice.Next(map.Length);
                Color32 c = map[at];
                if (c.a < 150) continue;
                int kind = Mathf.RoundToInt(c.b / 16f);
                births.Add(new Spark { Time = (c.r * 256 + c.g) / 2000f, X = at % born.width, Y = born.height - 1 - at / born.width, Silver = kind >= 10 && kind <= 13 });
            }
            births.Sort((a, b) => a.Time.CompareTo(b.Time));
            SetMaterialDirty();
        }

        public void Scatter(Vector2 at, int count)
        {
            for (int i = 0; i < count; i++) Throw(at + Any(7f), Any(26f) + new Vector2(0f, -8f), .5f + R() * .8f, 3f + R() * 5f, R() < .5f ? Gold : Hot, R() < .12f);
        }

        public void Tell(float seconds, float delta, float dive, Vector3 look)
        {
            clock = seconds;
            through = dive;
            eye = look;
            if (delta > 0f)
            {
                Move(delta);
                Make(delta);
            }
            SetVerticesDirty();
        }

        private float R() => (float)dice.NextDouble();

        private Vector2 Any(float far)
        {
            float a = R() * Mathf.PI * 2f, r = Mathf.Sqrt(R()) * far;
            return new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r);
        }

        private void Throw(Vector2 at, Vector2 speed, float life, float size, Color tint, bool star = false)
        {
            if (specks.Count >= Most) return;
            specks.Add(new Speck { At = at, Speed = speed, Life = life, Size = size, Tint = tint, Star = star, Phase = R() * 6.28f });
        }

        private void Move(float delta)
        {
            float slow = Mathf.Exp(-delta * 1.5f);
            for (int i = specks.Count - 1; i >= 0; i--)
            {
                Speck s = specks[i];
                s.Age += delta;
                if (s.Age >= s.Life)
                {
                    specks[i] = specks[specks.Count - 1];
                    specks.RemoveAt(specks.Count - 1);
                    continue;
                }
                if (!s.Star || s.Speed.sqrMagnitude > 1f)
                {
                    s.Speed = s.Speed * slow + new Vector2(Mathf.Sin(clock * 1.7f + s.Phase) * 10f, 20f) * delta;
                    s.At += s.Speed * delta;
                }
                specks[i] = s;
            }
        }

        private void Burst(Vector2 at, int count, float speed, Color tint)
        {
            for (int i = 0; i < count; i++) Throw(at, Any(speed), .5f + R() * 1.1f, 3f + R() * 6f, R() < .6f ? tint : Hot, R() < .15f);
        }

        private void Make(float delta)
        {
            if (clock > .2f && clock < StudioLogoRules.Star)
                for (int i = 0; i < 5; i++) Throw(StudioLogoRules.FallingStar(clock - delta * R()) + Any(4f), Any(20f), .4f + R() * .7f, 3f + R() * 6f, R() < .4f ? Pale : Hot);
            if (!struck && clock >= StudioLogoRules.Star) { struck = true; Burst(StudioLogoRules.TopGem, 90, 330f, Green); }
            if (!right && clock >= 1.72f) { right = true; Burst(StudioLogoRules.LeftStar, 26, 150f, Gold); Burst(StudioLogoRules.RightStar, 26, 150f, Gold); }
            if (!low && clock >= StudioLogoRules.Born) { low = true; Burst(StudioLogoRules.LowGem, 60, 240f, Green); }
            if (clock > StudioLogoRules.Circle && clock < StudioLogoRules.Circle + 1.25f)
                for (int side = -1; side <= 1; side += 2) for (int i = 0; i < 2; i++) Throw(StudioLogoRules.RingLight(clock - delta * R(), side) + Any(9f), Any(42f), .4f + R() * .8f, 3f + R() * 5f, Hot);

            for (; next < births.Count && births[next].Time <= clock; next++)
                if (clock - births[next].Time < .3f) Throw(new Vector2(births[next].X, births[next].Y), Any(24f) + new Vector2(0f, -20f), .4f + R() * .8f, 2.5f + R() * 4.5f, births[next].Silver ? Pale : Gold);

            if (clock > StudioLogoRules.Born + .1f && through <= 0f)
            {
                owed += delta * Mathf.Lerp(130f, 9f, StudioLogoRules.Smooth(StudioLogoRules.Home - .7f, StudioLogoRules.Home, clock));
                for (; owed >= 1f; owed--)
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float then = clock - delta * R();
                        Throw(StudioLogoRules.Fairy(then, side) + new Vector2(0f, 22f) + Any(16f), Any(22f) + new Vector2(0f, 16f), .5f + R() * 1.1f, 2.5f + R() * 5f, R() < .5f ? Gold : Hot, R() < .07f);
                    }
            }

            // Glitter on the gold that has cooled, and a few motes that drift through the picture.
            wink += delta;
            float every = clock < StudioLogoRules.Settled - .6f ? .11f : .055f;
            for (; wink > every; wink -= every)
            {
                if (next > 40)
                {
                    Spark on = births[dice.Next(next)];
                    if (clock - on.Time > .7f) Throw(new Vector2(on.X, on.Y), Vector2.zero, .35f + R() * .45f, 18f + R() * R() * 46f, on.Silver ? Pale : Hot, true);
                }
                if (R() < .3f) Throw(new Vector2(60f + R() * 880f, 120f + R() * 800f), new Vector2(R() * 16f - 8f, -14f - R() * 18f), 1.6f + R() * 1.6f, 2f + R() * 4f, Gold);
            }
        }

        // ---- drawing ----------------------------------------------------------------------------------------------------------------
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (!sheet) return;
            float t = clock, moon = StudioLogoRules.MoonAge(t);

            Light(mesh, "Glow", StudioLogoRules.Moon, 520f, Hot, .16f * moon);
            Light(mesh, "Glow", StudioLogoRules.TopGem, 250f, Green, Since(t, StudioLogoRules.Star) * (.34f + .16f * Mathf.Sin(t * 2.1f)));
            Light(mesh, "Glow", StudioLogoRules.LowGem, 200f, Green, Since(t, StudioLogoRules.Born) * (.28f + .14f * Mathf.Sin(t * 2.1f + 2f)));
            float gate = StudioLogoRules.Smooth(StudioLogoRules.Lights - .15f, StudioLogoRules.Lights + .35f, t);
            Light(mesh, "Glow", StudioLogoRules.Gate + new Vector2(0f, 6f), 170f, new Color(1f, .68f, .30f), gate * (.55f + .08f * Mathf.Sin(t * 9f) * Mathf.Sin(t * 5.3f)));

            if (t > .2f && t < StudioLogoRules.Star)
            {
                Vector2 at = StudioLogoRules.FallingStar(t);
                Light(mesh, "Glow", at, 260f, Pale, 1.3f);
                Light(mesh, "Flare", at, 120f, Hot, 1.4f, t * 2f);
            }
            Flash(mesh, StudioLogoRules.TopGem, t - StudioLogoRules.Star, 620f, Pale, 1f);
            Flash(mesh, StudioLogoRules.LeftStar, t - 1.72f, 260f, Hot, .8f);
            Flash(mesh, StudioLogoRules.RightStar, t - 1.72f, 260f, Hot, .8f);
            Flash(mesh, StudioLogoRules.LowGem, t - StudioLogoRules.Born, 420f, Pale, .9f);
            Flash(mesh, new Vector2(490f, 861f), t - StudioLogoRules.Last, 170f, Pale, .8f);
            // When the band of light has crossed the picture, the emeralds and the side stars answer.
            float answer = StudioLogoRules.Last + .5f;
            Flash(mesh, StudioLogoRules.TopGem, t - answer, 300f, Pale, .8f);
            Flash(mesh, StudioLogoRules.LeftStar, t - answer - .1f, 150f, Hot, .7f);
            Flash(mesh, StudioLogoRules.RightStar, t - answer - .5f, 150f, Hot, .7f);
            Flash(mesh, StudioLogoRules.LowGem, t - answer - .4f, 210f, Pale, .8f);

            float round = t - StudioLogoRules.Circle;
            if (round > 0f && round < 1.35f)
                for (int side = -1; side <= 1; side += 2)
                {
                    float fade = StudioLogoRules.Smooth(0f, .12f, round) * (1f - StudioLogoRules.Smooth(1.2f, 1.35f, round));
                    Vector2 at = StudioLogoRules.RingLight(t, side);
                    Light(mesh, "Glow", at, 300f, Gold, 1.5f * fade);
                    Light(mesh, "Flare", at, 130f, Hot, 1.3f * fade, t * 3f * side);
                }

            foreach (Vector3 star in StudioLogoRules.Stars)
            {
                float there = StudioLogoRules.Smooth(0f, .5f, t - StudioLogoRules.Moonrise - .5f - Mathf.Abs(star.x - 490f) / 500f), twinkle = .5f + .5f * Mathf.Sin(t * (2.2f + star.z) + star.x * 1.7f);
                Light(mesh, "Flare", star, (34f + 30f * twinkle) * star.z, Hot, there * (.15f + .75f * twinkle * twinkle));
            }

            foreach (Speck s in specks)
            {
                float u = s.Age / s.Life;
                if (s.Star) Light(mesh, "Flare", s.At, s.Size * (.6f + .4f * Mathf.Sin(u * Mathf.PI)), s.Tint, 1.2f * Mathf.Sin(u * Mathf.PI), s.Phase * .12f);
                else Light(mesh, "Dust", s.At, s.Size * (1f - .5f * u), s.Tint, (1f - u * u) * Mathf.Min(1f, u * 12f) * (.75f + .55f * Mathf.Sin(clock * 9f + s.Phase)) * 1.5f);
            }

            // Behind the gate there is light, and it comes nearer.
            if (through > 0f)
            {
                float near = Mathf.Pow(through, 1.7f), seen = 1f / (StudioLogoRules.Unit * eye.z);
                Light(mesh, "Glow", StudioLogoRules.Gate, Mathf.Lerp(300f, 9500f, near) * seen, new Color(1f, .76f, .38f), near * 11f);
                Light(mesh, "Flare", StudioLogoRules.Gate, Mathf.Lerp(200f, 2600f, near) * seen, Hot, through * 1.6f, through * .6f);
            }

            float size = StudioLogoRules.FairySize(t);
            if (size > .01f && through < .8f) for (int side = -1; side <= 1; side += 2) Fairy(mesh, t, side, size);
        }

        private void Fairy(VertexHelper mesh, float t, int side, float size)
        {
            Vector2 at = StudioLogoRules.Fairy(t, side), then = StudioLogoRules.Fairy(t - .04f, side);
            float turn = StudioLogoRules.Facing(t), lean = Mathf.Clamp((at.y - then.y) / .04f * .0009f, -.42f, .42f) * (1f - StudioLogoRules.Smooth(StudioLogoRules.Home - .3f, StudioLogoRules.Home, t));
            float flying = 1f - StudioLogoRules.Smooth(StudioLogoRules.Home - .5f, StudioLogoRules.Home + .3f, t);
            Light(mesh, "Glow", at + new Vector2(0f, 20f), 230f * size, Gold, .22f + .65f * flying);
            string name = side < 0 ? "Left" : "Right";
            // As painted, the left one looks to the right: leaning down turns her clockwise, the other one the other way.
            float angle = lean * -side * Mathf.Sign(turn);
            Put(mesh, StudioLogoRules.Pieces[name + "Wings"], at, new Vector2(size * turn * StudioLogoRules.Wings(t), size * (1f + .06f * (1f - StudioLogoRules.Wings(t)))), angle, Color.white, 1f + .25f * flying, 1f);
            Put(mesh, StudioLogoRules.Pieces[name + "Body"], at, new Vector2(size * turn, size), angle, Color.white, 1f + .15f * flying, 1f);
        }

        private static float Since(float t, float from) => StudioLogoRules.Smooth(from, from + .5f, t);

        private void Flash(VertexHelper mesh, Vector2 at, float age, float size, Color tint, float strength)
        {
            if (age < 0f || age > 1.4f) return;
            float up = Mathf.Min(1f, age * 14f), fade = up * Mathf.Exp(-age * 3.6f) * (1f - StudioLogoRules.Smooth(1f, 1.4f, age));
            Light(mesh, "Glow", at, size * (1.2f + .6f * age), tint, fade * strength * 1.7f);
            Light(mesh, "Flare", at, size * (.55f + .45f * fade), Color.white, fade * strength * 1.6f, age * .5f);
        }

        private void Light(VertexHelper mesh, string piece, Vector2 at, float size, Color tint, float strength, float angle = 0f)
        {
            if (strength < .004f) return;
            if (piece != "Dust")
            {
                Shine(mesh, at, size, tint, strength, angle, piece == "Flare" ? -2f : -1f);
                return;
            }
            StudioLogoRules.Piece p = StudioLogoRules.Pieces[piece];
            Put(mesh, p, at, Vector2.one * (size / p.W), angle, new Color(tint.r, tint.g, tint.b, Mathf.Min(1f, strength)), Mathf.Max(1f, strength), 0f);
        }

        /// <summary>A light that the shader reckons for itself.</summary>
        private void Shine(VertexHelper mesh, Vector2 at, float size, Color tint, float strength, float angle, float kind)
        {
            float unit = StudioLogoRules.Unit * eye.z, cos = Mathf.Cos(angle), sin = Mathf.Sin(angle);
            for (int i = 0; i < 4; i++)
            {
                float x = i == 1 || i == 2 ? 1f : -1f, y = i >= 2 ? 1f : -1f;
                Vector2 point = at + new Vector2(x * cos - y * sin, x * sin + y * cos) * (size * .5f);
                quad[i] = UIVertex.simpleVert;
                quad[i].position = new Vector3((point.x - eye.x) * unit, (eye.y - point.y) * unit);
                quad[i].color = new Color(tint.r, tint.g, tint.b, 1f);
                quad[i].uv0 = new Vector4(x, y, strength, kind);
            }
            mesh.AddUIVertexQuad(quad);
        }

        /// <param name="bright">Times the colour of the piece.</param>
        /// <param name="covers">1 lies over what is behind it, 0 only adds light.</param>
        private void Put(VertexHelper mesh, StudioLogoRules.Piece p, Vector2 at, Vector2 scale, float angle, Color tint, float bright, float covers)
        {
            float unit = StudioLogoRules.Unit * eye.z, cos = Mathf.Cos(angle), sin = Mathf.Sin(angle);
            for (int i = 0; i < 4; i++)
            {
                float x = i == 1 || i == 2 ? 1f : 0f, y = i >= 2 ? 1f : 0f, dx = (x * p.W - p.PivotX) * scale.x, dy = (y * p.H - p.PivotY) * scale.y;
                Vector2 point = at + new Vector2(dx * cos - dy * sin, dx * sin + dy * cos);
                quad[i] = UIVertex.simpleVert;
                quad[i].position = new Vector3((point.x - eye.x) * unit, (eye.y - point.y) * unit);
                quad[i].color = tint;
                quad[i].uv0 = new Vector4((p.X + x * p.W) / StudioLogoRules.SheetWidth, 1f - (p.Y + y * p.H) / StudioLogoRules.SheetHeight, bright, covers);
            }
            mesh.AddUIVertexQuad(quad);
        }
    }
}
