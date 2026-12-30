using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using FantasyMerchant.Core;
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
    /// <summary>The Long Blue, round 7C: Samut and Ink, the Overdue Fleet, Tully's news, who looks over the rail, and the scenes that are told.</summary>
    public sealed class LongBlueTalesTests
    {
        private readonly List<GameObject> hosts = new();

        [TearDown]
        public void Cleanup()
        {
            foreach (var host in hosts) if (host) Object.DestroyImmediate(host);
            hosts.Clear();
            SeaArt.Forget();
        }

        private T Host<T>(string name) where T : Component
        {
            var host = new GameObject(name);
            hosts.Add(host);
            return host.AddComponent<T>();
        }

        private static GameSaveFile Json(GameSaveFile file) => JsonUtility.FromJson<GameSaveFile>(JsonUtility.ToJson(file));

        /// <summary>Every day on which the boat comes, of many games.</summary>
        private static IEnumerable<(int seed, int day)> BoatDays()
        {
            for (int seed = -300; seed < 300; seed++)
                for (int day = SeaRules.FirstDay; day < 112; day++)
                    if (SeaRules.Comes(seed * 7919, day)) yield return (seed * 7919, day);
        }

        // ---- the days ---------------------------------------------------------------------------------------------------------------

        [Test]
        public void InkComesOnOneBoatDayInFive_AndTheFleetOnOneInFour_NeverOnTheFirstTrip()
        {
            int days = 0, ink = 0, fleet = 0, theirs = 0;
            foreach (var (seed, day) in BoatDays())
            {
                days++;
                if (SeaRules.InkComes(seed, day)) ink++;
                if (SeaFleetRules.Comes(seed, day, 2, false)) fleet++;
                if (SeaFleetRules.Comes(seed, day, 2, true)) theirs++;
                Assert.IsFalse(SeaFleetRules.Comes(seed, day, 1, false) || SeaFleetRules.Comes(seed, day, 1, true), "the fleet comes on the first trip of a game");
                Assert.That(SeaRules.InkAfter(seed, day), Is.InRange(34f, 94f));
                Assert.That(SeaFleetRules.After(seed, day), Is.InRange(75f, 194f));
            }
            Assert.Greater(days, 30000);
            Assert.AreEqual(.20f, ink / (float)days, .01f);
            Assert.AreEqual(.25f, fleet / (float)days, .01f);
            Assert.AreEqual(.60f, theirs / (float)days, .01f);
            for (int day = 0; day < SeaRules.FirstDay; day++) Assert.IsFalse(SeaRules.InkComes(7919, day), "Ink comes without a boat");
        }

        [Test]
        public void WhoComesToday_IsTheSame_HoweverOftenTheSaveIsLoaded()
        {
            var save = Host<SaveSystem>("Save");
            bool[] Days(SeaLog log) => Enumerable.Range(1, 160).SelectMany(day => new[]
            {
                SeaRules.InkComes(log.seed, day), SeaFleetRules.Comes(log.seed, day, 3, false), SeaNews.Story(log.seed, day) > 4, SeaNews.Fish(log, day) != null, SeaGuests.Comes(log, day, 0) == "lune",
            }).ToArray();
            var log = SeaSaveBridge.Of(save);
            log.trips = 3;
            log.Pearl.trips = 1;
            var days = Days(log);
            var file = Json(save.CaptureCurrentState());
            for (int i = 0; i < 3; i++)
            {
                save.ApplySaveFile(Json(file));
                CollectionAssert.AreEqual(days, Days(SeaSaveBridge.Of(save)), "loading rolled the days again");
            }
        }

        // ---- what a save keeps ------------------------------------------------------------------------------------------------------

        [Test]
        public void ASave_KeepsWhatWasMet_AndAFavourInTheMiddleOfIt()
        {
            var save = Host<SaveSystem>("Save");
            var log = SeaSaveBridge.Of(save);
            Assert.IsTrue(log.Board(Enumerable.Range(12, 200).First(log.Comes), 9, _ => true));
            log.Bless(20);
            log.Spend(12.5f);
            (log.favourOwed, log.inkMet, log.inkShells) = (true, true, true);
            (log.fleetDay, log.fleetCaught, log.fleetMet, log.homeDue, log.homeKnown) = (19, 3, true, true, true);
            (log.tullyMet, log.newsHeard, log.storyDay, log.newsDay, log.newsSold) = (true, 18, 17, 16, 4);
            (log.boatSeen, log.stormSeen, log.sealSaid, log.guestDay) = (true, true, true, 15);

            var file = Json(save.CaptureCurrentState());
            log.Land();
            log.newsSold = 0;
            save.ApplySaveFile(file);
            var back = SeaSaveBridge.Of(save);
            Assert.AreNotSame(log, back);
            Assert.IsTrue(back.aboard);
            Assert.AreEqual((37.5f, 12.5f, true, 20), (back.favour, back.favourSpent, back.favourOwed, back.inkDay));
            Assert.AreEqual((true, true), (back.inkMet, back.inkShells));
            Assert.AreEqual((19, 3, true, true, true), (back.fleetDay, back.fleetCaught, back.fleetMet, back.homeDue, back.homeKnown));
            Assert.AreEqual((true, 18, 17, 16, 4), (back.tullyMet, back.newsHeard, back.storyDay, back.newsDay, back.newsSold));
            Assert.AreEqual((true, true, true, 15), (back.boatSeen, back.stormSeen, back.sealSaid, back.guestDay));

            // Ink's hour is for this trip: on the beach it is over.
            back.Land();
            Assert.AreEqual((0f, 0f, false), (back.favour, back.favourSpent, back.favourOwed));
            Assert.AreEqual(20, back.inkDay, "he comes twice on one day");
        }

        [Test]
        public void ASaveOfTheRoundBefore_Loads_AndNobodyHasBeenMetInIt()
        {
            var save = Host<SaveSystem>("Save");
            var log = SeaSaveBridge.Of(save);
            log.trips = 6;
            log.metWake = true;
            log.Pearl.trips = 2;
            Assert.IsTrue(log.Fish.Write(SeaFish.All[4], 30, 14, out _));
            string text = JsonUtility.ToJson(save.CaptureCurrentState());
            // What round 7C added is not in such a file.
            string[] added =
            {
                "inkDay", "inkMet", "inkShells", "favour", "favourSpent", "favourOwed", "fleetDay", "fleetCaught", "fleetMet", "homeDue", "homeKnown",
                "tullyMet", "newsHeard", "storyDay", "newsDay", "newsSold", "boatSeen", "stormSeen", "sealSaid", "guestDay",
            };
            foreach (string field in added)
            {
                Assert.IsNotNull(typeof(SeaLog).GetField(field), field);
                string without = Regex.Replace(text, "\"" + field + "\":[^,{}]*,?", "");
                Assert.AreNotEqual(text, without, field + " is not saved");
                text = without;
            }
            text = text.Replace(",}", "}");

            save.ApplySaveFile(JsonUtility.FromJson<GameSaveFile>(text));
            var back = SeaSaveBridge.Of(save);
            Assert.AreEqual((log.seed, 6, true, 2, 1), (back.seed, back.trips, back.metWake, back.Pearl.trips, back.Fish.Known));
            foreach (string field in added) Assert.AreEqual(Activator.CreateInstance(typeof(SeaLog).GetField(field)!.FieldType), typeof(SeaLog).GetField(field)!.GetValue(back), field);
        }

        // ---- Ink's Favour -----------------------------------------------------------------------------------------------------------

        /// <summary>One favour from the first cast to the last: the seconds from cast to bite, those at the bar, and how often the bar is hit.</summary>
        private static bool Lucky(System.Random dice, float least, float most, float bar, float skill)
        {
            float Roll() => (float)dice.NextDouble();
            var water = new SeaWater { Sky = SkyKind.Sunny, Hour = 11f, Season = SeasonType.Summer, Carbon = 20 };
            var log = SeaLog.Start(3);
            log.Bless(20);
            while (true)
            {
                log.Spend(Mathf.Lerp(least, most, Roll()));
                var fish = SeaFishRules.Pick(water, 0f, Roll, log.Beg());
                log.Spend(bar);
                bool special = fish.Tier == SeaTier.Special;
                // Whom Ink sends stays until it is landed. Any other has to be hit at once.
                if (special) return true;
                if (Roll() > skill) log.Spend(bar);
                if (log.favour <= 0f) return false;
            }
        }

        [Test]
        public void InksFavour_BringsASpecialFishSevenTimesInTen_ToTheQuickAndToTheSlow()
        {
            var dice = new System.Random(20261229);
            foreach (var (least, most, bar, skill) in new[] { (3f, 7f, 1.5f, .9f), (4f, 9f, 2.5f, .6f), (8f, 16f, 3f, .5f), (2f, 3f, .8f, 1f) })
            {
                int lucky = 0;
                const int Favours = 6000;
                for (int i = 0; i < Favours; i++) if (Lucky(dice, least, most, bar, skill)) lucky++;
                Assert.AreEqual(SeaFavour.Promise, lucky / (float)Favours, .035f, $"a bite after {least} to {most} seconds");
            }
            Assert.AreEqual(50f, SeaFavour.Whole, "one hour of the game");
            Assert.AreEqual(.70f, SeaFavour.Chance(SeaFavour.Whole), .0001f);
            Assert.AreEqual(3, SeaFavour.Shells);
        }

        [Test]
        public void TheFavoursClock_CountsAnHourOfTheGame_AndRunsOnlyWhenItIsAsked()
        {
            Assert.AreEqual("1:00", SeaFavour.Clock(50f));
            Assert.AreEqual("0:30", SeaFavour.Clock(25f));
            Assert.AreEqual("0:01", SeaFavour.Clock(.1f));
            Assert.AreEqual("0:00", SeaFavour.Clock(0f));

            var log = SeaLog.Start(3);
            Assert.AreEqual(0f, log.Beg(), "without a favour nothing is promised");
            log.Bless(20);
            float once = 0f;
            for (int i = 0; i < 10; i++) once = Mathf.Max(once, log.Beg());
            Assert.AreEqual(0f, once, "asking again and again brings fish without fishing");
            log.Spend(10f);
            Assert.AreEqual(SeaFavour.Chance(10f), log.Beg(), .0001f);
            Assert.AreEqual(0f, log.Beg(), .0001f, "the same seconds count twice");
            log.Spend(36f);
            Assert.AreEqual(4f, log.favour, .001f);
            Assert.AreEqual(SeaFavour.Chance(40f), log.Beg(), .0001f, "the last seconds count at once: there may be no other bite");
            log.Spend(9f);
            Assert.AreEqual(0f, log.favour);
            Assert.AreEqual(0f, log.Beg(), .0001f, "and not once more afterwards");

            log.Bless(21);
            log.favourOwed = true;
            Assert.AreEqual(1f, log.Beg(), "the fish that he sent is gone after a miss");
        }

        // ---- the fleet --------------------------------------------------------------------------------------------------------------

        /// <summary>One hunt: how many of its five balls hit a boat whose helmsman sees a ring so many seconds after it is there, and then turns out of it. A negative number never looks.</summary>
        private static int Hits(System.Random dice, float sees)
        {
            float Roll() => (float)dice.NextDouble();
            const float Step = 1f / 60f;
            float a = Roll() * Mathf.PI * 2f;
            Vector2 course = new(Mathf.Cos(a), Mathf.Sin(a)), way = course * SeaRules.Speed, at = Vector2.zero;
            int hits = 0;
            for (int shot = 0; shot < SeaFleetRules.Shots.Length; shot++)
            {
                var ring = SeaFleetRules.Aim(at, way, shot, Roll);
                if (shot == 0) Assert.IsFalse(SeaFleetRules.Hits(ring, at + way * SeaFleetRules.RingSeconds), "the first one is a warning");
                var wish = course;
                for (float t = 0f; t < SeaFleetRules.RingSeconds; t += Step)
                {
                    if (sees >= 0f && t >= sees && wish == course) wish = ring.y - at.y - SeaFleetRules.Waterline.y > way.y * .4f ? Vector2.down : Vector2.up;
                    way = SeaRules.Sail(way, wish, SeaRules.Speed, Step, SeaFleetRules.Ramp);
                    at += way * Step;
                }
                if (shot > 0 && SeaFleetRules.Hits(ring, at)) hits++;
                for (float t = 0f; t < 2f; t += Step) at += (way = SeaRules.Sail(way, course, SeaRules.Speed, Step, SeaFleetRules.Ramp)) * Step;
            }
            return hits;
        }

        [Test]
        public void AHandOnTheWheel_GetsAwayFromTheFleet_AndSailingStraightOnDoesNot()
        {
            float Unhurt(float sees)
            {
                var dice = new System.Random(7);
                int safe = 0;
                for (int i = 0; i < 800; i++) if (Hits(dice, sees) == 0) safe++;
                return safe / 800f;
            }
            Assert.Greater(Unhurt(.3f), .95f, "whoever is awake is hit all the same");
            Assert.Greater(Unhurt(.5f), .75f, "half a second is not enough");
            Assert.Less(Unhurt(-1f), .15f, "nobody has to do anything");
            Assert.AreEqual(5, SeaFleetRules.Shots.Length);
            Assert.Less(SeaFleetRules.Shots[^1] + SeaFleetRules.RingSeconds, SeaFleetRules.Hunt, "a ball is still in the air when they turn away");
        }

        [Test]
        public void TheFleetsBalls_ComeOneByOne_AlsoWhenAnIslandLayBetween()
        {
            foreach (float cleared in new[] { 0f, 6f, 13f, 17.5f })
            {
                var sent = new List<float>();
                float last = -SeaFleetRules.Reload;
                for (float t = 0f; t < SeaFleetRules.Hunt; t += 1f / 60f)
                {
                    if (!SeaFleetRules.Due(sent.Count, t, last) || t < cleared) continue;
                    sent.Add(last = t);
                }
                for (int i = 1; i < sent.Count; i++) Assert.That(sent[i] - sent[i - 1], Is.GreaterThan(SeaFleetRules.RingSeconds * 1.9f), $"two rings at once after {cleared} seconds behind an island");
                if (cleared > 0f) Assert.That(sent.Count, Is.InRange(1, SeaFleetRules.Shots.Length));
                else for (int i = 0; i < SeaFleetRules.Shots.Length; i++) Assert.AreEqual(SeaFleetRules.Shots[i], sent[i], .02f, "in open water each has its own time");
            }
        }

        [Test]
        public void TheFleetMayNotFollow_IntoTheLight_OrIntoTheNarrows()
        {
            var rock = SeaMap.Isles[0];
            Assert.AreEqual("lantern", rock.Id);
            Assert.IsTrue(SeaFleetRules.Safe(rock.Middle + Vector2.down * (rock.Half.y + 4f)), "in the light");
            Assert.IsTrue(SeaFleetRules.Safe(SeaMap.Start) && SeaFleetRules.Safe(SeaMap.Narrows), "in the strait, where every voyage begins");
            Assert.IsFalse(SeaFleetRules.Safe(SeaMap.RedMargin), "their own waters");
            Assert.IsTrue(SeaFleetRules.TheirWaters(SeaMap.RedMargin));
            Assert.IsFalse(SeaFleetRules.TheirWaters(rock.Middle));
            // The arrow leads to the nearer one, and whoever follows it gets there.
            for (float x = SeaMap.Sailed.xMin + 2f; x < SeaMap.Sailed.xMax; x += 9f)
                for (float y = SeaMap.Sailed.yMin + 2f; y < SeaMap.Sailed.yMax; y += 9f)
                {
                    var boat = new Vector2(x, y);
                    var (light, _) = SeaFleetRules.Refuge(boat);
                    Assert.AreEqual(SeaFleetRules.ToLight(boat) < SeaFleetRules.ToNarrows(boat), light);
                    for (int i = 0; i < 400 && !SeaFleetRules.Safe(boat); i++) boat += SeaFleetRules.Refuge(boat).way * .5f;
                    Assert.IsTrue(SeaFleetRules.Safe(boat), $"from {x}, {y}");
                }

            // The glints on the water lie where the rule has its edge: a step in is safe, a step out is not.
            var border = SeaFleetRules.Border().ToArray();
            Assert.That(border.Length, Is.InRange(50, 90));
            foreach (var at in border)
            {
                bool narrows = at.x < -50f;
                var inwards = narrows ? Vector2.left : (rock.Middle + Vector2.Max(-rock.Half, Vector2.Min(rock.Half, at - rock.Middle)) - at).normalized;
                Assert.IsTrue(SeaFleetRules.Safe(at + inwards * .1f) && !SeaFleetRules.Safe(at - inwards * .1f), $"a glint in the wrong place, {at}");
            }
        }

        // ---- Tully ------------------------------------------------------------------------------------------------------------------

        [Test]
        public void Tully_TellsTenStoriesInTenDays_AndTheNextTenInAnotherOrder()
        {
            for (int seed = 1; seed < 40; seed++)
            {
                int[] Round(int n) => Enumerable.Range(n * SeaNews.Stories, SeaNews.Stories).Select(day => SeaNews.Story(seed * 104729, day)).ToArray();
                for (int n = 1; n < 6; n++) CollectionAssert.AreEquivalent(Enumerable.Range(0, SeaNews.Stories), Round(n), "a story is missing, or told twice");
                CollectionAssert.AreNotEqual(Round(1).Concat(Round(2)).ToArray(), Round(3).Concat(Round(4)).ToArray());
            }
            for (int i = 0; i < SeaNews.Stories; i++) Assert.IsTrue(SeaPeople.Talks.ContainsKey("tully_" + i), "story " + i);
        }

        [Test]
        public void TullysNews_IsAboutAFishThatBites_AndMakesFiveOfThemATenthDearer()
        {
            var kinds = new HashSet<SeaFish>();
            for (int seed = 1; seed < 60; seed++)
                for (int day = 12; day < 40; day++)
                    foreach (var sky in new[] { SkyKind.Sunny, SkyKind.HeavyRain, SkyKind.Storm })
                    {
                        var fish = SeaNews.Fish(seed, day, sky, SeasonType.Summer);
                        kinds.Add(fish);
                        Assert.LessOrEqual((int)fish.Tier, (int)SeaTier.Uncommon, fish.Name);
                        Assert.IsTrue(Enumerable.Range(SeaRules.BoardFrom, SeaRules.HomeHour - SeaRules.BoardFrom).Any(hour => fish.Awake(new SeaWater { Sky = sky, Season = SeasonType.Summer, Hour = hour })), $"{fish.Name} does not bite in {sky}");
                    }
            Assert.Greater(kinds.Count, 5);

            var log = SeaLog.Start(11);
            int with = Enumerable.Range(12, 200).First(log.Comes), without = Enumerable.Range(12, 200).First(day => !log.Comes(day));
            Assert.IsNull(SeaNews.Fish(log, without), "news on a day without a boat");
            var one = SeaNews.Fish(log, with);
            StringAssert.Contains(one.Name, SeaNews.Words(log, with));
            for (int i = 0; i < SeaNews.AtMost; i++)
            {
                Assert.AreEqual(SeaNews.More(one.Price), SeaNews.Price(one, log, with), "number " + (i + 1));
                SeaNews.Sold(log, with);
            }
            Assert.AreEqual(one.Price, SeaNews.Price(one, log, with), "the sixth costs what it always does");
            Assert.AreEqual(SeaNews.AtMost, SeaNews.Left(log, with + 1), "every day has five of its own");
            foreach (var other in SeaFish.All.Where(fish => fish != one)) Assert.AreEqual(other.Price, SeaNews.Price(other, log, with), other.Name);
            foreach (var fish in SeaFish.All.Where(fish => fish.Price > 0)) Assert.That(SeaNews.More(fish.Price) / (float)fish.Price, Is.InRange(1.05f, 1.15f), fish.Name);
            Assert.IsTrue(SeaTully.ThereOn(12, 7f) && SeaTully.ThereOn(30, 19.9f));
            Assert.IsFalse(SeaTully.ThereOn(11, 12f) || SeaTully.ThereOn(12, 6.9f) || SeaTully.ThereOn(12, 20f));
        }

        // ---- the town and the water -------------------------------------------------------------------------------------------------

        [Test]
        public void OnlyCleanWater_BringsSomebodyUp_OnceOnATrip()
        {
            var log = SeaLog.Start(5);
            log.trips = 1;
            Assert.IsNull(SeaGuests.Comes(log, 20, 0), "on the first trip nobody comes");
            log.trips = 2;
            Assert.AreEqual("lune", SeaGuests.Comes(log, 20, 0));
            Assert.AreEqual("lune", SeaGuests.Comes(log, 20, 100));
            Assert.IsNull(SeaGuests.Comes(log, 20, 101), "in the water of a town in Crisis");
            log.sealSaid = true;
            Assert.IsNull(SeaGuests.Comes(log, 20, 0), "the captain explains it twice");
            log.Pearl.trips = 1;
            var friends = Enumerable.Range(12, 200).Select(day => SeaGuests.Comes(log, day, 0)).Distinct().ToArray();
            Assert.AreEqual(7, friends.Length, "somebody never comes");
            foreach (string who in friends) CollectionAssert.Contains(PearlWords.Cast, who);
            Assert.Greater(SeaWords.Guests.Length, 3);
            log.guestDay = 20;
            Assert.IsNull(SeaGuests.Comes(log, 20, 0), "twice on one day");

            Assert.AreEqual(Color.white, SeaRules.Murk(0));
            Assert.AreEqual(Color.white, SeaRules.Murk(50));
            Assert.Less(SeaRules.Murk(100).b, SeaRules.Murk(50).b);
            Assert.Less(SeaRules.Murk(101).b, SeaRules.Murk(100).b);
        }

        // ---- the talks and the scenes -----------------------------------------------------------------------------------------------

        private static string[] Numbered(string name, int count) => Enumerable.Range(0, count).Select(i => name + i).ToArray();

        [Test]
        public void EveryTalkAtSea_IsHeardSomewhere_AndWhoeverSpeaksHasAFace()
        {
            var heard = new[] { "ink_first", "ink_sneeze", "ink_deal", "ink_deal_again", "fleet_caught", "tully_first", "tully_enough", "seal", "gull" }
                .Concat(Numbered("ink_again_", 3)).Concat(Numbered("ink_talk_", 5)).Concat(Numbered("fleet_caught_", 4)).Concat(Numbered("tully_", SeaNews.Stories)).ToArray();
            CollectionAssert.AreEquivalent(heard, SeaPeople.Talks.Keys);
            foreach (var (id, lines) in SeaPeople.Talks)
            {
                Assert.IsNotEmpty(lines, id);
                foreach (var line in lines)
                {
                    Assert.IsNull(line.Answers, id);
                    if (line.Who is "" or PearlWords.You) continue;
                    CollectionAssert.Contains(SeaPeople.Cast.Append("lune"), line.Who, $"{id}: {line.Words}");      // Lune is one of Pearlmere's
                    CollectionAssert.Contains(new[] { "", "glad", "calm" }, line.Mood, $"{id}: {line.Words}");
                }
            }
            foreach (string who in SeaPeople.Cast)
            {
                Assert.IsNotEmpty(PearlWords.Name(who), who);
                Assert.That(PearlWords.Voice(who), Is.InRange(.5f, 1.6f), who);
                foreach (string mood in new[] { "", "glad", "calm" }) Assert.IsTrue(SeaPeople.Face(who, mood), $"{who} {mood}");
            }
            // What the wall, the lighthouse and the stories hint at is never said: only that somebody else was on board once.
            foreach (string words in SeaPeople.Sentences().Concat(SeaWords.Logbook)) Assert.IsFalse(words.IndexOf("grandfather", StringComparison.OrdinalIgnoreCase) >= 0 || words.Contains("Isolde"), words);
        }

        [Test]
        public void EverySentenceOfTheTalksAndTheScenes_IsInTheOtherLanguages()
        {
            var said = new HashSet<string>(SeaPeople.Sentences());
            said.UnionWith(SeaPeople.Cast.Select(SeaPeople.Name));
            Assert.Greater(said.Count, 70);
            var rows = Resources.LoadAll<TextAsset>(LanguageBook.Folder).SelectMany(table => LanguageBook.Cells(table.text)).GroupBy(row => row[0]).ToDictionary(row => row.Key, row => row.First());
            CollectionAssert.IsEmpty(said.Where(line => !rows.ContainsKey(line)), "not in Doc/Dev/Languages/words");
            foreach (string line in said.Where(line => line[0] == '['))
                foreach (string cell in rows[line].Skip(1)) Assert.IsTrue(cell.StartsWith("[", StringComparison.Ordinal) && cell.EndsWith("]", StringComparison.Ordinal), cell);
        }

        [Test]
        public void EveryScene_HasItsPictures_ItsTimeToRead_AndItsSounds()
        {
            var known = Resources.Load<TextAsset>("Data/Sounds").text.Split('\n').Select(row => row.Split(',')[0]).ToHashSet();
            var asked = Regex.Matches(File.ReadAllText("Assets/Scripts/Sea/SeaTales.cs"), "(?:Noise|Piece)\\([^\"\\n]*\"([a-z_0-9]+)\"").Select(one => one.Groups[1].Value).Append("tale_again").ToArray();
            Assert.Greater(asked.Length, 15);
            foreach (string id in asked) Assert.IsTrue(known.Contains(id), $"there is no sound \"{id}\"");
            foreach (string id in SeaTales.All)
            {
                var scene = PearlScene.Of(id);
                Assert.IsNotNull(scene, id);
                Assert.AreEqual(id, scene.Id);
                Assert.That(scene.Seconds, Is.InRange(1.5f, 12f), id);
                CollectionAssert.DoesNotContain(PearlScene.All, id);
            }
            Assert.LessOrEqual(PearlScene.Of(SeaTales.Again).Seconds, 2.5f, "from the second time on it is short");
            foreach (string sheet in new[] { "LongBlueFolk", "LongBlueBeach", "LongBlueFleet", "LongBlueTales" }) Assert.IsNotNull(Resources.Load<Texture2D>("PixelArt/" + sheet), sheet);
            foreach (string id in new[] { "sam", "sam_glad", "sam_calm", "margo", "ditto", "carry", "lf_ring-0", "lf_ball-0", "lf_shade", "lf_puff-0", "lf_spout-0", "lf_bill-0", "st_glint" }) Assert.IsTrue(SeaArt.Get(id), id);
            foreach (string id in new[] { "tully-0", "tully_glad", "tully_calm", "lb_book", "lb_glass", "lb_favour", "map_ink", "map_pirate", "map_light" }) Assert.IsTrue(WorldArt.Has(id), id);
            foreach (string part in new[] { "big_back", "big_sail", "big_front", "big_foam", "small_back", "small_sail", "small_front1", "small_front2", "small_foam" })
                foreach (string way in new[] { "_l", "_r" }) Assert.IsNotEmpty(SeaArt.Frames("lf_" + part + way), part + way);
        }
    }
}
