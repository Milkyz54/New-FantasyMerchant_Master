using System;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Environment;
using FantasyMerchant.Pawprint;
using FantasyMerchant.UI;
using FantasyMerchant.Sea;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>Pawprint Harbor: the days of its boat, the crossing, the words in the bottle, and what a save keeps of it.</summary>
    public sealed class PawprintTests
    {
        private const int Seed = 4711;

        private static PawLog Known() => new() { unlocked = true };
        private static SkyKind Clear(int day) => SkyKind.Sunny;
        private static SkyKind Fog(int day) => SkyKind.ThickFog;
        private static SeasonType Summer(int day) => SeasonType.Summer;

        private static PawLog WithTicket(int day = 5)
        {
            var log = Known();
            log.Morning(day, Seed, false, Fog, Summer);
            Assert.IsTrue(log.TakeTicket(day, 6f));
            return log;
        }

        private static PawLog Aboard(int day = 5)
        {
            var log = WithTicket(day);
            Assert.IsTrue(log.Board(day, 15f, Seed, _ => true));
            return log;
        }

        // ---- the days ---------------------------------------------------------------------------------------------------------------

        [Test]
        public void NothingComes_BeforeItsTime()
        {
            var log = new PawLog();
            for (int day = 1; day < 60; day++) log.Morning(day, Seed, false, Fog, Summer);
            Assert.AreEqual((0, 0, CrossingState.None), (log.day, log.ferryDay, log.crossing));
        }

        [Test]
        public void FogBringsTheBoat_AndThenItRestsForTwoDays()
        {
            var log = Known();
            var came = new List<int>();
            for (int day = 10; day < 20; day++)
            {
                log.Morning(day, Seed, false, Fog, Summer);
                if (log.ferryDay == day) came.Add(day);
                Assert.AreEqual(log.ferryDay == day ? CrossingState.PrintAtDoor : CrossingState.None, log.crossing);
            }
            CollectionAssert.AreEqual(new[] { 10, 13, 16, 19 }, came);
            Assert.IsFalse(log.ownMist, "there is fog enough");
        }

        [Test]
        public void AfterTwentyClearDays_ItComesWithAMistOfItsOwn()
        {
            var log = Known();
            for (int day = 1; day <= 20; day++)
            {
                log.Morning(day, Seed, false, Clear, Summer);
                Assert.AreEqual(0, log.ferryDay, "day " + day);
            }
            log.Morning(21, Seed, false, Clear, Summer);
            Assert.AreEqual((21, true, 0), (log.ferryDay, log.ownMist, log.dryDays));
        }

        [Test]
        public void TheRains_BringNoBoat_AndAreNotCounted()
        {
            var log = Known();
            SeasonType Season(int day) => day is > 10 and <= 50 ? SeasonType.Rainy : SeasonType.Winter;
            for (int day = 1; day <= 50; day++) log.Morning(day, Seed, false, day => day > 10 ? SkyKind.ThickFog : SkyKind.Cold, Season);
            Assert.AreEqual((0, 10, true), (log.ferryDay, log.dryDays, log.rained));
        }

        [Test]
        public void DaysSleptThrough_AreTheSameAsDaysAwake_AndAskingTwiceChangesNothing()
        {
            static SkyKind Sky(int day) => day % 7 == 0 ? SkyKind.ThinFog : SkyKind.Sunny;
            PawLog awake = Known(), asleep = Known();
            awake.Morning(1, Seed, false, Sky, Summer);
            asleep.Morning(1, Seed, false, Sky, Summer);
            for (int day = 2; day <= 35; day++)
            {
                awake.Morning(day, Seed, false, Sky, Summer);
                string before = JsonUtility.ToJson(awake);
                awake.Morning(day, Seed, false, Sky, Summer);
                Assert.AreEqual(before, JsonUtility.ToJson(awake), "a second look at day " + day);
            }
            asleep.Morning(35, Seed, false, Sky, Summer);
            Assert.AreEqual(JsonUtility.ToJson(awake), JsonUtility.ToJson(asleep));
            Assert.AreEqual(35, awake.ferryDay);
        }

        [Test]
        public void ARaid_KeepsTheWait_AndATicketCostsNothing()
        {
            var log = Known();
            log.dryDays = 20;
            log.Morning(9, Seed, true, Clear, Summer);
            Assert.AreEqual((0, 21, CrossingState.None), (log.ferryDay, log.dryDays, log.crossing), "a raid at six: no prints");
            log.Morning(10, Seed, false, Clear, Summer);
            Assert.AreEqual(10, log.ferryDay, "the wait was not lost");

            log.Raid(10);
            Assert.AreEqual((0, 22, 0), (log.ferryDay, log.dryDays, log.restDays), "a raid before the ticket was taken");
            log.Morning(11, Seed, false, Clear, Summer);
            Assert.IsTrue(log.TakeTicket(11, 7f));
            log.Raid(11);
            Assert.AreEqual(CrossingState.Expired, log.crossing);
            Assert.IsFalse(log.Board(11, 16f, Seed, _ => throw new InvalidOperationException("no money for a boat that does not go")));
        }

        [Test]
        public void ABrokenStamp_BringsTheBoatALittleMoreOften()
        {
            int Boats(PawEnding ending)
            {
                int all = 0;
                for (int seed = 1; seed <= 40; seed++)
                {
                    var log = Known();
                    log.ending = ending;
                    for (int day = 1; day <= 40; day++)
                    {
                        log.Morning(day, seed, false, Clear, Summer);
                        if (log.ferryDay == day) all++;
                    }
                }
                return all;
            }
            int choose = Boats(PawEnding.Choose), broken = Boats(PawEnding.Break);
            Assert.AreEqual(Boats(PawEnding.None), choose, "only the broken stamp thins the fog");
            Assert.Greater(broken, choose * 1.5f);
            Assert.Less(broken, 40 * 40 / 5);
        }

        // ---- the crossing -----------------------------------------------------------------------------------------------------------

        [Test]
        public void TheTicket_IsGoodUntilSeven()
        {
            var log = Known();
            log.Morning(5, Seed, false, Fog, Summer);
            Assert.IsFalse(log.TakeTicket(5, 5.9f));
            Assert.IsTrue(log.TakeTicket(5, 6f));
            Assert.IsFalse(log.TakeTicket(5, 6f), "there is one");
            Assert.IsFalse(log.Board(5, 14.9f, Seed, _ => true), "before three");
            log.Late(5, 18.9f);
            Assert.AreEqual(CrossingState.TicketHeld, log.crossing);
            log.Late(5, 19f);
            Assert.AreEqual(CrossingState.Expired, log.crossing);
        }

        [Test]
        public void TheFirstTripIsFree_ThenAHundredGold_AndNinetyNineKeepTheTicket()
        {
            var log = WithTicket();
            Assert.IsTrue(log.Board(5, 15f, Seed, _ => throw new InvalidOperationException("the first one is free")));
            log = WithTicket();
            log.firstRideUsed = true;
            int asked = 0;
            Assert.IsFalse(log.Board(5, 15f, Seed, fare => { asked = fare; return 99 >= fare; }));
            Assert.AreEqual((100, CrossingState.TicketHeld, false), (asked, log.crossing, log.farePaid));
            Assert.IsTrue(log.Board(5, 15f, Seed, _ => true));
            var again = log.Copy();
            Assert.AreEqual((CrossingState.Bells, true), (again.crossing, again.farePaid));
            Assert.IsFalse(again.Board(5, 15f, Seed, _ => throw new InvalidOperationException("paid twice")));
        }

        [Test]
        public void ThreeBells_AreHeardInAnyCase_AndALoadedGameHearsTheSameOne()
        {
            var log = Aboard();
            log.Answer((log.bellDirection + 1) % 3, Seed);
            var loaded = JsonUtility.FromJson<PawLog>(JsonUtility.ToJson(log)).Copy();
            Assert.AreEqual((log.bellRound, log.bellDirection, 1), (loaded.bellRound, loaded.bellDirection, loaded.wrongThisRound));
            Assert.AreEqual(BellAnswer.Wrong, loaded.Answer((loaded.bellDirection + 1) % 3, Seed));
            Assert.AreEqual(BellAnswer.OarPicks, loaded.Answer((loaded.bellDirection + 1) % 3, Seed), "the third wrong one");
            Assert.AreEqual((1, 0), (loaded.bellRound, loaded.wrongThisRound));
            Assert.AreEqual(BellAnswer.Right, loaded.Answer(loaded.bellDirection, Seed));
            Assert.AreEqual(BellAnswer.Right, loaded.Answer(loaded.bellDirection, Seed));
            Assert.IsFalse(loaded.Listening);
            Assert.IsFalse(loaded.perfectRun);
            loaded.Arrive();
            Assert.AreEqual((CrossingState.AtHarbor, 1, true), (loaded.crossing, loaded.crossingsDone, loaded.inside));
            loaded.Arrive();
            Assert.AreEqual(1, loaded.crossingsDone, "one arrives once");
            loaded.GoHome();
            Assert.AreEqual((CrossingState.Returned, false), (loaded.crossing, loaded.inside));
        }

        [Test]
        public void AfterThreeCrossings_OneMaySkip_WithoutTheGift()
        {
            var log = Aboard();
            log.Skip();
            Assert.IsTrue(log.Listening, "not on the first trip");
            log.crossingsDone = 3;
            log.Skip();
            Assert.IsFalse(log.Listening);
            Assert.AreEqual(0, PawDew.Follows(log, Seed));
        }

        [Test]
        public void TheBells_ComeFromAllThreeSides()
        {
            var heard = Enumerable.Range(0, 60).GroupBy(i => PawRules.Bell(Seed, i / 3, i % 3)).ToDictionary(side => side.Key, side => side.Count());
            CollectionAssert.AreEquivalent(new[] { 0, 1, 2 }, heard.Keys);
            Assert.Greater(heard.Values.Min(), 8);
        }

        // ---- words in a bottle ------------------------------------------------------------------------------------------------------

        [Test]
        public void EightPairs_MakeEightTruths_AndAWrongPairLosesNothing()
        {
            var log = Known();
            for (int pair = 0; pair < PawDew.Drops / 2; pair++)
            {
                int one = pair * 2 + 1, other = one + 1;
                log.dewThisVisit = 0;
                Assert.IsTrue(PawDew.Take(log, one) && PawDew.Take(log, other), "pair " + pair);
                Assert.AreEqual(-1, PawDew.Join(log, one, one));
                Assert.AreEqual(pair, PawDew.Join(log, other, one));
                Assert.IsTrue(PawDew.Known(log, pair));
                Assert.IsFalse(PawDew.Take(log, one), "a drop that has become a truth is gone");
                Assert.IsEmpty(log.dew);
            }
            Assert.AreEqual(255, log.truths);
            log = Known();
            PawDew.Take(log, 1);
            PawDew.Take(log, 4);
            Assert.AreEqual(-1, PawDew.Join(log, 1, 4));
            CollectionAssert.AreEqual(new[] { 1, 4 }, log.dew);
        }

        [Test]
        public void ThereIsAlwaysRoomForTheStory()
        {
            var log = Known();
            foreach (int drop in new[] { 9, 11, 13 }) Assert.IsTrue(PawDew.Take(log, drop));
            Assert.IsFalse(PawDew.Take(log, 15), "three for each visit");
            Assert.IsTrue(PawDew.PourBack(log, 13));
            Assert.IsTrue(PawDew.Take(log, 13), "what was poured back can be taken again");
            log.dewThisVisit = 0;
            Assert.IsTrue(PawDew.Take(log, 15));
            Assert.IsFalse(PawDew.MayTake(log, 10), "two places stay free");
            Assert.IsTrue(PawDew.Take(log, 1) && PawDew.Take(log, 2));
            Assert.AreEqual(PawRules.BottleSize, log.dew.Length);
            Assert.IsFalse(PawDew.PourBack(log, 1), "the story's drops stay");
            Assert.IsTrue(PawDew.MayTake(Known(), 9, 2));
            log = Known();
            PawDew.Take(log, 9, 2);
            Assert.IsFalse(PawDew.MayTake(log, 11, 2), "the story wants two of the three");
        }

        [Test]
        public void ThreeRightAnswers_BringADropThatIsNew()
        {
            var log = Known();
            var got = new HashSet<int>();
            for (int trip = 1; trip <= 4; trip++)
            {
                log.crossingsDone = trip;
                Assert.IsTrue(got.Add(PawDew.Follows(log, Seed)));
            }
            Assert.IsTrue(got.All(drop => drop is > PawDew.StoryDrops and <= PawDew.Drops));
            Assert.AreEqual(0, log.dewThisVisit, "it is not one of the three");
            log.crossingsDone = 5;
            Assert.AreEqual(0, PawDew.Follows(log, Seed), "no room");
        }

        // ---- trust, chapters, air ---------------------------------------------------------------------------------------------------

        [Test]
        public void TenVisits_MakeFiveKnots_WithEveryCat()
        {
            var log = Known();
            for (int visit = 1; visit <= 10; visit++)
            {
                log.crossing = CrossingState.Bells;
                log.Arrive();
                foreach (PawCat cat in Enum.GetValues(typeof(PawCat)))
                {
                    Assert.AreEqual(1, log.Chat(cat));
                    Assert.AreEqual(2, log.Chat(cat));
                    Assert.AreEqual(cat != PawCat.Thimble, log.Gift(cat, 4), cat + " and a gift");
                    Assert.IsFalse(log.Gift(cat, 4), "one for each visit");
                    if (visit == 10) Assert.AreEqual(PawRules.GiftKnot, log.Knots(cat), cat.ToString());
                }
            }
        }

        [Test]
        public void OneChapterForEachVisit_TheFirstTwoTogether()
        {
            var log = Known();
            log.crossingsDone = 1;
            Assert.IsTrue(log.ChapterReady);
            log.EndChapter();
            Assert.IsTrue(log.ChapterReady, "the ninth bell is told on the first visit as well");
            log.EndChapter();
            for (int chapter = 2; chapter < PawLog.Chapters; chapter++)
            {
                Assert.IsFalse(log.ChapterReady, "chapter " + chapter);
                log.crossingsDone++;
                Assert.IsTrue(log.ChapterReady);
                log.EndChapter();
            }
            Assert.AreEqual((5, PawLog.Chapters), (log.crossingsDone, log.chapter));
        }

        [Test]
        public void AWrongAnswer_WaitsUntilTomorrow_AndOnlyTheKeptStampCanBeGivenBack()
        {
            var log = Known();
            Assert.IsFalse(log.Solve(1, false, 8));
            Assert.IsFalse(log.Solve(1, true, 8), "the same day");
            Assert.IsTrue(log.Solve(1, true, 9));
            Assert.AreEqual((2, 1), (log.solved, log.misses[1]));
            log.End(PawEnding.Keep, 9);
            Assert.IsFalse(log.NamesBack);
            log.End(PawEnding.Choose, 12);
            log.End(PawEnding.Break, 13);
            Assert.AreEqual((PawEnding.Choose, 12), (log.ending, log.endingDay));
        }

        [TestCase(0, PawAir.Silver, 24, true, true)]
        [TestCase(1, PawAir.Plain, 20, true, true)]
        [TestCase(50, PawAir.Plain, 20, true, true)]
        [TestCase(51, PawAir.Grey, 12, false, true)]
        [TestCase(100, PawAir.Grey, 12, false, true)]
        [TestCase(101, PawAir.Soot, 0, false, false)]
        public void TheAir_DecidesWhatIsOpen(int carbon, PawAir air, int scale, bool kitchen, bool exchange)
        {
            Assert.AreEqual((air, scale, kitchen, exchange), (PawRules.Air(carbon), PawRules.Scale(air), PawRules.KitchenOpen(air), PawRules.ExchangeOpen(air)));
            foreach (float hour in new[] { 16f, 19f, 21f }) Assert.LessOrEqual(PawRules.Strays(hour, air), 12);
        }

        // ---- trade ------------------------------------------------------------------------------------------------------------------

        [Test]
        public void ANap_IsPaidOnce_AlsoWhenTheGameWasLoadedInBetween()
        {
            var sea = SeaLog.Start(Seed);
            sea.Paw.tokens = PawRules.NapPrice + 1;
            Assert.IsTrue(PawNaps.Pay(sea.Paw, 2));
            Assert.AreEqual(1, sea.Paw.tokens);
            var loaded = JsonUtility.FromJson<SeaLog>(JsonUtility.ToJson(sea.Copy())).Copy().Paw;
            Assert.IsTrue(PawNaps.Pay(loaded, 2), "the same dream again costs nothing");
            Assert.AreEqual(1, loaded.tokens);
            Assert.IsFalse(PawNaps.Pay(loaded, 3), "another one has its price");
            Assert.AreEqual(1, loaded.tokens);
        }

        [Test]
        public void NothingOfTheHarbor_IsSoldAtHome()
        {
            var all = JsonUtility.FromJson<Shelf>(Resources.Load<TextAsset>("Data/HouseFurnitureData").text).furniture;
            var ids = PawShop.Loft.Concat(PawShop.Counter).Select(one => one.Id).Concat(PawShop.Gifts).Append(PawShop.Charm).ToList();
            Assert.AreEqual(19, ids.Distinct().Count());
            foreach (string id in ids)
            {
                var thing = all.Single(one => one.id == id);
                Assert.AreEqual(PawShop.Kind, thing.category, id + " must stay out of the furniture shop at home");
            }
            // For gold in the loft it costs what the counter says; what is paid in tokens or given has no price in gold.
            foreach (var (id, price) in PawShop.Loft) Assert.AreEqual(price, all.Single(one => one.id == id).price, id);
            foreach (string id in ids.Skip(PawShop.Loft.Length)) Assert.AreEqual(0, all.Single(one => one.id == id).price, id);
        }

        [Serializable] private sealed class Shelf { public Piece[] furniture = Array.Empty<Piece>(); }
        [Serializable] private sealed class Piece { public string id = "", category = ""; public int price = 0; }

        // ---- the save ---------------------------------------------------------------------------------------------------------------

        [Test]
        public void ASave_KeepsTheHarbor_AndAnOldOneHasNone()
        {
            var sea = SeaLog.Start(Seed);
            var paw = sea.Paw;
            (paw.unlocked, paw.chapter, paw.at, paw.tokens) = (true, 3, "register", 7);
            PawDew.Take(paw, 5);
            paw.Chat(PawCat.Kettle);
            var loaded = JsonUtility.FromJson<SeaLog>(JsonUtility.ToJson(sea.Copy())).Copy();
            Assert.AreEqual(JsonUtility.ToJson(sea.Paw), JsonUtility.ToJson(loaded.Paw));
            loaded.Paw.Chat(PawCat.Kettle);
            loaded.Paw.misses[0]++;
            Assert.AreEqual((1, 0), (paw.chats[(int)PawCat.Kettle], paw.misses[0]), "a copy is a copy");

            var old = JsonUtility.FromJson<SeaLog>("{\"version\":1,\"seed\":3}").Copy().Paw;
            Assert.AreEqual((false, 0, CrossingState.None), (old.unlocked, old.chapter, old.crossing));
            Assert.AreEqual((PawLog.Cats, PawLog.Questions), (old.trust.Length, old.misses.Length));
            Assert.DoesNotThrow(() => old.Chat(PawCat.Oar));
        }

        // ---- the words --------------------------------------------------------------------------------------------------------------

        [Test]
        public void EveryWordOfTheHarbor_IsInTheOtherLanguages()
        {
            var said = new HashSet<string>(PawWords.Sentences().Concat(PawWords.Short));
            Assert.Greater(said.Count, 600);
            var rows = Resources.LoadAll<TextAsset>(LanguageBook.Folder).SelectMany(table => LanguageBook.Cells(table.text)).GroupBy(row => row[0]).ToDictionary(row => row.Key, row => row.First());
            CollectionAssert.IsEmpty(said.Where(line => !rows.ContainsKey(line)), "not in Doc/Dev/Languages/words");
            // What is narrated stays between its brackets in every language, and nobody but himself says the kitten's name before he has found it.
            foreach (string line in said)
                foreach (string cell in rows[line].Skip(1))
                {
                    if (line[0] == '[') Assert.IsTrue(cell[0] == '[' && cell[cell.Length - 1] == ']', cell);
                    Assert.AreEqual(line.Contains("Nib"), cell.Contains("Nib"), cell);
                }
        }
    }
}
