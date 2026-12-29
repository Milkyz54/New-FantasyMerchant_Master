using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.House;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.Tools.Editor;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Pearlmere, the city on the whale's back: its story, its words, its rules, its map and what a save keeps of it.</summary>
    public sealed class PearlmereTests
    {
        private static readonly string[] Acts = { "talk", "stage", "song", "catch", "hand", "hush", "clue", "paid", "back", "ask", "choose", "to", "gate", "hall", "quake", "end", "gift", "rest" };

        private static IEnumerable<(PearlStep Step, string Act)> Everything() =>
            PearlStory.Steps.SelectMany(step => step.Do.Concat((step.Each ?? Array.Empty<string[]>()).SelectMany(part => part)).Select(act => (step, act)));

        private static PearlLog Told(int ending = 1, int day = 40) => new() { ending = ending, toldDay = day, trips = 5, at = "r5_waking" };

        [OneTimeTearDown]
        public void Close() => PearlArt.Forget();

        // ---- the story ----------------------------------------------------------------------------------------------------------------------

        [Test]
        public void EveryStep_KnowsWhatItDoes_AndEverybodyItNeedsHasAPicture()
        {
            CollectionAssert.AllItemsAreUnique(PearlStory.Steps.Select(step => step.Id));
            foreach (var (step, act) in Everything())
            {
                var part = act.Split(' ');
                CollectionAssert.Contains(Acts, part[0], step.Id);
                string value = part.Length > 1 ? part[1] : "";
                switch (part[0])
                {
                    case "talk" when value != "after": Assert.IsNotNull(PearlWords.Talk(value), $"{step.Id}: nobody knows the talk \"{value}\""); break;
                    case "stage" when value != "ending": Assert.IsNotNull(PearlScene.Of(value), $"{step.Id}: no scene \"{value}\""); break;
                    case "clue": Assert.IsTrue(Enum.IsDefined(typeof(PearlClue), value), act); break;
                    case "paid" or "back": Assert.IsTrue(Enum.IsDefined(typeof(PearlDebt), value), act); break;
                    case "ask": Assert.IsTrue(PearlStory.Questions.Any(one => one.Number == int.Parse(value)), act); break;
                }
            }
            foreach (string talk in new[] { "after_gate", "after_lull", "gate_song", "lull_song", "gift_gate", "gift_lull", "shoal", "shoal_pier", "shoal_friend", "shoal_sung", "pearl_ask", "pearl_made", "hush_late" }) Assert.IsNotNull(PearlWords.Talk(talk), talk);
            foreach (string scene in PearlScene.All.Append("down")) Assert.IsNotNull(PearlScene.Of(scene), scene);
            foreach (string who in PearlWords.Cast)
            {
                Assert.IsNotEmpty(PearlWords.Name(who), who);
                Assert.Greater(PearlWords.Voice(who), 0f, who);
                Assert.Greater(PearlArt.Frames("mer_" + who).Length, 1, who + " does not move");
                foreach (string mood in new[] { "glad", "sad" }) Assert.IsNotNull(PearlArt.Get($"mer_{who}_{mood}"), $"{who} cannot look {mood}");
            }
            for (int i = 0; i < 6; i++) Assert.Greater(PearlArt.Frames("mer_c" + i).Length, 1, "citizen " + i);
        }

        [Test]
        public void EveryTalk_IsUsed_AndEverySpeakerExists()
        {
            var used = new HashSet<string>(Everything().Select(one => one.Act.Split(' ')).Where(part => part[0] == "talk").Select(part => part[1]))
                { "after_gate", "after_lull", "gate_song", "lull_song", "gift_gate", "gift_lull", "shoal", "shoal_pier", "shoal_friend", "shoal_sung", "pearl_ask", "pearl_made", "hush_late", "idle_pip_sad", "idle_folk" };
            foreach (string who in PearlWords.Cast)
            {
                used.Add("hello_" + who);
                Assert.IsNotNull(PearlWords.Talk("idle_" + who), who + " has nothing to say on an ordinary day");
                used.Add("idle_" + who);
                used.Add("idle_" + who + "_told");
            }
            foreach (var (id, lines) in PearlWords.Talks)
            {
                Assert.IsTrue(used.Contains(id) || id.StartsWith("look_", StringComparison.Ordinal), $"The talk \"{id}\" is never heard.");
                Assert.IsNotEmpty(lines, id);
                foreach (var line in lines.SelectMany(line => line.Answers == null ? new List<PearlLine> { line } : line.Answers.SelectMany(answer => answer.Then).ToList()))
                {
                    if (line.Words[0] == '[' && line.Words != "[20:59]") Assert.IsEmpty(line.Who, line.Words);
                    if (line.Who is "" or PearlWords.You or "folk") continue;
                    CollectionAssert.Contains(PearlWords.Cast, line.Who, $"{id}: {line.Words}");
                    CollectionAssert.Contains(new[] { "", "glad", "sad" }, line.Mood, $"{id}: {line.Words}");
                }
                // A question that is asked again needs one answer that ends it.
                foreach (var line in lines.Where(line => line.Answers != null))
                {
                    Assert.Greater(line.Answers.Count, 1, id);
                    Assert.IsTrue(line.Answers.Any(answer => !answer.Again), id + " never ends");
                }
            }
            // Nobody says what must not be known yet: whose voice the second part of the song was.
            foreach (string words in PearlWords.Sentences()) Assert.IsFalse(words.IndexOf("grandfather", StringComparison.OrdinalIgnoreCase) >= 0, words);
        }

        [Test]
        public void NerissaOnThePier_AndNerissaAtTheRocks_AreOnePerson()
        {
            var host = new GameObject("Save");
            try
            {
                var page = DebtSaveBridge.Current(host.AddComponent<SaveSystem>()).Third;
                void Points(int points) => JsonUtility.FromJsonOverwrite("{\"affinity\":" + points + "}", page);
                var log = new PearlLog();
                Assert.AreEqual("shoal", PearlFriend.FirstTalk, "a stranger");
                Assert.IsFalse(PearlFriend.Introduce(log), "nobody knows her name before the first meeting");
                Assert.AreEqual(0, page.Points);

                Points(1);
                Assert.AreEqual("shoal_pier", PearlFriend.FirstTalk, "she has had a shell on the pier, but has not told her name");
                Points(PearlFriend.NameAt);
                Assert.AreEqual("shoal_friend", PearlFriend.FirstTalk, "her name is known from the pier");

                log.at = PearlStory.Pearl;
                Points(1);
                Assert.IsTrue(PearlFriend.Introduce(log), "her points in The Forgotten Debt are kept under another name now");
                Assert.AreEqual(PearlFriend.NameAt, page.Points, "whoever heard her name at sea knows it on the pier");
                Points(9);
                Assert.IsFalse(PearlFriend.Introduce(log));
                Assert.AreEqual(9, page.Points, "nothing is taken away");

                JsonUtility.FromJsonOverwrite("{\"waterDay\":20}", page);
                foreach (var (day, hour, there) in new[] { (20, 18.9f, false), (20, 19f, true), (20, 22.9f, true), (20, 23f, false), (21, 20f, false) })
                    Assert.AreEqual(there, PearlFriend.OnThePier(day, hour), $"day {day}, {hour}");
            }
            finally
            {
                Object.DestroyImmediate(host);
            }

            // All three first talks lead to the same question, and only the greeting differs.
            var talks = new[] { "shoal", "shoal_pier", "shoal_friend" }.Select(id => PearlWords.Talk(id).Select(line => line.Words ?? "?").ToArray()).ToArray();
            foreach (var talk in talks.Skip(1))
            {
                Assert.AreEqual(talks[0].Length, talk.Length);
                Assert.That(talk.Except(talks[0]).Count(), Is.InRange(1, 2));
                Assert.AreEqual(talks[0][^1], talk[^1]);
            }

            // One look: the pictures of The Forgotten Debt are the ones of Doc/Dev/PixelArt/lakesinger.py.
            foreach (string id in new[] { "debtSinger0", "debtSinger1", "debtSinger2", "thirdLake" }) Assert.AreEqual("LakeSinger", WorldArt.Get(id).texture.name, id + " is the old picture");
            Assert.IsNotEmpty(WorldArt.Lamps("debtSinger0"), "the shell in her hand gives no light");
        }

        [Test]
        public void TheStory_GoesFromTheFirstSongToTheLastQuestion_OneRoundADay()
        {
            var log = new PearlLog();
            Assert.AreEqual(PearlStory.Listen, PearlStory.Now(log).Id, "a new game begins with a song at sea");
            Assert.IsFalse(PearlStory.GateOpen(log));
            int day = 30, rests = 0;
            var seen = new List<string>();
            for (int i = 0; i < 99 && PearlStory.Now(log).Id != "r5_waking"; i++)
            {
                var step = PearlStory.Now(log);
                seen.Add(step.Id);
                Assert.IsNotEmpty(step.Goal, step.Id);
                if (step.Rest)
                {
                    log.restDay = day;
                    Assert.IsFalse(PearlStory.Wake(log, day), "the next round waits for another day");
                    Assert.IsTrue(PearlStory.Wake(log, ++day));
                    rests++;
                }
                else PearlStory.Next(log);
                Assert.IsTrue(PearlStory.Past(log, step.Id), step.Id);
            }
            Assert.AreEqual(4, rests, "five evenings");
            Assert.AreEqual(PearlStory.Steps.Length - 1, seen.Count);
            Assert.IsTrue(PearlStory.GateOpen(log));
            Assert.IsFalse(PearlStory.Wake(log, 99), "the last evening has no rest before its end");
            log.ending = 2;
            Assert.IsNull(PearlStory.Now(log));
            Assert.IsTrue(PearlStory.Past(log, "r5_waking"));
            // The rounds come in their order, and each of the first four ends with a rest.
            for (int i = 1; i < PearlStory.Steps.Length; i++) Assert.GreaterOrEqual(PearlStory.Steps[i].Round, PearlStory.Steps[i - 1].Round);
            for (int round = 1; round <= 4; round++) Assert.IsTrue(PearlStory.Steps.Last(step => step.Round == round).Rest, "round " + round);
            foreach (var step in PearlStory.Steps.Where(step => step.Rest)) Assert.AreEqual("rest", PearlStory.Steps[PearlStory.Index(step.Id) - 1].Do.Last(), step.Id + ": the day of the rest must be written down before");
        }

        [Test]
        public void BothQuestions_HaveOneAnswer_AndItsCluesWereFoundBefore()
        {
            Assert.AreEqual(2, PearlStory.Questions.Length);
            foreach (var question in PearlStory.Questions)
            {
                int right = 0;
                foreach (string name in question.Names)
                    foreach (PearlClue one in Enum.GetValues(typeof(PearlClue)))
                        foreach (PearlClue other in Enum.GetValues(typeof(PearlClue)))
                            if (one < other && question.Fits(name, one, other)) right++;
                Assert.AreEqual(1, right, question.Words);
                Assert.IsTrue(question.Fits(question.Right, question.Second, question.First), "the order of the clues does not matter");
                CollectionAssert.Contains(question.Names, question.Right);
                int asked = Array.FindIndex(PearlStory.Steps, step => step.Do.Contains("ask " + question.Number));
                var found = new HashSet<PearlClue> { PearlClue.Receipt };      // from Mermaid Shoal
                foreach (var (_, act) in Everything().Where(one => PearlStory.Index(one.Step.Id) <= asked && one.Act.StartsWith("clue ", StringComparison.Ordinal))) found.Add((PearlClue)Enum.Parse(typeof(PearlClue), act.Substring(5)));
                CollectionAssert.Contains(found, question.First, question.Words);
                CollectionAssert.Contains(found, question.Second, question.Words);
                foreach (string name in question.Names) Assert.IsNotNull(name == PearlWords.You ? WorldArt.Get("hero-0") : PearlArt.Get("mer_" + name), name);
            }
        }

        [Test]
        public void WhatThePageTook_ComesBack_OneByOne()
        {
            var log = new PearlLog();
            foreach (PearlDebt what in Enum.GetValues(typeof(PearlDebt)))
            {
                Assert.IsFalse(log.Missing(what));
                log.Take(what);
                Assert.IsTrue(log.Missing(what));
            }
            Assert.AreEqual("idle_pip_sad", PearlTale.Idle("pip", log), "Pip has no laugh to tell of");
            log.BuyBack(PearlDebt.Laughter);
            Assert.IsFalse(log.Missing(PearlDebt.Laughter));
            Assert.IsTrue(log.Missing(PearlDebt.Blue));
            Assert.AreEqual("idle_pip", PearlTale.Idle("pip", log));
            log.ending = 1;
            Assert.AreEqual("idle_pip_told", PearlTale.Idle("pip", log));
            Assert.AreEqual("idle_galen", PearlTale.Idle("galen", log), "who has nothing new says the old thing");
            // Everything the story takes, it gives back before the end.
            var took = Everything().Where(one => one.Act.StartsWith("paid ", StringComparison.Ordinal) || one.Act.StartsWith("hush ", StringComparison.Ordinal)).Select(one => one.Act.Split(' ')[1]).Select(what => (PearlDebt)Enum.Parse(typeof(PearlDebt), what));
            var gave = Everything().Where(one => one.Act.StartsWith("back ", StringComparison.Ordinal)).Select(one => (PearlDebt)Enum.Parse(typeof(PearlDebt), one.Act.Split(' ')[1]));
            CollectionAssert.AreEquivalent(took, gave);
            var debts = PearlStory.Of("r4_debts");
            for (int i = 0; i < debts.Who.Length; i++) CollectionAssert.Contains(debts.Each[i], "back " + (PearlDebt)i, "who is asked third must give back the third debt");
        }

        // ---- the rules ------------------------------------------------------------------------------------------------------------------------

        [Test]
        public void TheStair_TakesPeopleDownInTheEvening_ForThreeShells()
        {
            var log = new PearlLog();
            Assert.AreEqual(PearlWords.TooEarly, PearlTravel.Closed(log, 20, 14.9f, false, 0));
            Assert.IsNull(PearlTravel.Closed(log, 20, 15f, false, 0), "the first ride is free");
            Assert.IsNull(PearlTravel.Closed(log, 20, 19.9f, false, 0));
            Assert.AreEqual(PearlWords.TooLate, PearlTravel.Closed(log, 20, 20f, false, 9));
            Assert.AreEqual(PearlWords.Raid, PearlTravel.Closed(log, 20, 17f, true, 9), "nobody leaves a town that is attacked");
            log.trips = 1;
            Assert.AreEqual(PearlWords.NoShells, PearlTravel.Closed(log, 21, 17f, false, 2));
            Assert.IsNull(PearlTravel.Closed(log, 21, 17f, false, 3));
            var told = Told();
            for (int day = 40; day < 80; day++)
            {
                bool open = day > 40 && (day - 40) % 7 == 0;
                Assert.AreEqual(open, PearlRules.Tide(told, day), "day " + day);
                string shut = PearlTravel.Closed(told, day, 17f, false, 9);
                if (open) Assert.IsNull(shut);
                else StringAssert.Contains(PearlRules.NextTide(told, day).ToString(CultureInfo.InvariantCulture), shut);
            }
            // One goes back to the boat only when one came with it and it is still out.
            var sea = new SeaLog { aboard = true };
            sea.Pearl.byBoat = true;
            Assert.IsTrue(PearlTravel.ToBoat(sea, 20f));
            Assert.IsFalse(PearlTravel.ToBoat(sea, SeaRules.HomeHour - .5f), "an hour later the boat would be on its way home");
            sea.aboard = false;
            Assert.IsFalse(PearlTravel.ToBoat(sea, 18f));
        }

        [Test]
        public void Ottoline_BuysTenOfAKind_AsLongAsHerPurseLasts_AndFillsItWithTheTide()
        {
            var log = new PearlLog();
            Assert.AreEqual(150, PearlRules.Pays(100));
            Assert.AreEqual(1000, PearlRules.Purse(0));
            Assert.AreEqual(2500, PearlRules.Purse(3));
            Assert.AreEqual(2500, PearlRules.Purse(9));
            for (int i = 0; i < 10; i++)
            {
                Assert.IsTrue(log.Buys("corn", 30, 14, 0), "no. " + i);
                log.Sell("corn", 30, 14);
            }
            Assert.IsFalse(log.Buys("corn", 30, 14, 0), "ten of a kind");
            Assert.IsTrue(log.Buys("tomato", 30, 14, 0));
            Assert.AreEqual(700, log.Left(14, 0));
            Assert.IsFalse(log.Buys("melon", 701, 14, 0));
            Assert.AreEqual(700, log.Left(20, 0), "the same tide");
            Assert.AreEqual(1000, log.Left(21, 0), "a new one");
            Assert.AreEqual(0, log.Sold("corn", 21));
        }

        [Test]
        public void TheWeatherAbove_IsFeltBelow()
        {
            foreach (SkyKind sky in Enum.GetValues(typeof(SkyKind)))
            {
                Assert.That(PearlRules.Light(sky), Is.InRange(.1f, 1f), sky.ToString());
                Assert.That(PearlRules.Current(sky), Is.InRange(.5f, 2.5f), sky.ToString());
                Assert.That(PearlRules.Crowd(sky, 17f), Is.InRange(2, 6), sky.ToString());
                Assert.GreaterOrEqual(PearlRules.Crowd(sky, 22f), 0, sky.ToString());
                Assert.IsNotEmpty(PearlWords.Above(sky), sky.ToString());
            }
            Assert.Greater(PearlRules.Light(SkyKind.Sunny), PearlRules.Light(SkyKind.Rain));
            Assert.Greater(PearlRules.Light(SkyKind.Rain), PearlRules.Light(SkyKind.Storm));
            Assert.Greater(PearlRules.Current(SkyKind.Storm), PearlRules.Current(SkyKind.Sunny));
            Assert.Greater(PearlRules.Crowd(SkyKind.Rain, 17f), PearlRules.Crowd(SkyKind.Storm, 17f), "rain above keeps nobody at home");
            Assert.Greater(PearlRules.Noodles(SkyKind.Rain), PearlRules.Noodles(SkyKind.Sunny), "rain feeds the kelp");
            for (int note = 0; note < 12; note++) Assert.GreaterOrEqual(PearlRules.Width(note), .15f, "a note must stay in reach");
        }

        // ---- the save --------------------------------------------------------------------------------------------------------------------------

        [Test]
        public void ASave_KeepsTheCity_AndOldSavesBeginBeforeTheFirstSong()
        {
            var sea = new SeaLog { trips = 4 };
            var log = sea.Pearl;
            (log.at, log.restDay, log.trips, log.inside, log.toldDay, log.noodleDay) = ("r3_pool", 33, 3, true, 0, 31);
            log.Meet("pip");
            log.Meet("brine");
            log.Meet("nobody");
            log.Find(PearlClue.Painting);
            log.Take(PearlDebt.Laughter);
            log.Sell("corn", 45, 33);
            sea.Fish.lastLetter = true;
            var copy = JsonUtility.FromJson<SeaLog>(JsonUtility.ToJson(sea)).Copy();
            Assert.IsTrue(copy.Fish.lastLetter, "the last letter is lost with the next start of the game");
            Assert.AreEqual("r3_pool", PearlStory.Now(copy.Pearl).Id);
            Assert.AreEqual((33, 3, true, 31), (copy.Pearl.restDay, copy.Pearl.trips, copy.Pearl.inside, copy.Pearl.noodleDay));
            Assert.IsTrue(copy.Pearl.Met("pip") && copy.Pearl.Met("brine") && !copy.Pearl.Met("lune") && !copy.Pearl.Met("nobody"));
            Assert.IsTrue(copy.Pearl.Has(PearlClue.Painting) && !copy.Pearl.Has(PearlClue.Line));
            Assert.IsTrue(copy.Pearl.Missing(PearlDebt.Laughter));
            Assert.AreEqual(1, copy.Pearl.Sold("corn", 33));
            copy.Pearl.Sell("corn", 45, 33);
            Assert.AreEqual(1, log.Sold("corn", 33), "a copy keeps its own books");
            // A save of round 7A knows the sea and nothing of the city; one from before knows neither.
            var old = JsonUtility.FromJson<SeaLog>("{\"trips\":2,\"lastDay\":14}").Copy();
            Assert.AreEqual(2, old.trips);
            Assert.AreEqual(PearlStory.Listen, PearlStory.Now(old.Pearl).Id);
            Assert.AreEqual(0, old.Pearl.trips);
            // What nobody knows any more does not stop the story.
            old.Pearl.at = "a step of an older version";
            Assert.AreEqual(PearlStory.Listen, PearlStory.Now(old.Pearl).Id);
        }

        /// <summary>Unity writes public fields and leaves everything else out: a property that keeps something by itself would forget it with the next start of the game.</summary>
        [Test]
        public void NothingInTheLogs_IsKeptWhereASaveForgetsIt()
        {
            foreach (var kind in new[] { typeof(SeaLog), typeof(SeaCatchLog), typeof(PearlLog) })
                foreach (var field in kind.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                    Assert.IsTrue(field.IsPublic && !field.IsNotSerialized, kind.Name + " forgets " + field.Name);
        }

        /// <summary>Whoever goes to a later evening by the editor's menu finds the city as the story would have left it.</summary>
        [Test]
        public void TheTryOutMenu_BeginsEveryEvening_WithWhatIsMissingByThen()
        {
            var to = typeof(SeaManualTestEditorMenu).GetMethod("To", BindingFlags.NonPublic | BindingFlags.Static);
            Assert.IsNotNull(to);
            PearlLog At(string step) => (PearlLog)to.Invoke(null, new object[] { step });
            static string Gone(PearlLog log) => string.Join(" ", Enum.GetValues(typeof(PearlDebt)).Cast<PearlDebt>().Where(log.Missing));
            var sea = SeaSaveBridge.Now;
            var kept = sea.pearl;
            try
            {
                Assert.AreEqual("", Gone(At("r1_gate")));
                Assert.AreEqual("Laughter", Gone(At("r2_market")));
                Assert.AreEqual("Laughter Blue", Gone(At("r3_door")));
                Assert.AreEqual("Laughter Blue Name", Gone(At("r4_brine")));
                var last = At("r5_waking");
                Assert.AreEqual(("", 7), (Gone(last), last.back));
                Assert.IsTrue(Enum.GetValues(typeof(PearlClue)).Cast<PearlClue>().All(last.Has), "a clue is missing in the last evening");
            }
            finally { sea.pearl = kept; }
        }

        // ---- the place -------------------------------------------------------------------------------------------------------------------------

        [Test]
        public void EverythingOnTheMap_HasItsPicture_AndStandsOnTheWhale()
        {
            foreach (var house in PearlMap.Houses)
            {
                Assert.IsNotNull(PearlArt.Get(house.Art), house.Art);
                Assert.Greater(PearlMap.Inside(house.At), 0f, house.Art);
            }
            foreach (var house in PearlMap.OldHouses) Assert.IsNotNull(WorldArt.Get(house.Art), house.Art);
            foreach (var thing in PearlMap.Things) Assert.IsNotNull(PearlArt.Get(thing.Art), thing.Art);
            foreach (string id in new[] { "h_gate", "h_gate_open", "p_air", "p_airbase", "p_pot", "i_note0", "s_manta", "s_turtle", "s_jelly0", "s_bubble0", "s_fish0" }) Assert.IsNotNull(PearlArt.Get(id), id);
            foreach (string sheet in new[] { "PixelArt/Pearl_Hall", "PixelArt/Pearl_Deep", "PixelArt/Ground_Pearl", "PixelArt/Map_Pearl" }) Assert.IsNotNull(Resources.Load<Texture2D>(sheet), sheet);
            foreach (var thing in PearlMap.Things.Where(thing => thing.Solid > 0f))
                foreach (var house in PearlMap.Houses)
                    Assert.IsFalse(Mathf.Abs(thing.At.x - house.At.x) < house.Foot.x * .5f && thing.At.y > house.At.y && thing.At.y < house.At.y + house.Foot.y, $"{thing.Art} at {thing.At} stands in {house.Art}");
        }

        [Test]
        public void EveryPlaceOfTheStory_CanBeWalkedTo_FromTheOldStreet()
        {
            var reached = Reach(PearlMap.OldStreet);
            bool Near(Vector2 at, float reach) => reached.Any(one => (one - at).sqrMagnitude < reach * reach);
            foreach (var step in PearlStory.Steps.Where(step => step.Round > 0 && !step.Hall))
            {
                if (step.At != Vector2.zero) Assert.IsTrue(Near(step.At, step.Reach * .6f), $"{step.Id}: nobody gets to {step.At}");
                foreach (string row in step.Cast)
                {
                    var part = row.Split(' ');
                    if (part.Length < 3) continue;
                    var at = new Vector2(float.Parse(part[1], CultureInfo.InvariantCulture), float.Parse(part[2], CultureInfo.InvariantCulture));
                    CollectionAssert.Contains(PearlWords.Cast, part[0], step.Id);
                    if (!PearlMap.InHall(at)) Assert.IsTrue(Near(at, 1.7f), $"{step.Id}: {part[0]} at {at} is out of reach");
                }
            }
            foreach (var (name, at) in new[] { ("the stair", PearlMap.Air), ("the old stair", PearlMap.OldAir), ("the palace", PearlMap.PalaceDoor), ("the counter", PearlMap.Shop + new Vector2(-1.4f, -.8f)), ("the noodles", PearlMap.Noodles + new Vector2(0f, -.8f)), ("the board", PearlMap.Board + new Vector2(-.6f, -.8f)), ("the pool", PearlMap.Pool + new Vector2(5.6f, -1.6f)), ("the bell", PearlMap.Bell + new Vector2(0f, -.4f)), ("the bakery", new Vector2(PearlMap.Bakery.x, -23.9f)) })
                Assert.IsTrue(Near(at, 1.6f), $"{name} at {at} is out of reach");
            foreach (var (name, at) in PearlWords.Places) Assert.IsTrue(Near(at, 7f), name);
        }

        [Test]
        public void WhoComesDown_StandsInTheOpen_AndDoesNotGoUpAgainByAccident()
        {
            var at = PearlMap.Landing;
            Assert.IsTrue(Reach(PearlMap.Square).Any(one => (one - at).sqrMagnitude < .5f), "nobody gets from there to the square");
            foreach (var house in PearlMap.Houses)
                Assert.IsFalse(Mathf.Abs(at.x - house.At.x) < house.Foot.x * .5f + 1.6f && at.y > house.At.y - .3f && at.y < house.At.y + house.Foot.y + 3.4f, "behind the roof of " + house.Art);
            Assert.Greater(Vector2.Distance(at, PearlMap.Air + new Vector2(0f, -.6f)), 2.6f, "the stair offers the way up at once");
        }

        // Steps of half a unit from here to wherever feet may go.
        private static List<Vector2> Reach(Vector2 from)
        {
            const float Step = .5f;
            var start = new Vector2Int(Mathf.RoundToInt(from.x / Step), Mathf.RoundToInt(from.y / Step));
            var seen = new HashSet<Vector2Int> { start };
            var next = new Queue<Vector2Int>(seen);
            while (next.Count > 0)
            {
                var one = next.Dequeue();
                foreach (var way in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                {
                    var to = one + way;
                    if (seen.Contains(to) || !PearlMap.Open((Vector2)to * Step)) continue;
                    seen.Add(to);
                    next.Enqueue(to);
                }
            }
            return seen.Select(one => (Vector2)one * Step).ToList();
        }

        [Test]
        public void TheSmallMap_ShowsTheWholeCity_AndItsMarksHavePictures()
        {
            Assert.IsTrue(MiniMapRules.HasMap(PearlCity.Scene));
            Assert.IsTrue(MiniMapRules.TryZone(PearlCity.Scene, out var zone));
            Assert.AreEqual(PearlMap.Painted, zone.Land);
            var picture = Resources.Load<Texture2D>(zone.Picture);
            Assert.AreEqual(MiniMapRules.DotsWide, picture.width);
            Assert.AreEqual(zone.Land.height / zone.Land.width, picture.height / (float)picture.width, .01f, "the picture has the shape of the city");
            Assert.AreEqual(FilterMode.Point, picture.filterMode);
            foreach (string mark in new[] { "map_air", "map_shell", "map_bowl", "map_star", "map_hero" }) Assert.IsTrue(WorldArt.Has(mark), mark);
            foreach (var (name, at) in PearlWords.Places) Assert.IsTrue(MiniMapRules.Shows(zone.Land, at), name);
            Assert.IsFalse(MiniMapRules.Shows(zone.Land, PearlMap.Throne), "the hall is a room of its own");
            Assert.IsTrue(PearlMap.PlayArea.Contains(PearlMap.Throne) && PearlMap.PlayArea.Contains(PearlMap.OldAir));
        }

        [Test]
        public void EveryPart_HasItsTune_AndFeetSoundLikeWhatTheyStandOn()
        {
            string Tune(string part, float hour) => SoundRules.Tune(new SoundScene { Name = PearlCity.Scene, Part = part, Hour = hour });
            var tunes = new[] { Tune(null, 16f), Tune(null, 22f), Tune("hall", 16f), Tune("old", 16f), Tune("grey", 16f) };
            CollectionAssert.AllItemsAreUnique(tunes);
            foreach (string tune in tunes) Assert.IsNotNull(Resources.Load<AudioClip>("Sound/Tunes/" + tune), tune);
            foreach (string piece in new[] { "pearl_back", "pearl_song" }) Assert.IsNotNull(Resources.Load<AudioClip>("Sound/Pieces/" + piece), piece);

            string Step(Vector2 at) => SoundSteps.Under(new SoundScene { Name = PearlCity.Scene }, 0f, at);
            foreach (var at in new[] { PearlMap.Square, PearlMap.Gate + Vector2.up * 6f, PearlMap.Gate + Vector2.down * 3f, PearlMap.OldStreet, PearlMap.Throne }) Assert.AreEqual(SoundSteps.Stone, Step(at), at.ToString());
            var sand = Enumerable.Range(-36, 72).SelectMany(x => Enumerable.Range(-12, 26).Select(y => new Vector2(x, y))).Where(at => PearlMap.Inside(at) > 0f && PearlMap.StreetAt(at) > 1f).ToArray();
            Assert.Greater(sand.Length, 200, "the city is paved from end to end");
            foreach (var at in sand) Assert.AreEqual(SoundSteps.Sand, Step(at), at.ToString());
        }

        // ---- the house ---------------------------------------------------------------------------------------------------------------------------

        [Test]
        public void TheFurniture_IsSoldOnlyDownHere_AndTheTwoPresentsNowhere()
        {
            var store = new GameObject("House").AddComponent<HouseDecorationSystem>();
            try
            {
                foreach (string id in PearlMarket.Furniture.Select(one => one.Id).Append(PearlMarket.Bell).Append(PearlMarket.Shell))
                {
                    Assert.IsTrue(store.TryGetDefinition(id, out var known), id);
                    Assert.AreEqual("pearl", known.category, id);
                    Assert.IsTrue(WorldArt.Has("furn_" + id), "no picture of " + id);
                }
                foreach (var (id, price) in PearlMarket.Furniture)
                {
                    store.TryGetDefinition(id, out var known);
                    Assert.AreEqual(price, known.price, id);
                }
                store.TryGetDefinition(PearlMarket.Bell, out var bell);
                store.TryGetDefinition(PearlMarket.Shell, out var shell);
                Assert.AreEqual((PearlWords.GiftGate, PearlWords.GiftLullaby), (bell.nameEn, shell.nameEn), "one name for one thing");
                Assert.AreEqual((0, 0), (bell.price, shell.price));

                // The shop in the town has every kind on its list but this one.
                const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
                typeof(HouseDecorationSystem).GetProperty("Instance", Any)!.SetValue(null, store);
                var panel = store.gameObject.AddComponent<DecorationShopPanel>();
                var strip = new GameObject("Strip", typeof(RectTransform)).GetComponent<RectTransform>();
                strip.SetParent(store.transform, false);
                typeof(DecorationShopPanel).GetField("categoryStrip", Any)!.SetValue(panel, strip);
                typeof(DecorationShopPanel).GetMethod("RebuildCategoryButtons", Any)!.Invoke(panel, null);
                var kinds = strip.Cast<Transform>().Select(one => one.name).ToArray();
                CollectionAssert.Contains(store.GetAllCategoryKeys(), "pearl");
                Assert.Greater(kinds.Length, 3);
                CollectionAssert.DoesNotContain(kinds, "Cat_pearl");
            }
            finally { Object.DestroyImmediate(store.gameObject); }
        }

        [Test]
        public void ABreathPearl_IsMadeOfWhatTheLakeAndTheSeaGive()
        {
            ItemDatabase.EnsureLoaded();
            foreach (var (id, count) in PearlRules.BreathPearl)
            {
                Assert.IsTrue(ItemDatabase.TryGetItem(id, out _), id);
                Assert.Greater(count, 0);
            }
            Assert.IsNotNull(SeaFish.Of(PearlRules.Oyster), "a King Pearl Oyster does it alone");
        }

        // ---- the words -----------------------------------------------------------------------------------------------------------------------------

        [Test]
        public void EveryWordOfTheCity_IsInTheOtherLanguages()
        {
            var said = new HashSet<string>(PearlWords.Sentences());
            foreach (var field in typeof(PearlWords).GetFields(BindingFlags.Public | BindingFlags.Static))
                if (field.GetValue(null) is string one) said.Add(one);
            said.UnionWith(PearlStory.Steps.Select(step => step.Goal));
            said.UnionWith(PearlWords.Cast.Append("folk").Append("noland").Select(PearlWords.Name));
            said.UnionWith(PearlWords.Places.Select(place => place.Name));
            foreach (PearlClue clue in Enum.GetValues(typeof(PearlClue))) said.Add(PearlWords.ClueName(clue));
            foreach (PearlDebt debt in Enum.GetValues(typeof(PearlDebt))) said.Add(PearlWords.DebtName(debt));
            foreach (SkyKind sky in Enum.GetValues(typeof(SkyKind))) said.Add(PearlWords.Above(sky));
            // The file of the talks, the word the talks use for the hero, the hour of midnight; "Talk to Nerissa" follows from "Talk to {0}".
            said.ExceptWith(new[] { PearlWords.File, PearlWords.You, PearlWords.HomeLine, PearlWords.AskNerissa });
            Assert.Greater(said.Count, 400);
            var rows = Resources.LoadAll<TextAsset>(LanguageBook.Folder).SelectMany(table => LanguageBook.Cells(table.text)).GroupBy(row => row[0]).ToDictionary(row => row.Key, row => row.First());
            CollectionAssert.IsEmpty(said.Where(line => !rows.ContainsKey(line)), "not in Doc/Dev/Languages/words");
            // What is narrated stays between its brackets, and what is filled in stays to be filled in.
            foreach (string line in said)
                foreach (string cell in rows[line].Skip(1))
                {
                    if (line[0] == '[') Assert.IsTrue(cell.StartsWith("[", StringComparison.Ordinal) && cell.EndsWith("]", StringComparison.Ordinal), cell);
                    foreach (Match hole in Regex.Matches(line, @"\{\d\}")) StringAssert.Contains(hole.Value, cell);
                }
        }
    }
}
