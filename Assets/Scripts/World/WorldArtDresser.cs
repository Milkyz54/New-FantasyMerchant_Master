using System.Collections.Generic;
using FantasyMerchant.City;
using FantasyMerchant.Core;
using FantasyMerchant.Combat.BossRaid;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Farm;
using FantasyMerchant.Hero;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.World
{
    /// <summary>
    /// Gives every world object its picture, whichever system built it and whenever it appears. Objects are looked at
    /// once; only those whose picture depends on a state (soil, crops, doors, portals) are checked again.
    /// </summary>
    [DefaultExecutionOrder(700)]
    [DisallowMultipleComponent]
    public sealed class WorldArtDresser : MonoBehaviour
    {
        private const float RescanSeconds = .1f;
        private const float GhostAlpha = .6f;
        /// <summary>How large loot lies on the dungeon floor beside the same thing in the bag.</summary>
        public const float DropSize = .7f;
        private const string LegacyLoanRoom = "ApeLoanShopInterior_Runtime";

        private static WorldArtDresser instance;
        private readonly HashSet<int> seen = new();
        private readonly List<SpriteRenderer> live = new();
        private float nextScan;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (instance || WorldArt.Atlas == null) return;
            var host = new GameObject(nameof(WorldArtDresser));
            DontDestroyOnLoad(host);
            instance = host.AddComponent<WorldArtDresser>();
        }

        private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
        private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            seen.Clear();
            nextScan = 0f;
        }

        private void LateUpdate()
        {
            for (int i = live.Count - 1; i >= 0; i--)
            {
                if (live[i]) Dress(live[i]);
                else live.RemoveAt(i);
            }

            if (Time.unscaledTime < nextScan) return;
            nextScan = Time.unscaledTime + RescanSeconds;
            foreach (SpriteRenderer sr in FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
            {
                if (!seen.Add(sr.GetInstanceID())) continue;
                if (Dress(sr)) live.Add(sr);
            }
        }

        /// <summary>What is put down is seen as itself from its very first picture; the look round comes only ten times a second.</summary>
        public static void AtOnce(GameObject placed)
        {
            if (Application.isPlaying && placed && placed.TryGetComponent(out SpriteRenderer plain)) Dress(plain);
        }

        /// <summary>Returns true when the object's picture can still change with its state.</summary>
        public static bool Dress(SpriteRenderer sr)
        {
            GameObject host = sr.gameObject;
            if (sr.TryGetComponent<WorldArtSkin>(out _)) return false;
            string name = host.name;
            Transform picture = host.transform.Find(WorldArt.ChildName);
            if (picture && !picture.GetComponent<WorldArtSkin>()) return false; // dressed by the coast's own art

            if (sr.TryGetComponent<WorldFarmTile>(out var soil))
                return Follow(WorldCrop.Dress(soil));
            if (sr.TryGetComponent<FarmTile>(out var bed))
            {
                WorldCrop.Plant(host, bed.Crop == null ? null : WorldCrop.Picture(bed.Crop.CropId, (WorldFarmTileState)((int)bed.State + 1), bed.IsReady ? 1f : .5f, false, FungusSeverity.None));
                return Follow(WorldArt.Stand(host, WorldCrop.Soil(WorldFarmTileState.Tilled, bed.IsWateredToday), order: WorldArt.Flat));
            }
            if (sr.TryGetComponent<FarmPlotWorldInteract>(out var plot))
                return Follow(WorldCrop.Dress(plot));
            if (sr.TryGetComponent<PlayerController>(out _))
            {
                // Body and hair sort as one figure, by the feet.
                string figureId = WorldArtCatalog.Hero(HeroUnlockStateSystem.Instance ? HeroUnlockStateSystem.Instance.ActiveHeroId : null);
                if (picture && picture.TryGetComponent<WorldArtSkin>(out var worn) && worn.Id == figureId)
                {
                    LieDown(worn);
                    return true;
                }
                WorldArtSkin hero = WorldArt.Stand(host, figureId);
                if (hero)
                {
                    if (!hero.TryGetComponent<HeroOutfit>(out _)) hero.gameObject.AddComponent<HeroOutfit>();
                    var figure = hero.TryGetComponent<SortingGroup>(out var known) ? known : hero.gameObject.AddComponent<SortingGroup>();
                    figure.sortingLayerID = sr.sortingLayerID;
                    figure.sortingOrder = WorldArt.Standing;
                }
                return true; // the player can change heroes at any time
            }
            if (sr.TryGetComponent<SimpleEnemy>(out var mob))
            {
                WorldArt.Stand(host, WorldArtCatalog.Monster(mob.MonsterTypeId));
                return false;
            }
            if (sr.TryGetComponent<RaidBossEnemy>(out var boss))
            {
                WorldArt.Stand(host, WorldArtCatalog.RaidBoss(boss.BossId));
                return false;
            }
            if (sr.TryGetComponent<LivestockPenWorldAnimalInteract>(out var grazing))
                return Follow(WorldArt.Stand(host, WorldArtCatalog.Animal(grazing.AnimalDefId)));
            if (sr.TryGetComponent<AnimalNpc>(out var housed))
            {
                WorldArt.Stand(host, WorldArtCatalog.Animal(housed.AnimalDefId));
                return false;
            }
            if (Pickup(sr) is { } found)
            {
                WorldArtSkin lying = WorldArt.Stand(host, found);
                if (lying && sr.TryGetComponent<DungeonItemPickup>(out _)) lying.transform.localScale *= DropSize;
                return false;
            }

            if (name.StartsWith("ExitPortal_", System.StringComparison.Ordinal))
                return Follow(WorldArt.Stand(host, Blocking(host) ? "d_portal_on" : "d_portal_off"));
            if (sr.TryGetComponent<DungeonTreasureChest>(out var chest))
                return Follow(WorldArt.Stand(host, chest.IsOpen ? "d_chest_open" : "d_chest"));
            if (name.StartsWith("BossDoor_", System.StringComparison.Ordinal))
            {
                WorldArtSkin door = WorldArt.Stand(host, DungeonFloorScenery.Pick("d_bossdoor")); // as wide as the gap it shuts
                if (door) door.Shown = Blocking(host); // the gate switches its collider off when the way is clear
                return Follow(door);
            }
            if (name == "Wall" && host.transform.parent && host.transform.parent.name == "DungeonPathInteriorWalls")
            {
                DungeonWall(host);
                return false;
            }
            if (name == "BuildingPlacementGhost")
            {
                if (WorldArtSkin.Of(host)) return false; // dressed anew, the red of a place that is taken would pass for its own colour
                var mode = FindFirstObjectByType<BuildingPlacementMode>();
                if (mode && mode.GhostBuildingId is { } ghost) Building(host, ghost, 32000, GhostAlpha);
                return true;
            }
            if (picture)
            {
                // Dressed by whoever laid out this place; some objects only get their square afterwards.
                WorldArt.Hide(host);
                return false;
            }
            if (sr.forceRenderingOff) return false; // hidden by whoever laid out this place
            if (WorldArtCatalog.PlacedId(name) is { } placed)
            {
                if (WorldArt.Has("furn_" + placed))
                    Furnish(host, placed, host.TryGetComponent<House.FurniturePlacementObject>(out var piece) ? piece.Lift : House.HouseFurnitureSizes.HangsAt(placed));
                else Building(host, placed, WorldArt.Standing, 1f);
                return false;
            }

            if (!WorldArtCatalog.TryByName(name, out ArtLook look)) return false;
            // Every dungeon floor has pictures of its own for the ground, the pools and the trees.
            if (look.Id is "t_dungeon" or "d_lava" or "d_tree" or "d_walltop") look = new ArtLook(DungeonFloorScenery.Pick(look.Id), look.Fit, look.Order);
            // The old pop-up loan room is drawn over the street, so its parts keep their own high orders.
            int order = host.transform.root.name == LegacyLoanRoom || InsideLoanRoom(host.transform) ? sr.sortingOrder : look.Order;
            switch (look.Fit)
            {
                case ArtFit.Hide: WorldArt.Hide(host); break;
                case ArtFit.Cover: WorldArt.Cover(host, look.Id, order); break;
                case ArtFit.Lay: WorldArt.Lay(host, look.Id, order); break;
                case ArtFit.Gate: ZoneGate.Raise(host, look.Id); break;
                default: WorldDamage.Watch(host, WorldArt.Stand(host, look.Id, order: order)); break;
            }
            return false;
        }

        // A beaten hero lies where they fell, under their own soul, until Return Home is pressed.
        private static void LieDown(WorldArtSkin hero)
        {
            bool beaten = DeathPenaltyHandler.IsDeathFlowActive;
            if (beaten == hero.Fallen) return;
            hero.Fallen = beaten;
            if (beaten) WorldSoul.Above(hero, () => hero && hero.Fallen);
        }

        private static bool Follow(WorldArtSkin skin)
        {
            if (skin) skin.Settle();
            return true;
        }

        private static bool Blocking(GameObject gate) => gate.TryGetComponent<Collider2D>(out var col) && col.enabled;

        private static bool InsideLoanRoom(Transform node)
        {
            for (; node; node = node.parent) if (node.name == LegacyLoanRoom) return true;
            return false;
        }

        private static string Pickup(SpriteRenderer sr)
        {
            if (sr.TryGetComponent<WildMushroomPickup>(out var mushroom)) return Mushroom(mushroom.ItemId);
            if (sr.TryGetComponent<WinterForestResourcePickup>(out var winter))
                return winter.ItemId == WinterForestSpawnRules.IceFishId ? "p_fish_ice"
                    : winter.ItemId == WinterForestSpawnRules.CommonFishId ? "p_fish"
                    : winter.ItemId == WinterForestSpawnRules.WinterMushroomId ? "p_mush_brown" : "p_crystal";
            if (sr.TryGetComponent<WinterForestDeerInteract>(out _)) return "deer";
            if (sr.TryGetComponent<LakeBeachMaterialPickup>(out var beach))
                return beach.ItemId == Fishing.FishingRandomEvent.StarfishId ? "p_starfish" : "p_shell";
            if (sr.TryGetComponent<DungeonItemPickup>(out var drop)) return WorldArtCatalog.Item(drop.ItemId) ?? "p_loot";
            if (sr.TryGetComponent<BarnAnimalProductPickup>(out var produce)) return WorldArt.Has("p_" + produce.ProductItemId) ? "p_" + produce.ProductItemId : "p_basket";
            return null;
        }

        private static string Mushroom(string itemId)
        {
            if (WildMushroomSpawnRules.IsPoisonous(itemId)) return "p_mush_poison";
            if (itemId == WildMushroomSpawnRules.GoldenMushroomId) return "p_mush_gold";
            return itemId == WildMushroomSpawnRules.RedMushroomId ? "p_mush_red" : "p_mush_brown";
        }

        // The marker sits on the middle of the building's plot; the wall's lower edge belongs on the plot's.
        private static void Building(GameObject host, string id, int order, float alpha)
        {
            bool pen = id == AnimalFarmSystem.LivestockPenBuildingId, field = id == FarmPlotWorldInteract.FarmPlotBuildingId;
            string art = pen ? "pen" : field ? "plot_Empty" : "b_" + id;
            float front = pen ? 1.75f : field ? 1f
                : BuildingDataCatalog.TryGetBuilding(id, out var def) && def != null ? def.gridH * .5f : 1f;
            // Animals walk about inside the pen, so it lies under them like the ground does.
            if (pen && order == WorldArt.Standing) order = WorldArt.Flat;
            WorldArtSkin skin = WorldArt.StandAt(host, art, (Vector2)host.transform.position + Vector2.down * front, order, alpha);
            if (alpha >= 1f) WorldDamage.Watch(host, skin);
        }

        /// <summary>Stands a piece of furniture at its marker, this much above the floor.</summary>
        internal static WorldArtSkin Furnish(GameObject host, string id, float lift, float alpha = 1f)
        {
            float turn = Mathf.Repeat(host.transform.eulerAngles.z, 360f);
            bool flat = House.HouseFurnitureSizes.IsSurface(id);
            WorldArtSkin skin = WorldArt.StandAt(host, WorldArt.Raised("furn_" + id, lift),
                (Vector2)host.transform.position + (flat ? Vector2.zero : Vector2.down * .5f), flat ? WorldArt.Path : House.HouseFurnitureSizes.IsRug(id) ? WorldArt.Path + 1 : WorldArt.Standing, alpha);
            if (skin) skin.Picture.flipX = turn > 135f && turn < 315f;
            return skin;
        }

        // A wall with open floor below it shows its front face; one with more wall below shows its top.
        private static void DungeonWall(GameObject wall)
        {
            Vector2 below = (Vector2)wall.transform.position + Vector2.down * wall.transform.lossyScale.y;
            bool more = false;
            foreach (Collider2D hit in Physics2D.OverlapPointAll(below))
                more |= hit.transform.parent == wall.transform.parent && hit.name == "Wall";
            WorldArtSkin skin = WorldArt.Lay(wall, more ? DungeonFloorScenery.Pick("d_walltop") : DungeonFloorScenery.Face(wall.transform.position), WorldArt.Path + 1);
            // Cells are a hair wider than one unit; without this the floor shows through between them.
            if (skin) skin.transform.localScale = Vector3.Scale(skin.transform.localScale, new Vector3(1.02f, 1.02f, 1f));
        }
    }
}
