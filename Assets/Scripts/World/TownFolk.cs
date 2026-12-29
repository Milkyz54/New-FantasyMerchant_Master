using System;
using System.Collections.Generic;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// One of the people of a town with a land of its own (<see cref="TownLand"/>): the merfolk of Pearlmere, the Burrowfolk of Plumhollow. They stay where
    /// they live, look at whoever comes near, and go to where the story wants them: round the houses, not through them. Nobody walks through them either
    /// (<see cref="WorldBody"/>); whoever goes along with the hero makes way.
    /// </summary>
    public sealed class TownFolk : MonoBehaviour
    {
        /// <summary>How much a person weighs when E could be for several.</summary>
        public const int Weight = 30;
        private const float Stroll = 1.15f, Hurry = 5.2f, Dodge = 8.5f, Berth = 1.05f, Patience = 2f;
        private static readonly int[] Stride = { 1, 0, 2, 0 };
        private TownLand land;
        private SpriteRenderer picture;
        private Sprite[] idle;
        private SeaSpot spot;
        private readonly Queue<Vector2> way = new();
        private Action arrived;
        private float roam, wait, pace, phase, own;
        private Transform follows;
        private Vector2 home;
        private System.Random dice;
        private WorldBody body;
        private Vector2[] round = Array.Empty<Vector2>();
        private float look, pressed, side, bend, held, hurry, stepped;
        private Vector2 stood;

        public string Id { get; private set; }
        public string Art { get; private set; }
        public Vector2 At { get => transform.position; private set => transform.position = value; }
        public Vector2 Home => home;
        public bool Moves => way.Count > 0;
        public SeaSpot Spot => spot;
        /// <summary>When they can be talked to, for whoever is always beside the hero.</summary>
        public Func<bool> May { get; set; }
        public SpriteRenderer Picture => picture;

        public static TownFolk Put(TownLand land, Transform parent, string id, string art, Vector2 at, float roam, string label, Action<TownFolk> talk)
        {
            var one = land.Art.Stand(parent, land.Folk + art, at).gameObject.AddComponent<TownFolk>();
            one.name = "Folk_" + id;
            one.land = land;
            (one.Id, one.Art, one.home, one.roam) = (id, art, at, roam);
            one.picture = one.GetComponent<SpriteRenderer>();
            one.idle = land.Art.Frames(land.Folk + art);
            WorldBody.On(one.gameObject, "npc_mer", one.picture.sprite ? one.picture.sprite.bounds.size.x : 1.6f);
            one.TryGetComponent(out one.body);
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
            var through = land.Ways.Find(At, at);
            float left = 0f;
            for (int i = through.Length - 1; i >= 0 && (at - At).magnitude > 15f; i--)
            {
                Vector2 before = i > 0 ? through[i - 1] : At;
                float part = (through[i] - before).magnitude;
                if (left + part > 9f)
                {
                    At = Vector2.MoveTowards(through[i], before, 9f - left);
                    through = through[i..];
                    break;
                }
                left += part;
            }
            Go(dash ? Hurry * 1.7f : Hurry, null, through);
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
            float dt = land.Step;
            own += dt * (Moves ? 1.7f : 1f);
            if (land.Walks) Foot(dt);
            else if (idle.Length > 1) picture.sprite = idle[(int)(own * 5f + phase) % idle.Length];
            if (dt <= 0f || Time.timeScale <= 0f) return;
            if (follows) Trail(dt);
            else if (Moves) Travel(dt);
            else Idle(dt);
        }

        // Left, together, right, together; and whoever stands draws breath now and then.
        private void Foot(float dt)
        {
            Vector2 at = At;
            stepped = (at - stood).sqrMagnitude > .000001f ? .12f : stepped - dt;
            stood = at;
            int now = stepped > 0f && idle.Length > 2 ? Stride[(int)(own * (pace > 2f ? 6.5f : 4.5f) + phase) % 4] : idle.Length > 3 && Mathf.Repeat(own * .55f + phase, 1f) > .5f ? 3 : 0;
            if (now < idle.Length) picture.sprite = idle[now];
        }

        private void Trail(float dt)
        {
            Vector2 hero = (Vector2)follows.position + WorldBodies.HeroFeet, to = hero - At;
            float far = to.magnitude;
            if (Mathf.Abs(to.x) > .3f) picture.flipX = to.x < 0f;
            if (body && !body.enabled && far > 1.2f) body.enabled = true;
            if (MakesWay(-to, dt)) return;
            if (far > 16f || !land.Together(At, hero)) At = land.Beside(hero);     // the hero was taken somewhere else
            else if (far > 1.7f)
            {
                float step = Mathf.Min((far - 1.6f) * 3.4f, 9f) * dt;
                Vector2 aim = hero;
                if ((look -= dt) <= 0f)
                {
                    look = .25f;
                    round = land.Ways.Clear(At, hero) ? Array.Empty<Vector2>() : land.Ways.Find(At, hero);
                }
                foreach (var corner in round)
                {
                    if ((corner - At).sqrMagnitude < .05f) continue;
                    aim = corner;
                    break;
                }
                At = Vector2.MoveTowards(At, aim, step);
            }
        }

        /// <summary>
        /// Whoever swims beside the hero must never bar their way. Before the hero walks into them they go aside, to the side where they already are if
        /// there is room, else to the other, else on ahead. Only when there is no room at all do they let the hero pass.
        /// </summary>
        private bool MakesWay(Vector2 off, float dt)
        {
            var wish = SeaNow.Free ? new Vector2(ShortcutKeys.Axis("Horizontal", KeyCode.A, KeyCode.D, "left", "right"), ShortcutKeys.Axis("Vertical", KeyCode.S, KeyCode.W, "down", "up")) : Vector2.zero;
            return MakesWay(off, wish, dt);
        }

        internal bool MakesWay(Vector2 off, Vector2 wish, float dt)
        {
            float ahead = 0f, aside = 0f;
            if (wish.sqrMagnitude > .01f)
            {
                wish.Normalize();
                (ahead, aside) = (Vector2.Dot(off, wish), wish.x * off.y - wish.y * off.x);
            }
            if (wish.sqrMagnitude < .01f || ahead < -.1f || ahead > 2.5f || Mathf.Abs(aside) >= Berth)
            {
                (side, pressed) = (0f, 0f);
                return false;
            }
            var left = new Vector2(-wish.y, wish.x);
            if (side == 0f) side = aside >= 0f ? 1f : -1f;
            if (!Free(left * side)) side = Free(left * -side) ? -side : side;
            Vector2 way = Free(left * side) ? left * side : wish;
            Vector2 next = At + way * (Dodge * dt);
            if (land.Open(next, .3f)) At = next;
            else pressed += dt;
            if (pressed > .3f && body && off.magnitude < 1.2f) body.enabled = false;
            return true;

            bool Free(Vector2 there) => land.Open(At + there * .5f, .3f) && land.Open(At + there * 1.1f, .3f);
        }

        private void Travel(float dt)
        {
            Vector2 goal = way.Peek(), to = goal - At;
            float step = pace * dt;
            if (Mathf.Abs(to.x) > .05f) picture.flipX = to.x < 0f;
            if (to.magnitude > step)
            {
                Vector2 next = At + to.normalized * step, led = RoundTheHero(next, goal, dt);
                // The hero stands just where they wanted to be: beside them is near enough.
                bool there = way.Count == 1 && to.magnitude < 2.4f && WorldBodies.WalksIntoHero(gameObject, At, goal);
                if (!there)
                {
                    At = led;
                    return;
                }
                way.Dequeue();
            }
            else At = way.Dequeue();
            if (way.Count > 0) return;
            wait = Between(2f, 7f);
            var then = arrived;
            arrived = null;
            then?.Invoke();
        }

        /// <summary>
        /// A step on the way, led round the hero: on the shorter side, or on the other one where a wall is in the way. A hero who bars the only way for
        /// long is passed all the same, so the story never waits for somebody who can not come.
        /// </summary>
        private Vector2 RoundTheHero(Vector2 next, Vector2 goal, float dt)
        {
            hurry -= dt;
            if (hurry > 0f || !WorldBodies.WalksIntoHero(gameObject, At, next))
            {
                (bend, held) = (0f, Mathf.Max(0f, held - dt));
                return next;
            }
            if ((held += dt) > Patience) (held, hurry) = (0f, 1.5f);
            Vector2 hero = (Vector2)PlayerStats.Instance.transform.position + WorldBodies.HeroFeet, off = At - hero, on = goal - hero;
            if (bend == 0f) bend = off.x * on.y - off.y * on.x < 0f ? -1f : 1f;
            for (int i = 0; i < 2; i++)
            {
                Vector2 led = WorldBodies.RoundHero(gameObject, At, next, hero + new Vector2(-off.y, off.x) * bend);
                if (land.Open(led, .05f)) return led;
                bend = -bend;
            }
            return At;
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
                if (!land.Way(At, to) || WorldBodies.WalksIntoHero(gameObject, At, to)) continue;
                Go(Stroll, null, to);
                return;
            }
        }
    }
}
