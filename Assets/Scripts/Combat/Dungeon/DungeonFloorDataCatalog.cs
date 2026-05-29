using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    public static class DungeonFloorDataCatalog
    {
        private const string ResourcePathPrefix = "Dungeon/FloorData/FloorData_";

        public static FloorData Load(int floor)
        {
            int f = Mathf.Clamp(floor, DungeonFloorAscendRules.MinFloor, DungeonFloorAscendRules.MaxFloor);
            FloorData asset = Resources.Load<FloorData>($"{ResourcePathPrefix}{f:00}");
            if (asset != null)
            {
                return asset;
            }

            return CreateRuntimeFallback(f);
        }

        public static bool HasAsset(int floor)
        {
            int f = Mathf.Clamp(floor, DungeonFloorAscendRules.MinFloor, DungeonFloorAscendRules.MaxFloor);
            return Resources.Load<FloorData>($"{ResourcePathPrefix}{f:00}") != null;
        }

        private static FloorData CreateRuntimeFallback(int floor)
        {
            bool planA = floor >= DungeonPlanAScope.PlanAFloorStart;
            return FloorData.CreateRuntimeStub(
                floor,
                GetDefaultFloorName(floor),
                DungeonFloorMonsterLayoutRules.GetPrimaryMonsterTypeId(floor),
                planA,
                Mathf.Min(6, Mathf.Max(1, (floor + 1) / 2)));
        }

        private static string GetDefaultFloorName(int floor)
        {
            return floor switch
            {
                1 => "Slime Cave",
                2 => "Goblin Warren",
                3 => "Wolf Den",
                4 => "Crypt",
                5 => "Orcish Stronghold",
                6 => "Elemental Rift",
                7 => "Deep Crypt",
                8 => "Cursed Forest",
                9 => "Phantom Hall",
                10 => "Abyss",
                _ => $"Floor {floor}",
            };
        }
    }
}
