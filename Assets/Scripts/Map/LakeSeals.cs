using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// Seals that come out of the lake now and then, at no fixed time: they shuffle about the sand, doze, clap, and slide back into
    /// the water. Part of the scenery only: nothing to hit, feed or bump into, and they use dice of their own.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LakeSeals : MonoBehaviour
    {
        public const float ShoreY = -1.15f;                                  // the water's edge along the north beach
        private static readonly Rect Sand = Rect.MinMaxRect(9.2f, -.75f, 30.5f, 2.3f);
        private const float Speed = .62f;
        private const float Room = .85f;

        private enum Mood { Away, Coming, Resting, Walking, Clapping, Leaving }

        private sealed class Seal
        {
            public SpriteRenderer body, splash;
            public Sprite[] frames;
            public Mood mood;
            public Vector2 at, to;
            public float until, stay, splashed = 9f, phase;
            public Seal mother;
        }

        private readonly List<Seal> seals = new();
        private readonly System.Random rng = new();
        private Sprite[] rings;

        private float Range(float a, float b) => Mathf.Lerp(a, b, (float)rng.NextDouble());

        /// <summary>How many are on the sand now.</summary>
        public int Ashore
        {
            get
            {
                int n = 0;
                foreach (Seal s in seals) if (s.mood != Mood.Away) n++;
                return n;
            }
        }

        public void Settle(Transform layer)
        {
            rings = WorldArt.Frames("splash");
            Seal mother = Add(layer, "Seal0", "seal", null);
            Add(layer, "Seal1", "seal", null);
            Add(layer, "SealPup", "sealpup", mother);
        }

        /// <summary>Brings every seal out of the water at once.</summary>
        public void CallAshore()
        {
            foreach (Seal s in seals) if (s.mood == Mood.Away) s.until = 0f;
        }

        private Seal Add(Transform layer, string objectName, string id, Seal mother)
        {
            var s = new Seal { body = WorldArt.Place(layer, objectName, id, Sand.center), frames = WorldArt.Frames(id), mother = mother, phase = Range(0f, 5f) };
            if (!s.body || s.frames.Length < 6) return s;
            s.splash = WorldArt.Place(layer, objectName + "Splash", "splash", Sand.center, WorldArt.Flat);
            if (s.splash) s.splash.enabled = false;
            s.body.enabled = false;
            WorldBody.On(s.body.gameObject, id, s.body.sprite.bounds.size.x);
            s.until = Range(4f, 40f);
            seals.Add(s);
            return s;
        }

        private void Update()
        {
            foreach (Seal s in seals) Live(s);
        }

        private void Live(Seal s)
        {
            float dt = Time.deltaTime;
            s.until -= dt;
            if (s.mood is not (Mood.Away or Mood.Leaving)) s.stay -= dt;
            // The pup comes and goes with its mother.
            bool called = s.mother != null ? s.mother.mood is not (Mood.Away or Mood.Leaving) : s.until <= 0f;
            switch (s.mood)
            {
                case Mood.Away:
                    if (called) Come(s);
                    break;
                case Mood.Coming:
                case Mood.Walking:
                    if (Step(s, dt)) Rest(s);
                    break;
                case Mood.Leaving:
                    if (Step(s, dt * 1.3f)) Vanish(s);
                    break;
                default:
                    bool home = s.mother != null ? !called : s.stay <= 0f;
                    if (home) Head(s, new Vector2(s.at.x + Range(-1.2f, 1.2f), ShoreY - .5f), Mood.Leaving);
                    else if (s.until <= 0f) Next(s);
                    break;
            }
            Draw(s);
        }

        private void Come(Seal s)
        {
            float x = s.mother != null ? s.mother.at.x + Range(-1.4f, 1.4f) : Range(Sand.xMin + .6f, Sand.xMax - .6f);
            s.at = new Vector2(Mathf.Clamp(x, Sand.xMin, Sand.xMax), ShoreY - .5f);
            s.stay = Range(25f, 70f);
            Splash(s);
            Vector2 up = Choose(s, 2.2f);
            Head(s, up, Mood.Coming);
        }

        private void Next(Seal s)
        {
            double dice = rng.NextDouble();
            if (dice < .25)
            {
                s.mood = Mood.Clapping;
                s.until = Range(1.6f, 3.4f);
            }
            else if (dice < .8) Head(s, Choose(s, 3.4f), Mood.Walking);
            else Rest(s);
        }

        private void Rest(Seal s)
        {
            s.mood = Mood.Resting;
            s.until = Range(2f, 7f);
        }

        private void Vanish(Seal s)
        {
            Splash(s);
            s.mood = Mood.Away;
            s.until = Range(20f, 90f);
        }

        private void Splash(Seal s)
        {
            s.splashed = 0f;
            if (s.splash) s.splash.transform.localPosition = s.at;
        }

        // A spot the seal can reach in a straight line without crossing a palm, a parasol or another seal.
        private Vector2 Choose(Seal s, float reach)
        {
            Vector2 near = s.mother != null ? s.mother.at : s.at;
            for (int i = 0; i < 24; i++)
            {
                var p = new Vector2(near.x + Range(-reach, reach), Range(Sand.yMin, Sand.yMax));
                if (!Sand.Contains(p) || Mathf.Abs(p.x - s.at.x) < .5f || !LakeShoreLife.OpenSand(s.at, p, Room)) continue;
                bool taken = false;
                foreach (Seal other in seals) taken |= other != s && other.mood != Mood.Away && (other.at - p).sqrMagnitude < 2.2f;
                if (!taken) return p;
            }
            return new Vector2(s.at.x, Sand.yMin + .1f);
        }

        private static void Head(Seal s, Vector2 to, Mood mood)
        {
            s.to = to;
            s.mood = mood;
            if (Mathf.Abs(to.x - s.at.x) > .05f) s.body.flipX = to.x < s.at.x;
        }

        // Seals hump along: a push, a glide, a push.
        private bool Step(Seal s, float dt)
        {
            float push = .35f + 1.3f * Mathf.Max(0f, Mathf.Sin((Time.time + s.phase) * 5.5f));
            s.at = Vector2.MoveTowards(s.at, s.to, Speed * push * dt);
            return (s.at - s.to).sqrMagnitude < .0004f;
        }

        private void Draw(Seal s)
        {
            float t = Time.time + s.phase;
            s.body.enabled = s.mood != Mood.Away;
            s.body.transform.localPosition = s.at;
            s.body.sprite = s.frames[s.mood switch
            {
                Mood.Resting => Mathf.Repeat(t, 5f) < 3.4f ? 0 : 1,
                Mood.Clapping => 4 + (int)(t * 6f) % 2,
                _ => Mathf.Sin(t * 5.5f) > 0f ? 2 : 3
            }];
            // It rises out of the water and sinks back into it.
            float wet = Mathf.Clamp01((s.at.y - (ShoreY - .5f)) / .45f);
            s.body.color = new Color(1f, 1f, 1f, wet);
            if (!s.splash) return;
            s.splashed += Time.deltaTime;
            s.splash.enabled = s.splashed < .7f && rings.Length > 0;
            if (s.splash.enabled) s.splash.sprite = rings[Mathf.Min(rings.Length - 1, (int)(s.splashed / .175f))];
        }
    }
}
