using FantasyMerchant.Environment;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class DayNightTests
    {
        [Test]
        public void TestClockAdvancesCorrectly()
        {
            var go = CreateClockRoot();
            var clock = go.GetComponent<GameClock>();
            clock.ResetToStart();

            Assert.AreEqual(6, clock.Hour);
            Assert.AreEqual(0, clock.Minute);
            Assert.AreEqual("06:00", clock.TimeString);

            clock.AdvanceMinutes(90);

            Assert.AreEqual(7, clock.Hour);
            Assert.AreEqual(30, clock.Minute);
            Assert.AreEqual("07:30", clock.TimeString);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void TestDayNightTransitionAt20h()
        {
            var go = CreateDayNightRoot();
            var clock = go.GetComponent<GameClock>();
            var dayNight = go.GetComponent<DayNightSystem>();

            bool? nightFromEvent = null;
            dayNight.OnDayNightChanged += isNight => nightFromEvent = isNight;

            clock.SetTime(19, 0);
            dayNight.SyncLastObservedHourFromClock();
            Assert.IsFalse(dayNight.IsNight);

            clock.AdvanceMinutes(60);

            Assert.IsTrue(dayNight.IsNight);
            Assert.IsTrue(nightFromEvent);
            Assert.AreEqual(20, clock.Hour);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void TestMidnightDungeonMultiplier()
        {
            var go = CreateDayNightRoot();
            var clock = go.GetComponent<GameClock>();
            var dayNight = go.GetComponent<DayNightSystem>();

            clock.SetTime(2, 0);
            Assert.AreEqual(1.4f, dayNight.GetMultiplier(DayNightMultiplierType.Dungeon), 0.001f);

            clock.SetTime(21, 0);
            Assert.AreEqual(1.2f, dayNight.GetMultiplier(DayNightMultiplierType.Dungeon), 0.001f);

            clock.SetTime(10, 0);
            Assert.AreEqual(1.0f, dayNight.GetMultiplier(DayNightMultiplierType.Dungeon), 0.001f);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void TestAssignRoots_TogglesLampsAndMarket()
        {
            var go = CreateClockRoot();
            var clock = go.GetComponent<GameClock>();
            var controller = go.AddComponent<NightMarketController>();
            var lamps = new GameObject("StreetLamps_Test");
            var market = new GameObject("NightMarket_Test");

            controller.AssignRoots(lamps, market);

            clock.SetTime(20, 0);
            controller.SyncFromClock();
            Assert.IsTrue(lamps.activeSelf);
            Assert.IsFalse(market.activeSelf);

            clock.SetTime(21, 0);
            controller.SyncFromClock();
            Assert.IsTrue(lamps.activeSelf);
            Assert.IsTrue(market.activeSelf);

            clock.SetTime(10, 0);
            controller.SyncFromClock();
            Assert.IsFalse(lamps.activeSelf);
            Assert.IsFalse(market.activeSelf);

            Object.DestroyImmediate(lamps);
            Object.DestroyImmediate(market);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void TestNightMarketOpenHours()
        {
            Assert.IsTrue(NightMarketController.ShouldNightMarketBeOpen(21));
            Assert.IsTrue(NightMarketController.ShouldNightMarketBeOpen(3));
            Assert.IsFalse(NightMarketController.ShouldNightMarketBeOpen(10));
            Assert.IsFalse(NightMarketController.ShouldNightMarketBeOpen(6));

            Assert.IsTrue(NightMarketController.ShouldStreetLampsBeOn(20));
            Assert.IsTrue(NightMarketController.ShouldStreetLampsBeOn(6));
            Assert.IsFalse(NightMarketController.ShouldStreetLampsBeOn(10));

            var go = CreateClockRoot();
            var clock = go.GetComponent<GameClock>();
            var market = go.AddComponent<NightMarketController>();
            market.Initialize();

            clock.SetTime(21, 0);
            market.SyncFromClock();
            Assert.IsTrue(market.IsNightMarketOpen);
            Assert.IsTrue(market.AreStreetLampsOn);

            clock.SetTime(10, 0);
            market.SyncFromClock();
            Assert.IsFalse(market.IsNightMarketOpen);
            Assert.IsFalse(market.AreStreetLampsOn);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void TestDungeonZone_DisablesDirectionalLightAtNoon()
        {
            var go = CreateClockRoot();
            var visuals = go.AddComponent<DayNightVisuals>();
            visuals.ConfigureDefaults();
            GameObject lightGo = new GameObject("dir_light");
            Light light = lightGo.AddComponent<Light>();
            visuals.AssignGlobalLight(light);
            visuals.Initialize();

            visuals.SetActiveZone("Dungeon");
            visuals.ApplyForTime(12, 0);

            Assert.IsFalse(visuals.IsDirectionalLightEnabled);

            Object.DestroyImmediate(lightGo);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void TestCityZone_LightDimmerAtNightThanNoon()
        {
            var go = CreateClockRoot();
            var visuals = go.AddComponent<DayNightVisuals>();
            visuals.ConfigureDefaults();
            GameObject lightGo = new GameObject("dir_light");
            Light light = lightGo.AddComponent<Light>();
            visuals.AssignGlobalLight(light);
            visuals.Initialize();

            visuals.SetActiveZone("City");
            visuals.ApplyForTime(12, 0);
            float noonIntensity = light.intensity;

            visuals.ApplyForTime(22, 0);
            Assert.Less(light.intensity, noonIntensity);

            Object.DestroyImmediate(lightGo);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void TestResolveZoneId_MapsScenes()
        {
            Assert.AreEqual("Dungeon", DayNightVisualsRuntimeBootstrap.ResolveZoneId("Dungeon"));
            Assert.AreEqual("City", DayNightVisualsRuntimeBootstrap.ResolveZoneId("Main"));
            Assert.AreEqual("City", DayNightVisualsRuntimeBootstrap.ResolveZoneId("CityIndoor"));
            Assert.AreEqual("Forest", DayNightVisualsRuntimeBootstrap.ResolveZoneId("ForestZone"));
        }

        [Test]
        public void TestBloodMoonEffect()
        {
            var go = CreateClockRoot();
            var clock = go.GetComponent<GameClock>();
            var events = go.AddComponent<NightEventSystem>();

            events.ForceEventForTests(NightEventType.BloodMoon);

            Assert.IsTrue(events.IsBloodMoonActive);
            Assert.AreEqual(1.3f, events.GetDungeonStatMultiplier(), 0.001f);
            Assert.AreEqual(1.5f, events.GetDropMultiplier(), 0.001f);

            events.ClearEventForTests();
            Assert.IsFalse(events.IsBloodMoonActive);
            Assert.AreEqual(1f, events.GetDungeonStatMultiplier(), 0.001f);

            Object.DestroyImmediate(go);
        }

        private static GameObject CreateClockRoot()
        {
            var go = new GameObject("day_night_clock_test");
            var clock = go.AddComponent<GameClock>();
            clock.ResetToStart();
            return go;
        }

        private static GameObject CreateDayNightRoot()
        {
            var go = new GameObject("day_night_system_test");
            var clock = go.AddComponent<GameClock>();
            var dayNight = go.AddComponent<DayNightSystem>();
            clock.ResetToStart();
            dayNight.Initialize();
            return go;
        }
    }
}
