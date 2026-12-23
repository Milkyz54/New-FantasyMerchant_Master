using FantasyMerchant.Map;
using FantasyMerchant.NPC;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Ambient
{
    /// <summary>§Ac3 — spawns wandering pedestrians in CityIndoor shop lane.</summary>
    public static class PedestrianSpawner
    {
        public static void ClearPopulation()
        {
            GameObject root = GameObject.Find(PedestrianPopulationRules.PedestriansRootName);
            if (root != null)
            {
                // Same-frame respawn: deferred Destroy leaves Find() seeing the old root.
                Object.DestroyImmediate(root);
            }
        }

        public static void SyncPopulation(Scene scene)
        {
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (GameObject.Find(CityIndoorCommercialZoneLayoutRules.ShopLaneName) == null)
            {
                return;
            }

            ClearPopulation();
            EnsurePopulation(scene);
        }

        public static void EnsurePopulation(Scene scene)
        {
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (GameObject.Find(PedestrianPopulationRules.PedestriansRootName) != null)
            {
                return;
            }

            Bounds patrol = CityIndoorSidewalkPathLayoutRules.GetShopLaneWorldBounds();
            int count = PedestrianDayNightRespawnRules.GetTargetPopulationCount();
            count = Mathf.Min(count, CityIndoorSidewalkPathLayoutRules.Capacity);
            Transform parent = GetOrCreateParent(scene);
            for (int i = 0; i < count; i++)
            {
                SpawnOne(scene, parent, patrol, i);
            }
        }

        public static Transform EnsurePopulationRoot(Scene scene)
        {
            return GetOrCreateParent(scene);
        }

        public static void SpawnWalkIn(Scene scene, Transform parent, Bounds patrol, int index, float delaySeconds)
        {
            Bounds slot = CityIndoorSidewalkPathLayoutRules.GetPatrolSlot(patrol, index);
            Vector3 destination = RandomPointInBounds(slot);
            Vector3 entry = PedestrianTransitionLayoutRules.GetEntryWorldPoint(patrol, index);
            GameObject go = new GameObject($"Pedestrian_{index:00}");
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.SetParent(parent, true);
            ApplyVisual(go, index);
            PedestrianWalkInTransition walkIn = go.AddComponent<PedestrianWalkInTransition>();
            go.transform.position = entry;
            walkIn.Configure(destination, slot, delaySeconds);
        }

        public static void BeginWalkAway(Transform pedestrian, Bounds patrol, int slotIndex, float delaySeconds)
        {
            if (pedestrian == null)
            {
                return;
            }

            if (pedestrian.GetComponent<PedestrianWalkAwayTransition>() != null)
            {
                return;
            }

            Vector3 exit = PedestrianTransitionLayoutRules.GetExitWorldPoint(patrol, slotIndex);
            exit.y = CityIndoorSidewalkPathLayoutRules.StreetCenter(pedestrian.position.y);
            PedestrianWalkAwayTransition walkAway = pedestrian.gameObject.AddComponent<PedestrianWalkAwayTransition>();
            walkAway.Configure(exit, delaySeconds);
        }

        private static Transform GetOrCreateParent(Scene scene)
        {
            GameObject existing = GameObject.Find(PedestrianPopulationRules.PedestriansRootName);
            if (existing != null)
            {
                return existing.transform;
            }

            GameObject root = new GameObject(PedestrianPopulationRules.PedestriansRootName);
            root.AddComponent<MarketChatter>();
            SceneManager.MoveGameObjectToScene(root, scene);
            Transform shopLane = GameObject.Find(CityIndoorCommercialZoneLayoutRules.ShopLaneName)?.transform;
            if (shopLane != null)
            {
                root.transform.SetParent(shopLane, false);
            }

            return root.transform;
        }

        private static void SpawnOne(Scene scene, Transform parent, Bounds patrol, int index)
        {
            Bounds slot = CityIndoorSidewalkPathLayoutRules.GetPatrolSlot(patrol, index);
            Vector3 pos = RandomPointInBounds(slot);
            GameObject go = new GameObject($"Pedestrian_{index:00}");
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.position = pos;
            go.transform.SetParent(parent, true);

            ApplyVisual(go, index);
            ShopNpcWander wander = go.AddComponent<ShopNpcWander>();
            wander.ConfigureMarket(slot);
        }

        private static Vector3 RandomPointInBounds(Bounds bounds)
        {
            return new Vector3(
                Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y),
                0f);
        }

        private static void ApplyVisual(GameObject go, int index)
        {
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            // Match Player (1×1 sprite @ PPU 1) in world space — shop-lane parent is scaled 34×20.
            Vector3 worldSize = Vector3.one;
            Transform parent = go.transform.parent;
            if (parent != null)
            {
                Vector3 p = parent.lossyScale;
                go.transform.localScale = new Vector3(
                    worldSize.x / Mathf.Max(p.x, 0.0001f),
                    worldSize.y / Mathf.Max(p.y, 0.0001f),
                    worldSize.z / Mathf.Max(p.z, 0.0001f));
            }
            else
            {
                go.transform.localScale = worldSize;
            }

            // The person stands 1.4 units tall on the same 1x1 body, so shop doors fit them.
            sr.sprite = UnitWhiteSpriteRules.CreateUnitSprite(Texture2D.whiteTexture);
            if (WorldArt.Stand(go, "person" + index % PeopleLooks) == null)
            {
                go.AddComponent<MarketWalkerArt>().Setup(sr, index);
            }
        }

        private const int PeopleLooks = 12;
    }
}
