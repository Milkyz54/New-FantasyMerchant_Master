using System;
using System.Collections.Generic;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.World
{
    public enum ArtFit
    {
        /// <summary>Stands on the object's bottom edge and sorts with everything else that stands.</summary>
        Stand,

        /// <summary>Lies flat over the object's centre.</summary>
        Lay,

        /// <summary>Repeats over the whole object.</summary>
        Cover,

        /// <summary>The object is part of a bigger picture and draws nothing itself.</summary>
        Hide,

        /// <summary>A great gate that stands behind the spot it is used from.</summary>
        Gate
    }

    /// <summary>Which picture an object wears and how.</summary>
    public readonly struct ArtLook
    {
        public readonly string Id;
        public readonly ArtFit Fit;
        public readonly int Order;

        public ArtLook(string id, ArtFit fit = ArtFit.Stand, int order = WorldArt.Standing)
        {
            Id = id;
            Fit = fit;
            Order = order;
        }
    }

    /// <summary>
    /// Object name to picture. Names are the only thing the scenes, prefabs and runtime builders have in common,
    /// and gameplay already finds these objects by the same names, so nothing new has to be kept in step.
    /// </summary>
    public static class WorldArtCatalog
    {
        private static readonly Dictionary<string, ArtLook> ByName = new(StringComparer.Ordinal)
        {
            // Home
            ["House"] = new("house"),
            ["Warehouse"] = new("warehouse"),
            ["Well"] = new("well"),
            ["TrashCan"] = new("trash"),
            ["CraftingStation"] = new("workshop"),
            ["ForestZoneGate"] = new("gate_forest", ArtFit.Gate),
            ["CommerceHubGate"] = new("gate_market", ArtFit.Gate),

            // Forest
            ["ForestExitPortal"] = new("gate_home", ArtFit.Gate),
            ["LakeZoneGate"] = new("gate_lake", ArtFit.Gate),
            ["DungeonGate"] = new("gate_dungeon", ArtFit.Gate),
            ["ForestTrail"] = new("t_forest", ArtFit.Cover, WorldArt.Ground),
            ["WaterZone"] = new("kappa_pool", ArtFit.Lay, WorldArt.Path + 1),
            ["KappaNpcPlaceholder"] = new("npc_kappa"),

            // Market
            ["CityExitDoor"] = new("gate_home", ArtFit.Gate),
            ["CityMarketHall"] = new("b_MARKET_HALL"),
            ["CityFloor"] = new(null, ArtFit.Hide),
            ["Stall"] = new("night_stall"),
            ["MikChang_NPC"] = new("npc_mikchang"),
            ["WeddingShopNpc_World"] = new("npc_wedding"),
            ["ConstructionShopNpc_World"] = new("npc_robin"),
            ["LoanSharkApe_CommercialSabotage"] = new("ape_wreck"),
            ["LoanSharkApe_Sabotage"] = new("ape_wreck"),
            ["Zincrae_NPC_HS10"] = new("npc_zincrae"),
            ["Zincrae_NPC_HS11"] = new("npc_zincrae"),
            ["ZincraeNoteProp_HS11"] = new("p_note"),

            // Shop interiors
            ["InteriorFloor"] = new("t_wood", ArtFit.Cover, WorldArt.Ground),
            ["FloorOutline"] = new(null, ArtFit.Hide),
            ["Wall_North"] = new("t_beam", ArtFit.Cover, WorldArt.Flat),
            ["Wall_South"] = new("t_beam", ArtFit.Cover, WorldArt.Flat),
            ["Wall_East"] = new("t_beam", ArtFit.Cover, WorldArt.Flat),
            ["Wall_West"] = new("t_beam", ArtFit.Cover, WorldArt.Flat),
            ["Exit_Door"] = new("exit_mat", ArtFit.Lay, WorldArt.Flat + 1),
            ["Counter"] = new("r_bar_ApeLoan"),
            ["NolandShop_Counter"] = new("r_bar_Fishing"),
            ["NolandNpc"] = new("npc_noland"),
            ["WeddingShopNpc"] = new("npc_wedding"),
            ["LoanSharkApeNpc"] = new("npc_ape"),

            // Inside the hero's house
            ["Floor"] = new("t_wood", ArtFit.Cover, WorldArt.Ground - 1),
            ["RoomBounds_N"] = new("t_beam", ArtFit.Cover, WorldArt.Flat),
            ["RoomBounds_S"] = new("t_beam", ArtFit.Cover, WorldArt.Flat),
            ["RoomBounds_E"] = new("t_beam", ArtFit.Cover, WorldArt.Flat),
            ["RoomBounds_W"] = new("t_beam", ArtFit.Cover, WorldArt.Flat),
            ["Bed"] = new("bed"),
            ["HomeWardrobe"] = new("wardrobe"),
            ["HouseExit"] = new("exit_mat", ArtFit.Lay, WorldArt.Flat + 1),

            // Barn and the pen outside it
            ["BarnPenFloorVisual"] = new("t_straw", ArtFit.Cover, WorldArt.Path),
            ["BarnPenBorder_N"] = new("t_beam", ArtFit.Cover, WorldArt.Flat),
            ["BarnPenBorder_S"] = new("t_beam", ArtFit.Cover, WorldArt.Flat),
            ["BarnPenBorder_E"] = new("t_beam", ArtFit.Cover, WorldArt.Flat),
            ["BarnPenBorder_W"] = new("t_beam", ArtFit.Cover, WorldArt.Flat),
            ["PenInteriorFloor"] = new(null, ArtFit.Hide),
            ["Edge_N"] = new(null, ArtFit.Hide),
            ["Edge_S"] = new(null, ArtFit.Hide),
            ["Edge_E"] = new(null, ArtFit.Hide),
            ["Edge_W"] = new(null, ArtFit.Hide),
            ["GrowthVisual"] = new(null, ArtFit.Hide),
            ["FungusIndicator"] = new(null, ArtFit.Hide),
            ["Fill"] = new(null, ArtFit.Hide),

            // Dungeon
            ["DungeonGround"] = new("t_dungeon", ArtFit.Cover, WorldArt.Ground),
            ["FloorTile"] = new(null, ArtFit.Hide),
            ["HazardTile"] = new("d_lava", ArtFit.Lay, WorldArt.Path + 1),
            ["TreeObstacle"] = new("d_tree"),
            ["DungeonAscendWarp"] = new("d_stairs", ArtFit.Lay, WorldArt.Path + 1),
            ["DungeonDescendWarp"] = new("d_stairs_up", ArtFit.Lay, WorldArt.Path + 1),
            ["DungeonAscendStairs"] = new("d_stairs", ArtFit.Lay, WorldArt.Path + 1),
        };

        // Longer, numbered or generated names. The first match wins.
        private static readonly (string Prefix, ArtLook Look)[] ByPrefix =
        {
            ("GatherNode_Tree", new("g_Tree")),
            ("GatherNode_Rock", new("g_Rock")),
            ("GatherNode_IronDeposit", new("g_IronDeposit")),
            ("GatherNode_ClayDeposit", new("g_ClayDeposit")),
            ("GatherNode_GrassBush", new("g_GrassBush")),
            ("FarmDeco_FarmDecoSp", new("deco_sp")),
            ("FarmDeco_FarmDecoWp", new("deco_wp")),
            ("FarmDeco_FarmDecoSf", new("deco_wall")),
            ("FarmDeco_FarmDecoBw", new("deco_wall")),
            ("FarmDeco_FarmDecoCw", new("deco_wall")),
            ("FarmDeco_FarmDecoWf", new("deco_wf")),
            ("FarmDeco_FarmDecoLt", new("lamp")),
            ("PenFenceRail_", new(null, ArtFit.Hide)),
            ("PenWall_", new(null, ArtFit.Hide)),
            ("TreasureChest_", new("d_chest")),
            ("TrapSpike_", new("d_spikes", ArtFit.Lay, WorldArt.Path + 1)),
            ("StairDown_", new("d_stairs", ArtFit.Lay, WorldArt.Path + 2)),
            ("BoundaryWall_", new("d_walltop", ArtFit.Cover, WorldArt.Path + 1)),
            ("DungeonFloorEscapeExitInteract_F", new("d_stairs_up", ArtFit.Lay, WorldArt.Path + 1)),
            ("Lamp_", new("lamp")),
        };

        private static readonly Dictionary<string, string> AnimalByDefinition = new(StringComparer.OrdinalIgnoreCase)
        {
            ["AN001"] = "animal_bee",
            ["AN002"] = "animal_chicken",
            ["AN-NEW01"] = "animal_cow",
            ["AN-NEW02"] = "animal_pig",
        };

        /// <summary>Every fixed picture this class can answer with, so a test can check they are all drawn.</summary>
        public static IEnumerable<string> FixedPictures()
        {
            foreach (ArtLook look in ByName.Values) if (look.Id != null) yield return look.Id;
            foreach (var entry in ByPrefix) if (entry.Look.Id != null) yield return entry.Look.Id;
            foreach (string id in AnimalByDefinition.Values) yield return id;
        }

        public static bool TryByName(string name, out ArtLook look)
        {
            look = default;
            if (string.IsNullOrEmpty(name)) return false;
            if (ByName.TryGetValue(name, out look)) return true;
            foreach (var entry in ByPrefix)
            {
                if (!name.StartsWith(entry.Prefix, StringComparison.Ordinal)) continue;
                look = entry.Look;
                return true;
            }

            // Shopkeepers: "Tina" indoors, "marisa_npc" for the ones who also carry a relationship id.
            string person = name.EndsWith("_npc", StringComparison.Ordinal) ? name.Substring(0, name.Length - 4) : name;
            string npc = "npc_" + person.ToLowerInvariant();
            if (person.IndexOf('_') < 0 && WorldArt.Has(npc))
            {
                look = new ArtLook(npc);
                return true;
            }

            return false;
        }

        /// <summary>The definition id inside "Placed_RS002_1a2b3c4d" or "Placed_UT001"; null for other names.</summary>
        public static string PlacedId(string name)
        {
            const string prefix = "Placed_";
            if (name == null || !name.StartsWith(prefix, StringComparison.Ordinal)) return null;
            string id = name.Substring(prefix.Length);
            if (WorldArt.Has("b_" + id) || WorldArt.Has("furn_" + id)) return id;
            int cut = id.LastIndexOf('_');
            return cut > 0 ? id.Substring(0, cut) : id;
        }

        /// <summary>The picture of a hero. The merchant is the player's own figure, whose hair is drawn and coloured apart.</summary>
        public static string Hero(string heroId)
        {
            string own = "hero_" + heroId;
            return heroId == HeroProgressionRules.MerchantHeroId || !WorldArt.Has(own + "-0") ? "hero" : own;
        }

        public static string Animal(string definitionId) =>
            definitionId != null && AnimalByDefinition.TryGetValue(definitionId.Trim(), out string id) ? id : "animal_sheep";

        public static string Monster(string typeId)
        {
            string id = typeId?.Trim().ToUpperInvariant() ?? string.Empty;
            if (WorldArt.Has("mob_" + id)) return "mob_" + id;
            return WorldArt.Has("boss_" + id) ? "boss_" + id : "mob_MS001";
        }

        private static readonly string[] BossNames = { "Goblin King", "Ogre Lord", "Fire Dragon", "Shadow Demon", "Ancient Titan" };

        /// <summary>What a raid boss is called over its head, as in Fixed_Boss_Types.csv.</summary>
        public static string RaidBossName(string bossId) => BossNames[RaidBoss(bossId)[^1] - '1'];

        /// <summary>Raid bosses are numbered by tier; the last picture serves any tier beyond the drawn ones.</summary>
        public static string RaidBoss(string bossId)
        {
            int tier = !string.IsNullOrEmpty(bossId) && char.IsDigit(bossId.Trim()[^1]) ? bossId.Trim()[^1] - '0' : 1;
            return "boss_BS00" + Mathf.Clamp(tier, 1, 5);
        }

        /// <summary>What a menu shows for an id: an item, else a building, a piece of furniture or an animal.</summary>
        public static string Icon(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;
            if (Item(id) is { } item) return item;
            id = id.Trim();
            foreach (string kind in new[] { "b_", "furn_" }) if (WorldArt.Has(kind + id)) return kind + id;
            return null;
        }

        /// <summary>The picture of an item, the same in the bag, in the shops and on the ground; null when it has none.</summary>
        public static string Item(string itemId) => !string.IsNullOrWhiteSpace(itemId) && WorldArt.Has("i_" + itemId.Trim()) ? "i_" + itemId.Trim() : null;
    }
}
