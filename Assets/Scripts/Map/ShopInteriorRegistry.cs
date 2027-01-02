using FantasyMerchant.Economy;
using UnityEngine;

namespace FantasyMerchant.Map
{
    public enum ShopNpcSpawnRole
    {
        MerchantOnly = 0,
        RelationshipSingle = 1,
        Cashier = 2,
        Partner = 3,
        ServiceWedding = 4,
        ServiceConstruction = 5,
        LoanApeBroker = 6
    }

    public readonly struct ShopNpcSpawnDef
    {
        public readonly string ObjectName;
        public readonly string NpcId;
        public readonly Color Color;
        public readonly Vector3 LocalPosition;
        public readonly NpcMerchantShopKind? ShopKind;
        public readonly ShopNpcSpawnRole Role;

        public ShopNpcSpawnDef(
            string objectName,
            string npcId,
            Color color,
            Vector3 localPosition,
            ShopNpcSpawnRole role,
            NpcMerchantShopKind? shopKind = null)
        {
            ObjectName = objectName;
            NpcId = npcId ?? string.Empty;
            Color = color;
            LocalPosition = localPosition;
            Role = role;
            ShopKind = shopKind;
        }
    }

    public readonly struct ShopInteriorDef
    {
        public readonly string SceneName;
        public readonly string DoorName;
        public readonly Vector3 DoorPositionOnCityIndoor;
        public readonly Vector3 PlayerSpawn;
        public readonly Vector3 ExitLocalPosition;
        public readonly Vector2 PatrolHalfExtents;
        public readonly ShopNpcSpawnDef[] Npcs;

        public ShopInteriorDef(
            string sceneName,
            string doorName,
            Vector3 doorPositionOnCityIndoor,
            Vector3 playerSpawn,
            Vector3 exitLocalPosition,
            Vector2 patrolHalfExtents,
            ShopNpcSpawnDef[] npcs)
        {
            SceneName = sceneName;
            DoorName = doorName;
            DoorPositionOnCityIndoor = doorPositionOnCityIndoor;
            PlayerSpawn = playerSpawn;
            ExitLocalPosition = exitLocalPosition;
            PatrolHalfExtents = patrolHalfExtents;
            Npcs = npcs ?? System.Array.Empty<ShopNpcSpawnDef>();
        }
    }

    /// <summary>Static registry for all shop interior scenes and CityIndoor doors.</summary>
    public static class ShopInteriorRegistry
    {
        public const string SceneNamePrefix = "ShopInterior_";

        /// <summary>When true, street merchants / relationship row / service NPCs on CityIndoor are suppressed.</summary>
        public static bool UseInteriorShops { get; set; } = true;

        /// <summary>Blocks global Wedding/Construction auto-spawn hosts when interiors own those NPCs.</summary>
        public static bool SuppressGlobalServiceNpcSpawn { get; set; } = true;

        private static readonly ShopInteriorDef[] AllInteriors = BuildAll();

        public static System.Collections.Generic.IReadOnlyList<ShopInteriorDef> Interiors => AllInteriors;

        public static bool TryGetBySceneName(string sceneName, out ShopInteriorDef def)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                def = default;
                return false;
            }

            string key = sceneName.Trim();
            for (int i = 0; i < AllInteriors.Length; i++)
            {
                if (string.Equals(AllInteriors[i].SceneName, key, System.StringComparison.OrdinalIgnoreCase))
                {
                    def = AllInteriors[i];
                    return true;
                }
            }

            def = default;
            return false;
        }

        public static bool IsShopInteriorScene(string sceneName)
        {
            return !string.IsNullOrWhiteSpace(sceneName)
                && sceneName.StartsWith(SceneNamePrefix, System.StringComparison.OrdinalIgnoreCase);
        }

        private static ShopInteriorDef[] BuildAll()
        {
            // Spawn just inside the entrance door (exit portal at y=-3.5) so the hero
            // appears at the shop doorway instead of mid-room.
            Vector3 spawn = new Vector3(0f, -2.5f, 0f);
            Vector3 exit = new Vector3(0f, -3.5f, 0f);
            Vector2 patrol = new Vector2(5.5f, 3.5f);

            return new[]
            {
                new ShopInteriorDef(
                    "ShopInterior_Seed",
                    "Door_Seed",
                    new Vector3(-6f, 2f, 0f),
                    spawn,
                    exit,
                    patrol,
                    new[]
                    {
                        new ShopNpcSpawnDef("Tina", string.Empty, new Color(0.45f, 0.82f, 0.38f, 1f),
                            new Vector3(1.5f, 0.5f, 0f), ShopNpcSpawnRole.MerchantOnly, NpcMerchantShopKind.SeedShop)
                    }),
                new ShopInteriorDef(
                    "ShopInterior_Livestock",
                    "Door_Livestock",
                    new Vector3(-2f, 2f, 0f),
                    spawn,
                    exit,
                    patrol,
                    new[]
                    {
                        new ShopNpcSpawnDef("Millie", string.Empty, new Color(0.88f, 0.62f, 0.32f, 1f),
                            new Vector3(1.5f, 0.5f, 0f), ShopNpcSpawnRole.MerchantOnly, NpcMerchantShopKind.LivestockShop)
                    }),
                new ShopInteriorDef(
                    "ShopInterior_Material",
                    "Door_Material",
                    new Vector3(2f, 2f, 0f),
                    spawn,
                    exit,
                    patrol,
                    new[]
                    {
                        new ShopNpcSpawnDef("Vitra", string.Empty, new Color(0.55f, 0.72f, 0.92f, 1f),
                            new Vector3(1.5f, 0.5f, 0f), ShopNpcSpawnRole.MerchantOnly, NpcMerchantShopKind.MaterialShop)
                    }),
                new ShopInteriorDef(
                    "ShopInterior_Building",
                    "Door_Building",
                    new Vector3(6f, 2f, 0f),
                    spawn,
                    exit,
                    patrol,
                    new[]
                    {
                        new ShopNpcSpawnDef("Roy", string.Empty, new Color(0.72f, 0.55f, 0.42f, 1f),
                            new Vector3(1.5f, 0.5f, 0f), ShopNpcSpawnRole.MerchantOnly, NpcMerchantShopKind.BuildingShop)
                    }),
                new ShopInteriorDef(
                    "ShopInterior_Pharmacy",
                    "Door_Pharmacy",
                    new Vector3(-8f, -2f, 0f),
                    spawn,
                    exit,
                    patrol,
                    new[]
                    {
                        new ShopNpcSpawnDef("Niko", "niko", new Color(0.45f, 0.62f, 0.88f, 1f),
                            new Vector3(-1f, 0.5f, 0f), ShopNpcSpawnRole.Cashier, NpcMerchantShopKind.MaterialShop),
                        new ShopNpcSpawnDef("Lavender", "puri", new Color(1f, 0.26f, 0.71f, 1f),
                            new Vector3(1.5f, 0.5f, 0f), ShopNpcSpawnRole.Partner)
                    }),
                new ShopInteriorDef(
                    "ShopInterior_Cake",
                    "Door_Cake",
                    new Vector3(-4f, -2f, 0f),
                    spawn,
                    exit,
                    patrol,
                    new[]
                    {
                        new ShopNpcSpawnDef("Ayumi", "ayumi", new Color(1f, 0.78f, 0.86f, 1f),
                            new Vector3(-1f, 0.5f, 0f), ShopNpcSpawnRole.Cashier, NpcMerchantShopKind.SeedShop),
                        new ShopNpcSpawnDef("Namisa", "namisa", new Color(0.98f, 0.72f, 0.58f, 1f),
                            new Vector3(1.5f, 0.5f, 0f), ShopNpcSpawnRole.Partner)
                    }),
                new ShopInteriorDef(
                    "ShopInterior_Fortune",
                    "Door_Fortune",
                    new Vector3(0f, -2f, 0f),
                    spawn,
                    exit,
                    patrol,
                    new[]
                    {
                        new ShopNpcSpawnDef("marisa_npc", "marisa", new Color(0.62f, 0.38f, 0.82f, 1f),
                            new Vector3(1f, 0.5f, 0f), ShopNpcSpawnRole.RelationshipSingle)
                    }),
                new ShopInteriorDef(
                    "ShopInterior_Pet",
                    "Door_Pet",
                    new Vector3(4f, -2f, 0f),
                    spawn,
                    exit,
                    patrol,
                    new[]
                    {
                        new ShopNpcSpawnDef("marin_npc", "marin", new Color(0.95f, 0.55f, 0.22f, 1f),
                            new Vector3(1f, 0.5f, 0f), ShopNpcSpawnRole.RelationshipSingle)
                    }),
                new ShopInteriorDef(
                    "ShopInterior_Brewery",
                    "Door_Brewery",
                    new Vector3(8f, -2f, 0f),
                    spawn,
                    exit,
                    patrol,
                    new[]
                    {
                        new ShopNpcSpawnDef("astra_npc", "astra", new Color(0.88f, 0.62f, 0.18f, 1f),
                            new Vector3(1f, 0.5f, 0f), ShopNpcSpawnRole.RelationshipSingle)
                    }),
                new ShopInteriorDef(
                    "ShopInterior_Fishing",
                    "Door_Fishing",
                    new Vector3(12f, -2f, 0f),
                    spawn,
                    exit,
                    patrol,
                    new[]
                    {
                        new ShopNpcSpawnDef("mawinie_npc", "mawinie", new Color(0.28f, 0.72f, 0.58f, 1f),
                            new Vector3(1f, 0.5f, 0f), ShopNpcSpawnRole.RelationshipSingle)
                    }),
                new ShopInteriorDef(
                    "ShopInterior_OrangeFarm",
                    "Door_OrangeFarm",
                    new Vector3(-10f, -5f, 0f),
                    spawn,
                    exit,
                    patrol,
                    new[]
                    {
                        new ShopNpcSpawnDef("rawin_npc", "rawin", new Color(1f, 0.82f, 0.35f, 1f),
                            new Vector3(1f, 0.5f, 0f), ShopNpcSpawnRole.RelationshipSingle)
                    }),
                new ShopInteriorDef(
                    "ShopInterior_FishFarm",
                    "Door_FishFarm",
                    new Vector3(-6f, -5f, 0f),
                    spawn,
                    exit,
                    patrol,
                    new[]
                    {
                        new ShopNpcSpawnDef("set_npc", "set", new Color(0.35f, 0.78f, 0.92f, 1f),
                            new Vector3(1f, 0.5f, 0f), ShopNpcSpawnRole.RelationshipSingle)
                    }),
                new ShopInteriorDef(
                    "ShopInterior_Wedding",
                    "Door_Wedding",
                    new Vector3(10f, 2f, 0f),
                    spawn,
                    exit,
                    patrol,
                    new[]
                    {
                        new ShopNpcSpawnDef("WeddingShopNpc", string.Empty, new Color(1f, 0.45f, 0.75f, 1f),
                            new Vector3(1f, 0.5f, 0f), ShopNpcSpawnRole.ServiceWedding)
                    }),
                new ShopInteriorDef(
                    "ShopInterior_Construction",
                    "Door_Construction",
                    new Vector3(12f, 2f, 0f),
                    spawn,
                    exit,
                    patrol,
                    new[]
                    {
                        new ShopNpcSpawnDef("Robin", string.Empty, new Color(0.95f, 0.55f, 0.2f, 1f),
                            new Vector3(1f, 0.5f, 0f), ShopNpcSpawnRole.ServiceConstruction)
                    }),
                new ShopInteriorDef(
                    "ShopInterior_ApeLoan",
                    "Door_ApeLoan",
                    new Vector3(-6f, -9.9f, 0f),
                    spawn,
                    exit,
                    patrol,
                    new[]
                    {
                        new ShopNpcSpawnDef("LoanSharkApeNpc", string.Empty,
                            new Color(0.85f, 0.55f, 0.2f, 1f),
                            new Vector3(1f, 0.5f, 0f), ShopNpcSpawnRole.LoanApeBroker)
                    })
            };
        }
    }
}
