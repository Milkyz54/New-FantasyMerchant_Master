using FantasyMerchant.Core;
using FantasyMerchant.Fishing;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>§L10 — ร้าน Noland + สะพาน + FishingSpot ใน LakeZone (runtime).</summary>
    public static class LakeZoneContentBootstrap
    {
        private static bool s_sceneHooked;
        private static Sprite s_sprite;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void RegisterSceneHook()
        {
            if (s_sceneHooked)
            {
                return;
            }

            s_sceneHooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!string.Equals(scene.name, LakeNavContext.LakeSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            GameObject host = new GameObject("LakeZoneContentHost");
            host.AddComponent<LakeZoneContentSceneHost>();
        }

        public static void EnsureLakeContent()
        {
            Transform root = GameObject.Find("ForestRoot")?.transform;
            if (root == null)
            {
                return;
            }

            EnsureInteractionManager();
            EnsureNolandShop(root);
            EnsureFishingBridgeAndSpots(root);
            LakeBeachMaterialBootstrap.EnsureBeachPickups(root);
            if (Application.isPlaying) CoastMarketArt.DecorateLake(root);
        }

        private static void EnsureInteractionManager()
        {
            if (InteractionManager.Instance != null)
            {
                return;
            }

            new GameObject("InteractionManager").AddComponent<InteractionManager>();
        }

        private static void EnsureNolandShop(Transform root)
        {
            Transform shopRoot = GetOrCreateChild(root, LakeZoneContentLayoutRules.ShopRootName);
            shopRoot.localPosition = LakeZoneContentLayoutRules.NolandShopLocalPosition;

            GameObject building = GetOrCreateChildObject(shopRoot, "NolandShop_Building");
            building.transform.localPosition = Vector3.zero;
            building.transform.localScale = LakeZoneContentLayoutRules.NolandShopBuildingScale;
            StyleSprite(building, LakeZoneContentLayoutRules.NolandShopBuildingColor, 3);

            GameObject door = GetOrCreateChildObject(shopRoot, "NolandShop_EntryDoor");
            door.transform.localPosition = LakeZoneContentLayoutRules.NolandShopDoorLocalPosition;
            door.transform.localScale = new Vector3(2.8f, 2.2f, 1f);
            StyleSprite(door, new Color(0.75f, 0.55f, 0.3f, 0.9f), 6);
            EnsureTrigger(door, new Vector2(1.4f, 1.1f));

            if (!door.TryGetComponent<LakeNolandShopEntryDoor>(out _))
            {
                door.AddComponent<LakeNolandShopEntryDoor>();
            }

            GameObject counter = GameObject.Find("NolandShop_Counter");
            if (counter != null)
            {
                Object.Destroy(counter);
            }

            GameObject npc = GameObject.Find("NolandNpc");
            if (npc != null && npc.transform.parent == shopRoot)
            {
                Object.Destroy(npc);
            }
        }

        private static void EnsureFishingBridgeAndSpots(Transform root)
        {
            Transform bridgeRoot = GetOrCreateChild(root, LakeZoneContentLayoutRules.BridgeRootName);
            bridgeRoot.localPosition = LakeZoneContentLayoutRules.BridgeRootLocalPosition;

            Vector3[] offsets = LakeZoneContentLayoutRules.BridgePlankLocalOffsets;
            for (int i = 0; i < offsets.Length; i++)
            {
                string plankName = "Bridge_Plank_" + i;
                GameObject plank = GetOrCreateChildObject(bridgeRoot, plankName);
                plank.transform.localPosition = offsets[i];
                plank.transform.localScale = LakeZoneContentLayoutRules.BridgePlankScale;
                StyleSprite(plank, LakeZoneContentLayoutRules.BridgePlankColor, 2);
            }

            Transform spotsRoot = GetOrCreateChild(bridgeRoot, LakeZoneContentLayoutRules.FishingSpotsRootName);
            spotsRoot.localPosition = LakeZoneContentLayoutRules.FishingSpotsRootLocalPosition;

            EnsureFishingSpot(spotsRoot, "FishingSpot_Common", LakeZoneContentLayoutRules.FishingSpotCommonLocal, FishRarity.Common);
            EnsureFishingSpot(spotsRoot, "FishingSpot_Rare", LakeZoneContentLayoutRules.FishingSpotRareLocal, FishRarity.Rare);
            EnsureFishingSpot(spotsRoot, "FishingSpot_Legendary", LakeZoneContentLayoutRules.FishingSpotLegendaryLocal, FishRarity.Legendary);
            LakeFishingBridgeCastBootstrap.EnsureBridgeCastZone(bridgeRoot);
        }

        private static void EnsureFishingSpot(Transform parent, string name, Vector3 localPos, FishRarity rarity)
        {
            GameObject spotGo = GetOrCreateChildObject(parent, name);
            spotGo.transform.localPosition = localPos;
            spotGo.transform.localScale = LakeZoneContentLayoutRules.FishingSpotScale;
            SuppressFishingSpotSprite(spotGo);
            EnsureTrigger(spotGo, new Vector2(4f, 3f));

            FishingSpot spot = spotGo.GetComponent<FishingSpot>();
            if (spot == null)
            {
                spot = spotGo.AddComponent<FishingSpot>();
            }

            spot.ConfigureZone(rarity);
            if (!spotGo.TryGetComponent<FishingSpotLakeDriver>(out _))
            {
                spotGo.AddComponent<FishingSpotLakeDriver>();
            }
        }

        private static void SuppressFishingSpotSprite(GameObject spotGo)
        {
            if (spotGo.TryGetComponent(out SpriteRenderer sr))
            {
                sr.enabled = false;
            }
        }

        private static Transform GetOrCreateChild(Transform parent, string name)
        {
            Transform child = parent.Find(name);
            if (child != null)
            {
                return child;
            }

            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        private static GameObject GetOrCreateChildObject(Transform parent, string name)
        {
            return GetOrCreateChild(parent, name).gameObject;
        }

        private static void StyleSprite(GameObject go, Color color, int sortOrder)
        {
            SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                sr = go.AddComponent<SpriteRenderer>();
            }

            sr.sprite = GetSprite();
            sr.color = color;
            sr.sortingOrder = sortOrder;
        }

        private static void EnsureTrigger(GameObject go, Vector2 size)
        {
            BoxCollider2D col = go.GetComponent<BoxCollider2D>();
            if (col == null)
            {
                col = go.AddComponent<BoxCollider2D>();
            }

            col.isTrigger = true;
            col.size = size;
        }

        private static Sprite GetSprite()
        {
            if (s_sprite != null)
            {
                return s_sprite;
            }

            const int size = 4;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color[size * size];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Color.white;
            }

            tex.SetPixels(pixels);
            tex.Apply();
            s_sprite = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
            return s_sprite;
        }

        private sealed class LakeZoneContentSceneHost : MonoBehaviour
        {
            private void Start()
            {
                LakeZoneContentBootstrap.EnsureLakeContent();
                Destroy(gameObject);
            }
        }
    }
}
