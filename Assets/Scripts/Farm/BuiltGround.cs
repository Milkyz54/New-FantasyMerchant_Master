using System;
using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// The ground the player has put to use: buildings, farm plots, pens, dug soil and decorations. Trees, rocks, logs and grass do not
    /// come back there. Once it is cleared away they grow again, counting their days from then (owner 2026-12-24).
    /// </summary>
    public static class BuiltGround
    {
        /// <summary>How far from the edge things keep off; a tree needs more, or its crown would hang over the beds.</summary>
        public const float Margin = .25f, TreeMargin = .6f;
        private const float PenSide = 3.5f, PlotSide = 2f;

        private static readonly List<WorldFarmTile> dug = new();
        private static readonly List<Rect> rects = new();
        private static int dugChanges, markFrame = -1, mark, listed;
        private static Scene listedScene;

        internal static void Dug(WorldFarmTile tile)
        {
            if (!dug.Contains(tile)) dug.Add(tile);
            dugChanges++;
            markFrame = -1;
        }

        internal static void Filled(WorldFarmTile tile)
        {
            dug.Remove(tile);
            dugChanges++;
            markFrame = -1;
        }

        /// <summary>A number that changes whenever something is placed, dug, made bigger or taken away.</summary>
        public static int Mark()
        {
            if (markFrame == Time.frameCount && Application.isPlaying) return mark;
            markFrame = Time.frameCount;
            unchecked
            {
                int sum = dugChanges * 486187739 + SceneManager.GetActiveScene().handle;
                if (BuildingSystem.Instance)
                    foreach (BuildingSystem.PlacedBuilding built in BuildingSystem.Instance.GetPlacedBuildings())
                        if (built != null) sum = ((sum * 31 + (built.instanceGuid?.GetHashCode() ?? 0)) * 31 + (built.buildingId?.GetHashCode() ?? 0)) * 31 + built.worldX.GetHashCode() * 7 + built.worldY.GetHashCode();
                if (FarmDecorationSystem.Instance)
                    foreach (FarmDecorationPlacedEntry entry in FarmDecorationSystem.Instance.GetPlacedEntries())
                        if (entry != null) sum = sum * 31 + entry.cellX * 397 + entry.cellY;
                return mark = sum;
            }
        }

        /// <summary>Everything in use on this scene's ground.</summary>
        public static List<Rect> In(Scene scene)
        {
            if (Mark() == listed && scene == listedScene && Application.isPlaying) return rects;
            listed = Mark();
            listedScene = scene;
            rects.Clear();
            if (BuildingSystem.Instance)
                foreach (BuildingSystem.PlacedBuilding built in BuildingSystem.Instance.GetPlacedBuildings())
                    if (StandsIn(built, scene)) rects.Add(Foot(built.buildingId, new Vector2(built.worldX, built.worldY)));
            foreach (WorldFarmTile tile in dug)
                if (tile && tile.gameObject.scene == scene) rects.Add(Square(tile.transform.position, WorldFarmTileRules.CellSize));
            if (FarmDecorationSystem.Instance && FarmDecorationPlacementRules.IsAllowedPlacementScene(scene.name))
                foreach (FarmDecorationPlacedEntry entry in FarmDecorationSystem.Instance.GetPlacedEntries())
                    if (entry != null) rects.Add(Square(FarmDecorationGridRules.CellToWorldCenter(new Vector2Int(entry.cellX, entry.cellY)), FarmDecorationGridRules.CellSize));
            return rects;
        }

        /// <summary>Whether a building stands in this scene. One at 0, 0 is kept in the bag of the town and was never put anywhere.</summary>
        internal static bool StandsIn(BuildingSystem.PlacedBuilding built, Scene scene) =>
            built != null && (built.worldX != 0f || built.worldY != 0f)
            && string.Equals(string.IsNullOrWhiteSpace(built.placementSceneName) ? Map.CityNavContext.MainSceneName : built.placementSceneName.Trim(), scene.name, StringComparison.OrdinalIgnoreCase);

        /// <summary>Every bed that was dug with the hoe.</summary>
        internal static IReadOnlyList<WorldFarmTile> Soil => dug;

        /// <summary>The ground one building takes up when it is put down here.</summary>
        public static Rect Foot(string buildingId, Vector2 at)
        {
            if (string.Equals(buildingId, AnimalFarmSystem.LivestockPenBuildingId, StringComparison.OrdinalIgnoreCase)) return Square(at, PenSide);
            if (string.Equals(buildingId, FarmPlotWorldInteract.FarmPlotBuildingId, StringComparison.OrdinalIgnoreCase)) return Square(at, PlotSide);
            BuildingDataCatalog.EnsureLoaded();
            if (BuildingDataCatalog.TryGetBuilding(buildingId, out BuildingEntryJson def) && def != null
                && WorldMovementCoverageSolidRules.TryResolvePlacedFootprintWorld(def.gridW, def.gridH, out Vector2 size, out Vector2 offset))
                return new Rect(at + offset - size * .5f, size);
            return Square(at, 1f);
        }

        public static bool Covers(List<Rect> built, Vector2 foot, float margin)
        {
            foreach (Rect ground in built)
                if (foot.x > ground.xMin - margin && foot.x < ground.xMax + margin && foot.y > ground.yMin - margin && foot.y < ground.yMax + margin) return true;
            return false;
        }

        /// <summary>How far off a plant has to be. What still stands beside the new bed may stay; only what was cleared keeps its distance.</summary>
        public static float MarginOf(SceneryKind kind, bool stands) => stands && kind != SceneryKind.Grass ? 0f : kind == SceneryKind.Tree ? TreeMargin : Margin;

        /// <summary>
        /// Whether this ground cannot be built on yet, and what to tell the player: a tree, log or rock still stands there, or it is
        /// water, a wall or a gate. Those are painted into the land: a building on top would leave a gap to walk through beside it.
        /// Grass is simply built over.
        /// </summary>
        public static bool Occupied(Scene scene, Rect ground, out string why)
        {
            why = Standing(scene, ground, out string what) ? $"Clear the {what} here first" : null;
            if (why == null && string.Equals(scene.name, Map.CityNavContext.MainSceneName, StringComparison.OrdinalIgnoreCase)) why = Painted(ground);
            return why != null;
        }

        private static string Painted(Rect ground)
        {
            const int steps = 8;
            for (int i = 0; i <= steps; i++)
                for (int k = 0; k <= steps; k++)
                {
                    var spot = new Vector2(Mathf.Lerp(ground.xMin, ground.xMax, i / (float)steps), Mathf.Lerp(ground.yMin, ground.yMax, k / (float)steps));
                    if (Map.HomeHillLayoutRules.InWater(spot)) return "You cannot build on the water";
                    if (Map.HomeHillLayoutRules.Land.OnWall(spot, .1f) || Map.HomeHillLayoutRules.Land.OnFlight(spot, .1f)) return "The wall is in the way here";
                    if (Map.ZoneGate.Covers("gate_forest", Map.HomeYardLayoutRules.Spots["ForestZoneGate"].Use, spot, 0f)
                        || Map.ZoneGate.Covers("gate_market", Map.HomeYardLayoutRules.Spots["CommerceHubGate"].Use, spot, 0f)) return "Keep the gate free";
                }
            return null;
        }

        private static bool Standing(Scene scene, Rect ground, out string what)
        {
            what = null;
            foreach (SceneryGather keeper in UnityEngine.Object.FindObjectsByType<SceneryGather>(FindObjectsSortMode.None))
            {
                if (keeper.gameObject.scene != scene) continue;
                foreach (SceneryGather.Thing thing in keeper.Things)
                {
                    if (!thing.Stands || thing.Kind == SceneryKind.Grass || !Touches(ground, thing.Foot)) continue;
                    what = thing.Kind.ToString().ToLowerInvariant();
                    return true;
                }
            }
            foreach (FarmGatherNode node in UnityEngine.Object.FindObjectsByType<FarmGatherNode>(FindObjectsSortMode.None))
            {
                if (node.gameObject.scene != scene || !node.Stands || node.Kind == FarmGatherKind.GrassBush || !Touches(ground, node.transform.position)) continue;
                what = node.Kind switch { FarmGatherKind.Tree => "tree", FarmGatherKind.Rock => "rock", FarmGatherKind.IronDeposit => "iron deposit", _ => "clay deposit" };
                return true;
            }
            return false;
        }

        private static bool Touches(Rect ground, Vector2 foot) =>
            foot.x > ground.xMin - Margin && foot.x < ground.xMax + Margin && foot.y > ground.yMin - Margin && foot.y < ground.yMax + Margin;

        private static Rect Square(Vector2 middle, float side) => new(middle - Vector2.one * (side * .5f), Vector2.one * side);
    }
}
