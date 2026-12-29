using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace FantasyMerchant.Sea
{
    /// <summary>One of the three hulls of the Overdue Fleet: deck, crew, near side, red sails and foam. It sails where it is told to, and round every island.</summary>
    public sealed class SeaShip : MonoBehaviour
    {
        private const float P = WorldArt.PixelsPerUnit, TurnSeconds = .5f, Gathers = 5f, SailFps = 6f, FoamFps = 8f, CrewFps = 4.2f;

        private Transform sway;
        private SpriteRenderer back, sail, foam;
        private readonly SpriteRenderer[] front = new SpriteRenderer[2];
        private readonly Sprite[][] backs = new Sprite[2][], sails = new Sprite[2][], foams = new Sprite[2][];
        private readonly List<(string who, SpriteRenderer body, Sprite[] frames, Vector2 at)> crew = new();
        private int way = 1, goal = 1, round = 1;
        private float turn = 1f, clock, size;

        public bool Flagship { get; private set; }
        /// <summary>1 when the bow is to the right, -1 to the left.</summary>
        public int Way => way;
        /// <summary>Where it is, from the middle of the sea, and how fast it goes.</summary>
        public Vector2 At { get; private set; }
        public Vector2 Going { get; private set; }
        /// <summary>From where it shoots.</summary>
        public Vector2 Gun => At + new Vector2(.6f * way, .5f) * size;

        public static SeaShip Build(Transform sea, string kind, string name, Vector2 at, int way)
        {
            var ship = new GameObject(name).AddComponent<SeaShip>();
            ship.transform.SetParent(sea, false);
            ship.Flagship = kind == "big";
            ship.size = ship.Flagship ? 1f : .66f;
            (ship.At, ship.way, ship.goal) = (at, way, way);
            ship.Make(kind, name == "SecondReminder" ? "front2" : kind == "big" ? "front" : "front1");
            return ship;
        }

        private void Make(string kind, string side)
        {
            gameObject.AddComponent<SortingGroup>().sortingOrder = WorldArt.Standing;
            sway = new GameObject("Sway").transform;
            sway.SetParent(transform, false);
            clock = At.x * .37f;
            for (int i = 0; i < 2; i++)
            {
                string s = i == 0 ? "_r" : "_l";
                backs[i] = SeaArt.Frames("lf_" + kind + "_back" + s);
                sails[i] = SeaArt.Frames("lf_" + kind + "_sail" + s);
                foams[i] = SeaArt.Frames("lf_" + kind + "_foam" + s);
            }
            back = SeaArt.Put(sway, "Deck", null, Vector2.zero, 0);
            sail = SeaArt.Put(sway, "Sails", null, Vector2.zero, 1);
            for (int i = 0; i < 2; i++)
            {
                string id = "lf_" + kind + "_" + side + (i == 0 ? "_r" : "_l");
                front[i] = SeaArt.Put(sway, "Side" + i, SeaArt.Get(id), Vector2.zero, 3);
                WorldGlow.With(front[i], SeaArt.Lamps(id));
            }
            foam = SeaArt.Put(sway, "Foam", null, Vector2.zero, 4);
            if (Flagship)
            {
                Man(SeaPeople.Carry, new Vector2(-42f, 42f));
                Man(SeaPeople.Ditto, new Vector2(30f, 42f));
                Man(SeaPeople.Margo, new Vector2(92f, 46f));
            }
            Show();
        }

        private void Man(string who, Vector2 dots) => crew.Add((who, SeaArt.Put(sway, who, null, dots / P, 2), SeaArt.Frames(who), dots / P));

        /// <summary>Where somebody of the crew stands; the ship itself when they are not aboard.</summary>
        public Transform Of(string who)
        {
            foreach (var one in crew) if (one.who == who) return one.body.transform;
            return transform;
        }

        /// <summary>Whether this hull has water under it there.</summary>
        public bool Floats(Vector2 at, bool noNameThere) => Floats(at, size, noNameThere);

        public static bool Floats(Vector2 at, float size, bool noNameThere) => SeaShores.Open(at + Vector2.down * (.5f * size), 6.8f * size, 1.3f * size + .5f, noNameThere);

        /// <summary>Goes on for this long the way it is told to. Where land lies before the bow it feels its way round, always on the same side.</summary>
        public void Sail(Vector2 wish, float dt, bool noNameThere)
        {
            Going = Vector2.MoveTowards(Going, wish, Gathers * dt);
            Vector2 step = Going * dt;
            if (Floats(At + step, noNameThere)) At += step;
            else
            {
                bool gone = false;
                for (int i = 1; i <= 7 && !gone; i++)
                    for (int side = 0; side < 2 && !gone; side++)
                    {
                        int to = side == 0 ? round : -round;
                        float a = i * to * 20f * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
                        var along = At + new Vector2(step.x * c - step.y * s, step.x * s + step.y * c) * .8f;
                        if (!Floats(along, noNameThere)) continue;
                        At = along;
                        round = to;
                        gone = true;
                    }
                if (!gone) Going *= .5f;
            }
            if (Mathf.Abs(Going.x) > 1f) Face(Going.x > 0f ? 1 : -1);
        }

        /// <summary>Makes room at once, when there is water there.</summary>
        public bool Yield(Vector2 to, bool noNameThere)
        {
            if (!Floats(to, noNameThere)) return false;
            At = to;
            return true;
        }

        public void Face(int to)
        {
            if (to == goal) return;
            goal = to;
            turn = turn < 1f ? 1f - turn : 0f;
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            clock += dt;
            if (turn < 1f)
            {
                turn = Mathf.Min(1f, turn + dt / TurnSeconds);
                if (turn >= .5f) way = goal;
            }
            Show();
        }

        private void Show()
        {
            int i = way > 0 ? 0 : 1;
            transform.localPosition = At;
            sway.localScale = new Vector3(turn < 1f ? Mathf.Max(.12f, Mathf.Abs(Mathf.Cos(turn * Mathf.PI))) : 1f, 1f, 1f);
            sway.localPosition = new Vector3(0f, Mathf.Round(Mathf.Sin(clock * 1.3f) * .1f * P) / P);
            sway.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(clock * 1.1f + .8f) * 1.1f);
            back.sprite = Frame(backs[i], 0f);
            sail.sprite = Frame(sails[i], clock * SailFps);
            foam.sprite = Frame(foams[i], clock * FoamFps);
            front[0].enabled = i == 0;
            front[1].enabled = i == 1;
            for (int n = 0; n < crew.Count; n++)
            {
                var (_, body, frames, at) = crew[n];
                body.sprite = Frame(frames, clock * CrewFps + n * 1.7f);
                body.transform.localPosition = new Vector3(at.x * way, at.y);
            }
        }

        private static Sprite Frame(Sprite[] frames, float at) => frames.Length == 0 ? null : frames[(int)Mathf.Repeat(at, frames.Length) % frames.Length];
    }
}
