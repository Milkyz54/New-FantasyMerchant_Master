using System;
using System.Collections.Generic;
using FantasyMerchant.Map;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Plumhollow
{
    /// <summary>
    /// Plumhollow, the town under five stone governors. Builds it from <see cref="PlumMap"/> and keeps its people and its hours: the traders in the streets,
    /// the boats, the evening with its lamps and its dragon, and the road in the east that leads back into the west.
    /// </summary>
    [DefaultExecutionOrder(505)]
    public sealed class PlumTown : MonoBehaviour
    {
        public const string Scene = "Plumhollow";

        public static PlumTown Live { get; private set; }

        /// <summary>The town's own seconds. They stand still while the game does.</summary>
        public static float Beat { get; private set; }

        /// <summary>How many of them went by since the last picture.</summary>
        public static float Step { get; private set; }

        private readonly Dictionary<string, TownFolk> folk = new();
        private PearlFade fade;
        private PlumChart chart;
        private int part = -1;
        private bool leaving, seen;

        public PlumBuild Built { get; private set; }
        public PlumEye Eye { get; private set; }
        public PlumBoats Boats { get; private set; }
        public PlumLife Life { get; private set; }

        /// <summary>Something is told or on its way: the keys are the scene's.</summary>
        public bool Telling => leaving || fade && fade.Moving || Eye && Eye.Away;
        public bool Danger => SeaNow.Danger;
        /// <summary>How many small lights burn beyond the last lantern, and how thick the haze is there.</summary>
        public int Farther { get; private set; } = 3;
        public float Haze => 1f;
        /// <summary>The colour of the air under the smoke of the city; white when it is clean.</summary>
        public Color Smog { get; private set; } = Color.white;

        public TownFolk Who(string id) => folk.TryGetValue(id, out var one) && one.Picture.enabled ? one : null;
        public IEnumerable<TownFolk> Everybody => folk.Values;

        private void Awake()
        {
            Live = this;
            Beat = 0f;
            Smog = Color.Lerp(Color.white, SeaRules.Murk(City.CityRepute.Carbon), .6f);
            Built = new PlumBuild(transform);
            PlumLand.Own.Ways.Learn();
            Eye = gameObject.AddComponent<PlumEye>();
            Boats = gameObject.AddComponent<PlumBoats>();
            Life = PlumLife.Build(this);
            fade = PearlFade.Build(transform);
            MiniMap.Guide = chart = new PlumChart(this);
        }

        private void Start()
        {
            foreach (var one in PlumFolk.All)
                folk[one.Id] = TownFolk.Put(PlumLand.Own, transform, one.Id, one.Id, one.At, one.Roam, PlumWords.TalkTo(one.Id), Talk);
            FarlightScene.ConnectRiver(this);
            Cast(true);
            Eye.Snap();
        }

        private void OnDestroy()
        {
            if (Live == this) Live = null;
            if (MiniMap.Guide == chart) MiniMap.Guide = null;
            PlumArt.Forget();
        }

        private void Talk(TownFolk one) => FarlightScene.RiverTalk(this, one);

        // ---- who is where ---------------------------------------------------------------------------------------------------------------

        /// <summary>The part of the evening: 0 while there is daylight, 1 while the dragon dances, 2 afterwards.</summary>
        public static int PartOf(float hour) => hour < PlumLife.DanceAt - .45f ? 0 : hour < PlumLife.DanceUntil + .1f ? 1 : 2;

        /// <summary>Everybody to where they are at this hour. For the dance whoever has no shop to keep stands round the square.</summary>
        public void Cast(bool atOnce = false)
        {
            part = PartOf(SeaNow.Hour);
            int guest = 0, guests = 0;
            foreach (var one in PlumFolk.All) if (one.Goes) guests++;
            guests = City.CityRepute.Out(guests);
            foreach (var one in PlumFolk.All)
            {
                if (one.Goes && guest >= guests)
                {
                    folk[one.Id].Show(false);       // stays at home
                    continue;
                }
                Vector2 to = one.At;
                float around = one.Roam;
                if (one.Goes && part == 1) (to, around) = (Ring(guest, guests), 0f);
                if (one.Goes) guest++;
                if (atOnce) folk[one.Id].Stand(to);
                folk[one.Id].Live(to, around);
            }
        }

        /// <summary>A place among those who watch: on a ring round the square, a little farther out where something stands in the way.</summary>
        public static Vector2 Ring(int i, int of)
        {
            float turn = (i + .5f) / of * Mathf.PI * 2f;
            for (float wide = 1.04f; wide < 1.7f; wide += .06f)
            {
                Vector2 at = PlumMap.Square + new Vector2(Mathf.Cos(turn) * PlumMap.SquareHalf.x, Mathf.Sin(turn) * PlumMap.SquareHalf.y) * wide;
                if (PlumLand.Own.Open(at, .4f)) return at;
            }
            return PlumMap.Square + new Vector2(0f, -PlumMap.SquareHalf.y - 1f);
        }

        /// <summary>The dragon comes, or is put away again: whoever watches looks at it.</summary>
        public void Clear(bool dancing)
        {
            foreach (var one in PlumFolk.All)
                if (one.Goes && dancing) folk[one.Id].Look(PlumMap.Square.x);
        }

        // ---- from place to place -----------------------------------------------------------------------------------------------------------

        /// <summary>The hero to another place at once.</summary>
        public void Bring(Vector2 feet)
        {
            ZoneSceneTeleport.ApplyToPlayer(feet - WorldBodies.HeroFeet);
            Eye.Snap();
        }

        // Whoever goes on past the last lantern comes into the square from the west. The town knows, and does not talk about it.
        private void Loop()
        {
            leaving = true;
            fade.Through(() => Bring(PlumMap.WestGate + new Vector2(1.6f, 0f)), () => { leaving = false; FarlightScene.AcrossTown(this); });
        }

        private void Update()
        {
            Step = MenuPause.GameStandsStill ? 0f : Mathf.Min(Time.unscaledDeltaTime, .05f);
            Beat = Mathf.Repeat(Beat + Step, 3600f);
            Behind(Mathf.Min(Time.unscaledDeltaTime, .05f));
            if (PartOf(SeaNow.Hour) != part) Cast();
            var hero = PlayerStats.Instance;
            if (!hero || !SeaNow.Free || leaving) return;
            if (SeaNow.Hour >= 23 || Danger) { FarlightScene.LeaveRiver(this); return; }
            Vector2 at = (Vector2)hero.transform.position + WorldBodies.HeroFeet;
            if (at.x > 46.7f && Mathf.Abs(at.y - PlumMap.WestGate.y) < 3f) Loop();
        }

        /// <summary>Whatever the hero stands behind is seen through.</summary>
        private void Behind(float dt)
        {
            var hero = PlayerStats.Instance;
            if (!hero) return;
            Vector2 at = (Vector2)hero.transform.position + WorldBodies.HeroFeet;
            foreach (var tall in Built.Talls)
            {
                var ink = tall.Picture.color;
                float to = tall.Behind.Contains(at) ? .42f : 1f;
                if (ink.a == to) continue;
                ink.a = Mathf.MoveTowards(ink.a, to, dt * 3.4f);
                tall.Picture.color = ink;
            }
        }
    }

    /// <summary>One of the people of the town: their picture, where they are at home in the streets, how far they stroll, and whether they go to see the dragon.</summary>
    public readonly struct PlumPerson
    {
        public readonly string Id;
        public readonly Vector2 At;
        public readonly float Roam;
        public readonly bool Goes;
        public PlumPerson(string id, float x, float y, float roam = 0f, bool goes = false) => (Id, At, Roam, Goes) = (id, new Vector2(x, y), roam, goes);
    }

    public static class PlumFolk
    {
        /// <summary>Everybody who is met out of doors. The eight who keep a shop or a counter stand first.</summary>
        public static readonly PlumPerson[] All =
        {
            new("bao", -20.6f, -5.8f), new("hua", -10f, -5.8f), new("dou", -43f, -6.4f), new("yushan", -40f, -23.8f), new("lian", 10f, -5.8f), new("gu", 20.4f, -5.8f), new("cha", 25.4f, -22.4f), new("jun", 17.4f, 23.2f, .8f),
            new("meian", 0f, 17f, .6f), new("luo", -3.4f, -22f), new("ruo", -15f, -32.1f), new("yin", 14.8f, -32.1f), new("shen", 12f, -10.2f, 1f), new("shuang", -20.4f, -22.2f), new("ren", -40f, 15.6f, .8f), new("ming", -6f, -13.6f, .6f),
            new("fan", -8.4f, -13.4f, .6f), new("fei", 6.2f, -13.2f, .6f),
            new("c1", 2f, -5.8f, 3f, true), new("c2", -13.4f, -8.4f, 3f, true), new("c6", 23.6f, -9f, 3f, true), new("c7", -1.4f, 2f, 3f, true), new("c9", 1.2f, -17.4f, 3f, true), new("c10", 13.4f, -12.4f, 2f, true),
            new("c11", 12.6f, -16.8f, 2f, true), new("c12", -18.6f, 7.2f, 4f, true), new("c14", 14.4f, 7.2f, 4f, true), new("c15", 6f, -32.8f, 3f), new("c16", -12.6f, -9.6f, 2f, true),
        };
    }

    /// <summary>What the small map shows of the town.</summary>
    public sealed class PlumChart : IMiniMapGuide
    {
        private readonly PlumTown town;
        public PlumChart(PlumTown town) => this.town = town;

        public Vector2 Hero => PlayerStats.Instance ? (Vector2)PlayerStats.Instance.transform.position : PlumMap.Square;
        public float Sight => 0f;

        public IEnumerable<(string Name, string Mark, Vector2 At)> Marks
        {
            get
            {
                yield return ("Wagon", "map_home", PlumMap.Landing);
                for(int i=0;i<7;i++)
                    yield return (PlumFolk.All[i].Id, "map_market", PlumFolk.All[i].At);
                yield return ("Records", "map_star", PlumFolk.All[7].At);
                yield return ("Lantern", "map_star", PlumMap.Last);
            }
        }
    }
}
