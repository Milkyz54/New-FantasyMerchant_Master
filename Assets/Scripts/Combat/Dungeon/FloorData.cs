using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>Per-floor dungeon metadata — layout cells come from <see cref="DungeonFloorAsciiLayoutRules"/>.</summary>
    [CreateAssetMenu(fileName = "FloorData", menuName = "FantasyMerchant/Dungeon/FloorData")]
    public class FloorData : ScriptableObject
    {
        [SerializeField, Min(1)] private int floorNumber = 1;
        [SerializeField] private string floorName = "Slime Cave";
        [SerializeField] private string primaryMonsterTypeId = "MS001";
        [SerializeField] private string secondaryMonsterTypeId = string.Empty;
        [SerializeField, Min(1)] private int difficultyStars = 1;
        [SerializeField] private bool planAOnly;
        [SerializeField, Min(0), Tooltip("HP lost on a trap spike. 0 = floor number x 3.")] private int trapDamage;
        [SerializeField, Min(0), Tooltip("Things in each chest, picked from what this floor's monsters drop.")] private int chestRolls = 2;

        public int FloorNumber => Mathf.Clamp(floorNumber, DungeonFloorAscendRules.MinFloor, DungeonFloorAscendRules.MaxFloor);
        public string FloorName => string.IsNullOrWhiteSpace(floorName) ? $"Floor {FloorNumber}" : floorName.Trim();
        public string PrimaryMonsterTypeId => primaryMonsterTypeId ?? string.Empty;
        public string SecondaryMonsterTypeId => secondaryMonsterTypeId ?? string.Empty;
        public int DifficultyStars => Mathf.Max(1, difficultyStars);
        public bool PlanAOnly => planAOnly;
        public int TrapDamage => trapDamage > 0 ? trapDamage : FloorNumber * 3;

        public int ChestRolls => Mathf.Max(0, chestRolls);

        public bool IsEnabledAtRuntime => DungeonPlanAScope.IsFloorLayoutEnabled(FloorNumber, PlanAOnly);

        public static FloorData CreateRuntimeStub(
            int floor,
            string name,
            string primaryMonsterId,
            bool planAOnly,
            int stars = 1)
        {
            FloorData data = CreateInstance<FloorData>();
            data.floorNumber = Mathf.Clamp(floor, DungeonFloorAscendRules.MinFloor, DungeonFloorAscendRules.MaxFloor);
            data.floorName = name;
            data.primaryMonsterTypeId = primaryMonsterId ?? string.Empty;
            data.planAOnly = planAOnly;
            data.difficultyStars = stars;
            data.name = $"FloorData_{data.floorNumber:00}_Runtime";
            return data;
        }
    }
}
