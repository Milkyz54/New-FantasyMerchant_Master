using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Map;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pawprint
{
    /// <summary>What has happened already, one bit each. The first of a personal story is followed by the other eight.</summary>
    public static class PawSeen
    {
        public const int Arrived = 0, Bells = 1, DoorOne = 2, DoorTwo = 3, Shop = 4, Asked = 5, WalkA = 6, Register = 7, Drawer = 8, Sal = 9, Pepper = 10, Thimble = 11, Same = 12, OarBook = 13, AskedAgain = 14, WalkB = 15,
            TansyTold = 16, OarWays = 17, Circle = 18, Printed = 19, Story = 20, SatDown = 29, Plank = 30;

        public static bool Is(this PawLog log, int what) => (log.seen & 1 << what) != 0;
        public static void Set(this PawLog log, int what) => log.seen |= 1 << what;
    }

    /// <summary>What the story waits for now, worked out from the log alone.</summary>
    public enum PawTask
    {
        None, Meet, Bells, Doors, Dew, Join, Bye, Shop, Smudge, WalkA, AskOne, Register, Drawer, Twins, Thimble, Same, OarBook, AskTwo, SmudgeAgain, WalkB, TansyTold, OarWays, AskThree, Circle, Dream, Choose, Later, Final,
    }

    public static class PawStory
    {
        public const int MeetFirst = 5;

        /// <summary>The two doors with the same print.</summary>
        public static readonly int[] Printed = { 8, 9 };

        /// <summary>How many of those who live there have been spoken to, besides Tansy and the little one, who come to the boat themselves.</summary>
        public static int MetOthers(PawLog log) => Enumerable.Range(0, PawLog.Cats).Count(i => (PawCat)i is not (PawCat.Tansy or PawCat.Kitten) && log.Met((PawCat)i));

        /// <summary>What a chapter asks to be known before it begins: the truth of the chapter before it, and that chapter's question.</summary>
        public static PawTask Before(PawLog log)
        {
            int pair = log.chapter - 2, question = log.chapter - 3;
            if (pair is < 0 or > 3) return PawTask.None;
            if (question >= 0 && !log.Solved(question)) return PawTask.AskOne + (question == 0 ? 0 : question == 1 ? PawTask.AskTwo - PawTask.AskOne : PawTask.AskThree - PawTask.AskOne);
            return PawDew.Known(log, pair) ? PawTask.None : Both(log, pair) ? PawTask.Join : PawTask.Dew;
        }

        private static bool Both(PawLog log, int pair) => PawDew.Holds(log, pair * 2 + 1) && PawDew.Holds(log, pair * 2 + 2);

        /// <summary>The next step. Where several are open at once, the first of them.</summary>
        public static PawTask Now(PawLog log)
        {
            if (log.chapter >= PawLog.Chapters) return log.NamesBack && !log.finalSeen ? PawTask.Final : PawTask.None;
            if (log.chapter < 1) return PawTask.None;
            // The question of a chapter can be answered as soon as its clues are there, also on the way home.
            if (Before(log) is not PawTask.None and var first) return first;
            if (!log.ChapterReady) return PawTask.None;
            switch (log.chapter)
            {
                case 1:
                    if (MetOthers(log) < MeetFirst) return PawTask.Meet;
                    if (!log.Is(PawSeen.Bells)) return PawTask.Bells;
                    if (!log.Is(PawSeen.DoorTwo)) return PawTask.Doors;
                    if (!PawDew.Known(log, 0)) return Both(log, 0) ? PawTask.Join : PawTask.Dew;
                    return PawTask.Bye;
                case 2: return !log.Is(PawSeen.Shop) ? PawTask.Shop : !log.Is(PawSeen.Asked) ? PawTask.Smudge : PawTask.WalkA;
                case 3:
                    if (!log.Is(PawSeen.Register)) return PawTask.Register;
                    if (!log.Is(PawSeen.Drawer)) return PawTask.Drawer;
                    if (!log.Is(PawSeen.Sal) || !log.Is(PawSeen.Pepper)) return PawTask.Twins;
                    return !log.Is(PawSeen.Thimble) ? PawTask.Thimble : !log.Is(PawSeen.Same) ? PawTask.Same : PawTask.OarBook;
                case 4: return !log.Is(PawSeen.AskedAgain) ? PawTask.SmudgeAgain : !log.Is(PawSeen.WalkB) ? PawTask.WalkB : !log.Is(PawSeen.TansyTold) ? PawTask.TansyTold : PawTask.OarWays;
                default: return log.at == "later" ? PawTask.Later : !log.Is(PawSeen.Circle) ? PawTask.Circle : log.dreamDone ? PawTask.Choose : PawTask.Dream;
            }
        }

        /// <summary>What is written at the upper edge of the picture.</summary>
        public static string Goal(PawLog log, float hour) => Now(log) switch
        {
            PawTask.Meet => PawWords.GoalMeet, PawTask.Bells => PawWords.GoalBells, PawTask.Doors => PawWords.GoalDoors, PawTask.Dew => PawWords.GoalDew, PawTask.Join => PawWords.GoalJoin, PawTask.Bye => PawWords.GoalBye, PawTask.Shop => PawWords.GoalShop,
            PawTask.Smudge or PawTask.WalkA or PawTask.SmudgeAgain or PawTask.WalkB => hour < 19f ? PawWords.GoalSmudgeWakes : PawWords.GoalSmudge, PawTask.AskOne => Ask(log, 0, PawWords.GoalAsk1), PawTask.AskTwo => Ask(log, 1, PawWords.GoalAsk2), PawTask.AskThree => Ask(log, 2, PawWords.GoalAsk3),
            PawTask.Register or PawTask.TansyTold => PawWords.GoalTansy, PawTask.Drawer => PawWords.GoalDrawer, PawTask.Twins => log.Is(PawSeen.Sal) ? PawWords.GoalPepper : PawWords.GoalSal, PawTask.Thimble => PawWords.GoalThimble, PawTask.Same => PawWords.GoalSame,
            PawTask.OarBook or PawTask.OarWays => PawWords.GoalOar, PawTask.Circle or PawTask.Dream or PawTask.Choose => PawWords.GoalCircle, PawTask.Later => PawWords.GoalLater, PawTask.Final => PawWords.GoalFinal, _ => log.chapter < PawLog.Chapters ? PawWords.GoalNext : null,
        };

        private static string Ask(PawLog log, int question, string words) => log.MayAnswer(question, SeaSaveBridge.Day) ? words : PawWords.GoalTomorrow;
    }

    /// <summary>Tells the story in the harbor: who says what when E is pressed, and what comes of it.</summary>
    public sealed class PawTale : MonoBehaviour
    {
        private static PawLog Log => PawHarbor.Log;
        private static PawHarbor Town => PawHarbor.Live;
        private int running;

        /// <summary>A step is on its way: between two talks, in the dark, or while somebody comes.</summary>
        public bool Busy => running > 0;

        public PawTask Task => PawStory.Now(Log);

        // ---- the beginning -----------------------------------------------------------------------------------------------------------------

        public void Begin()
        {
            var log = Log;
            foreach (int door in PawStory.Printed)
            {
                int which = door;
                Vector2 at = PawMap.Houses[which].At;
                if (log.chapter < 5 || log.ending == PawEnding.Keep) PawArt.Put(transform, "PrintOnTheDoor", PawArt.Get("pp_ink"), at + new Vector2(0f, 1.05f), WorldArt.Standing + 1);
                SeaSpot.Put(transform, "Print" + which, at + new Vector2(0f, -.5f), PawWords.LookDoor, 1.4f, 20, () => !Town.Telling && WantsDoor(which), () => Door(which), .7f);
            }
            SeaSpot.Put(transform, "NinthBell", PawMap.NinthBell + new Vector2(0f, -.6f), PawWords.Listen, 1.9f, 20, () => !Town.Telling, Ninth, .6f);
            SeaSpot.Put(transform, "TallyKnock", PawMap.Tally + new Vector2(0f, .5f), PawWords.Knock, 1.3f, 13, () => !Town.Telling && !TallyOpen, () => Knock(PawWords.TallyShut), .6f);
            Run(Arrive());
        }

        private IEnumerator Arrive()
        {
            while (SceneCurtain.Covers) yield return null;
            var log = Log;
            if (!log.Is(PawSeen.Arrived)) yield return Stage(PawScenes.Sight);
            yield return Wait(.5f);
            if (!log.Is(PawSeen.Arrived))
            {
                yield return Talk("c1_tansy");
                log.Set(PawSeen.Arrived);
                log.Meet(PawCat.Tansy);
                log.Meet(PawCat.Kitten);
                Town.Cast();
            }
            else if (log.rained && log.Met(PawCat.Kitten) && log.crossingsDone > 1 && !log.NamesBack)
            {
                log.rained = false;
                yield return Talk("after_rain");
            }
            else log.rained = false;
            if (log.finalSeen) Charm();
            Town.Hud.Tell(PawStory.Goal(log, SeaNow.Hour));
        }

        public void Leave() => Town.Drops.Clear();

        // ---- where the story wants somebody ------------------------------------------------------------------------------------------------

        private static readonly Vector2[] Ring = Enumerable.Range(0, 10).Select(i =>
        {
            // A ring round Tansy that is open towards whoever comes up the street.
            float turn = Mathf.PI * (-.28f + 1.56f * i / 9f);
            return new Vector2(Mathf.Cos(turn) * 2.7f, Mathf.Sin(turn) * 1.7f);
        }).ToArray();

        private static readonly string[] Lying = { PawPeople.Oar, PawPeople.Pepper, PawPeople.Sal, PawPeople.Thimble, PawPeople.Purl, PawPeople.Biscuit, PawPeople.Kettle, PawPeople.Smudge };

        public static readonly Vector2 Heart = PawMap.Square + new Vector2(5.8f, -1.2f);

        /// <summary>The place the story needs one of them at, or null when they are about as usual.</summary>
        public PawPlace? Place(string who)
        {
            var log = Log;
            if (!log.Is(PawSeen.Arrived))
                return who switch { PawPeople.Tansy => At(PawMap.Arrival + new Vector2(2.1f, 1.1f)), PawPeople.Kitten => At(PawMap.Arrival + new Vector2(1f, 1.7f)), _ => null };
            if (PawStory.Now(log) is PawTask.Circle or PawTask.Dream or PawTask.Choose or PawTask.Later)
            {
                if (who == PawPeople.Tansy) return At(Heart, PawPose.Sit);
                if (log.at == "later") return null;
                if (who == PawPeople.Kitten) return At(Heart + new Vector2(-1.3f, -1.5f), PawPose.Sit);
                int at = Array.IndexOf(Lying, who);
                return at < 0 ? null : At(Heart + Ring[at + 1], who == PawPeople.Thimble ? PawPose.Sleep : PawPose.Sit);
            }
            if (who == PawPeople.Tansy && Town.Inside) return At(PawRooms.Keeper);
            int part = PawPeople.PartOf(SeaNow.Hour);
            switch (who)
            {
                case PawPeople.Smudge when part == 2 && PawStory.Now(log) is PawTask.Smudge or PawTask.WalkA or PawTask.SmudgeAgain or PawTask.WalkB && part > 0:
                    return PawPeople.Place(PawPeople.Smudge, 1);
                case PawPeople.Tansy when PawStory.Now(log) is PawTask.Register or PawTask.Drawer or PawTask.TansyTold:
                    return PawPeople.Place(PawPeople.Tansy, 0);
                case PawPeople.Kitten when PawStory.Now(log) is PawTask.Same or PawTask.Final:
                    return PawPeople.Place(PawPeople.Kitten, 1);
                case PawPeople.Kitten when PawStory.Now(log) is PawTask.Shop:
                    return PawPeople.Place(PawPeople.Kitten, 0);
            }
            return null;
        }

        private static PawPlace At(Vector2 at, PawPose pose = PawPose.Stand) => new(at.x, at.y, 0f, pose);

        /// <summary>Where the star of the small map is.</summary>
        public Vector2? Goal
        {
            get
            {
                string who = Task switch
                {
                    PawTask.Bye or PawTask.Shop or PawTask.Same or PawTask.Final => PawPeople.Kitten, PawTask.Smudge or PawTask.WalkA or PawTask.SmudgeAgain or PawTask.WalkB => PawPeople.Smudge, PawTask.TansyTold or PawTask.Circle or PawTask.Dream or PawTask.Choose or PawTask.Later => PawPeople.Tansy,
                    PawTask.Twins => Log.Is(PawSeen.Sal) ? PawPeople.Pepper : PawPeople.Sal, PawTask.Thimble => PawPeople.Thimble, PawTask.OarBook or PawTask.OarWays => PawPeople.Oar, _ => null,
                };
                if (who != null) return Town.Who(who) is { } one ? one.At : PawPeople.Place(who, PawPeople.PartOf(SeaNow.Hour)).At;
                return Task switch
                {
                    PawTask.Bells => PawMap.NinthBell, PawTask.Doors => PawMap.Houses[PawStory.Printed[Log.Is(PawSeen.DoorOne) ? 1 : 0]].At, PawTask.Register or PawTask.Drawer => PawMap.Tally, _ => null,
                };
            }
        }

        // ---- places ----------------------------------------------------------------------------------------------------------------------

        public bool TallyOpen => Log.chapter > 3 || Log.chapter == 3 && Log.ChapterReady && PawStory.Before(Log) == PawTask.None;

        public bool WantsDoor(int which) => Log.chapter == 1 && Log.Is(PawSeen.Arrived) && !Log.Is(PawSeen.DoorTwo) && which != firstDoor && Array.IndexOf(PawStory.Printed, which) >= 0;

        private int firstDoor = -1;

        private void Door(int which)
        {
            if (!Log.Is(PawSeen.DoorOne))
            {
                firstDoor = which;
                Log.Set(PawSeen.DoorOne);
                Town.Hud.Sound(PawWords.OneDoor, 3.4f);
                return;
            }
            Run(Doors());
        }

        private IEnumerator Doors()
        {
            yield return Talk("c1_doors");
            Log.Set(PawSeen.DoorTwo);
            Clue(PawClue.TwinPrints);
        }

        private void Knock(string answer)
        {
            SoundHost.Noise("paw_knock", .7f);
            Town.Hud.Sound(answer);
        }

        private void Ninth()
        {
            if (Log.Is(PawSeen.Bells) || Log.chapter != 1)
            {
                Town.Built.Ring(8);
                SoundHost.Noise(Log.NamesBack ? "paw_bell_9" : "paw_creak", .8f);
                Town.Hud.Sound(Log.NamesBack ? PawWords.NinthRings : PawWords.Creak);
                return;
            }
            Run(Bells());
        }

        /// <summary>Where Biscuit comes to: beside the ninth bell and still on the boards.</summary>
        public static readonly Vector2 AtTheNinth = PawMap.NinthBell + new Vector2(1.1f, -.45f);

        private IEnumerator Bells()
        {
            yield return Stage(PawScenes.Bells);
            var biscuit = Town.Who(PawPeople.Biscuit);
            if (biscuit)
            {
                biscuit.Live(AtTheNinth, 0f, true);
                for (float t = 0f; t < 3f && biscuit.Moves; t += Time.deltaTime) yield return null;
                biscuit.Look(Hero.x);
            }
            yield return Talk("c1_bells");
            Log.Set(PawSeen.Bells);
            Log.Meet(PawCat.Biscuit);
            Town.Drops.Say(PawPeople.Biscuit);
            yield return Wait(2f);
            Town.Cast();
        }

        /// <summary>The table in the Tally House.</summary>
        public void Read()
        {
            var log = Log;
            if (Task == PawTask.Register) Run(Register());
            else Town.Hud.Sound(log.NamesBack ? PawWords.RegisterNames : PawWords.RegisterAgain, 3.6f);
        }

        private IEnumerator Register()
        {
            yield return Talk("c3_tansy");
            Log.Set(PawSeen.Register);
            Clue(PawClue.ReturnColumn);
        }

        public void OpenDrawer()
        {
            if (Task == PawTask.Drawer) Run(Drawer());
            else Town.Hud.Sound(Log.Is(PawSeen.Register) || Log.chapter > 3 ? PawWords.DrawerEmpty : PawWords.DrawerShut, 3f);
        }

        private IEnumerator Drawer()
        {
            SoundHost.Noise("paw_creak", .6f, 1.3f);
            yield return Talk("c3_drawer");
            Log.Set(PawSeen.Drawer);
            Clue(PawClue.WarmHandle);
        }

        // ---- talking ----------------------------------------------------------------------------------------------------------------------

        private static Vector2 Hero => PlayerStats.Instance ? (Vector2)PlayerStats.Instance.transform.position : PawMap.Arrival;

        public void Talk(TownFolk one)
        {
            if (Busy) return;
            Run(Speak(one.Id, one));
        }

        /// <summary>The step of the story that belongs to this cat now, or null.</summary>
        private Func<IEnumerator> Step(string who) => (who, Task) switch
        {
            (PawPeople.Kitten, PawTask.Bye) => Bye, (PawPeople.Kitten, PawTask.Shop) => Shop, (PawPeople.Smudge, PawTask.Smudge or PawTask.WalkA) when Awake(who) => WalkOne, (PawPeople.Smudge, PawTask.SmudgeAgain or PawTask.WalkB) when Awake(who) => WalkTwo,
            (PawPeople.Tansy, PawTask.Register) => TansyReads, (PawPeople.Sal, PawTask.Twins) when !Log.Is(PawSeen.Sal) => Sal, (PawPeople.Pepper, PawTask.Twins) when !Log.Is(PawSeen.Pepper) => Pepper, (PawPeople.Thimble, PawTask.Thimble) => Thimble,
            (PawPeople.Kitten or PawPeople.Kettle, PawTask.Same) => Same, (PawPeople.Oar, PawTask.OarBook) => OarBook, (PawPeople.Tansy, PawTask.TansyTold) => TansyTold, (PawPeople.Oar, PawTask.OarWays) => OarWays,
            (PawPeople.Tansy, PawTask.Circle or PawTask.Dream or PawTask.Choose) => Circle, (PawPeople.Tansy, PawTask.Later) => Later, (PawPeople.Tansy, PawTask.None) when Log.ending == PawEnding.Keep => KeepAsk, (PawPeople.Kitten or PawPeople.Kettle, PawTask.Final) => Final,
            _ => null,
        };

        private static bool Awake(string who) => PawPeople.Bed(who, PawPeople.PartOf(SeaNow.Hour)) == null;

        private IEnumerator Speak(string who, TownFolk one)
        {
            var log = Log;
            var cat = PawPeople.Of(who);
            one.Look(Hero.x);
            if (Step(who) is { } step)
            {
                yield return step();
                yield break;
            }
            if (!Awake(who) && who == PawPeople.Smudge)
            {
                Town.Hud.Sound(PawWords.Asleep, 3f);
                yield break;
            }
            bool first = !log.Met(cat);
            int knots = log.Knots(cat), chat = log.Chat(cat);
            string talk;
            if (first && PawWords.Has("hello_" + Whole(who))) talk = "hello_" + Whole(who);
            else if (who == PawPeople.Kitten && !log.NamesBack && log.Is(PawSeen.Shop) && chat == 1) talk = log.ending == PawEnding.Keep ? "keep_night" : "shop_again";
            else if (knots >= PawRules.StoryKnot && !log.Is(PawSeen.Story + (int)cat))
            {
                talk = "story_" + Whole(who);
                log.Set(PawSeen.Story + (int)cat);
            }
            else if (chat == 1) talk = "day_" + Whole(who) + "_" + (log.NamesBack ? "e" : Town.Air >= PawAir.Grey ? "p" : SeaNow.Winter ? "w" : "n");
            else
            {
                int most = who == PawPeople.Biscuit ? 5 : 4;
                talk = "tease_" + Whole(who) + "_" + (1 + (chat - 2 + log.crossingsDone) % most);
            }
            yield return Talk(talk);
            if (talk == "shop_again" && PearlTalk.Chosen == 0) yield return SitDown();
            yield return Braid(cat, knots);
            Town.Drops.Say(who);
            if (PawVisit.Has(who)) PawVisit.Ask(who);
        }

        // Sal and Pepper share their lines, as they share everything but the memory.
        private static string Whole(string who) => who == PawPeople.Pepper ? PawPeople.Sal : who;

        /// <summary>The fifth knot of a braid: something for the house at home.</summary>
        public IEnumerator Braid(PawCat cat, int before)
        {
            var log = Log;
            int now = log.Knots(cat), bit = 1 << (int)cat;
            if (now > before) Town.Hud.Hold(PawWords.Knots, PawPeople.Called(PawPeople.All.First(who => PawPeople.Of(who) == cat)), new string('•', now) + new string('·', PawRules.GiftKnot - now), PawArt.Get("pp_heart"), 2.6f);
            if (now < PawRules.GiftKnot || (log.given & bit) != 0 || !PearlMarket.Give(PawShop.Gifts[(int)cat])) yield break;
            log.given |= bit;
            SoundHost.Piece("found");
            Town.Hud.Hold(PawWords.FromFriend, PawShop.NameOf(PawShop.Gifts[(int)cat]), PawWords.BoughtFor, PawShop.Picture(PawShop.Gifts[(int)cat]));
            yield return Wait(.4f);
        }

        // ---- chapter one ------------------------------------------------------------------------------------------------------------------

        private IEnumerator Bye()
        {
            yield return Talk("c1_bye");
            End();
        }

        private void End()
        {
            Log.EndChapter();
            SoundHost.Piece("found");
            Town.Cast();
        }

        // ---- chapter two ------------------------------------------------------------------------------------------------------------------

        private IEnumerator Shop()
        {
            yield return Talk("c2_shop");
            Log.Set(PawSeen.Shop);
            if (PearlTalk.Chosen == 0)
            {
                yield return Stage(PawSeat.Shop);
                yield return Talk("c2_loss");
                yield return SitDown();
            }
            Town.Cast();
        }

        /// <summary>A seat beside somebody small, and nothing else for a while. The evening does not wait for it, but it is not in a hurry either.</summary>
        private IEnumerator SitDown()
        {
            Log.Set(PawSeen.SatDown);
            Town.Body(PawPeople.Kitten)?.Feel("glad", 4f);
            SoundHost.Noise("paw_purr", .8f, 1.3f);
            yield return Wait(4f);
        }

        private IEnumerator WalkOne()
        {
            var log = Log;
            if (!log.Is(PawSeen.Asked))
            {
                yield return Talk("c2_smudge");
                log.Set(PawSeen.Asked);
                log.Meet(PawCat.Smudge);
            }
            bool whole = false;
            yield return PawWalk.Go(PawWalk.First, log.at, done => whole = done);
            if (!whole) yield break;
            log.Set(PawSeen.WalkA);
            yield return Talk("c2_end");
            Town.Drops.Say(PawPeople.Smudge);
            End();
        }

        // ---- chapter three ----------------------------------------------------------------------------------------------------------------

        private IEnumerator TansyReads()
        {
            if (Town.Inside) { yield return Register(); yield break; }
            bool there = false;
            Town.GoIn(true, () => there = true);
            while (!there) yield return null;
        }

        private IEnumerator Sal()
        {
            yield return Talk("c3_sal");
            Log.Set(PawSeen.Sal);
            Log.Meet(PawCat.Twins);
            Town.Drops.Say(PawPeople.Sal);
        }

        private IEnumerator Pepper()
        {
            yield return Talk("c3_pepper");
            Log.Set(PawSeen.Pepper);
            Log.Meet(PawCat.Twins);
            Town.Drops.Say(PawPeople.Pepper);
        }

        private IEnumerator Thimble()
        {
            yield return Talk("c3_thimble");
            Log.Set(PawSeen.Thimble);
            Log.Chat(PawCat.Thimble);
            Town.Cast();
        }

        private IEnumerator Same()
        {
            // The clue in the bowl is for whoever has put two of its words together.
            yield return Talk("c3_same");
            yield return Stage(PawSeat.Cloth);
            if (PawDew.Known(Log, 5)) yield return Talk("c3_bowl");
            Log.Set(PawSeen.Same);
            Town.Drops.Say(PawPeople.Kettle);
        }

        private IEnumerator OarBook()
        {
            yield return Talk("c3_oar");
            Log.Set(PawSeen.OarBook);
            End();
        }

        // ---- chapter four -----------------------------------------------------------------------------------------------------------------

        private IEnumerator WalkTwo()
        {
            var log = Log;
            if (!log.Is(PawSeen.AskedAgain))
            {
                yield return Talk("c4_smudge");
                log.Set(PawSeen.AskedAgain);
            }
            bool whole = false;
            yield return PawWalk.Go(PawWalk.Second, log.at, done => whole = done);
            if (!whole) yield break;
            log.Set(PawSeen.WalkB);
            log.at = "";
            Town.Cast();
        }

        private IEnumerator TansyTold()
        {
            yield return Talk("c4_tansy");
            Log.Set(PawSeen.TansyTold);
            Town.Drops.Say(PawPeople.Tansy);
        }

        private IEnumerator OarWays()
        {
            yield return Talk("c4_oar");
            Log.Set(PawSeen.OarWays);
            End();
        }

        // ---- chapter five -----------------------------------------------------------------------------------------------------------------

        private IEnumerator Circle()
        {
            var log = Log;
            if (!log.Is(PawSeen.Circle))
            {
                yield return Talk("c5_circle");
                log.Set(PawSeen.Circle);
            }
            if (!log.dreamDone)
            {
                bool answered = false, goes = false;
                PawBoard.Ask(PawWords.DreamTitle, PawWords.DreamAsk, null, PawWords.DreamEnter, PawWords.DreamNot, true, () => goes = true, PawArt.Get("pf_tansy_asleep"), () => answered = true);
                while (!answered) yield return null;
                if (!goes) yield break;
                yield return PawDream.Go();
                if (!log.dreamDone) yield break;
            }
            yield return Stage(PawScenes.Stamp);
            yield return Talk("c5_stamp");
            yield return Decide();
        }

        private IEnumerator Later()
        {
            yield return Talk("later_ask");
            if (PearlTalk.Chosen == 0) yield return Decide();
        }

        private IEnumerator KeepAsk()
        {
            Log.Chat(PawCat.Tansy);
            yield return Talk("keep_ask");
            if (PearlTalk.Chosen == 1) yield return Decide();
            else if (PawVisit.Has(PawPeople.Tansy)) PawVisit.Ask(PawPeople.Tansy);
        }

        /// <summary>Four answers of one size, each with what comes of it, and asked once more before it counts.</summary>
        private IEnumerator Decide()
        {
            var log = Log;
            int answer = -1;
            PawChoice.Ask(which => answer = which);
            while (answer < 0) yield return null;
            switch (answer)
            {
                case 0: yield return Return("end_break", PawEnding.Break); break;
                case 1: yield return Return("end_choose", PawEnding.Choose); break;
                case 2:
                    yield return Talk("end_keep");
                    log.End(PawEnding.Keep, SeaSaveBridge.Day);
                    log.at = "";
                    yield return Stage(PawSeat.Lap);
                    if (log.chapter < PawLog.Chapters) End();
                    else Town.Cast();
                    break;
                default:
                    yield return Talk("end_later");
                    if (log.ending == PawEnding.None) log.at = "later";
                    PawSeat.PutOff(log);
                    Town.Cast();
                    break;
            }
        }

        private IEnumerator Return(string talk, PawEnding ending)
        {
            yield return Talk(talk);
            SoundHost.Noise(ending == PawEnding.Break ? "paw_stamp_breaks" : "paw_stamp", .9f);
            yield return Stage(PawScenes.Names);
            Log.End(ending, SeaSaveBridge.Day);
            Log.at = "";
            if (ending == PawEnding.Choose) yield return Stage(PawSeat.Paper);
            if (Log.chapter < PawLog.Chapters) End();
            Town.Cast();
        }

        private IEnumerator Final()
        {
            var log = Log;
            yield return Talk("final");
            yield return Stage(PawSeat.Bowl);
            var lines = PawWords.Lines("final_held");
            int at = lines.FindIndex(line => line.Words == PawWords.HeroLine);
            lines.RemoveAt(at);
            lines.InsertRange(at, PawWords.Lines("final_whisper"));
            bool done = false;
            PearlTalk.Play(lines.GetRange(0, at), () => done = true, null, true);
            while (!done) yield return null;
            done = false;
            SoundHost.Noise("seat_boil", .9f);
            PearlTalk.Play(lines.GetRange(at, lines.Count - at), () => done = true, null, true);
            while (!done) yield return null;
            (log.nibNamed, log.finalSeen) = (true, true);
            Town.Body(PawPeople.Kitten)?.Feel("glad", 4f);
            Charm();
            Town.Rename();
            Town.Cast();
        }

        /// <summary>The present of the last evening. If the house could not take it then, it comes on the next visit.</summary>
        private void Charm()
        {
            if (Log.charmGiven || !PearlMarket.Give(PawShop.Charm)) return;
            Log.charmGiven = true;
            SoundHost.Piece("found");
            Town.Hud.Hold(PawWords.FromFriend, PawShop.NameOf(PawShop.Charm), PawWords.BoughtFor, PawShop.Picture(PawShop.Charm), 6f);
        }

        // ---- how it is told ---------------------------------------------------------------------------------------------------------------

        public void Clue(PawClue what)
        {
            Log.Find(what);
            Town.Hud.Clue(what);
        }

        public static IEnumerator Talk(params string[] names)
        {
            bool done = false;
            PawWords.Say(() => done = true, names);
            while (!done) yield return null;
        }

        public static IEnumerator Stage(string scene)
        {
            bool done = false;
            PearlStage.Show(scene, () => done = true);
            while (!done) yield return null;
        }

        /// <summary>Seconds that also pass while the clock stands still.</summary>
        public static IEnumerator Wait(float seconds)
        {
            for (float t = 0f; t < seconds; t += Mathf.Min(Time.unscaledDeltaTime, .1f)) yield return null;
        }

        /// <summary>One step at a time; the keys are its own until it is over.</summary>
        public void Run(IEnumerator step) => StartCoroutine(Whole(step));

        private IEnumerator Whole(IEnumerator step)
        {
            running++;
            yield return step;
            running--;
        }

        private float looked;

        private void Update()
        {
            if ((looked -= Time.unscaledDeltaTime) > 0f || Busy) return;
            looked = .4f;
            var log = Log;
            if (!log.Is(PawSeen.Arrived)) { Town.Hud.Tell(null); return; }
            var now = Task;
            int done = now == PawTask.Meet ? PawStory.MetOthers(log) : 0;
            Town.Hud.Tell(PawStory.Goal(log, SeaNow.Hour), done, now == PawTask.Meet ? PawStory.MeetFirst : 0);
        }
    }
}
