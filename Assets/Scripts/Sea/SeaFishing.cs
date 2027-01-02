using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Fishing;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// The near rail of the Maybe Tuesday, where F casts a line as it does at the lake. Rod, bait and the bar are the lake's; what bites is told
    /// by the place, the hour, the sky and how clean the town keeps its water.
    /// </summary>
    [RequireComponent(typeof(FishingSpot))]
    public sealed class SeaFishing : MonoBehaviour, IFishingGround
    {
        /// <summary>The stretch of the near rail that is free of mast, wheel and hammock, for a boat that looks to the right.</summary>
        private static readonly Vector2 RailMiddle = new(-.95f, -.62f), RailSize = new(5.6f, .72f);
        private const float Out = 2f, BelowRail = -3.3f;

        private readonly System.Random dice = new();
        private FishingSpot spot;
        private SeaBoat boat;
        private SeaFish hooked;
        private int size, missed;
        private bool given, first, record, sent;

        /// <summary>What is on the hook or was just landed, for tests and for pictures.</summary>
        public SeaFish Hooked => hooked;

        /// <summary>The next thing to bite, whatever the dice say. For tests and for pictures.</summary>
        public static SeaFish Next { get; set; }

        public static SeaFishing Build(Transform parent, SeaBoat boat)
        {
            var node = new GameObject("RailWater");
            node.transform.SetParent(parent, false);
            var box = node.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = RailSize;
            // The lake's plain water freezes over in winter and says so. The sea does not.
            node.AddComponent<FishingSpot>().ConfigureZone(FishRarity.Rare);
            var rail = node.AddComponent<SeaFishing>();
            rail.boat = boat;
            rail.spot = node.GetComponent<FishingSpot>();
            rail.Follow();
            return rail;
        }

        private SeaWater Water => SeaForecast.Water(SeaVoyage.Live ? SeaVoyage.Live.At : SeaMap.Start, SeaSaveBridge.Now);

        private void Follow() => transform.localPosition = boat.Stand(RailMiddle);

        private void Update()
        {
            if (!boat) return;
            Follow();
            Hourglass();
            if (!spot.ShouldShowFishingPrompt || FishingLakePlaySession.IsActive || !SeaNow.Free || SeaVoyage.Live && (SeaVoyage.Live.Steering || SeaVoyage.Live.Telling)) return;
            var water = Water;
            FishingBoard.Ready(Name(water), SeaFishRules.Tells(water.Sky));
            if (!ShortcutKeys.Down(KeyCode.F)) return;
            given = false;
            FishingAction.TryStartLakeCast(spot, out _);
        }

        // The hour of Ink's Favour runs only while the float lies on the water.
        private static void Hourglass()
        {
            var log = SeaSaveBridge.Now;
            if (log.favour <= 0f || !FishingLakePlaySession.LineInWater) return;
            log.Spend(Time.deltaTime);
            if (log.favour <= 0f) SeaTalk.Caption("", SeaWords.FavourOver, 2.4f);
        }

        // "Coral Crown" or "Open water"; the height of the waves stands beside it because the bar moves with them.
        private static string Name(in SeaWater water) => string.Format(SeaWords.WaterLine, SeaPlaces.Name(water.Place), water.Waves);

        // ---- what the round asks ----------------------------------------------------------------------------------------------------

        public float Wait => SeaFishRules.Wait(SeaNow.Sky);
        public float Pace => SeaFishRules.BarPace(SeaRules.Waves(SeaNow.Sky));

        public Vector2 Float(Vector2 hero, float facing) => new(hero.x + (facing < 0f ? -Out : Out), transform.position.y - RailMiddle.y + BelowRail);

        public float Green(float start, float width, float seconds) => SeaFishRules.Green(start, width, SeaRules.Waves(SeaNow.Sky), seconds);

        public FishRarity Bites(string bait)
        {
            // The same fish tries again after a miss. A rare one has only so much patience, and what comes after it is a plain one. Whom Ink sent stays until it is landed.
            var log = SeaSaveBridge.Now;
            if (!given)
            {
                float favour = log.Beg();
                hooked = Next ?? SeaFishRules.Pick(Water, FishingCatchOddsBridge.RareBonusFor(bait) + FishingCatchOddsBridge.LegendaryBonusFor(bait), Roll, favour);
                sent = log.favourOwed = favour > 0f && hooked.Tier == SeaTier.Special;
                missed = 0;
                given = true;
            }
            else if (!sent && missed >= SeaFishRules.Patience && hooked.Tier is SeaTier.Rare or SeaTier.Special)
            {
                hooked = SeaFish.All[2];
                missed = 0;
            }
            size = SeaFishRules.Size(hooked, Roll);
            return hooked.Tier switch { SeaTier.Special => FishRarity.Legendary, SeaTier.Rare => FishRarity.Rare, _ => FishRarity.Common };
        }

        private float Roll() => (float)dice.NextDouble();

        public void Escapes() => missed++;

        public string Caught()
        {
            given = false;                      // whatever comes of it, the next cast is another one
            if (hooked == null || !FishingCatchHeroBagBridge.TryStoreAndAwardExperience(hooked.Id)) return null;
            Next = null;
            SeaSaveBridge.Now.favourOwed = false;
            if (hooked.Tier != SeaTier.Trash) UI.TrophyBook.Fish(hooked.Tier == SeaTier.Special);
            first = SeaSaveBridge.Now.Fish.Write(hooked, size, SeaSaveBridge.Day, out record);
            return hooked.Id;
        }

        public bool Shown(string itemId)
        {
            var fish = SeaFish.Of(itemId);
            if (fish == null) return false;
            if (fish.Tier == SeaTier.Special) SeaCatchScene.Show(fish, size, first, record);
            else SeaCatchCard.Show(fish, size, first, record);
            return true;
        }
    }

    /// <summary>Lets the small map show the sea as a chart with the boat on it, and where something bites that is not in the book yet.</summary>
    public sealed class SeaChart : IMiniMapGuide
    {
        private readonly SeaVoyage voyage;
        public SeaChart(SeaVoyage voyage) => this.voyage = voyage;

        public Vector2 Hero => voyage ? voyage.At : default;
        public float Sight => SeaRules.Foggy(SeaNow.Sky) ? 24f : 0f;

        public System.Collections.Generic.IEnumerable<(string, string, Vector2)> Marks
        {
            get
            {
                yield return ("Narrows", "map_lake", new Vector2(SeaMap.HomeLine - 5f, SeaMap.Narrows.y));
                if (SeaShoal.SongTonight) yield return ("Shoal", "map_mermaid", SeaPlaces.Middle(SeaMap.Shoal) + new Vector2(0f, 7f));
                if (SeaInk.Live && SeaInk.Live.Seen) yield return ("Ink", "map_ink", SeaInk.Live.At);
                if (SeaFleet.Live && SeaFleet.Live.Near)
                {
                    yield return ("Light", "map_light", SeaMap.Isles[0].Middle);
                    foreach (var ship in SeaFleet.Live.Ships) yield return (ship.name, "map_pirate", ship.At);
                }
                var log = SeaSaveBridge.Now;
                var water = SeaForecast.Water(Hero, log);
                foreach (var fish in SeaFish.All)
                {
                    if (fish.Place == null || !fish.Awake(water) || log.Fish.Has(fish)) continue;
                    yield return ("Fish_" + fish.Place, "map_fish", SeaPlaces.Middle(fish.Place) + new Vector2(0f, -7.5f));
                }
            }
        }
    }
}
