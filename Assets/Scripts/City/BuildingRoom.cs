using System;
using System.Collections.Generic;
using FantasyMerchant.Farm;
using FantasyMerchant.Map;
using FantasyMerchant.Utilities;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace FantasyMerchant.City
{
    /// <summary>
    /// No building stands on another one (owner 2026-12-26). Each has a plot of its own: as deep as its card says and at least as wide as it is
    /// drawn. What belongs to the place keeps its ground as well: the house and the shed at home, the Market Hall and the stalls in town, tilled soil
    /// and decorations. In town all of the plot lies on the lots, and decorations keep off the buildings too (owner 2026-12-27). What was put too
    /// close before stays where it is.
    /// </summary>
    public static class BuildingRoom
    {
        /// <summary>Two plots may reach into each other by this much, in world units. Nobody sees it, and nobody aims better with a mouse.</summary>
        public const float Slack = .15f;

        // The room in front of a door, a well or a bench, for the hero to stand in.
        private const float Doorway = 1.4f;

        /// <summary>What the night market puts up on the lots: its stall, and the lamps that stand there by day as well.</summary>
        public static readonly Vector2 NightStall = new(5f, -2f);
        public static readonly Vector2[] NightLamps = { new(2.5f, 1f), new(5f, 1f), new(7.5f, 1f) };

        private static readonly Dictionary<string, Rect> plots = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>The ground that belongs to a building which is put down here.</summary>
        public static Rect Plot(string buildingId, Vector2 at)
        {
            buildingId ??= string.Empty;
            if (!plots.TryGetValue(buildingId, out Rect plot)) plots[buildingId] = plot = Measure(buildingId);
            plot.position += at;
            return plot;
        }

        private static Rect Measure(string buildingId)
        {
            Rect plot = BuiltGround.Foot(buildingId, Vector2.zero);
            // Beds lie edge to edge.
            if (string.Equals(buildingId, FarmPlotWorldInteract.FarmPlotBuildingId, StringComparison.OrdinalIgnoreCase)) return plot;
            bool pen = string.Equals(buildingId, AnimalFarmSystem.LivestockPenBuildingId, StringComparison.OrdinalIgnoreCase);
            if (!pen && BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson card) && card != null)
            {
                var side = new Vector2(Mathf.Max(1, card.gridW), Mathf.Max(1, card.gridH));
                plot = new Rect(side * -.5f, side);
            }
            if (WorldArt.Get(pen ? "pen" : "b_" + buildingId) is not { } picture) return plot;
            plot.xMin = Mathf.Min(plot.xMin, picture.bounds.min.x);
            plot.xMax = Mathf.Max(plot.xMax, picture.bounds.max.x);
            return plot;
        }

        /// <summary>Whether two plots share more ground than nobody would notice.</summary>
        public static bool Share(Rect one, Rect other) =>
            one.xMin < other.xMax - Slack && other.xMin < one.xMax - Slack && one.yMin < other.yMax - Slack && other.yMin < one.yMax - Slack;

        /// <summary>The fewest tiles between the middles of these two when they stand wall to wall, counted as the bonus of a pair counts them.</summary>
        public static int Nearest(string one, string other)
        {
            Rect a = Plot(one, Vector2.zero), b = Plot(other, Vector2.zero);
            return Mathf.RoundToInt(Mathf.Min(a.xMax - b.xMin, b.xMax - a.xMin, (a.height + b.height) * .5f) - Slack);
        }

        /// <summary>Whether two buildings stand side by side: wall towards wall, with less than a tile between them.</summary>
        public static bool SideBySide(string one, Vector2 at, string other, Vector2 there)
        {
            Rect a = Plot(one, at), b = Plot(other, there);
            float across = Mathf.Max(a.xMin, b.xMin) - Mathf.Min(a.xMax, b.xMax), along = Mathf.Max(a.yMin, b.yMin) - Mathf.Min(a.yMax, b.yMax);
            return Mathf.Max(across, along) < 1f && Mathf.Min(across, along) < 0f;
        }

        /// <summary>Whether this building cannot be put here, and what to tell the player.</summary>
        public static bool InTheWay(Scene scene, string buildingId, Vector2 at, out string why)
        {
            if (scene.name == CityNavContext.CityIndoorSceneName && !BuildingPlacementCommercialPadRules.IsAllowedPlacementPosition(at))
            {
                why = "Build on the lots, to the right of the avenue";
                return true;
            }
            if (OverTheEdge(scene, buildingId, at))                                                         // before the trees: no clearing helps here
            {
                why = Sentence(Edge);
                return true;
            }
            if (BuiltGround.Occupied(scene, BuiltGround.Foot(buildingId, at), out why)) return true;
            if (!Taken(scene, buildingId, at, out string what)) return false;
            why = Sentence(what);
            return true;
        }

        /// <summary>The same for a path, a fence or a lamp on this cell. They may lie in front of a door, but not under a wall, on a bed or on each other.</summary>
        public static bool InTheWay(Scene scene, Rect cell, out string why)
        {
            if (BuiltGround.Occupied(scene, cell, out why)) return true;
            if (!Taken(scene, cell, 0f, out string what, null)) return false;
            why = Sentence(what);
            return true;
        }

        private static string Sentence(string what) => char.ToUpperInvariant(what[0]) + what.Substring(1) + " is in the way here";

        /// <summary>Whether a placed building can become the next bigger one where it stands. One that does not grow always can.</summary>
        public static bool CanGrow(BuildingSystem buildings, string instanceGuid, out string why)
        {
            why = null;
            BuildingSystem.PlacedBuilding built = null;
            foreach (BuildingSystem.PlacedBuilding one in buildings.GetPlacedBuildings()) if (one != null && one.instanceGuid == instanceGuid) built = one;
            Scene scene = SceneManager.GetActiveScene();
            if (built == null || !BuiltGround.StandsIn(built, scene) || Next(built.buildingId) is not { } next) return true;
            var at = new Vector2(built.worldX, built.worldY);
            Vector2 now = Plot(built.buildingId, at).size, then = Plot(next, at).size;
            if (then.x <= now.x && then.y <= now.y) return true;
            string what = Edge;
            if (OverTheEdge(scene, next, at) || !BuiltGround.Occupied(scene, BuiltGround.Foot(next, at), out why) && Taken(scene, next, at, out what, instanceGuid)) why = $"No room to grow: {what} is in the way";
            else if (why != null) why = "No room to grow. " + why;
            return why == null;
        }

        private const string Edge = "the edge of the lots";

        // One that is there from before keeps its place, but the next bigger one does not reach further out.
        private static bool OverTheEdge(Scene scene, string buildingId, Vector2 at) =>
            scene.name == CityNavContext.CityIndoorSceneName && !BuildingPlacementCommercialPadRules.HoldsWholePlot(Plot(buildingId, at));

        private static string Next(string buildingId)
        {
            BuildingDataCatalog.EnsureLoaded();
            if (BuildingDataCatalog.Upgrades?.rows is { } rows)
                foreach (BuildingUpgradeRowJson row in rows)
                    if (row != null && string.Equals(row.fromId, buildingId, StringComparison.OrdinalIgnoreCase)) return row.toId;
            return null;
        }

        /// <summary>What stands on the ground this building needs, as it is called in the middle of a sentence. <paramref name="except"/> is the building itself.</summary>
        public static bool Taken(Scene scene, string buildingId, Vector2 at, out string what, string except = null) => Taken(scene, Plot(buildingId, at), Doorway, out what, except);

        private static bool Taken(Scene scene, Rect plot, float front, out string what, string except)
        {
            foreach ((Rect ground, string name, string building) in Standing(scene, front, except))
            {
                if (!Share(plot, ground)) continue;
                what = name ?? NameOf(building);
                return true;
            }
            what = null;
            return false;
        }

        // "Blueprint: Power Station" is what the bag calls it.
        private static string NameOf(string buildingId)
        {
            string name = BuildingDataCatalog.GetBuildingDisplayName(buildingId);
            return "the " + name.Substring(name.IndexOf(':') + 1).Trim();
        }

        private static IEnumerable<(Rect ground, string name, string building)> Standing(Scene scene, float front, string except)
        {
            if (BuildingSystem.Instance)
                foreach (BuildingSystem.PlacedBuilding built in BuildingSystem.Instance.GetPlacedBuildings())
                    if (BuiltGround.StandsIn(built, scene) && built.instanceGuid != except)
                        yield return (Plot(built.buildingId, new Vector2(built.worldX, built.worldY)), null, built.buildingId);
            foreach (UtilityPlacedBuildingMarkerTag built in Object.FindObjectsByType<UtilityPlacedBuildingMarkerTag>(FindObjectsSortMode.None))
                if (built.gameObject.scene == scene) yield return (Plot(built.BuildingCode, built.transform.position), null, built.BuildingCode);
            foreach ((Rect ground, string name) in scene.name == CityNavContext.MainSceneName ? AtHome(scene, front) : InTown(scene)) yield return (ground, name, null);
        }

        private static IEnumerable<(Rect, string)> AtHome(Scene scene, float front)
        {
            foreach (KeyValuePair<string, HomeYardLayoutRules.Spot> spot in HomeYardLayoutRules.Spots)
                if (spot.Key switch { "House" => "your house", "Warehouse" => "the warehouse", "Well" => "the well", "TrashCan" => "the trash can", "CraftingStation" => "the crafting station", _ => null } is { } name)
                    yield return (InFront(spot.Value.Foot, spot.Value.Solid, front), name);
            foreach (Vector2 bed in HomeYardLayoutRules.GardenBeds) yield return (new Rect(bed.x - 1f, bed.y - .5f, 2f, 1f), "a garden bed");
            foreach (WorldFarmTile soil in BuiltGround.Soil)
                if (soil && soil.gameObject.scene == scene) yield return (Square(soil.transform.position, WorldFarmTileRules.CellSize), "tilled soil");
            if (!FarmDecorationSystem.Instance) yield break;
            foreach (FarmDecorationPlacedEntry entry in FarmDecorationSystem.Instance.GetPlacedEntries())
                if (entry != null) yield return (Square(FarmDecorationGridRules.CellToWorldCenter(new Vector2Int(entry.cellX, entry.cellY)), FarmDecorationGridRules.CellSize), "a decoration");
        }

        private static IEnumerable<(Rect, string)> InTown(Scene scene)
        {
            yield return (InFront(CityIndoorCommercialZoneLayoutRules.MarketHallWorld, CityIndoorCommercialZoneBootstrap.MarketHallWalls, Doorway), "the Market Hall");
            foreach (MikChangShopInteractable keeper in Object.FindObjectsByType<MikChangShopInteractable>(FindObjectsSortMode.None))
                if (keeper.gameObject.scene == scene) yield return (Square(keeper.transform.position, 2f), "Mik Chang");
            yield return (Square(NightStall, 2.6f), "the night market");
            foreach (Vector2 lamp in NightLamps) yield return (new Rect(lamp.x - .4f, lamp.y - .75f, .8f, .6f), "a street lamp");
        }

        /// <summary>Walls that stand on this foot, with that much ground in front of them.</summary>
        private static Rect InFront(Vector2 foot, Vector2 walls, float front) => new(foot.x - walls.x * .5f, foot.y - front, walls.x, walls.y + front);

        private static Rect Square(Vector2 middle, float side) => new(middle - Vector2.one * (side * .5f), Vector2.one * side);
    }
}
