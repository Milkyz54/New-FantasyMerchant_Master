using System.Collections.Generic;
using FantasyMerchant.Combat;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.House;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sounds
{
    /// <summary>Looks at the game and says what there is to hear. It reads and never changes anything.</summary>
    internal sealed class SoundSenses
    {
        private const float Glance = .2f, Look = 1f;

        public SoundScene Scene;
        public SoundAround Around;
        public Vector2 Ear { get; private set; }

        private readonly List<Vector2> falls = new();
        private readonly List<float> far = new();
        private WorldPath[] brooks = System.Array.Empty<WorldPath>();
        private GameClock clock;
        private WorldWeather sky;
        private Camera view;
        private float nextGlance, nextLook;
        private bool lit;

        public void Arrive(string scene)
        {
            Scene = new SoundScene { Name = scene, Hour = Scene.Hour };
            Around = default;
            clock = null;
            view = null;
            nextGlance = nextLook = 0f;
            falls.Clear();
            far.Clear();
            brooks = scene switch
            {
                "ForestZone" => new List<WorldPath>(ForestHillLayoutRules.Streams) { ForestScenery.Brook }.ToArray(),
                "LakeZone" => LakeHillLayoutRules.Streams,
                _ => System.Array.Empty<WorldPath>(),
            };
            if (scene == "ForestZone")
            {
                falls.Add(ForestScenery.CliffFoot);
                far.Add(17f);
                Cascades(ForestHillLayoutRules.Land, ForestHillLayoutRules.Falls);
            }
            else if (scene == "LakeZone") Cascades(LakeHillLayoutRules.Land, LakeHillLayoutRules.Falls);
            else if (scene == Pawprint.PawHarbor.Scene) { falls.Add(Pawprint.PawMap.Pool); far.Add(14f); }
        }

        private void Cascades(WorldTerraces land, Vector2[] drops)
        {
            foreach (Vector2 drop in drops)
            {
                falls.Add(new Vector2(drop.x, land.RimAt((int)drop.y, drop.x) - WorldTerraces.WallHeight));
                far.Add(11f);
            }
        }

        /// <summary>True once for every flash of lightning.</summary>
        public bool Flashed()
        {
            if (!sky) return false;
            bool now = Scene.Outdoors && sky.Now.storm > .5f && sky.Tint.r - sky.Now.tint.r > .22f, first = now && !lit;
            lit = now;
            return first;
        }

        public void Update()
        {
            Scene.Logo = StudioLogoScene.IsVisible;
            Scene.Title = OnboardingTitleScreenModal.IsVisible;
            Scene.Story = IntroStoryModal.IsVisible;
            Scene.Wedding = WeddingScene.IsVisible;
            Scene.Summon = SummonScene.IsVisible;
            Scene.BossShown = BossIntroScene.IsVisible;
            if (Time.unscaledTime < nextGlance) return;
            nextGlance = Time.unscaledTime + Glance;

            if (!clock) clock = Object.FindFirstObjectByType<GameClock>();
            if (clock) Scene.Hour = clock.Hour + clock.Minute / 60f;
            Scene.InHouse = Scene.Name == "Main" && HouseInteriorManager.Instance && HouseInteriorManager.Instance.IsInsideHouse;
            Scene.Floor = Scene.Dungeon && DungeonSystem.Instance ? DungeonSystem.Instance.CurrentFloor : 0;
            Scene.Part = Pearlmere.PearlCity.Live ? Pearlmere.PearlCity.Live.Part : Pawprint.PawHarbor.Live ? Pawprint.PawHarbor.Live.Part : Sea.SeaFleet.Live && Sea.SeaFleet.Live.Near ? "fleet" : null;
            Scene.BossMet = false;
            foreach (BossMeeting meeting in Object.FindObjectsByType<BossMeeting>(FindObjectsSortMode.None)) Scene.BossMet |= meeting.Met && Stands(meeting);
            Scene.RaidBoss = Scene.Name is "CityIndoor" or "Main" && Object.FindFirstObjectByType<RaidBossEnemy>() is { RemainingHp: > 0f };

            if (PlayerStats.Instance) Ear = PlayerStats.Instance.transform.position;
            else
            {
                if (!view) view = Camera.main;
                if (view) Ear = view.transform.position;
            }
            Around.Falls = 0f;
            for (int i = 0; i < falls.Count; i++) Around.Falls = Mathf.Max(Around.Falls, SoundRules.Reach(Vector2.Distance(Ear, falls[i]), 2.5f, far[i]));
            float brook = float.MaxValue;
            foreach (WorldPath one in brooks)
                foreach (Vector2 point in one.Line) brook = Mathf.Min(brook, (point - Ear).sqrMagnitude);
            Around.Brook = SoundRules.Reach(Mathf.Sqrt(brook), 1.2f, 7f);
            Around.Shore = Scene.Name == "LakeZone" ? SoundRules.Reach(ToSea(Ear), 1.5f, 16f) : Sea.SeaVoyage.Live ? Sea.SeaVoyage.Live.Coast : 0f;
            Around.Swell = Sea.SeaVoyage.Live ? Sea.SeaVoyage.Live.Waves : 0;
            Around.Way = Sea.SeaBoatSounds.Way;
            Around.Runoff = 0f;
            if (Scene.Name == "CityIndoor")
            {
                var lane = Ambient.CityIndoorSidewalkPathLayoutRules.GetShopLaneWorldBounds();
                float distance = Vector2.Distance(Ear, new Vector2(Mathf.Clamp(Ear.x, lane.min.x, lane.max.x - 2f),
                    Ambient.CityIndoorSidewalkPathLayoutRules.StreetCenter(Ear.y)));
                Around.Runoff = SoundRules.Reach(distance, 1.8f, 14f);
            }
            if (Time.unscaledTime < nextLook) return;
            nextLook = Time.unscaledTime + Look;

            if (!sky) sky = Object.FindFirstObjectByType<WorldWeather>();
            DailyCycleSystem days = DailyCycleSystem.Instance;
            SeasonSystem seasons = DailyCycleEnvironmentResolver.ResolveSeasonSystem(days);
            SkyKind kind = WeatherSkyRules.Today(DailyCycleEnvironmentResolver.ResolveWeatherSystem(days));
            WorldWeather.Look today = WorldWeather.Of(kind, seasons ? seasons.CurrentSeason : SeasonType.Summer);
            Around.Mist = kind is SkyKind.ThinFog or SkyKind.ThickFog ? today.fog : 0f;
            (Around.Rain, Around.Snow, Around.Storm, Around.Wind, Around.Winter) = (today.rain, today.snow, today.storm, today.wind, today.winter);
        }

        private static bool Stands(BossMeeting meeting) => meeting.TryGetComponent(out SimpleEnemy boss) ? boss.RemainingHp > 0f : !meeting.TryGetComponent(out RaidBossEnemy raider) || raider.RemainingHp > 0f;

        /// <summary>How far it is from here to the sea of the lake zone: it lies south of the beach in the east, and below the cove in the south.</summary>
        internal static float ToSea(Vector2 at)
        {
            float east = Vector2.Distance(at, new Vector2(Mathf.Max(at.x, 6f), Mathf.Min(at.y, LakeSeals.ShoreY)));
            return Mathf.Min(east, Mathf.Max(0f, at.y - LakeHillLayoutRules.CoastAt(at.x)));
        }
    }
}
