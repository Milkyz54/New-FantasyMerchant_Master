using FantasyMerchant.Core;
using FantasyMerchant.Fishing;
using FantasyMerchant.NPC;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>§L10.1 — ภายใน ShopInterior_Fishing เมื่อเข้าจาก Lake: Noland เดินในร้าน + E ซื้อของ.</summary>
    public static class LakeNolandShopInteriorBootstrap
    {
        private static bool s_hooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Register()
        {
            if (s_hooked)
            {
                return;
            }

            s_hooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!LakeShopNavContext.IsFromLake
                || !string.Equals(scene.name, LakeShopNavContext.NolandInteriorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            ApplyFromLakeVisit();
            SceneDeferredInvoke.NextFrame(ApplyFromLakeVisit);
            LakeNolandShopInteriorLateApplyBridge.ScheduleAfterShopInteriorBootstrap();
        }

        internal static void ApplyFromLakeVisit()
        {
            if (!LakeShopNavContext.IsFromLake)
            {
                return;
            }

            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid()
                || !string.Equals(scene.name, LakeShopNavContext.NolandInteriorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            EnsureInteractionManager();
            FantasyMerchant.UI.UiEventSystemEnsure.EnsureExists();
            SuppressDefaultRelationshipNpc(scene);
            EnsureNolandMerchant(scene);
            ReplaceCityExitPortalsWithLake(scene);
            LakeNolandShopInteriorVisualBootstrap.EnsureShell(scene);
        }

        private static void SuppressDefaultRelationshipNpc(Scene scene)
        {
            GameObject legacy = GameObject.Find("mawinie_npc");
            if (legacy != null)
            {
                Object.Destroy(legacy);
            }
        }

        private static void EnsureNolandMerchant(Scene scene)
        {
            GameObject legacy = GameObject.Find("NolandNpc");
            if (legacy != null)
            {
                Object.DestroyImmediate(legacy);
            }

            GameObject npc = new GameObject("NolandNpc");
            SceneManager.MoveGameObjectToScene(npc, scene);
            npc.transform.position = LakeNolandShopInteriorRules.NolandNpcPosition;
            npc.transform.localScale = LakeNolandShopInteriorRules.NolandNpcScale;

            SpriteRenderer sr = npc.AddComponent<SpriteRenderer>();
            sr.sprite = GetSprite();
            sr.color = LakeNolandShopInteriorRules.NolandNpcColor;
            sr.sortingOrder = 8;

            BoxCollider2D col = npc.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1.2f, 1.8f);

            npc.AddComponent<NolandLakeMerchantNpc>();
            ShopNpcWander wander = npc.AddComponent<ShopNpcWander>();
            wander.Configure(new Bounds(
                LakeNolandShopInteriorRules.NolandNpcPosition,
                LakeNolandShopInteriorRules.PatrolHalfExtents * 2f));
        }

        private static void ReplaceCityExitPortalsWithLake(Scene scene)
        {
            RemoveOrphanExitDoors(scene);

            ShopInteriorExitPortal[] cityExits = Object.FindObjectsByType<ShopInteriorExitPortal>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < cityExits.Length; i++)
            {
                if (cityExits[i] == null)
                {
                    continue;
                }

                GameObject exitGo = cityExits[i].gameObject;
                EnsureExitVisual(exitGo);
                Object.Destroy(cityExits[i]);
                AttachLakeExitPortal(exitGo);
            }

            GameObject exitUnderRoot = FindExitUnderShopRoot(scene);
            if (exitUnderRoot != null)
            {
                EnsureExitVisual(exitUnderRoot);
                AttachLakeExitPortal(exitUnderRoot);
                return;
            }

            Transform root = FindShopInteriorRoot(scene);
            if (root == null)
            {
                return;
            }

            GameObject created = new GameObject(LakeNolandShopInteriorRules.SpawnedExitObjectName);
            created.transform.SetParent(root, false);
            created.transform.localPosition = LakeNolandShopInteriorRules.ExitLocalPosition;
            created.transform.localScale = new Vector3(2.5f, 1.2f, 1f);
            EnsureExitVisual(created);
            AttachLakeExitPortal(created);
        }

        private static void EnsureExitVisual(GameObject exitGo)
        {
            if (exitGo == null)
            {
                return;
            }

            if (exitGo.transform.parent != null)
            {
                exitGo.transform.localPosition = LakeNolandShopInteriorRules.ExitLocalPosition;
            }
            else
            {
                exitGo.transform.position = LakeNolandShopInteriorRules.ExitLocalPosition;
            }

            if (!exitGo.TryGetComponent(out SpriteRenderer sr))
            {
                sr = exitGo.AddComponent<SpriteRenderer>();
            }

            sr.sprite = GetSprite();
            sr.color = new Color(0.55f, 0.35f, 0.2f, 1f);
            sr.sortingOrder = 5;

            if (!exitGo.TryGetComponent(out BoxCollider2D col))
            {
                col = exitGo.AddComponent<BoxCollider2D>();
            }

            col.isTrigger = true;
            if (col.size.sqrMagnitude < 0.01f)
            {
                col.size = new Vector2(2f, 1f);
            }
        }

        private static void AttachLakeExitPortal(GameObject exitGo)
        {
            if (exitGo == null)
            {
                return;
            }

            LakeNolandShopExitPortal[] existing = exitGo.GetComponents<LakeNolandShopExitPortal>();
            for (int i = 1; i < existing.Length; i++)
            {
                Object.Destroy(existing[i]);
            }

            if (!exitGo.TryGetComponent<LakeNolandShopExitPortal>(out _))
            {
                exitGo.AddComponent<LakeNolandShopExitPortal>();
            }
        }

        private static Transform FindShopInteriorRoot(Scene scene)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                if (string.Equals(roots[i].name, "ShopInteriorRoot", System.StringComparison.Ordinal))
                {
                    return roots[i].transform;
                }
            }

            return null;
        }

        private static GameObject FindExitUnderShopRoot(Scene scene)
        {
            Transform root = FindShopInteriorRoot(scene);
            if (root == null)
            {
                return null;
            }

            Transform exit = root.Find(LakeNolandShopInteriorRules.SpawnedExitObjectName);
            return exit != null ? exit.gameObject : null;
        }

        private static void RemoveOrphanExitDoors(Scene scene)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                if (string.Equals(roots[i].name, LakeNolandShopInteriorRules.SpawnedExitObjectName, System.StringComparison.Ordinal)
                    && roots[i].transform.parent == null)
                {
                    Object.Destroy(roots[i]);
                }
            }
        }

        private static void EnsureInteractionManager()
        {
            if (InteractionManager.Instance != null)
            {
                return;
            }

            new GameObject("InteractionManager").AddComponent<InteractionManager>();
        }

        private static Sprite s_sprite;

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
    }
}
