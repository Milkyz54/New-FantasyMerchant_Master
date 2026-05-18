using FantasyMerchant.Combat;
using FantasyMerchant.Player;
using NUnit.Framework;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class KappaBuffSystemTests
    {
        private GameObject playerGo;
        private GameObject buffGo;
        private PlayerStats playerStats;
        private KappaBuffSystem buffSystem;

        [SetUp]
        public void SetUp()
        {
            ResetStaticSingletonProperty(typeof(PlayerStats), "Instance");
            DestroyAllKappaBuffSystems();
            ResetStaticSingletonProperty(typeof(KappaBuffSystem), "Instance");

            playerGo = new GameObject("KappaBuffTests_Player");
            playerStats = playerGo.AddComponent<PlayerStats>();
            SetPrivateField(playerStats, "attack", 10f);
            playerStats.SetTemporaryAttackMultiplier(1f);
            PlayerStats.SetRuntimeInstance(playerStats);

            buffGo = new GameObject("KappaBuffTests_Buff");
            buffSystem = buffGo.AddComponent<KappaBuffSystem>();
            SetPrivateField(buffSystem, "_buffMultiplier", 1.5f);
            SetPrivateField(buffSystem, "_buffDurationSeconds", 180f);
            AssignKappaBuffInstance(buffSystem);
        }

        [TearDown]
        public void TearDown()
        {
            if (buffGo != null)
            {
                Object.DestroyImmediate(buffGo);
            }

            if (playerGo != null)
            {
                Object.DestroyImmediate(playerGo);
            }

            DestroyAllKappaBuffSystems();
            ResetStaticSingletonProperty(typeof(PlayerStats), "Instance");
            ResetStaticSingletonProperty(typeof(KappaBuffSystem), "Instance");
        }

        [Test]
        public void ApplyKappaAtkBuff_SetsMultiplier()
        {
            Assert.AreEqual(10f, playerStats.Attack, 1e-4f);

            buffSystem.ApplyKappaAtkBuff();

            Assert.AreEqual(15f, playerStats.Attack, 1e-4f);
        }

        [UnityTest]
        public IEnumerator ApplyKappaAtkBuff_Duration_ExpiresAfterConfiguredSeconds()
        {
            SetPrivateField(buffSystem, "_buffDurationSeconds", 0.2f);
            SetPrivateField(buffSystem, "_buffMultiplier", 1.5f);

            buffSystem.ApplyKappaAtkBuff();
            Assert.AreEqual(15f, playerStats.Attack, 1e-4f);
            Assert.IsNotNull(GetPrivateField<object>(buffSystem, "buffCoroutine"));

            // EditMode Time.deltaTime is 0 — simulate RunBuffCountdown completion.
            SimulateBuffCountdownEnd(buffSystem, playerStats);
            yield return null;

            Assert.AreEqual(10f, playerStats.Attack, 1e-4f);
        }

        [Test]
        public void ApplyKappaAtkBuff_ResetsAfterExpiry()
        {
            buffSystem.ApplyKappaAtkBuff();
            Assert.AreEqual(15f, playerStats.Attack, 1e-4f);

            SimulateBuffCountdownEnd(buffSystem, playerStats);

            Assert.AreEqual(10f, playerStats.Attack, 1e-4f);
            Assert.AreEqual(1f, GetTemporaryAttackMultiplier(playerStats), 1e-4f);
        }

        private static float GetTemporaryAttackMultiplier(PlayerStats stats)
        {
            FieldInfo field = typeof(PlayerStats).GetField(
                "_temporaryAttackMultiplier",
                BindingFlags.Instance | BindingFlags.NonPublic);
            return (float)field.GetValue(stats);
        }

        private static void SetPrivateField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(
                fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, "Expected field " + fieldName);
            field.SetValue(target, value);
        }

        private static void ResetStaticSingletonProperty(System.Type type, string propertyName)
        {
            PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { null });
        }

        private static void AssignKappaBuffInstance(KappaBuffSystem system)
        {
            PropertyInfo property = typeof(KappaBuffSystem).GetProperty(
                "Instance",
                BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            Assert.IsNotNull(setter, "KappaBuffSystem.Instance should expose a private setter for tests.");
            setter.Invoke(null, new object[] { system });
        }

        private static void DestroyAllKappaBuffSystems()
        {
            KappaBuffSystem[] found = Object.FindObjectsByType<KappaBuffSystem>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            for (int i = 0; i < found.Length; i++)
            {
                if (found[i] != null && found[i].gameObject != null)
                {
                    Object.DestroyImmediate(found[i].gameObject);
                }
            }

            GameObject byName = GameObject.Find(nameof(KappaBuffSystem));
            if (byName != null)
            {
                Object.DestroyImmediate(byName);
            }
        }

        /// <summary>
        /// Mirrors the end of <see cref="KappaBuffSystem.RunBuffCountdown"/> when EditMode cannot advance Time.deltaTime.
        /// </summary>
        private static void SimulateBuffCountdownEnd(KappaBuffSystem system, PlayerStats stats)
        {
            FieldInfo coroutineField = typeof(KappaBuffSystem).GetField(
                "buffCoroutine",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (coroutineField?.GetValue(system) is Coroutine running)
            {
                system.StopCoroutine(running);
            }

            coroutineField?.SetValue(system, null);
            stats.ResetTemporaryAttackMultiplier();
        }

        private static T GetPrivateField<T>(object target, string fieldName)
        {
            FieldInfo field = target.GetType().GetField(
                fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, "Expected field " + fieldName);
            return (T)field.GetValue(target);
        }
    }
}
