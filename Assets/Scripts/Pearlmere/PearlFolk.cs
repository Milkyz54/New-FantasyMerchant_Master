using System;
using System.Collections.Generic;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>One of the people of Pearlmere. They float where they live, look at whoever comes near, and swim to where the story wants them.</summary>
    public sealed class PearlFolk : MonoBehaviour
    {
        /// <summary>How much a person weighs when E could be for several.</summary>
        public const int Weight = 30;
        private const float Stroll = 1.15f, Swim = 5.2f;
        private SpriteRenderer picture;
        private Sprite[] idle;
        private SeaSpot spot;
        private readonly Queue<Vector2> way = new();
        private Action arrived;
        private float roam, wait, pace, phase, own;
        private Transform follows;
        private Vector2 home;
        private System.Random dice;

        public string Id { get; private set; }
        public string Art { get; private set; }
        public Vector2 At { get => transform.position; private set => transform.position = value; }
        public Vector2 Home => home;
        public bool Moves => way.Count > 0;
        public SeaSpot Spot => spot;
        /// <summary>When they can be talked to, for whoever is always beside the hero.</summary>
        public Func<bool> May { get; set; }
        public SpriteRenderer Picture => picture;

        public static PearlFolk Put(Transform parent, string id, string art, Vector2 at, float roam, string label, Action<PearlFolk> talk)
        {
            var one = PearlArt.Stand(parent, "mer_" + art, at).gameObject.AddComponent<PearlFolk>();
            one.name = "Folk_" + id;
            (one.Id, one.Art, one.home, one.roam) = (id, art, at, roam);
            one.picture = one.GetComponent<SpriteRenderer>();
            one.idle = PearlArt.Frames("mer_" + art);
            one.dice = new System.Random(StableHash(id));
            one.phase = one.Between(0f, 9f);
            one.wait = one.Between(1f, 6f);
            float top = one.idle.Length > 0 && one.idle[0] ? one.idle[0].bounds.max.y : 2f;
            if (talk != null) one.spot = SeaSpot.Put(one.transform, "Talk", Vector2.zero, label, 2.1f, Weight, () => one.picture.enabled && !one.Moves && (one.May == null || one.May()), () => talk(one), Mathf.Max(0f, top - .7f));
            return one;
        }

        internal static int StableHash(string id)
        {
            int h = 17;
            foreach (char c in id) h = unchecked(h * 31 + c);
            return h & 0xFFFFFF;
        }

        private float Between(float a, float b) => a + (b - a) * (float)dice.NextDouble();

        /// <summary>Lives here from now on. Somebody far away is not seen coming the whole way.</summary>
        public void Live(Vector2 at, float around, bool dash = false)
        {
            home = at;
            roam = around;
            Show(true);
            if ((at - At).sqrMagnitude < .05f) return;
            Vector2 from = At - at;
            if (from.magnitude > 15f) At = at + from.normalized * 9f;
            Go(dash ? Swim * 1.7f : Swim, null, at);
        }

        public void Show(bool on)
        {
            picture.enabled = on;
            if (spot) spot.gameObject.SetActive(on);
        }

        public void Stand(Vector2 at)
        {
            way.Clear();
            At = home = at;
        }

        public void Go(float speed, Action then, params Vector2[] through)
        {
            way.Clear();
            foreach (var point in through) way.Enqueue(point);
            (pace, arrived) = (speed, then);
        }

        /// <summary>Stays close behind somebody.</summary>
        public void Follow(Transform whom) => follows = whom;

        public void Look(float x) => picture.flipX = x < transform.position.x;

        private void Update()
        {
            float dt = PearlCity.Step;
            own += dt * (Moves ? 1.7f : 1f);
            if (idle.Length > 1) picture.sprite = idle[(int)(own * 5f + phase) % idle.Length];
            if (dt <= 0f || Time.timeScale <= 0f) return;
            if (follows) Trail(dt);
            else if (Moves) Travel(dt);
            else Idle(dt);
        }

        private void Trail(float dt)
        {
            Vector2 to = (Vector2)follows.position - At;
            float far = to.magnitude;
            if (far > 16f) At = (Vector2)follows.position + Vector2.left * 1.4f;     // the hero was taken somewhere else
            else if (far > 1.7f) At += to / far * Mathf.Min((far - 1.6f) * 3.4f, 9f) * dt;
            if (Mathf.Abs(to.x) > .3f) picture.flipX = to.x < 0f;
        }

        private void Travel(float dt)
        {
            Vector2 to = way.Peek() - At;
            float step = pace * dt;
            if (Mathf.Abs(to.x) > .05f) picture.flipX = to.x < 0f;
            if (to.magnitude > step)
            {
                At += to.normalized * step;
                return;
            }
            At = way.Dequeue();
            if (way.Count > 0) return;
            wait = Between(2f, 7f);
            var then = arrived;
            arrived = null;
            then?.Invoke();
        }

        private void Idle(float dt)
        {
            var hero = PlayerStats.Instance;
            if (hero && ((Vector2)hero.transform.position - At).sqrMagnitude < 3.4f * 3.4f)
            {
                Look(hero.transform.position.x);
                wait = Mathf.Max(wait, 1.5f);
                return;
            }
            if (roam <= 0f || (wait -= dt) > 0f) return;
            wait = Between(3f, 9f);
            for (int i = 0; i < 6; i++)
            {
                float turn = Between(0f, Mathf.PI * 2f);
                Vector2 to = home + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn) * .6f) * Between(roam * .3f, roam);
                if (!PearlMap.Way(At, to)) continue;
                Go(Stroll, null, to);
                return;
            }
        }
    }
}
