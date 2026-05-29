#if UNITY_EDITOR
using FantasyMerchant.Combat.Dungeon;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace FantasyMerchant.EditorTools
{
    public static class DungeonFloorDataAssetFactory
    {
        private const string OutputFolder = "Assets/Resources/Dungeon/FloorData";

        [MenuItem("FantasyMerchant/Dungeon/Create FloorData Assets (01-10)")]
        public static void CreateAllFloorDataAssets()
        {
            EnsureFolder(OutputFolder);
            for (int floor = 1; floor <= DungeonFloorAscendRules.MaxFloor; floor++)
            {
                CreateOrUpdateAsset(floor);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"Created/updated FloorData_01..10 under {OutputFolder}");
        }

        private static void CreateOrUpdateAsset(int floor)
        {
            string path = $"{OutputFolder}/FloorData_{floor:00}.asset";
            FloorData asset = AssetDatabase.LoadAssetAtPath<FloorData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<FloorData>();
                AssetDatabase.CreateAsset(asset, path);
            }

            SerializedObject so = new SerializedObject(asset);
            so.FindProperty("floorNumber").intValue = floor;
            so.FindProperty("floorName").stringValue = GetFloorName(floor);
            so.FindProperty("primaryMonsterTypeId").stringValue =
                DungeonFloorMonsterLayoutRules.GetPrimaryMonsterTypeId(floor);
            so.FindProperty("secondaryMonsterTypeId").stringValue = GetSecondaryMonsterId(floor);
            so.FindProperty("difficultyStars").intValue = GetStars(floor);
            so.FindProperty("planAOnly").boolValue = floor >= DungeonPlanAScope.PlanAFloorStart;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        private static void EnsureFolder(string folder)
        {
            if (!AssetDatabase.IsValidFolder(folder))
            {
                Directory.CreateDirectory(folder);
                AssetDatabase.Refresh();
            }
        }

        private static string GetFloorName(int floor)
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

        private static string GetSecondaryMonsterId(int floor)
        {
            var lines = DungeonFloorMonsterLayoutRules.GetSpawnLines(floor);
            if (lines.Count < 2)
            {
                return string.Empty;
            }

            return lines[1].MonsterTypeId;
        }

        private static int GetStars(int floor)
        {
            if (floor <= 1)
            {
                return 1;
            }

            if (floor <= 3)
            {
                return 2;
            }

            if (floor <= 5)
            {
                return 3;
            }

            if (floor <= 7)
            {
                return 4;
            }

            if (floor == 8)
            {
                return 5;
            }

            return floor == 9 ? 5 : 6;
        }
    }
}
#endif
