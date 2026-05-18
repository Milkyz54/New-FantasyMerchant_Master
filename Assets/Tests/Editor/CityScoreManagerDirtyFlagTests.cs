using FantasyMerchant.City;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class CityScoreManagerDirtyFlagTests
    {
        [SetUp]
        public void SetUp()
        {
            PurgeAllCityScoreManagers();
            PurgeAllBuildingSystems();
            ResetStaticSingletonProperty(typeof(CityScoreManager), "Instance");
            ResetStaticSingletonProperty(typeof(BuildingSystem), "Instance");
        }

        [TearDown]
        public void TearDown()
        {
            SetUp();
        }

        private static void PurgeAllCityScoreManagers()
        {
            for (int guard = 0; guard < 32; guard++)
            {
                CityScoreManager found = Object.FindFirstObjectByType<CityScoreManager>(FindObjectsInactive.Include);
                if (found == null)
                {
                    break;
                }

                Object.DestroyImmediate(found.gameObject);
            }

            ResetStaticSingletonProperty(typeof(CityScoreManager), "Instance");
        }

        private static void PurgeAllBuildingSystems()
        {
            for (int guard = 0; guard < 32; guard++)
            {
                BuildingSystem found = Object.FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include);
                if (found == null)
                {
                    break;
                }

                Object.DestroyImmediate(found.gameObject);
            }

            ResetStaticSingletonProperty(typeof(BuildingSystem), "Instance");
        }

        [Test]
        public void NoBuildingSystem_ThreeLateUpdates_DoesNotRerunRecomputeCache()
        {
            PurgeAllCityScoreManagers();
            PurgeAllBuildingSystems();
            Assert.IsNull(Object.FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include), "Test expects no BuildingSystem in the edit test domain.");
            GameObject go = new GameObject("CityScore");
            CityScoreManager mgr = go.AddComponent<CityScoreManager>();
            Assert.IsNotNull(mgr, "Expected singleton owner to survive Awake.");
            Assert.IsTrue(mgr.gameObject != null, "CityScoreManager GameObject should not be destroyed as duplicate.");

            InvokeLateUpdate(mgr);
            Assert.IsFalse(mgr.EditorDiagnosticsIsDirty, "Score cache should settle clean after one LateUpdate tick.");
            int afterSettle = mgr.EditorDiagnosticsRecomputeCount;
            Assert.GreaterOrEqual(afterSettle, 1, "At least one recompute should have run during Awake/LateUpdate settle.");

            InvokeLateUpdate(mgr);
            InvokeLateUpdate(mgr);
            InvokeLateUpdate(mgr);

            Assert.AreEqual(afterSettle, mgr.EditorDiagnosticsRecomputeCount);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void DirtySet_RecomputesOnceThenStaysColdAcrossLateUpdates()
        {
            GameObject go = new GameObject("CityScore");
            CityScoreManager mgr = go.AddComponent<CityScoreManager>();

            int baseline = mgr.EditorDiagnosticsRecomputeCount;
            SetIsDirty(mgr, true);
            InvokeLateUpdate(mgr);
            Assert.AreEqual(baseline + 1, mgr.EditorDiagnosticsRecomputeCount);

            InvokeLateUpdate(mgr);
            InvokeLateUpdate(mgr);
            Assert.AreEqual(baseline + 1, mgr.EditorDiagnosticsRecomputeCount);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void DirtyFlushMatchesDirectRecomputeCacheSnapshot()
        {
            GameObject go = new GameObject("CityScore");
            CityScoreManager mgr = go.AddComponent<CityScoreManager>();

            InvokeRecomputeCache(mgr);
            float sentDirect = mgr.GetLastSentimentScore();
            int carbonDirect = mgr.GetLastNetCarbon();
            bool blockProdDirect = mgr.BlocksProduction();
            bool blockNewDirect = mgr.BlocksNewBuildingPurchases();

            SetIsDirty(mgr, true);
            InvokeLateUpdate(mgr);

            Assert.AreEqual(sentDirect, mgr.GetLastSentimentScore(), 1e-5f);
            Assert.AreEqual(carbonDirect, mgr.GetLastNetCarbon());
            Assert.AreEqual(blockProdDirect, mgr.BlocksProduction());
            Assert.AreEqual(blockNewDirect, mgr.BlocksNewBuildingPurchases());

            Object.DestroyImmediate(go);
        }

        private static void SetIsDirty(CityScoreManager mgr, bool value)
        {
            FieldInfo f = typeof(CityScoreManager).GetField("_isDirty", BindingFlags.Instance | BindingFlags.NonPublic);
            f.SetValue(mgr, value);
        }

        private static void InvokeLateUpdate(CityScoreManager mgr)
        {
            MethodInfo m = typeof(CityScoreManager).GetMethod("LateUpdate", BindingFlags.Instance | BindingFlags.NonPublic);
            m.Invoke(mgr, null);
        }

        private static void InvokeRecomputeCache(CityScoreManager mgr)
        {
            MethodInfo m = typeof(CityScoreManager).GetMethod("RecomputeCache", BindingFlags.Instance | BindingFlags.NonPublic);
            m.Invoke(mgr, null);
        }

        private static void ResetStaticSingletonProperty(System.Type type, string propertyName)
        {
            PropertyInfo property = type.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Static);
            MethodInfo setter = property?.GetSetMethod(true);
            setter?.Invoke(null, new object[] { null });
        }
    }
}
