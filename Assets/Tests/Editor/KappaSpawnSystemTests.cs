using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Map;
using FantasyMerchant.NPC;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// Integration checkpoint for <see cref="KappaSpawnSystem"/> (manual force spawn,
    /// duplicate placeholder handling, midnight HeavyRain + random roll fail gate,
    /// non-HeavyRain blocks spawn; production uses ForestZone + WaterZone only).
    /// </summary>
    public class KappaSpawnSystemTests
    {
        private GameObject weatherGo;
        private GameObject timeGo;
        private GameObject spawnGo;
        private GameObject placeholderGo;
        private WeatherSystem weather;
        private TimeSystem time;
        private KappaSpawnSystem spawn;

        [SetUp]
        public void SetUp()
        {
            KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate = true;
            PurgeKappaRuntimeHosts();
            DestroyAllRootsWithComponent<KappaSpawnSystem>();
            DestroyAllRootsWithComponent<KappaNpc>();
            DestroyAllRootsWithComponent<WeatherSystem>();
            DestroyAllRootsWithComponent<TimeSystem>();
            ResetStaticSingletonProperty(typeof(KappaSpawnSystem), "Instance");

            weatherGo = new GameObject("KappaTests_Weather");
            timeGo = new GameObject("KappaTests_Time");
            weather = weatherGo.AddComponent<WeatherSystem>();
            time = timeGo.AddComponent<TimeSystem>();
            spawnGo = null;
            spawn = null;
            placeholderGo = null;
        }

        [TearDown]
        public void TearDown()
        {
            if (placeholderGo != null)
            {
                Object.DestroyImmediate(placeholderGo);
            }

            if (spawnGo != null)
            {
                Object.DestroyImmediate(spawnGo);
            }

            if (timeGo != null)
            {
                Object.DestroyImmediate(timeGo);
            }

            if (weatherGo != null)
            {
                Object.DestroyImmediate(weatherGo);
            }

            PurgeKappaRuntimeHosts();
            DestroyAllRootsWithComponent<KappaSpawnSystem>();
            DestroyAllRootsWithComponent<KappaNpc>();
            DestroyAllRootsWithComponent<WeatherSystem>();
            DestroyAllRootsWithComponent<TimeSystem>();
            ResetStaticSingletonProperty(typeof(KappaSpawnSystem), "Instance");
            KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate = false;
        }

        [Test]
        public void KappaSpawnSceneGate_IsHeavyRainForKappaSpawn_OnlyHeavyRain()
        {
            Assert.IsTrue(KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(WeatherType.HeavyRain));
            Assert.IsFalse(KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(WeatherType.Rainy));
            Assert.IsFalse(KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(WeatherType.Storm));
            Assert.IsFalse(KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(WeatherType.Sunny));
            Assert.IsFalse(KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(WeatherType.Cloudy));
            Assert.IsFalse(KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(WeatherType.Scorching));
            Assert.IsFalse(KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(WeatherType.Drizzle));
            Assert.IsFalse(KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(WeatherType.SteadyRain));
            Assert.IsFalse(KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(WeatherType.Foggy));
            Assert.IsFalse(KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(WeatherType.Brisk));
            Assert.IsFalse(KappaSpawnSceneGate.IsHeavyRainForKappaSpawn(WeatherType.Freezing));
        }

        [Test]
        public void KappaSpawnSceneGate_TryGetForestZoneLoadedScene_WhenNoForest_ReturnsFalse()
        {
            Assert.IsFalse(KappaSpawnSceneGate.TryGetForestZoneLoadedScene(out Scene s));
            Assert.IsFalse(s.IsValid());
        }

        [Test]
        public void KappaSpawnSceneGate_IsForestScene_MatchesForestZoneName()
        {
            Scene s = SceneManager.GetActiveScene();
            Assert.AreEqual(
                string.Equals(s.name, ForestNavContext.ForestSceneName, System.StringComparison.OrdinalIgnoreCase),
                KappaSpawnSceneGate.IsForestScene(s));
        }

        [Test]
        public void ForceSpawnKappa_ActivatesPlaceholder_AndSetsExpectedWorldPosition()
        {
            CreateStandardPlaceholder();
            EnsureSpawnHost();
            spawn.ForceSpawnKappa();

            GameObject ph = FindKappaPlaceholderRoot();
            Assert.IsNotNull(ph);
            Assert.IsTrue(ph.activeSelf);
            Assert.AreEqual(new Vector3(-3f, 4f, 0f), ph.transform.position);
            Assert.IsNotNull(ph.GetComponent<KappaNpc>());
        }

        [UnityTest]
        public IEnumerator DuplicatePlaceholders_DisablesExtras_ExactlyOneActiveAfterForceSpawn()
        {
            GameObject a = new GameObject("KappaNpcPlaceholder");
            EnsureColliderBeforeKappaNpc(a);
            a.AddComponent<KappaNpc>();
            GameObject b = new GameObject("KappaNpcPlaceholder");
            EnsureColliderBeforeKappaNpc(b);
            b.AddComponent<KappaNpc>();
            a.SetActive(false);
            b.SetActive(false);

            try
            {
                EnsureSpawnHost();
                spawn.ForceSpawnKappa();

                int activeNamed = CountActiveKappaPlaceholdersInScenes();
                Assert.AreEqual(1, activeNamed);
            }
            finally
            {
                Object.DestroyImmediate(a);
                Object.DestroyImmediate(b);
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator Midnight_HeavyRain_AndSpawnRoll_Fails_KappaStaysHidden()
        {
            yield return Midnight_HeavyRain_RollFails();
        }

        [UnityTest]
        public IEnumerator Midnight_HeavyRain_RollFails()
        {
            CreateStandardPlaceholder();
            EnsureSpawnHost();
            time.Initialize();
            SetPrivateField(time, "startHour", 23);
            time.Initialize();
            weather.ForceHeavyRain();

            int seed = FindSpawnFailSeed();
            Assert.GreaterOrEqual(seed, 0, "Need a Random seed where first value > 0.3.");
            Random.InitState(seed);

            time.AdvanceHour();

            for (int i = 0; i < 16; i++)
            {
                EditorApplication.QueuePlayerLoopUpdate();
                yield return null;
            }

            GameObject ph = FindKappaPlaceholderRoot();
            Assert.IsNotNull(ph);
            Assert.IsFalse(ph.activeSelf);
        }

        [UnityTest]
        public IEnumerator Midnight_HeavyRain_RollPasses_KappaPlaceholderBecomesActive()
        {
            CreateStandardPlaceholder();
            EnsureSpawnHost();
            weather.ForceHeavyRain();
            InvokePrivate(spawn, "BindSystems");
            InvokePrivate(spawn, "LoadKappaData");

            int seed = FindSpawnPassSeed();
            Assert.GreaterOrEqual(seed, 0, "Need a Random seed where roll <= spawn chance.");
            Random.InitState(seed);

            GameObject resetPh = FindKappaPlaceholderRoot();
            if (resetPh != null)
            {
                resetPh.SetActive(false);
            }

            IEnumerator routine = (IEnumerator)typeof(KappaSpawnSystem).GetMethod(
                "CheckNightAndSpawn",
                BindingFlags.Instance | BindingFlags.NonPublic).Invoke(spawn, null);
            while (routine.MoveNext())
            {
                yield return routine.Current;
            }

            GameObject ph = FindKappaPlaceholderRoot();
            Assert.IsNotNull(ph);
            Assert.IsTrue(ph.activeSelf);
        }

        [UnityTest]
        public IEnumerator AlreadyActive_Midnight_HeavyRain_DoesNotSpawnTwice()
        {
            CreateStandardPlaceholder();
            EnsureSpawnHost();
            spawn.ForceSpawnKappa();

            GameObject ph = FindKappaPlaceholderRoot();
            Assert.IsNotNull(ph);
            Assert.IsTrue(ph.activeSelf);
            int instanceId = ph.GetInstanceID();

            time.Initialize();
            SetPrivateField(time, "startHour", 23);
            time.Initialize();
            weather.ForceHeavyRain();

            int seed = FindSpawnPassSeed();
            Assert.GreaterOrEqual(seed, 0);
            Random.InitState(seed);

            time.AdvanceHour();

            for (int i = 0; i < 16; i++)
            {
                EditorApplication.QueuePlayerLoopUpdate();
                yield return null;
            }

            Assert.AreEqual(1, CountActiveKappaPlaceholdersInScenes());
            GameObject after = FindKappaPlaceholderRoot();
            Assert.IsNotNull(after);
            Assert.AreEqual(instanceId, after.GetInstanceID());
            Assert.IsTrue(after.activeSelf);
        }

        [UnityTest]
        public IEnumerator Midnight_NotHeavyRain_DoesNotSpawn_EvenWithPassingRoll()
        {
            CreateStandardPlaceholder();
            EnsureSpawnHost();
            time.Initialize();
            SetPrivateField(time, "startHour", 23);
            time.Initialize();
            SetWeatherViaReflection(weather, WeatherType.Sunny);

            int seed = FindSpawnPassSeed();
            Assert.GreaterOrEqual(seed, 0);
            Random.InitState(seed);

            time.AdvanceHour();

            for (int i = 0; i < 16; i++)
            {
                EditorApplication.QueuePlayerLoopUpdate();
                yield return null;
            }

            GameObject ph = FindKappaPlaceholderRoot();
            Assert.IsNotNull(ph);
            Assert.IsFalse(ph.activeSelf);
        }

        [UnityTest]
        public IEnumerator Midnight_Rainy_DoesNotSpawn_EvenWithPassingRoll()
        {
            CreateStandardPlaceholder();
            EnsureSpawnHost();
            time.Initialize();
            SetPrivateField(time, "startHour", 23);
            time.Initialize();
            SetWeatherViaReflection(weather, WeatherType.Rainy);

            int seed = FindSpawnPassSeed();
            Assert.GreaterOrEqual(seed, 0);
            Random.InitState(seed);

            time.AdvanceHour();

            for (int i = 0; i < 16; i++)
            {
                EditorApplication.QueuePlayerLoopUpdate();
                yield return null;
            }

            GameObject ph = FindKappaPlaceholderRoot();
            Assert.IsNotNull(ph);
            Assert.IsFalse(ph.activeSelf);
        }

        private void EnsureSpawnHost()
        {
            if (spawn != null)
            {
                return;
            }

            spawnGo = new GameObject("KappaTests_Spawn");
            spawn = spawnGo.AddComponent<KappaSpawnSystem>();
        }

        private void CreateStandardPlaceholder()
        {
            placeholderGo = new GameObject("KappaNpcPlaceholder");
            placeholderGo.SetActive(false);
            EnsureColliderBeforeKappaNpc(placeholderGo);
            placeholderGo.AddComponent<KappaNpc>();
        }

        private static void EnsureColliderBeforeKappaNpc(GameObject go)
        {
            if (go.GetComponent<Collider2D>() == null)
            {
                BoxCollider2D box = go.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(1.5f, 1.5f);
            }
        }

        private static List<KappaNpc> FindKappaNpcsInLoadedScenes()
        {
            KappaNpc[] primary = Object.FindObjectsByType<KappaNpc>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            if (primary.Length > 0)
            {
                return new List<KappaNpc>(primary);
            }

            KappaNpc[] all = Resources.FindObjectsOfTypeAll<KappaNpc>();
            var list = new List<KappaNpc>(all.Length);
            for (int i = 0; i < all.Length; i++)
            {
                KappaNpc k = all[i];
                if (k == null)
                {
                    continue;
                }

                GameObject go = k.gameObject;
                if (go == null)
                {
                    continue;
                }

#if UNITY_EDITOR
                if (EditorUtility.IsPersistent(go))
                {
                    continue;
                }
#endif

                list.Add(k);
            }

            return list;
        }

        private static GameObject FindKappaPlaceholderRoot()
        {
            List<KappaNpc> list = FindKappaNpcsInLoadedScenes();
            for (int i = 0; i < list.Count; i++)
            {
                KappaNpc k = list[i];
                if (k != null
                    && k.gameObject != null
                    && k.gameObject.name == "KappaNpcPlaceholder")
                {
                    return k.gameObject;
                }
            }

            return null;
        }

        private static int CountActiveKappaPlaceholdersInScenes()
        {
            int count = 0;
            List<KappaNpc> list = FindKappaNpcsInLoadedScenes();
            for (int i = 0; i < list.Count; i++)
            {
                KappaNpc k = list[i];
                if (k != null
                    && k.gameObject != null
                    && k.gameObject.name == "KappaNpcPlaceholder"
                    && k.gameObject.activeSelf)
                {
                    count++;
                }
            }

            return count;
        }

        private static int FindSpawnPassSeed()
        {
            for (int s = 0; s < 200000; s++)
            {
                Random.InitState(s);
                if (Random.value <= 0.3f)
                {
                    return s;
                }
            }

            return -1;
        }

        private static int FindSpawnFailSeed()
        {
            for (int s = 0; s < 200000; s++)
            {
                Random.InitState(s);
                if (Random.value > 0.3f)
                {
                    return s;
                }
            }

            return -1;
        }

        private static void SetWeatherViaReflection(WeatherSystem w, WeatherType type)
        {
            PropertyInfo prop = typeof(WeatherSystem).GetProperty(
                "CurrentWeather",
                BindingFlags.Instance | BindingFlags.Public);
            MethodInfo setter = prop?.GetSetMethod(true);
            Assert.IsNotNull(setter, "WeatherSystem.CurrentWeather should expose a private setter for tests.");
            setter.Invoke(w, new object[] { type });
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(
                fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, "Expected field " + fieldName);
            field.SetValue(target, value);
        }

        private static void InvokePrivate(object target, string methodName)
        {
            MethodInfo method = target.GetType().GetMethod(
                methodName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(method, "Expected method " + methodName);
            method.Invoke(target, null);
        }

        private static void PurgeKappaRuntimeHosts()
        {
            KappaSpawnSystem[] found = Object.FindObjectsByType<KappaSpawnSystem>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                if (found[i] != null && found[i].gameObject != null)
                {
                    Object.DestroyImmediate(found[i].gameObject);
                }
            }

            GameObject byName = GameObject.Find(nameof(KappaSpawnSystem));
            if (byName != null)
            {
                Object.DestroyImmediate(byName);
            }
        }

        private static void DestroyAllRootsWithComponent<T>() where T : Component
        {
            T[] found = Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                T c = found[i];
                if (c != null && c.gameObject != null)
                {
                    Object.DestroyImmediate(c.gameObject);
                }
            }
        }

        private static void ResetStaticSingletonProperty(System.Type type, string propertyName)
        {
            PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { null });
        }
    }
}
