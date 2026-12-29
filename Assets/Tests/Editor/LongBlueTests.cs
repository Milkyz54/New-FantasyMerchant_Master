using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sea;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The Long Blue, round 7A: the days the boat comes, the fare, what a save keeps, the water and the islands.</summary>
    public sealed class LongBlueTests
    {
        private SaveSystem save;
        private readonly List<GameObject> hosts = new();

        [SetUp]
        public void Create() => save = Host<SaveSystem>("SeaSave");

        [TearDown]
        public void Cleanup()
        {
            foreach (var host in hosts) if (host) Object.DestroyImmediate(host);
            hosts.Clear();
        }

        private T Host<T>(string name) where T : Component
        {
            var host = new GameObject(name);
            hosts.Add(host);
            return host.AddComponent<T>();
        }

        private static GameSaveFile Json(GameSaveFile file) => JsonUtility.FromJson<GameSaveFile>(JsonUtility.ToJson(file));

        private static bool[] Days(SeaLog log) => Enumerable.Range(1, 160).Select(log.Comes).ToArray();

        // ---- the days ---------------------------------------------------------------------------------------------------------------

        [Test]
        public void TheBoat_ComesOnSeventyOfAHundredDays_FromTheTwelfthOn()
        {
            int came = 0, asked = 0;
            for (int seed = -400; seed < 400; seed++)
            {
                for (int day = 0; day < SeaRules.FirstDay; day++) Assert.IsFalse(SeaRules.Comes(seed * 7919, day), $"day {day}");
                for (int day = SeaRules.FirstDay; day < 132; day++, asked++) if (SeaRules.Comes(seed * 7919, day)) came++;
            }
            Assert.AreEqual(12, SeaRules.FirstDay);
            Assert.AreEqual(.70f, came / (float)asked, .01f);
        }

        [Test]
        public void TheDaysRoll_DoesNotChange_HoweverOftenTheSaveIsLoaded()
        {
            var log = SeaSaveBridge.Of(save);
            var days = Days(log);
            Assert.Contains(true, days);
            Assert.Contains(false, days);
            var file = Json(save.CaptureCurrentState());
            for (int i = 0; i < 3; i++)
            {
                save.ApplySaveFile(Json(file));
                CollectionAssert.AreEqual(days, Days(SeaSaveBridge.Of(save)), "loading rolled the days again");
                // Another game on the same machine has days of its own.
                var other = Host<SaveSystem>("AnotherWorld" + i);
                CollectionAssert.AreNotEqual(days, Days(SeaSaveBridge.Of(other)));
                other.ApplySaveFile(Json(file));
                CollectionAssert.AreEqual(days, Days(SeaSaveBridge.Of(other)), "the same save, another run of the game");
            }
        }

        [Test]
        public void ASaveFromBeforeTheSea_Loads_AndHasTheSameDaysEveryTime()
        {
            const string old = "{\"saveDataVersion\":1,\"currentDay\":14,\"totalGameDaysElapsed\":13,\"savedAtUnixSeconds\":1766700000,\"gold\":250}";
            Assert.IsFalse(old.Contains("longBlue"));
            save.ApplySaveFile(JsonUtility.FromJson<GameSaveFile>(old));
            var log = SeaSaveBridge.Of(save);
            Assert.AreEqual(SeaLog.Current, log.version);
            Assert.IsFalse(log.aboard);
            Assert.IsFalse(log.metWake);
            Assert.Zero(log.trips);
            var days = Days(log);
            save.ApplySaveFile(JsonUtility.FromJson<GameSaveFile>(old));
            CollectionAssert.AreEqual(days, Days(SeaSaveBridge.Of(save)));
            save.ApplySaveFile(JsonUtility.FromJson<GameSaveFile>(old.Replace("1766700000", "1766786400")));
            CollectionAssert.AreNotEqual(days, Days(SeaSaveBridge.Of(save)), "every old save would get the same days");
            // Once it has been saved again it keeps what it got.
            var again = Json(save.CaptureCurrentState());
            days = Days(SeaSaveBridge.Of(save));
            again.savedAtUnixSeconds = 1;
            save.ApplySaveFile(again);
            CollectionAssert.AreEqual(days, Days(SeaSaveBridge.Of(save)));
        }

        // ---- the fare ---------------------------------------------------------------------------------------------------------------

        private static (SeaLog log, int day) OnADayItComes()
        {
            var log = SeaLog.Start(4711);
            return (log, Enumerable.Range(SeaRules.FirstDay, 100).First(log.Comes));
        }

        [Test]
        public void TheFare_IsTakenOnceForEveryBoarding_WayBackIncluded()
        {
            var ledger = Host<LedgerSystem>("Purse");
            ledger.SetStartingGold(250);
            ledger.Initialize();
            var (log, day) = OnADayItComes();
            bool Pay(int fare) => ledger.TryRecordExpense("Boat fare", fare);

            Assert.IsTrue(log.Board(day, 9, Pay));
            Assert.AreEqual(150, ledger.Gold);
            Assert.IsTrue(log.aboard);
            Assert.IsTrue(log.Board(day, 9, Pay), "somebody on board");
            Assert.AreEqual(150, ledger.Gold, "paid twice for one boarding");

            // Loading at sea asks for nothing either.
            var file = save.CaptureCurrentState();
            file.longBlue = log.Copy();
            save.ApplySaveFile(Json(file));
            Assert.IsTrue(SeaSaveBridge.Of(save).Board(day, 9, Pay));
            Assert.AreEqual(150, ledger.Gold, "loading at sea cost a fare");

            log.Land();
            Assert.AreEqual(150, ledger.Gold, "the way back cost something");
            Assert.IsTrue(log.Board(day, 15, Pay), "a second trip on the same day");
            Assert.AreEqual(50, ledger.Gold);
            Assert.AreEqual(2, log.trips);

            log.Land();
            Assert.IsFalse(log.Board(day, 16, Pay), "50 G are not a fare");
            Assert.AreEqual(50, ledger.Gold);
            Assert.IsFalse(log.aboard);
            Assert.AreEqual(2, log.trips);
        }

        [Test]
        public void Boarding_IsFromEightToSix_AndNotOnTheDayOfARaid()
        {
            var (log, day) = OnADayItComes();
            for (int hour = 0; hour < 24; hour++) Assert.AreEqual(hour is >= 8 and < 18, log.Sails(day, hour), $"{hour}:00");
            int without = Enumerable.Range(SeaRules.FirstDay, 100).First(d => !log.Comes(d));
            Assert.IsFalse(log.Sails(without, 12), "no boat today");
            log.raidDay = day;
            Assert.IsFalse(log.Board(day, 12, _ => throw new InvalidOperationException("asked for money on the day of a raid")));
            int next = Enumerable.Range(day + 1, 100).First(log.Comes);
            Assert.IsTrue(log.Sails(next, 12), "the raid is over");
        }

        // ---- at sea in a save -------------------------------------------------------------------------------------------------------

        [Test]
        public void ASaveMadeAtSea_KeepsTheBoatWhereItIs()
        {
            var log = SeaSaveBridge.Of(save);
            int day = Enumerable.Range(SeaRules.FirstDay, 100).First(log.Comes);
            Assert.IsTrue(log.Board(day, 10, _ => true));
            log.Boat = new Vector2(12.5f, -7.25f);
            log.facesLeft = log.metWake = true;
            log.sunsetDay = day;
            var file = Json(save.CaptureCurrentState());
            // The save is a copy: sailing on does not move it.
            log.Boat = Vector2.zero;
            log.Land();
            save.ApplySaveFile(file);
            var back = SeaSaveBridge.Of(save);
            Assert.IsTrue(back.aboard);
            Assert.AreEqual(new Vector2(12.5f, -7.25f), back.Boat);
            Assert.IsTrue(back.facesLeft);
            Assert.IsTrue(back.metWake);
            Assert.AreEqual(day, back.sunsetDay);
            Assert.AreEqual(1, back.trips);
        }

        // ---- the water --------------------------------------------------------------------------------------------------------------

        [TestCase(SkyKind.Sunny, 1, 0f, 1f)]
        [TestCase(SkyKind.Hot, 1, 0f, .85f)]
        [TestCase(SkyKind.ThinFog, 1, 0f, 1f)]
        [TestCase(SkyKind.ThickFog, 1, 0f, 1f)]
        [TestCase(SkyKind.Cloudy, 2, .08f, 1f)]
        [TestCase(SkyKind.Drizzle, 2, .08f, 1f)]
        [TestCase(SkyKind.Cold, 2, .08f, 1f)]
        [TestCase(SkyKind.LightSnow, 2, .08f, 1f)]
        [TestCase(SkyKind.HeavySnow, 2, .08f, 1f)]
        [TestCase(SkyKind.Rain, 3, .15f, 1f)]
        [TestCase(SkyKind.Cool, 3, .15f, 1f)]
        [TestCase(SkyKind.HeavyRain, 4, .25f, 1f)]
        [TestCase(SkyKind.Storm, 4, .25f, 1f)]
        public void TheTownsWeather_MakesTheWaves(SkyKind sky, int waves, float push, float pace)
        {
            Assert.AreEqual(waves, SeaRules.Waves(sky));
            Assert.AreEqual(push, SeaRules.Push(waves), .0001f);
            Assert.AreEqual(pace, SeaRules.Pace(sky), .0001f);
        }

        [Test]
        public void TheBoat_IsAtFullSpeedInOneAndAHalfSeconds_AndGlidesForTwo()
        {
            const float Step = 1f / 60f;
            Assert.AreEqual(5f, SeaRules.Speed);
            Vector2 way = Vector2.zero;
            float t = 0f;
            while (way.magnitude < SeaRules.Speed - .001f && t < 5f)
            {
                way = SeaRules.Sail(way, new Vector2(1f, 1f), SeaRules.Speed, Step);
                t += Step;
            }
            Assert.AreEqual(1.5f, t, .05f);
            Assert.AreEqual(way.x, way.y, .001f, "aslant is no faster and no other way");
            t = 0f;
            while (way.magnitude > .001f && t < 5f)
            {
                way = SeaRules.Sail(way, Vector2.zero, SeaRules.Speed, Step);
                t += Step;
            }
            Assert.AreEqual(2f, t, .05f);
        }

        [Test]
        public void TheWind_IsOneOfEight_AndStaysAllDay()
        {
            var seen = new HashSet<int>();
            for (int day = 1; day < 200; day++)
            {
                var wind = SeaRules.Wind(99, day);
                Assert.AreEqual(1f, wind.magnitude, .001f);
                Assert.AreEqual(wind, SeaRules.Wind(99, day));
                seen.Add(SeaRules.Eighth(wind));
            }
            Assert.AreEqual(8, seen.Count);
        }

        [Test]
        public void AGreatWave_IsTakenWithTheBow()
        {
            var fromTheNorth = Vector2.down;
            Assert.IsTrue(SeaRules.BowToWave(Vector2.up, fromTheNorth));
            Assert.IsTrue(SeaRules.BowToWave(new Vector2(1f, 1f), fromTheNorth), "aslant into it");
            Assert.IsFalse(SeaRules.BowToWave(Vector2.right, fromTheNorth), "from the side");
            Assert.IsFalse(SeaRules.BowToWave(Vector2.down, fromTheNorth), "from behind");
            Assert.IsFalse(SeaRules.BowToWave(Vector2.zero, fromTheNorth), "standing still");
        }

        [Test]
        public void TheSun_GoesDownBetweenFiveAndSeven_InAClearSky()
        {
            Assert.IsFalse(SeaRules.Sunset(SkyKind.Sunny, 16.9f));
            Assert.IsTrue(SeaRules.Sunset(SkyKind.Sunny, 17f));
            Assert.IsTrue(SeaRules.Sunset(SkyKind.Hot, 18.9f));
            Assert.IsFalse(SeaRules.Sunset(SkyKind.Sunny, 19f));
            foreach (SkyKind sky in Enum.GetValues(typeof(SkyKind)))
            {
                if (SeaRules.Clear(sky)) continue;
                Assert.IsFalse(SeaRules.Sunset(sky, 18f), sky.ToString());
                Assert.Zero(SeaRules.Gold(sky, 18f), sky.ToString());
            }
            Assert.AreEqual(1f, SeaRules.Gold(SkyKind.Sunny, 18f));
            Assert.Zero(SeaRules.Gold(SkyKind.Sunny, 12f));
            Assert.Zero(SeaRules.Gold(SkyKind.Sunny, 20f));
        }

        // ---- the map ----------------------------------------------------------------------------------------------------------------

        [Test]
        public void TheSea_Is160By96_WithEightIslandsInIt()
        {
            Assert.AreEqual(new Vector2(160f, 96f), SeaMap.Waters.size);
            var isles = SeaMap.Isles.Where(isle => !isle.IsCoast).ToArray();
            Assert.AreEqual(8, isles.Length);
            foreach (var isle in isles)
            {
                Assert.IsTrue(SeaMap.Waters.Contains(isle.Middle - isle.Half) && SeaMap.Waters.Contains(isle.Middle + isle.Half), isle.Name);
                Assert.AreEqual(1f, SeaMap.Shallows(isle.Middle, true, out _, out var at));
                Assert.AreEqual(isle.Id, at.Id);
            }
            int there = Enumerable.Range(1, 1000).Count(day => SeaRules.NoNameThere(5, day));
            Assert.That(there, Is.InRange(560, 640), "the Isle With No Name comes and goes");
        }

        [Test]
        public void TheNarrows_AreOpen_AndTheWavesOfAnIslandCarryTheBoatAway()
        {
            for (float x = SeaMap.HomeLine; x <= SeaMap.Start.x + 4f; x += .5f)
                Assert.Zero(SeaMap.Shallows(new Vector2(x, SeaMap.Start.y), true, out _, out _), $"the way home is blocked at {x}");
            Assert.IsTrue(SeaMap.InTheStrait(SeaMap.Start));
            Assert.IsFalse(SeaMap.InTheStrait(new Vector2(SeaMap.HomeLine - 2f, 19f)), "sailing past the northern coast ends the trip");
            foreach (var isle in SeaMap.Isles)
                for (int i = 0; i < 24; i++)
                {
                    var side = new Vector2(Mathf.Cos(i * Mathf.PI / 12f), Mathf.Sin(i * Mathf.PI / 12f));
                    var shore = isle.Middle + Vector2.Scale(side, isle.Half);
                    if (!SeaMap.Waters.Contains(shore)) continue;
                    Assert.AreEqual(1f, SeaMap.Shallows(shore, true, out var away, out _), .001f, $"{isle.Id} lets the boat onto the beach");
                    if (!isle.IsCoast) Assert.Greater(Vector2.Dot(away, side), 0f, $"{isle.Id} pulls the boat in");
                }
        }

        /// <summary>Owner, 2026-12-29: the boat sails through no island and through no rock.</summary>
        [Test]
        public void TheHull_NeverTouchesLand_FromWhicheverSideItComes()
        {
            // The shores are where the islands are painted: whatever grows on one stands inside its edge.
            foreach (var isle in SeaMap.Isles) Assert.IsTrue(SeaShores.All.Any(one => one.Isle == isle.Id), $"{isle.Id} has no shore");
            foreach (var tree in SeaMap.Trees())
                Assert.IsTrue(SeaShores.All.Any(one => one.Isle == tree.Isle && one.Edge.Near(tree.At, .5f)), $"{tree.Art} at {tree.At} of {tree.Isle} stands in the water");
            Assert.IsTrue(SeaShores.Touches(PearlShoal.Rock, true), "the rock she sings on can be sailed through");
            // Straight at each of them from all sides, without the waves that carry a boat off before: the land itself holds.
            foreach (var isle in SeaMap.Isles)
                for (int i = 0; i < 48; i++)
                {
                    var side = new Vector2(Mathf.Cos(i * Mathf.PI / 24f), Mathf.Sin(i * Mathf.PI / 24f));
                    Vector2 from = isle.Middle + side * 34f, at = from;
                    if (SeaShores.Touches(from, true)) continue;
                    bool met = false;
                    for (int step = 0; step < 260 && (isle.Middle - at).magnitude > 1f; step++)
                    {
                        at = SeaShores.Keep(at, at + (isle.Middle - at).normalized * .2f, true, out bool aground);
                        met |= aground;
                        Assert.IsFalse(SeaShores.Touches(at, true), $"the boat is on {isle.Id} at {at}, coming from {from}");
                    }
                    Assert.IsTrue(met, $"the boat sails into {isle.Id} from {from}");
                    Assert.Greater((isle.Middle - at).magnitude, 3f, $"the boat reaches the middle of {isle.Id} from {from}");
                }
            // Along a shore one gets on, and out at sea nothing holds anybody.
            var pine = SeaMap.Isles.First(isle => isle.Id == "pine");
            Vector2 beside = pine.Middle + new Vector2(-4f, -pine.Half.y - 1.2f);
            for (int step = 0; step < 60; step++) beside = SeaShores.Keep(beside, beside + new Vector2(.15f, .1f), true, out _);
            Assert.Greater(beside.x, pine.Middle.x + 2f, "the shore holds a boat that sails along it");
            Assert.AreEqual(new Vector2(1f, 38f), SeaShores.Keep(new Vector2(0f, 38f), new Vector2(1f, 38f), true, out bool stopped));
            Assert.IsFalse(stopped);
        }

        [Test]
        public void ABoatThatIsFoundOnLand_IsPutBackIntoTheWater()
        {
            foreach (var isle in SeaMap.Isles)
            {
                var at = SeaShores.Afloat(isle.Middle, true);
                Assert.IsTrue(!SeaShores.Touches(at, true) && SeaMap.Sailed.Contains(at), $"{isle.Id}: {at}");
                Assert.Less(Vector2.Distance(at, isle.Middle), 30f, isle.Id);
            }
            Assert.AreEqual(SeaMap.Start, SeaShores.Afloat(SeaMap.Start, true));
            for (float x = SeaMap.HomeLine - 1f; x < SeaMap.Start.x + 8f; x += .25f) Assert.IsFalse(SeaShores.Touches(new Vector2(x, SeaMap.Start.y), true), $"the way home is blocked at {x}");
            // The Isle With No Name is only in the way on the days when it is there.
            var ruin = SeaMap.Isles.First(isle => isle.Id == SeaMap.NoName).Middle;
            Assert.IsTrue(SeaShores.Touches(ruin, true));
            Assert.IsFalse(SeaShores.Touches(ruin, false));
        }

        // ---- pictures and words -----------------------------------------------------------------------------------------------------

        [Test]
        public void EveryPictureOfTheSea_IsThere()
        {
            foreach (string way in new[] { "_r", "_l" })
            {
                foreach (string part in new[] { "lb_deck", "lb_side", "lb_rig" }) Assert.IsTrue(WorldArt.Has(part + way), part + way);
                foreach (string part in new[] { "lb_sail", "lb_foam", "lb_run" }) Assert.AreEqual(4, WorldArt.Frames(part + way).Length, part + way);
            }
            foreach (string part in new[] { "lb_wheel", "lb_wake", "lb_wave" }) Assert.AreEqual(4, WorldArt.Frames(part).Length, part);
            foreach (string part in new[] { "lb_lamp", "lb_trail" }) Assert.IsTrue(WorldArt.Has(part), part);
            var far = new List<string> { "sunset_sky", "sunset_sun", "sunset_sea-0", "sunset_sea-3", "sunset_rail", "lb_ring-0", "lb_ring-3", "lb_petals0", "lb_petals2", "lb_whale-0", "lb_whale-3" };
            foreach (var isle in SeaMap.Isles) far.AddRange(new[] { "isle_" + isle.Id, "isle_" + isle.Id + "_bed" });
            foreach (string part in far) Assert.IsNotNull(SeaArt.Get(part), part);
            var trees = SeaMap.Trees();
            Assert.Greater(trees.Count, 80);
            foreach (var tree in trees)
            {
                Assert.IsTrue(SeaMap.Isles.Any(isle => isle.Id == tree.Isle), tree.Isle);
                Assert.IsTrue(WorldArt.Has(tree.Art) || SeaArt.Get(tree.Art), tree.Art);
            }
        }

        [Test]
        public void EveryWordAtSea_IsInTheOtherLanguages()
        {
            var said = new List<string>();
            foreach (var field in typeof(SeaWords).GetFields(BindingFlags.Public | BindingFlags.Static))
                switch (field.GetValue(null))
                {
                    case string one: said.Add(one); break;
                    case string[] many: said.AddRange(many); break;
                    case (string who, string words)[] talk: said.AddRange(talk.Select(line => line.words)); break;
                }
            Assert.Greater(said.Count, 40);
            var known = new HashSet<string>(Resources.LoadAll<TextAsset>(LanguageBook.Folder).SelectMany(table => LanguageBook.Cells(table.text)).Select(row => row[0]));
            // The boat's name is painted on it, and an hour is an hour everywhere.
            foreach (string line in said.Where(line => line is not (SeaWords.Boat or SeaWords.HomeLine)))
                Assert.IsTrue(known.Contains(line), $"\"{line}\" is in no table of Doc/Dev/Languages/words.");
        }
    }
}
