using System.Collections;
using System.Reflection;
using FantasyMerchant.Environment;
using FantasyMerchant.NPC;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>
    /// Kappa came out at midnight, when the game takes the hero home to bed: measured 2026-12-20, it stood
    /// by the pond for two seconds and was gone by morning. Owner decision the same day: out from 20:00
    /// until midnight.
    /// </summary>
    public sealed class KappaEveningPlayModeTests
    {
        private const BindingFlags Priv = BindingFlags.Instance | BindingFlags.NonPublic;

        private KappaSpawnSystem kappas;
        private GameObject pond;
        private GameObject sky;
        private object usualChance;
        private object usualWeather;

        [SetUp]
        public void SetUp()
        {
            KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate = true;
            kappas = KappaSpawnSystem.Instance;
            pond = new GameObject("WaterZone");
            sky = new GameObject("__KappaEveningTest_Sky");
            WeatherSystem weather = sky.AddComponent<WeatherSystem>();
            typeof(WeatherSystem).GetProperty("CurrentWeather").SetValue(weather, WeatherType.HeavyRain);
            usualChance = Field("_kappaSpawnChance").GetValue(kappas);
            usualWeather = Field("_weather").GetValue(kappas);
            Field("_kappaSpawnChance").SetValue(kappas, 1f);
            Field("_weather").SetValue(kappas, weather);
        }

        [TearDown]
        public void TearDown()
        {
            Strike(0);
            Field("_kappaSpawnChance").SetValue(kappas, usualChance);
            Field("_weather").SetValue(kappas, usualWeather);
            foreach (KappaNpc npc in Object.FindObjectsByType<KappaNpc>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(npc.gameObject);
            }

            Object.DestroyImmediate(pond);
            Object.DestroyImmediate(sky);
            KappaSpawnSceneGate.EditModeTestsBypassForestWaterSpawnGate = false;
        }

        [UnityTest]
        public IEnumerator OutAtEight_GoneAtMidnight()
        {
            Strike(0);
            yield return Frames();
            Assert.IsFalse(IsOut(), "Out at midnight, when nobody can be there.");

            Strike(20);
            yield return Frames();
            Assert.IsTrue(IsOut(), "Not out at 20:00.");

            Strike(0);
            Assert.IsFalse(IsOut(), "Still there after midnight.");
        }

        [UnityTest]
        public IEnumerator OnceTalkedTo_ItIsNotWaitingAnyMoreTonight()
        {
            Strike(20);
            yield return Frames();
            Assert.IsTrue((bool)Field("_outTonight").GetValue(kappas), "Test setup: Kappa did not come out.");

            kappas.MarkMet();

            Assert.IsFalse((bool)Field("_outTonight").GetValue(kappas), "Walking out and in again would bring it back.");
        }

        private void Strike(int hour)
        {
            typeof(KappaSpawnSystem).GetMethod("HandleHourChanged", Priv).Invoke(kappas, new object[] { hour });
        }

        private static IEnumerator Frames()
        {
            yield return null;
            yield return null;
            yield return null;
        }

        private static bool IsOut()
        {
            return Object.FindFirstObjectByType<KappaNpc>() != null;
        }

        private static FieldInfo Field(string name)
        {
            return typeof(KappaSpawnSystem).GetField(name, Priv);
        }
    }
}
