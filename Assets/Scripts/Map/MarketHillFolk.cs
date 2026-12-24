using System.Collections.Generic;
using FantasyMerchant.Ambient;
using FantasyMerchant.Player;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// The families of the hill. By day they leave their own front door, follow the lanes and steps to a bench, the pond or a
    /// neighbour, stop for a while and walk on; in the evening each goes home and stays in until morning. They are scenery:
    /// they wait when the hero stands in their way, and after a while walk round. Neither ever walks through the other.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MarketHillFolk : MonoBehaviour
    {
        public const int Residents = 20;
        public const int OutHour = 7, HomeHour = 19;
        private const int Looks = 12;
        private const float Speed = 1.25f, StepsSpeed = .72f, FadeSeconds = .5f, KeepRight = .45f, NodeStep = 1f;

        private enum Doing { Inside, Walking, Resting }

        private sealed class Person
        {
            public SpriteRenderer Body;
            public Vector2 Feet, Heading;
            public readonly List<Vector2> Way = new();
            public int Next, Home, Stops, Spot = -1;
            public Doing Now;
            public bool Homeward;
            public float Until, Pace, Held, Seen;
        }

        private readonly List<Person> people = new();
        private List<Vector2> nodes;
        private List<List<int>> links;
        private List<Vector2> spots;
        private System.Random random;
        private int minutes = 12 * 60;
        private float nextClock;

        public IEnumerable<Vector2> Outdoors
        {
            get { foreach (Person one in people) if (one.Now != Doing.Inside) yield return one.Feet; }
        }

        private void Start()
        {
            random = new System.Random(unchecked((int)System.DateTime.Now.Ticks));
            Survey();
            ReadClock();
            for (int i = 0; i < Residents; i++)
            {
                var body = new GameObject("Resident_" + i.ToString("00"), typeof(SpriteRenderer));
                body.transform.SetParent(transform, false);
                var one = new Person { Body = body.GetComponent<SpriteRenderer>(), Home = i * 7 % MarketHillLayoutRules.Homes.Length, Pace = Range(.85f, 1.12f) };
                one.Body.sprite = UnitWhiteSpriteRules.CreateUnitSprite(Texture2D.whiteTexture);
                WorldArt.Stand(body, "person" + (i * 5 + 2) % Looks);
                people.Add(one);
                one.Feet = MarketHillLayoutRules.Homes[one.Home].Door;
                one.Until = Time.time + Range(0f, 25f);
                // Whoever comes to town by day finds most of them already out.
                if (IsAwake(i) && i % 5 != 0 && FreeSpot() is var spot and >= 0)
                {
                    one.Spot = spot;
                    one.Feet = spots[spot];
                    one.Now = Doing.Resting;
                    one.Until = Time.time + Range(.5f, 9f);
                    one.Seen = 1f;
                }
                Show(one);
            }
            WorldDucks.Settle(gameObject, MarketHillLayoutRules.PondMiddle, MarketHillLayoutRules.PondSize);
        }

        private void Update()
        {
            if (Time.time >= nextClock) ReadClock();
            for (int i = 0; i < people.Count; i++) Live(people[i], i);
        }

        private void Live(Person one, int index)
        {
            bool out_ = IsAwake(index);
            if (one.Now == Doing.Walking) Walk(one);
            else if (one.Now == Doing.Inside)
            {
                one.Seen = Mathf.MoveTowards(one.Seen, 0f, Time.deltaTime / FadeSeconds);
                if (out_ && Time.time >= one.Until) Leave(one);
            }
            else if (Time.time >= one.Until || (!out_ && !one.Homeward))
            {
                if (!out_ || one.Stops <= 0) GoHome(one);
                else GoOn(one);
            }
            if (one.Now != Doing.Inside) one.Seen = Mathf.MoveTowards(one.Seen, 1f, Time.deltaTime / FadeSeconds);
            if (one.Now == Doing.Walking && !out_ && !one.Homeward) GoHome(one);
            Show(one);
        }

        private void Leave(Person one)
        {
            one.Stops = random.Next(1, 4);
            one.Feet = MarketHillLayoutRules.Homes[one.Home].Door;
            GoOn(one);
        }

        private void GoOn(Person one)
        {
            int spot = FreeSpot();
            if (spot < 0)
            {
                one.Until = Time.time + 2f;
                return;
            }
            one.Stops--;
            one.Spot = spot;
            Set(one, spots[spot]);
        }

        private void GoHome(Person one)
        {
            one.Spot = -1;
            one.Homeward = true;
            Set(one, MarketHillLayoutRules.Homes[one.Home].Door);
        }

        private void Set(Person one, Vector2 goal)
        {
            one.Now = Doing.Walking;
            one.Next = 0;
            Route(one.Feet, goal, one.Way);
        }

        private void Walk(Person one)
        {
            if (one.Next >= one.Way.Count)
            {
                one.Now = one.Homeward ? Doing.Inside : Doing.Resting;
                one.Until = Time.time + (one.Homeward ? Range(8f, 40f) : Range(3.5f, 11f));
                one.Homeward = false;
                return;
            }
            Vector2 goal = one.Way[one.Next];
            bool lane = one.Next > 0 && one.Next < one.Way.Count - 1;
            if (lane)
            {
                // Everyone keeps to the right, so people who meet on the steps pass each other.
                Vector2 along = (one.Way[one.Next + 1] - one.Way[one.Next - 1]).normalized;
                goal += new Vector2(along.y, -along.x) * KeepRight;
            }
            Vector2 way = goal - one.Feet;
            if (way.magnitude < .12f)
            {
                one.Next++;
                return;
            }
            one.Heading = way.normalized;
            if (Blocked(one) && one.Held < 2.4f)
            {
                one.Held += Time.deltaTime;
                return;
            }
            if (one.Held > 0f) one.Held = Mathf.Max(0f, one.Held >= 2.4f ? one.Held + Time.deltaTime * .5f : one.Held - Time.deltaTime);
            if (one.Held > 3.4f) one.Held = 0f;
            float pace = Speed * one.Pace * (MarketHillLayoutRules.OnFlight(one.Feet) ? StepsSpeed : 1f);
            Vector2 step = Vector2.MoveTowards(one.Feet, goal, pace * Time.deltaTime);
            Vector3 lift = one.Body.transform.position - (Vector3)one.Feet;
            one.Feet = WorldBodies.RoundHero(one.Body.gameObject, (Vector3)one.Feet + lift, (Vector3)step + lift, (Vector3)goal + lift) - lift;
        }

        // Someone right in front: the hero, or a neighbour going the same way or standing still.
        private bool Blocked(Person one)
        {
            if (PlayerStats.Instance && Ahead(one, (Vector2)PlayerStats.Instance.transform.position + Vector2.down * .5f, 1.1f)) return true;
            foreach (Person other in people)
                if (other != one && other.Now == Doing.Walking && Vector2.Dot(other.Heading, one.Heading) > .2f && Ahead(one, other.Feet, .95f)) return true;
            return false;
        }

        private static bool Ahead(Person one, Vector2 other, float reach)
        {
            Vector2 gap = other - one.Feet;
            return gap.sqrMagnitude < reach * reach && Vector2.Dot(gap.normalized, one.Heading) > .6f;
        }

        private static void Show(Person one)
        {
            Transform body = one.Body.transform;
            body.position = new Vector3(one.Feet.x, one.Feet.y + .5f, body.parent.position.z);
            one.Body.enabled = one.Seen > .01f;
            one.Body.color = new Color(1f, 1f, 1f, Mathf.Max(.02f, one.Seen));
        }

        private void ReadClock()
        {
            nextClock = Time.time + .5f;
            minutes = PedestrianGameTimeAuthority.TryGetTime(out int hour, out int minute) ? hour * 60 + minute : 12 * 60;
        }

        // Not all at once: each has a time of their own within the hour.
        // Not named Awake: Unity reserves that name and logs "Awake() can not take parameters".
        private bool IsAwake(int index) => IsOut(minutes, index);

        public static bool IsOut(int minuteOfDay, int index)
        {
            int own = index * 23 % 60;
            return minuteOfDay >= OutHour * 60 + own && minuteOfDay < HomeHour * 60 + own;
        }

        private int FreeSpot()
        {
            for (int i = 0; i < 24; i++)
            {
                int spot = random.Next(spots.Count);
                if (!people.Exists(other => other.Spot >= 0 && other.Now != Doing.Inside && (spots[other.Spot] - spots[spot]).sqrMagnitude < .8f)) return spot;
            }
            return -1;
        }

        /// <summary>Turns the lanes, streets and garden paths into a net to find ways on, and lists where people stop.</summary>
        private void Survey()
        {
            nodes = new List<Vector2>();
            links = new List<List<int>>();
            var lines = new List<WorldPath>(MarketHillLayoutRules.Lanes);
            lines.AddRange(MarketHillLayoutRules.Streets());
            var owner = new List<int>();
            for (int k = 0; k < lines.Count; k++)
            {
                IReadOnlyList<Vector2> line = lines[k].Line;
                int before = -1;
                for (int i = 0; i < line.Count; i++)
                {
                    if (before >= 0 && i < line.Count - 1 && (line[i] - nodes[before]).magnitude < NodeStep) continue;
                    nodes.Add(line[i]);
                    links.Add(new List<int>());
                    owner.Add(k);
                    int own = nodes.Count - 1;
                    if (before >= 0) Link(before, own);
                    before = own;
                }
            }
            for (int a = 0; a < nodes.Count; a++)
                for (int b = a + 1; b < nodes.Count; b++)
                    if (owner[a] != owner[b] && (nodes[a] - nodes[b]).sqrMagnitude < 1.3f * 1.3f) Link(a, b);
            // The west lane passes under the first flight; the steps join it to the terrace.
            foreach (Vector3 flight in MarketHillLayoutRules.Flights)
            {
                float top = MarketHillLayoutRules.RimAt((int)flight.y, flight.x);
                Link(Nearest(new Vector2(flight.x, top + .2f)), Nearest(new Vector2(flight.x, top - MarketHillLayoutRules.WallHeight - .2f)));
            }

            spots = new List<Vector2>();
            foreach (Vector2 bench in MarketHill.Benches)
            {
                spots.Add(bench + new Vector2(-.5f, -.3f));
                spots.Add(bench + new Vector2(.55f, -.3f));
            }
            for (int i = 0; i < MarketHillLayoutRules.Homes.Length; i++)
            {
                spots.Add(MarketHillLayoutRules.Gates[i] + new Vector2(-.55f, .75f));
                spots.Add(MarketHillLayoutRules.Gates[i] + new Vector2(.55f, .75f));
            }
            foreach (float x in new[] { 15f, 18f, 22f, 25f }) spots.Add(new Vector2(x, -23.55f));
            spots.Add(MarketHill.Bandstand + new Vector2(-.8f, -.5f));
            spots.Add(MarketHill.Bandstand + new Vector2(.8f, -.5f));
        }

        private void Link(int a, int b)
        {
            if (a == b || links[a].Contains(b)) return;
            links[a].Add(b);
            links[b].Add(a);
        }

        private int Nearest(Vector2 point)
        {
            int best = 0;
            for (int i = 1; i < nodes.Count; i++) if ((nodes[i] - point).sqrMagnitude < (nodes[best] - point).sqrMagnitude) best = i;
            return best;
        }

        /// <summary>The way from one place to another along the lanes. Both ends lie a few steps off a lane at most.</summary>
        public void Route(Vector2 from, Vector2 to, List<Vector2> way)
        {
            way.Clear();
            int start = Nearest(from), goal = Nearest(to);
            var far = new float[nodes.Count];
            var back = new int[nodes.Count];
            var done = new bool[nodes.Count];
            for (int i = 0; i < far.Length; i++) far[i] = float.PositiveInfinity;
            far[goal] = 0f;
            back[goal] = -1;
            var open = new List<int> { goal };
            while (open.Count > 0)
            {
                int at = 0;
                for (int i = 1; i < open.Count; i++) if (far[open[i]] < far[open[at]]) at = i;
                int node = open[at];
                open.RemoveAt(at);
                if (done[node]) continue;
                done[node] = true;
                if (node == start) break;
                foreach (int other in links[node])
                {
                    float d = far[node] + (nodes[node] - nodes[other]).magnitude;
                    if (d >= far[other]) continue;
                    far[other] = d;
                    back[other] = node;
                    open.Add(other);
                }
            }
            if (float.IsInfinity(far[start])) return;
            way.Add(nodes[start]);
            for (int node = back[start]; node >= 0; node = back[node]) way.Add(nodes[node]);
            way.Add(to);
        }

        private float Range(float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());
    }
}
