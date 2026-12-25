using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// How the weapon goes in a hero's blow, as one movement and not as a row of poses (owner 2026-12-26: a blow must not jerk). All of it follows from
    /// where the weapon points. Above the horizontal the arm is in line with it, below it the wrist bends. A cut keeps the same time as the light
    /// painted behind it (Doc/Dev/PixelArt/skills.py: crescent), so the blade is always at its front edge.
    /// </summary>
    public static class WorldSwing
    {
        /// <summary>How many pictures of the arms there are for it.</summary>
        public const int Poses = 17;

        /// <summary>The weapon stays where the blow ended until <see cref="Rest"/>, so the next one goes on from there; without a next one it is put away.</summary>
        public const float Rest = .42f, Away = .54f;
        private const int Round = 14;
        private const float Step = 12f, First = -120f, Wrist = .57f, Steep = 20f, Plain = .26f;

        // The near hand in each picture, in pixels of the drawing (folk.py: ARC): fourteen round the shoulder, every twelve degrees from behind the head
        // down to the ground, and three for a thrust, from the hip outwards. Stretched all the way it is one of the fourteen again.
        private static readonly Vector2[] Hands =
        {
            new(3f, 16f), new(7f, 12f), new(11f, 10f), new(15f, 9f), new(20f, 10f), new(24f, 11f), new(28f, 14f), new(30f, 18f), new(31f, 22f), new(32f, 26f), new(32f, 30f), new(30f, 34f), new(29f, 37f), new(27f, 40f),
            new(9f, 33f), new(17f, 31f), new(25f, 30f)
        };

        /// <summary>Where the near hand is in one of the pictures, counted from the top left.</summary>
        public static Vector2 Hand(int pose) => Hands[pose];

        /// <summary>Where a weapon points, in degrees: 0 ahead, -90 up, 90 down; and how far the arm is stretched, from 0 at the hip to 3.</summary>
        public readonly struct Grip
        {
            public readonly float Points, Reach;

            public Grip(float points, float reach) => (Points, Reach) = (points, reach);

            /// <summary>Which of the pictures belongs to it.</summary>
            public int Pose => Reach < 2.5f ? Round + Mathf.Max(0, Mathf.RoundToInt(Reach)) : Mathf.Clamp(Mathf.RoundToInt(((Points < 0f ? Points : Points * Wrist) - First) / Step), 0, Round - 1);
        }

        // Led there; cutting through what is in the way, quick at first like the painted light; or falling faster and faster.
        internal enum Gait { Lead, Cut, Fall }

        internal readonly struct Move
        {
            public readonly float Until;
            public readonly Grip To;
            public readonly Gait How;

            public Move(float until, float points, float reach, Gait how) => (Until, To, How) = (until, new Grip(points, reach), how);
        }

        // How high and how far ahead the figure leaps, when it is down, until when it stays there, and when it is back on the spot.
        internal readonly struct Jump
        {
            public readonly float High, Ahead, Down, Stays, Back;

            public Jump(float high, float ahead, float down, float back, float stays = 0f) => (High, Ahead, Down, Back, Stays) = (high, ahead, down, back, Mathf.Max(down, stays));
        }

        /// <summary>One way to strike.</summary>
        public sealed class Blow
        {
            /// <summary>After how many seconds its light begins, when the foe is struck, and when it has been seen through.</summary>
            public readonly float Light, Lands, Over;

            /// <summary>Where the weapon comes from when the hands were empty before.</summary>
            public readonly Grip From;

            private readonly Jump jump;
            private readonly Move[] moves;

            internal Blow(float light, float lands, Grip from, Jump jump, params Move[] way)
            {
                (Light, Lands, From, this.jump) = (light, lands, from, jump);
                Over = Mathf.Max(jump.Back, Plain);
                Grip end = way[^1].To;
                moves = new Move[way.Length + 2];
                way.CopyTo(moves, 0);
                moves[^2] = Lead(Rest, end.Points, end.Reach);
                moves[^1] = Lead(Away, -45f, 0f);
            }

            /// <summary>Where the weapon is by now. It started from <paramref name="first"/>, and all of it is aimed so many degrees lower.</summary>
            public Grip At(float age, Grip first, float lower)
            {
                Grip at = first;
                float since = 0f;
                foreach (Move move in moves)
                {
                    if (age < move.Until)
                    {
                        float k = Mathf.Clamp01((age - since) / (move.Until - since));
                        k = move.How switch { Gait.Cut => 1f - (1f - k) * (1f - k) * (1f - k), Gait.Fall => k * k, _ => k * k * (3f - 2f * k) };
                        at = new Grip(Mathf.Lerp(at.Points, move.To.Points, k), Mathf.Lerp(at.Reach, move.To.Reach, k));
                        break;
                    }
                    (at, since) = (move.To, move.Until);
                }
                lower *= Mathf.Clamp01((Away - age) / (Away - Rest));
                return new Grip(at.Points + lower, Mathf.Abs(lower) > Steep ? 3f : at.Reach);
            }

            /// <summary>How far the figure is ahead of the spot and above it.</summary>
            public Vector2 Leap(float age)
            {
                if (jump.Down <= 0f) return Vector2.zero;
                float up = Mathf.Clamp01(age / jump.Down), home = Mathf.InverseLerp(jump.Stays, jump.Back, age);
                return new Vector2(jump.Ahead * up * (1f - home * home * (3f - 2f * home)), jump.High * 4f * up * (1f - up));
            }
        }

        private static Move Lead(float until, float points, float reach = 3f) => new(until, points, reach, Gait.Lead);
        private static Move Cut(float until, float points, float reach = 3f) => new(until, points, reach, Gait.Cut);
        private static Move Fall(float until, float points) => new(until, points, 3f, Gait.Fall);

        private static readonly Grip Shoulder = new(-70f, 3f), Hip = new(0f, 1f);
        private static readonly Jump None = default;

        // For each hero the blow, the one that comes back the other way, and the great one that is kept for bosses.
        private static readonly Blow[] Merchant =
        {
            new(.033f, .085f, Shoulder, None, Lead(.033f, -112f), Cut(.224f, 46f)),
            new(.033f, .085f, Shoulder, None, Lead(.033f, 112f), Cut(.224f, -46f)),
            new(0f, .164f, Shoulder, new Jump(.35f, .1f, .17f, .38f), Lead(.09f, -104f), Lead(.11f, -110f), Fall(.164f, 26f), Cut(.21f, 12f), Lead(.34f, 22f))
        };
        private static readonly Blow[] Warrior =
        {
            new(.033f, .085f, Shoulder, None, Lead(.033f, -118f), Cut(.224f, 48f)),
            new(.033f, .085f, Shoulder, None, Lead(.033f, 118f), Cut(.224f, -48f)),
            new(0f, .14f, Shoulder, new Jump(.8f, .5f, .2f, .38f), Lead(.08f, -140f), Cut(.23f, 22f), Lead(.34f, 26f))
        };
        // The bow is pushed out and kicks back; the great shot is aimed from above, on the way back out of reach.
        private static readonly Blow[] Archer =
        {
            new(.05f, .05f, Hip, None, Lead(.02f, 3f, 0f), Cut(.05f, 0f), Cut(.09f, -10f, 2f), Lead(.2f, 0f)),
            new(.05f, .05f, Hip, None, Lead(.02f, 6f, 1f), Cut(.05f, 0f), Cut(.09f, 9f, 2f), Lead(.22f, -2f)),
            new(.06f, .06f, Shoulder, new Jump(.3f, -.55f, .2f, .38f), Lead(.03f, -56f), Cut(.06f, 0f), Cut(.1f, -14f, 2f), Lead(.24f, 0f))
        };
        // The staff calls and then points; the next time it is held up high.
        private static readonly Blow[] Mage =
        {
            new(0f, .15f, Shoulder, None, Lead(.06f, -104f), Lead(.15f, -8f)),
            new(0f, .15f, Shoulder, None, Lead(.11f, -96f), Lead(.3f, -102f)),
            new(0f, .2245f, Shoulder, new Jump(.45f, 0f, .36f, .38f), Lead(.07f, -100f), Lead(.16f, -106f), Fall(.2245f, 24f), Lead(.34f, 16f))
        };
        // A hammer is lifted, falls with its whole weight, together with the sword of light, and springs up a little from the ground.
        private static readonly Blow[] Paladin =
        {
            new(.016f, .13f, Shoulder, None, Lead(.07f, -132f), Fall(.13f, 24f), Cut(.17f, 10f), Lead(.3f, 20f)),
            new(.016f, .13f, Shoulder, None, Lead(.078f, -92f), Fall(.13f, 24f), Cut(.17f, 4f), Lead(.3f, 20f)),
            new(0f, .2f, Shoulder, new Jump(.6f, .25f, .2f, .38f), Lead(.1f, -132f), Lead(.135f, -138f), Fall(.2f, 24f), Cut(.25f, 6f), Lead(.36f, 20f))
        };
        private static readonly Blow[] Assassin =
        {
            new(.02f, .08f, Shoulder, None, Lead(.03f, -86f), Cut(.11f, 48f), Cut(.21f, -52f)),
            new(.035f, .09f, Shoulder, None, Lead(.045f, 62f), Cut(.125f, -58f), Cut(.225f, 50f)),
            new(0f, .1f, Shoulder, new Jump(.12f, 1.1f, .09f, .4f, .28f), Lead(.03f, -86f), Cut(.08f, 50f), Cut(.13f, -60f), Cut(.18f, 50f), Cut(.23f, -60f), Cut(.29f, 50f))
        };
        // The spear is thrust out from the hip, then up from below, and at a boss from the height of a leap.
        private static readonly Blow[] Dragon =
        {
            new(.04f, .1f, Hip, None, Lead(.04f, -4f, 0f), Cut(.11f, 0f), Lead(.36f, 2f)),
            new(.045f, .1f, Hip, None, Lead(.045f, 46f), Cut(.12f, -12f), Lead(.3f, -6f)),
            new(0f, .15f, Hip, new Jump(.95f, .45f, .24f, .38f), Lead(.06f, -34f, 0f), Cut(.12f, -14f), Lead(.24f, 10f), Lead(.36f, 4f))
        };

        public static Blow Of(string hero, bool back = false, bool great = false) =>
            (hero switch { "HR001" => Warrior, "HR002" => Archer, "HR003" => Mage, "HR004" => Paladin, "HR005" => Assassin, "HR006" => Dragon, _ => Merchant })[great ? 2 : back ? 1 : 0];
    }
}
