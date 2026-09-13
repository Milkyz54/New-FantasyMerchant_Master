using UnityEngine;

namespace FantasyMerchant.Combat.Dungeon
{
    public static class DungeonFloorLayoutSpawnBridge
    {
        public static void RefreshMonsterSpawnGrid(int floor)
        {
            if (!DungeonFloorLayoutBootstrap.TryGetSpawnZonePositions(floor, out System.Collections.Generic.IReadOnlyList<Vector3> zones))
            {
                return;
            }

            MonsterSpawner spawner = Object.FindFirstObjectByType<MonsterSpawner>(FindObjectsInactive.Include);
            if (spawner == null)
            {
                return;
            }

            Transform gridRoot = GameObject.Find(DungeonArenaLayoutRules.SpawnGridRootName)?.transform;
            if (gridRoot == null)
            {
                GameObject arena = GameObject.Find(DungeonArenaLayoutRules.ArenaRootName);
                GameObject created = new GameObject(DungeonArenaLayoutRules.SpawnGridRootName);
                if (arena != null)
                {
                    created.transform.SetParent(arena.transform, false);
                }

                gridRoot = created.transform;
            }

            for (int i = gridRoot.childCount - 1; i >= 0; i--)
            {
                Object.Destroy(gridRoot.GetChild(i).gameObject);
            }

            var points = new Transform[zones.Count];
            for (int i = 0; i < zones.Count; i++)
            {
                GameObject node = new GameObject($"Spawn_{i:00}");
                node.transform.SetParent(gridRoot, false);
                node.transform.position = zones[i];
                DungeonFloorLayoutPhysics.TrySetTag(node, "SpawnZone");
                points[i] = node.transform;
            }

            spawner.ApplyRuntimeSpawnGrid(points, 3f);
        }
    }
}
