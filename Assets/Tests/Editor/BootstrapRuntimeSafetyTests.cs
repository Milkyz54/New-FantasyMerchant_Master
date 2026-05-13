using FantasyMerchant.Core;
using FantasyMerchant.Player;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class BootstrapRuntimeSafetyTests
    {
        [Test]
        public void Awake_WithMissingReferences_AutoCreatesCoreSystems()
        {
            DestroyEveryGameBootstrapperAndClearStaticInstance();
            DestroyAllPlayerStatsRoots();

            var go = new GameObject("bootstrap-test");
            var bootstrapper = go.AddComponent<GameBootstrapper>();

            MethodInfo runBootstrap = ResolveRunBootstrapIfNeededMethod();
            Assert.IsNotNull(runBootstrap, "RunBootstrapIfNeeded(bool) must exist for Edit Mode bootstrap tests.");
            runBootstrap.Invoke(bootstrapper, new object[] { true });

            // Read wired references from the bootstrapper itself — GameObject.Find(name) can hit an unrelated
            // stale root with the same name and return null from GetComponent<T>().
            var csv = GetNonPublicInstanceField<CsvDataLibrary>(bootstrapper, "csvLib");
            var time = GetNonPublicInstanceField<TimeSystem>(bootstrapper, "time");
            var save = GetNonPublicInstanceField<SaveSystem>(bootstrapper, "saveSystem");

            Assert.IsNotNull(csv);
            Assert.IsNotNull(time);
            Assert.IsNotNull(save);

            Object.DestroyImmediate(csv.gameObject);
            Object.DestroyImmediate(time.gameObject);
            Object.DestroyImmediate(save.gameObject);
            if (go != null)
            {
                Object.DestroyImmediate(go);
            }

            // Full bootstrap calls EnsureRuntimeSceneSetup → EnsurePlayerRuntime spawns a "Player" root; remove it
            // so other tests (e.g. ResolvePlayerStatsFromScene) do not pick up a stale PlayerStats first.
            DestroyAllPlayerStatsRoots();

            DestroyEveryGameBootstrapperAndClearStaticInstance();
        }

        private static MethodInfo ResolveRunBootstrapIfNeededMethod()
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            MethodInfo direct = typeof(GameBootstrapper).GetMethod(
                "RunBootstrapIfNeeded",
                flags,
                binder: null,
                types: new[] { typeof(bool) },
                modifiers: null);
            if (direct != null)
            {
                return direct;
            }

            foreach (MethodInfo m in typeof(GameBootstrapper).GetMethods(flags))
            {
                if (m.Name != "RunBootstrapIfNeeded")
                {
                    continue;
                }

                ParameterInfo[] p = m.GetParameters();
                if (p.Length == 1 && p[0].ParameterType == typeof(bool))
                {
                    return m;
                }
            }

            return null;
        }

        private static T GetNonPublicInstanceField<T>(object instance, string fieldName) where T : class
        {
            FieldInfo f = instance.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            return f?.GetValue(instance) as T;
        }

        [Test]
        public void ResolvePlayerStatsFromScene_ReturnsAnyScenePlayerStats()
        {
            DestroyEveryGameBootstrapperAndClearStaticInstance();
            DestroyAllPlayerStatsRoots();

            var playerGo = new GameObject("player-a");
            var playerGoB = new GameObject("player-b");
            var bootstrapGo = new GameObject("bootstrap");
            var playerStatsA = playerGo.AddComponent<PlayerStats>();
            var playerStatsB = playerGoB.AddComponent<PlayerStats>();
            var bootstrapper = bootstrapGo.AddComponent<GameBootstrapper>();

            MethodInfo method = typeof(GameBootstrapper).GetMethod("ResolvePlayerStatsFromScene", BindingFlags.Instance | BindingFlags.NonPublic);
            var resolved = method.Invoke(bootstrapper, null) as PlayerStats;

            Assert.IsNotNull(resolved);
            Assert.IsTrue(ReferenceEquals(resolved, playerStatsA) || ReferenceEquals(resolved, playerStatsB));

            Object.DestroyImmediate(bootstrapGo);
            Object.DestroyImmediate(playerGo);
            Object.DestroyImmediate(playerGoB);

            DestroyEveryGameBootstrapperAndClearStaticInstance();
        }

        private static void DestroyAllPlayerStatsRoots()
        {
            PlayerStats[] stats = Object.FindObjectsByType<PlayerStats>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < stats.Length; i++)
            {
                PlayerStats s = stats[i];
                if (s != null && s.gameObject != null)
                {
                    Object.DestroyImmediate(s.gameObject);
                }
            }
        }

        private static void DestroyEveryGameBootstrapperAndClearStaticInstance()
        {
            GameBootstrapper[] boots = Object.FindObjectsByType<GameBootstrapper>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < boots.Length; i++)
            {
                GameBootstrapper b = boots[i];
                if (b != null && b.gameObject != null)
                {
                    Object.DestroyImmediate(b.gameObject);
                }
            }

            PropertyInfo inst = typeof(GameBootstrapper).GetProperty(
                "Instance",
                BindingFlags.Public | BindingFlags.Static);
            inst?.GetSetMethod(true)?.Invoke(null, new object[] { null });
        }
    }
}
