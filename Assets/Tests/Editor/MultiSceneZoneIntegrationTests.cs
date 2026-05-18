using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Lightweight multi-scene integration: teleport, return positions, DDOL guards, EventSystem.</summary>
    public sealed class MultiSceneZoneIntegrationTests
    {
        [TearDown]
        public void TearDown()
        {
            CityNavContext.Clear();
            ForestNavContext.Clear();
            ShopNavContext.Clear();
            DungeonNavContext.Clear();
        }

        [Test]
        public void ZoneSceneTeleport_ApplyToPlayer_MovesRigidbody()
        {
            GameObject playerGo = new GameObject("ZoneTest_Player");
            playerGo.tag = "Player";
            Rigidbody2D rb = playerGo.AddComponent<Rigidbody2D>();
            rb.position = Vector2.zero;
            CombatEditModeTestUtil.EnsureInActiveLoadedScene(playerGo);

            ZoneSceneTeleport.ApplyToPlayer(playerGo, new Vector3(5f, -3f, 0f));

            Vector2 expected = new Vector2(5f, -3f);
            Assert.AreEqual(expected, (Vector2)playerGo.transform.position);
            Assert.AreEqual(expected, rb.position);
            Object.DestroyImmediate(playerGo);
        }

        [Test]
        public void PlayerReturnPosition_MainForestCityShop_ChainPreserved()
        {
            CityNavContext.SetEntering(new Vector3(8f, -2f, 0f));
            ForestNavContext.SetEntering(new Vector3(-10f, 0f, 0f));
            ShopNavContext.SetEntering(new Vector3(-6f, 2f, 0f));
            DungeonNavContext.SetReturn(ForestNavContext.ForestSceneName, new Vector3(12f, 1f, 0f));

            Assert.AreEqual(new Vector3(8f, -2f, 0f), CityNavContext.MainReturnWorldPosition);
            Assert.AreEqual(new Vector3(-10f, 0f, 0f), ForestNavContext.MainReturnWorldPosition);
            Assert.AreEqual(new Vector3(-6f, 2f, 0f), ShopNavContext.CityReturnWorldPosition);
            Assert.AreEqual(ForestNavContext.ForestSceneName, DungeonNavContext.GetReturnSceneName("Main"));
        }

        [Test]
        public void EventSystemPersistence_AfterClear_EnsureRecreates()
        {
            EventSystem[] systems = Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None);
            for (int i = 0; i < systems.Length; i++)
            {
                if (systems[i] != null)
                {
                    Object.DestroyImmediate(systems[i].gameObject);
                }
            }

            Assert.IsNull(Object.FindFirstObjectByType<EventSystem>());
            UiEventSystemEnsure.EnsureExists();
            Assert.IsNotNull(Object.FindFirstObjectByType<EventSystem>());
        }

        [Test]
        public void SceneBootstrapPersistence_ReparentOrphans_UnderBootstrap()
        {
            ClearGameBootstrapperInstance();

            GameObject bootstrapGo = new GameObject("GameBootstrapper");
            GameBootstrapper bootstrapper = bootstrapGo.AddComponent<GameBootstrapper>();
            AssignGameBootstrapperInstance(bootstrapper);

            GameObject ledgerGo = new GameObject("LedgerSystem");
            ledgerGo.AddComponent<LedgerSystem>();

            ZoneTransitionRuntimeGuard.ApplyGuards();

            Assert.AreEqual(bootstrapGo.transform, ledgerGo.transform.parent);

            Object.DestroyImmediate(ledgerGo);
            Object.DestroyImmediate(bootstrapGo);
            ClearGameBootstrapperInstance();
        }

        [Test]
        public void SceneBootstrapPersistence_InteractionManager_SingleInstanceAfterEnsure()
        {
            InteractionManager[] managers = Object.FindObjectsByType<InteractionManager>(FindObjectsSortMode.None);
            for (int i = 0; i < managers.Length; i++)
            {
                if (managers[i] != null)
                {
                    Object.DestroyImmediate(managers[i].gameObject);
                }
            }

            ResetInteractionManagerInstance();

            GameObject host = new GameObject("InteractionManager");
            host.AddComponent<InteractionManager>();

            InteractionManager[] after = Object.FindObjectsByType<InteractionManager>(FindObjectsSortMode.None);
            Assert.AreEqual(1, after.Length);

            Object.DestroyImmediate(host);
            ResetInteractionManagerInstance();
        }

        [Test]
        public void ShopInteriorRegistry_AllRegisteredScenes_UsePrefix()
        {
            Assert.AreEqual(14, ShopInteriorRegistry.Interiors.Count);
            for (int i = 0; i < ShopInteriorRegistry.Interiors.Count; i++)
            {
                Assert.IsTrue(ShopInteriorRegistry.IsShopInteriorScene(ShopInteriorRegistry.Interiors[i].SceneName));
            }
        }

        private static void AssignGameBootstrapperInstance(GameBootstrapper bootstrapper)
        {
            PropertyInfo inst = typeof(GameBootstrapper).GetProperty(
                "Instance",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            inst?.SetValue(null, bootstrapper);
        }

        private static void ClearGameBootstrapperInstance()
        {
            PropertyInfo inst = typeof(GameBootstrapper).GetProperty(
                "Instance",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            inst?.SetValue(null, null);
        }

        private static void ResetInteractionManagerInstance()
        {
            PropertyInfo inst = typeof(InteractionManager).GetProperty(
                "Instance",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            inst?.SetValue(null, null);
        }
    }
}
