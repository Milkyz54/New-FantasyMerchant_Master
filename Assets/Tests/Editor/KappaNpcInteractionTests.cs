using FantasyMerchant.Combat;
using FantasyMerchant.Economy;
using FantasyMerchant.NPC;
using FantasyMerchant.Player;
using NUnit.Framework;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class KappaNpcInteractionTests
    {
        private const string CucumberItemId = "Cucumber";

        private GameObject playerGo;
        private GameObject invGo;
        private GameObject buffGo;
        private GameObject kappaGo;
        private PlayerStats playerStats;
        private InventorySystem inventory;
        private KappaBuffSystem buffSystem;
        private KappaNpc kappa;

        [SetUp]
        public void SetUp()
        {
            ResetStaticSingletonProperty(typeof(PlayerStats), "Instance");
            ResetStaticSingletonProperty(typeof(InventorySystem), "Instance");
            DestroyAllKappaBuffSystems();
            ResetStaticSingletonProperty(typeof(KappaBuffSystem), "Instance");

            playerGo = new GameObject("KappaInteractTests_Player");
            playerStats = playerGo.AddComponent<PlayerStats>();
            SetPrivateField(playerStats, "attack", 10f);
            playerStats.SetTemporaryAttackMultiplier(1f);
            PlayerStats.SetRuntimeInstance(playerStats);

            invGo = new GameObject("KappaInteractTests_Inventory");
            inventory = invGo.AddComponent<InventorySystem>();
            inventory.Initialize();

            buffGo = new GameObject("KappaInteractTests_Buff");
            buffSystem = buffGo.AddComponent<KappaBuffSystem>();
            SetPrivateField(buffSystem, "_buffMultiplier", 1.5f);
            SetPrivateField(buffSystem, "_buffDurationSeconds", 180f);
            AssignKappaBuffInstance(buffSystem);

            kappaGo = new GameObject("KappaNpcPlaceholder");
            BoxCollider2D box = kappaGo.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            kappa = kappaGo.AddComponent<KappaNpc>();
            kappaGo.SetActive(true);
        }

        [TearDown]
        public void TearDown()
        {
            if (kappaGo != null)
            {
                Object.DestroyImmediate(kappaGo);
            }

            if (buffGo != null)
            {
                Object.DestroyImmediate(buffGo);
            }

            if (invGo != null)
            {
                Object.DestroyImmediate(invGo);
            }

            if (playerGo != null)
            {
                Object.DestroyImmediate(playerGo);
            }

            ResetStaticSingletonProperty(typeof(PlayerStats), "Instance");
            ResetStaticSingletonProperty(typeof(InventorySystem), "Instance");
            ResetStaticSingletonProperty(typeof(KappaBuffSystem), "Instance");
        }

        [UnityTest]
        public IEnumerator PlayerHasCucumber_PressE_InteractionSucceeds()
        {
            inventory.AddItem(CucumberItemId, 1);
            Assert.AreEqual(1, inventory.GetCount(CucumberItemId));
            yield return RunKappaInteract();

            Assert.AreEqual(0, inventory.GetCount(CucumberItemId));
        }

        [UnityTest]
        public IEnumerator PlayerHasCucumber_PressE_KappaDespawns()
        {
            inventory.AddItem(CucumberItemId, 1);
            yield return RunKappaInteract();

            Assert.IsFalse(kappaGo.activeSelf);
        }

        [UnityTest]
        public IEnumerator PlayerHasCucumber_PressE_AtkBuffApplies()
        {
            inventory.AddItem(CucumberItemId, 1);
            yield return RunKappaInteract();

            Assert.AreEqual(15f, playerStats.Attack, 1e-4f);
        }

        [UnityTest]
        public IEnumerator PlayerNoCucumber_PressE_DialogAndDespawn()
        {
            yield return RunKappaInteract();

            Assert.IsFalse(kappaGo.activeSelf);
        }

        [UnityTest]
        public IEnumerator PlayerNoCucumber_PressE_NoBuff()
        {
            yield return RunKappaInteract();

            Assert.AreEqual(10f, playerStats.Attack, 1e-4f);
        }

        private IEnumerator RunKappaInteract()
        {
            SetPrivateField(kappa, "_playerNearby", true);
            SetPrivateField(kappa, "dialogDurationSeconds", 0.01f);
            SetPrivateField(kappa, "_consumed", true);

            IEnumerator routine = (IEnumerator)typeof(KappaNpc).GetMethod(
                "InteractRoutine",
                BindingFlags.Instance | BindingFlags.NonPublic).Invoke(kappa, null);
            Assert.IsNotNull(routine);

            while (routine.MoveNext())
            {
                yield return routine.Current;
            }
        }

        private static T GetPrivateField<T>(object target, string fieldName)
        {
            FieldInfo field = target.GetType().GetField(
                fieldName,
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, "Expected field " + fieldName);
            return (T)field.GetValue(target);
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
    }
}
