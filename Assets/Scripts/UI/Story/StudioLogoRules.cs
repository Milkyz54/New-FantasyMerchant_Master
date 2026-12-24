using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// The story the studio logo tells when the game is started, in seconds and in points of the owner's picture (998 x 992, y down).
    /// The times up to <see cref="Last"/> are painted into Born.png by Doc/Dev/StudioLogo/logo.py and must be the same there.
    /// </summary>
    public static class StudioLogoRules
    {
        public const float Width = 998f, Height = 992f;
        public const string LaunchScene = "Main";

        /// <summary>A star falls into the emerald, its light runs round the ring, the moon waxes, gold is poured into the R.</summary>
        public const float Star = .95f, Circle = 1.10f, Moonrise = 2.15f, Pour = 2.55f;

        /// <summary>The castle lights up, the river runs, two fairies write the name, then the smaller words arrive.</summary>
        public const float Lights = 3.55f, Stream = 3.75f, Write = 2.95f, Games = 4.60f, Motto = 5.25f, World = 5.95f, Last = 6.35f;

        /// <summary>Points a second that the writing goes outwards on either side.</summary>
        public const float Pace = 244f;

        /// <summary>All has arrived; the eye starts through the castle gate; how long that takes; how long the light takes to clear.</summary>
        public const float Settled = 7.2f, Leaves = 9.2f, Dive = 1.3f, HurriedDive = .7f, Clearing = .8f;

        /// <summary>A key pressed for something else a moment before does not end the logo unseen.</summary>
        public const float SkipAfter = .35f;

        /// <summary>A slow frame while the game is still loading does not eat a piece of the story.</summary>
        public const float LongestStep = 1f / 20f;

        /// <summary>Reference units to one point of the picture, at a screen of 1920 x 1080.</summary>
        public const float Unit = 1.1f;

        public static readonly Vector2 Ring = new Vector2(486f, 350f), Moon = new Vector2(497f, 273.5f), Gate = new Vector2(498f, 450f), Middle = new Vector2(490f, 457f);
        public static readonly Vector2 TopGem = new Vector2(490f, 87f), LowGem = new Vector2(490f, 583f), LeftStar = new Vector2(233f, 336f), RightStar = new Vector2(739f, 336f);

        /// <summary>The stars painted round the R, with their size.</summary>
        public static readonly Vector3[] Stars =
        {
            new Vector3(350, 226, 1f), new Vector3(371, 259, .5f), new Vector3(365, 323, .5f), new Vector3(354, 350, .75f), new Vector3(588, 183, .5f),
            new Vector3(628, 213, 1f), new Vector3(604, 196, .4f), new Vector3(643, 238, .4f), new Vector3(621, 325, .5f), new Vector3(600, 344, .75f),
        };

        /// <summary>A piece of Fairies.png: where it lies (from the top left) and the point it hangs on.</summary>
        public readonly struct Piece
        {
            public readonly float X, Y, W, H, PivotX, PivotY;

            public Piece(float x, float y, float w, float h, float px, float py) { X = x; Y = y; W = w; H = h; PivotX = px; PivotY = py; }
        }

        public const float SheetWidth = 512f, SheetHeight = 128f;

        public static readonly Dictionary<string, Piece> Pieces = new Dictionary<string, Piece>
        {
            { "LeftBody", new Piece(2, 2, 103, 94, 70, 19) },
            { "RightBody", new Piece(109, 2, 89, 87, 24, 19) },
            { "RightWings", new Piece(202, 2, 56, 63, 0, 58) },
            { "LeftWings", new Piece(262, 2, 63, 62, 62, 58) },
            { "Dust", new Piece(329, 2, 16, 16, 8.0f, 8.0f) },
        };

        /// <summary>Only a real start of the game shows the logo, not a scene opened by a test or by travelling.</summary>
        public static bool ShownAtLaunch(string scene, bool shownBefore) => !shownBefore && scene == LaunchScene;

        public static float Step(float delta) => Mathf.Clamp(delta, 0f, LongestStep);

        public static float Smooth(float from, float to, float t) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, t));

        /// <summary>Which point of the picture is in the middle of the screen, and how much larger than at rest it is seen.</summary>
        public static Vector3 Eye(float t)
        {
            float back = Smooth(Star - .1f, 3.15f, t);
            Vector2 focus = Vector2.Lerp(new Vector2(490f, 150f), Middle, back);
            float zoom = Mathf.Lerp(1.75f, 1f, back) + .035f * Smooth(4.4f, Leaves + Dive, t);
            if (t > Star) zoom += .05f * Mathf.Exp(-(t - Star) * 7f);
            return new Vector3(focus.x, focus.y, zoom);
        }

        /// <summary>The eye flies through the gate: <paramref name="u"/> goes from 0 to 1 while the gate comes to the middle and grows.</summary>
        public static Vector3 Through(Vector3 eye, float u)
        {
            float zoom = eye.z * Mathf.Exp(Mathf.Log(16f) * Mathf.Pow(Mathf.Clamp01(u), 2.1f));
            Vector2 off = (Gate - new Vector2(eye.x, eye.y)) * eye.z * (1f - Smooth(0f, .85f, u));
            Vector2 focus = Gate - off / zoom;
            return new Vector3(focus.x, focus.y, zoom);
        }

        /// <summary>How much of the screen the light behind the gate fills.</summary>
        public static float Flood(float u) => Smooth(.68f, .99f, u);

        /// <summary>Where the ring's two lights are; <paramref name="side"/> is -1 or 1.</summary>
        public static Vector2 RingLight(float t, int side)
        {
            float a = Mathf.PI * Mathf.Clamp01((t - Circle) / 1.25f);
            return Ring + 252f * new Vector2(Mathf.Sin(a) * side, -Mathf.Cos(a));
        }

        /// <summary>From nowhere above the picture into the top emerald.</summary>
        public static Vector2 FallingStar(float t)
        {
            float u = Mathf.Clamp01((t - .2f) / (Star - .2f));
            Vector2 from = new Vector2(990f, -250f), bend = new Vector2(700f, 40f);
            u *= u * (1.6f - .6f * u);
            return (1f - u) * (1f - u) * from + 2f * u * (1f - u) * bend + u * u * TopGem;
        }

        // ---- the fairies ------------------------------------------------------------------------------------------------------------
        public const float Born = 2.35f, Home = 5.75f;
        private const float Turn = Write + 1.6f, Centre = 490.5f;
        public static readonly Vector2 LeftHome = new Vector2(341f, 281f), RightHome = new Vector2(640f, 281f);

        /// <summary>Shoulders of the fairy on this side (-1 left, 1 right): out of the low emerald, along the name with the dust, and up to her place.</summary>
        public static Vector2 Fairy(float t, int side)
        {
            Vector2 at;
            if (t < Write)
            {
                float u = Mathf.InverseLerp(Born, Write, t);
                at = new Vector2(Centre - 58f * u * (.35f + .65f * u), Mathf.Lerp(583f, 676f, Mathf.SmoothStep(0f, 1f, u)));
            }
            else if (t < Turn) at = Line(t);
            else
            {
                float u = Mathf.Clamp01((t - Turn) / (Home - Turn)), v = 1f - u, third = (Home - Turn) / 3f;
                Vector2 a = Line(Turn), b = a + (Line(Turn) - Line(Turn - .01f)) / .01f * third, c = new Vector2(120f, 190f);
                u = Mathf.Lerp(u, u * (2f - u), .5f); v = 1f - u;
                at = v * v * v * a + 3f * v * v * u * b + 3f * v * u * u * c + u * u * u * LeftHome;
                float rest = Smooth(Home - .3f, Home + .8f, t);
                at += rest * new Vector2(1.6f * Mathf.Sin(t * 1.1f + side), 3.4f * Mathf.Sin(t * 1.9f + side * .8f));
            }
            if (side > 0) at.x = Centre * 2f - at.x;
            return at;
        }

        private static Vector2 Line(float t) => new Vector2(Centre - 58f - (t - Write) * Pace, 676f + 26f * Mathf.Sin((t - Write) * 5.5f));

        /// <summary>1 when she looks to the middle of the picture as she is painted, -1 when she flies the other way; in between she turns.</summary>
        public static float Facing(float t)
        {
            if (t < Write) return -1f;
            float speed = (Fairy(t + .02f, -1).x - Fairy(t - .02f, -1).x) / .04f;
            return Mathf.Lerp(Mathf.Clamp(speed / 90f, -1f, 1f), 1f, Smooth(Home - .55f, Home - .25f, t));
        }

        public static float FairySize(float t) => Smooth(Born, Born + .4f, t) * Mathf.Lerp(1.4f, 1f, Smooth(Turn, Home, t));

        /// <summary>How wide the wings are open (1 = as painted).</summary>
        public static float Wings(float t)
        {
            float calm = Smooth(Home - .4f, Home + .4f, t), beat = 7f * Mathf.Min(t, Home) + 2.4f * Mathf.Max(0f, t - Home);
            return 1f - Mathf.Lerp(.55f, .22f, calm) * (.5f - .5f * Mathf.Cos(beat * Mathf.PI * 2f));
        }

        // ---- light ------------------------------------------------------------------------------------------------------------------
        /// <summary>From new to full.</summary>
        public static float MoonAge(float t) => Smooth(Moonrise + .05f, Moonrise + 1.3f, t);

        /// <summary>The castle, the rocks and the bed of the river stand there dark before their light comes.</summary>
        public static float Shapes(float t) => Smooth(Moonrise + .35f, Moonrise + 1f, t);

        /// <summary>x: how far the band of light has come over the gold, y: how strong it is, z and w: where the wandering light hangs.</summary>
        public static Vector4 Shine(float t)
        {
            float first = Mathf.InverseLerp(Last + .3f, Last + 1.45f, t), second = Mathf.InverseLerp(Leaves - .75f, Leaves + .25f, t);
            float u = second > 0f ? second : first, strength = Mathf.Sin(Mathf.PI * u) * (second > 0f ? .7f : 1f);
            return new Vector4(Mathf.Lerp(60f, 1330f, u), Mathf.Max(0f, strength), 490f + 520f * Mathf.Cos(t * .9f + 2f), 330f + 380f * Mathf.Sin(t * .9f + 2f));
        }
    }
}
