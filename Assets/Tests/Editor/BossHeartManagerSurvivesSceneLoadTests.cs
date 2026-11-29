using FantasyMerchant.Combat.BossHeart;
using FantasyMerchant.Core;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// GameBootstrapper lives only in Main and spawns BossHeartManager on a loose root GameObject, so
    /// it was destroyed by the next single-scene load. Boss fights happen in Dungeon and CityIndoor,
    /// never in Main, so by the time a boss died the manager was gone: RaidBossEnemy logged
    /// "BossHeartManager not found" and DungeonSystem returned false without a word. No boss heart
    /// could ever drop, which also meant hero grades C/B/A/S were unreachable.
    ///
    /// BootstrapOrphanSystemParentFix already exists for exactly this failure; the manager was simply
    /// missing from its list.
    /// </summary>
    public sealed class BossHeartManagerSurvivesSceneLoadTests
    {
        [Test]
        public void ReparentSpawnedSystems_ParentsRootBossHeartManagerUnderBootstrap()
        {
            ClearGameBootstrapperInstance();

            var bootstrapGo = new GameObject("GameBootstrapper");
            var bootstrapper = bootstrapGo.AddComponent<GameBootstrapper>();
            AssignGameBootstrapperInstance(bootstrapper);

            var heartGo = new GameObject(nameof(BossHeartManager));
            heartGo.AddComponent<BossHeartManager>();
            Assert.IsNull(heartGo.transform.parent, "Precondition: spawned as a loose root, as EnsureComponent does.");

            BootstrapOrphanSystemParentFix.ReparentSpawnedSystemsUnderBootstrap();

            Assert.AreEqual(
                bootstrapGo.transform,
                heartGo.transform.parent,
                "Under the DontDestroyOnLoad bootstrap is the only way it survives into Dungeon/CityIndoor.");

            Object.DestroyImmediate(heartGo);
            Object.DestroyImmediate(bootstrapGo);
            ClearGameBootstrapperInstance();
        }

        [Test]
        public void ReparentSpawnedSystems_LeavesAnAlreadyParentedManagerAlone()
        {
            ClearGameBootstrapperInstance();

            var bootstrapGo = new GameObject("GameBootstrapper");
            var bootstrapper = bootstrapGo.AddComponent<GameBootstrapper>();
            AssignGameBootstrapperInstance(bootstrapper);

            var otherParent = new GameObject("SomeSceneParent");
            var heartGo = new GameObject(nameof(BossHeartManager));
            heartGo.transform.SetParent(otherParent.transform, false);
            heartGo.AddComponent<BossHeartManager>();

            BootstrapOrphanSystemParentFix.ReparentSpawnedSystemsUnderBootstrap();

            Assert.AreEqual(
                otherParent.transform,
                heartGo.transform.parent,
                "A manager a scene owns must not be stolen from its parent.");

            Object.DestroyImmediate(otherParent);
            Object.DestroyImmediate(bootstrapGo);
            ClearGameBootstrapperInstance();
        }

        private static void AssignGameBootstrapperInstance(GameBootstrapper bootstrapper)
        {
            PropertyInfo inst = typeof(GameBootstrapper).GetProperty(
                "Instance",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.IsNotNull(inst, "GameBootstrapper.Instance property missing.");
            inst.SetValue(null, bootstrapper);
        }

        private static void ClearGameBootstrapperInstance()
        {
            PropertyInfo inst = typeof(GameBootstrapper).GetProperty(
                "Instance",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            inst?.SetValue(null, null);
        }
    }
}
