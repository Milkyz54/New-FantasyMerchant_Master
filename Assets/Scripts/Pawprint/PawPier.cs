using System.Collections;
using System.Collections.Generic;
using FantasyMerchant.Fishing;
using FantasyMerchant.Map;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Pawprint
{
    /// <summary>
    /// Counts the mornings of the boat wherever the hero is, and tells once a day that somebody has walked up out of the lake. The prints begin when
    /// Nightpaw is known and the second page of the ledger is closed; the ledger itself is only read.
    /// </summary>
    public sealed class PawDays : MonoBehaviour
    {
        private float next, away;
        private int told;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (FindFirstObjectByType<PawDays>()) return;
            var watch = new GameObject("PawDays").AddComponent<PawDays>();
            DontDestroyOnLoad(watch.gameObject);
        }

        /// <summary>Whether the story of the town has come far enough for prints on the pier.</summary>
        public static bool Ready(DebtJournal book) => book != null && book.Solved(1) && book.HasPage(2);

        private static DebtJournal Book => SeaSaveBridge.Owner ? DebtSaveBridge.Current(SeaSaveBridge.Owner) : null;

        /// <summary>Nightpaw's wagon would come this evening.</summary>
        public static bool Wagon => Book is { } book && book.Wagon.Arrives(SeaSaveBridge.Day);

        /// <summary>Whoever takes the boat lets the wagon go. It comes again on the next evening.</summary>
        public static void LetWagonGo()
        {
            if (Wagon) Book.Wagon.RaidAtClosing(SeaSaveBridge.Day);
        }

        /// <summary>Everything a day may change, once and always with the same result.</summary>
        public static void Look()
        {
            if (!SeaSaveBridge.Owner) return;
            var sea = SeaSaveBridge.Now;
            var log = sea.Paw;
            int day = SeaSaveBridge.Day;
            if (!log.unlocked)
            {
                if (!Ready(Book)) return;
                log.unlocked = true;
            }
            bool raid = SeaNow.Danger || sea.raidDay == day;
            // Today's own sky and season are what the town sees; for the days before, the ones that were.
            log.Morning(day, sea.seed, raid, now => now == day ? SeaNow.Sky : SeaForecast.On(now - 1), now => now == day ? SeaNow.Season : SeaForecast.SeasonOn(now - 1));
            if (raid) log.Raid(day);
            log.Late(day, SeaNow.Hour);
        }

        private void Update()
        {
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + 1f;
            Look();
            if (!SeaSaveBridge.Owner) return;
            var log = SeaSaveBridge.Now.Paw;
            string scene = SceneManager.GetActiveScene().name;
            // A save made over there is loaded at home: the boat has brought everybody back.
            away = log.inside && scene != PawHarbor.Scene && !SceneCurtain.Covers ? away + 1f : 0f;
            if (away > 3f) log.GoHome();
            if (log.crossing != CrossingState.PrintAtDoor || told == SeaSaveBridge.Day || SeaNow.Hour < PawRules.PrintsAt || !SeaNow.Free || SeaTalk.Shown) return;
            if (scene != CityNavContext.MainSceneName && scene != LakeNavContext.LakeSceneName) return;
            told = SeaSaveBridge.Day;
            SeaTalk.Caption("", PawWords.Prints, 5f);
        }
    }

    /// <summary>
    /// What Amberlake's pier has to do with it: wet prints in the morning, a plank that shouts, a lamp to put out, and a boat that comes out of the mist for
    /// whoever has a ticket. Without one the pier is the pier, and the fish bite as always.
    /// </summary>
    public sealed class PawPier : MonoBehaviour
    {
        /// <summary>The first plank at the land's end, the pale one behind it, the lamp on the side post, and where the boat lies.</summary>
        public static readonly Vector2 FirstPlank = new(4.7f, -5f), Pale = new(7.1f, -5f), Lamp = new(12f, -4.15f), Berth = new(12.3f, -2.9f), Ashore = new(11.4f, -5f);
        private static int back;

        private readonly List<SpriteRenderer> prints = new();
        private SpriteRenderer lamp, boat, oar, plank, mist;
        private float shows, creaked = -9f;
        private bool dark, busy, over;

        public bool Dark => dark;
        public bool Busy => busy;
        private static PawLog Log => SeaSaveBridge.Now.Paw;
        private static int Day => SeaSaveBridge.Day;

        /// <summary>The boat has just brought the hero back; <paramref name="last"/>: with the last ride of the night.</summary>
        public static void Back(bool last) => back = last ? 2 : 1;

        private void Start()
        {
            plank = PawArt.Put(transform, "PalePlank", PawArt.Get("pp_plank"), Pale, WorldArt.Path + 3);
            plank.enabled = false;
            Vector2[] steps = { new(3.7f, -7.2f), new(4.3f, -6.7f), new(4.1f, -6.1f), new(4.7f, -5.7f), new(4.5f, -5.2f), new(5.1f, -4.9f) };
            foreach (var at in steps)
            {
                var one = PawArt.Put(transform, "WetPrint", PawArt.Get("pp_wet1"), at, WorldArt.Path + 4);
                one.enabled = false;
                prints.Add(one);
            }
            lamp = PawArt.Put(transform, "Lamp", PawArt.Get("pp_lamp-0"), Lamp, WorldArt.Standing);
            WorldGlow.With(lamp, PawArt.Lamps("pp_lamp-0"));
            boat = PawArt.Stand(transform, "pp_boat", Berth, WorldArt.Standing - 1, 1.1f);
            oar = PawArt.Stand(transform, "pc_oar", Berth + new Vector2(.6f, .35f), WorldArt.Standing);
            mist = PawArt.Put(transform, "Mist", Plumhollow.PlumLights.Haze, Berth + Vector2.up * .4f, WorldArt.Standing + 2);
            mist.transform.localScale = new Vector3(11f, 3.4f, 1f);
            SeaSpot.Put(transform, "Prints", FirstPlank, PawWords.LookPrints, 1.7f, 42, () => !busy && Log.crossing == CrossingState.PrintAtDoor && SeaNow.Hour >= PawRules.PrintsAt, Take);
            SeaSpot.Put(transform, "Plank", Pale, PawWords.LookPlank, 1.2f, 41, () => !busy && Log.unlocked && Log.met != 0 | Log.crossing >= CrossingState.TicketHeld && !Fresh, Plank);
            SeaSpot.Put(transform, "PutOut", Lamp + new Vector2(0f, -.7f), PawWords.PutOut, 1.6f, 43, () => !busy && Waits, () => StartCoroutine(Come()));
            if (back == 0) return;
            over = back == 2;
            back = 0;
            StartCoroutine(Return());
        }

        // The six wet prints of this morning are still there.
        private static bool Fresh => Log.crossing == CrossingState.PrintAtDoor;

        /// <summary>The lamp hangs there for whoever has a ticket, between three and seven.</summary>
        private static bool Waits => Log.ferryDay == Day && (Log.crossing == CrossingState.TicketHeld && PawRules.Open(SeaNow.Hour) || Log.crossing == CrossingState.Bells) && !FishingLakePlaySession.IsActive;

        private void OnDestroy()
        {
            if (!PawHarbor.Live) PawArt.Forget();
        }

        private void Update()
        {
            var log = Log;
            bool today = log.ferryDay == Day, wet = today && SeaNow.Hour >= PawRules.PrintsAt && SeaNow.Hour < PawRules.BoatUntil && log.crossing is CrossingState.PrintAtDoor or CrossingState.TicketHeld;
            foreach (var one in prints) one.enabled = wet && today;
            plank.enabled = log.unlocked && (log.crossingsDone > 0 || today);
            bool hangs = busy || Waits;
            lamp.enabled = hangs;
            foreach (Transform light in lamp.transform) light.gameObject.SetActive(hangs && !dark);
            var now = PawArt.Get(dark ? "pp_lamp-1" : "pp_lamp-0");
            if (now) lamp.sprite = now;
            // Only whoever has put the light out sees what lies beside the pier.
            shows = Mathf.MoveTowards(shows, dark ? 1f : 0f, Mathf.Min(Time.unscaledDeltaTime, .05f) * .9f);
            boat.enabled = oar.enabled = mist.enabled = shows > 0f;
            boat.color = oar.color = new Color(1f, 1f, 1f, Mathf.Clamp01(shows * 1.6f - .6f));
            mist.color = new Color(.88f, .88f, 1f, .5f * Mathf.Clamp01(shows * 1.6f) * (dark ? 1f : shows));
            Creaks();
        }

        private void Creaks()
        {
            var hero = PlayerStats.Instance;
            if (!plank.enabled || Log.afterPrint || !hero || Time.time - creaked < 4f) return;
            Vector2 feet = (Vector2)hero.transform.position + WorldBodies.HeroFeet;
            if (Mathf.Abs(feet.x - Pale.x) > .45f || Mathf.Abs(feet.y - Pale.y) > .9f) return;
            creaked = Time.time;
            SoundHost.Noise("paw_creak", .6f);
        }

        // ---- the morning -------------------------------------------------------------------------------------------------------------------

        private void Take()
        {
            var log = Log;
            if (!log.TakeTicket(Day, SeaNow.Hour)) return;
            StartCoroutine(Tell());
            IEnumerator Tell()
            {
                busy = true;
                if (log.chapter == 0 && !log.Is(PawSeen.Printed))
                {
                    yield return PawTale.Stage(PawScenes.Prints);
                    yield return PawTale.Talk("c0_print");
                    log.Set(PawSeen.Printed);
                }
                SoundHost.Piece("found");
                SeaTalk.Caption("", PawWords.TicketGot, 4.6f);
                busy = false;
            }
        }

        private void Plank()
        {
            var log = Log;
            SoundHost.Noise("paw_creak", .9f);
            if (log.NamesBack && log.finalSeen)
            {
                string talk = !log.afterPrint ? "after_print" : !log.afterCloth ? "after_cloth" : null;
                if (talk == null) { SeaTalk.Caption("", PawWords.Purrs, 2f); SoundHost.Noise("paw_purr", .7f); return; }
                if (talk == "after_print") log.afterPrint = true;
                else log.afterCloth = true;
                SoundHost.Noise("paw_purr", .8f);
                PawWords.Say(null, talk);
                return;
            }
            if (log.Is(PawSeen.Plank)) return;
            log.Set(PawSeen.Plank);
            PawWords.Say(null, "c0_plank");
        }

        // ---- the boat ----------------------------------------------------------------------------------------------------------------------

        private IEnumerator Come()
        {
            var log = Log;
            busy = dark = true;
            SoundHost.Noise("paw_lamp", .8f);
            yield return PawTale.Wait(1.5f);
            SoundHost.Noise("paw_oars", .6f);
            // Whoever was on the way already, and has paid, goes on from there.
            if (log.crossing != CrossingState.Bells)
            {
                int fare = PawRules.FareFor(log);
                var purse = PearlMarket.Purse;
                bool enough = fare == 0 || purse && purse.Gold >= fare, answered = false, goes = false;
                var rows = new List<(string, string)> { (PawWords.Fare, fare == 0 ? PawWords.FirstFree : fare + " G"), (PawWords.Hours, PawWords.HoursLine) };
                PawBoard.Ask(PawWords.BoardTitle, enough ? PawWords.BoardAsk : PawWords.NoGold, rows, PawWords.GetIn, PawWords.NotToday, enough, () => goes = true, PawArt.Get("pf_oar"), () => answered = true);
                while (!answered) yield return null;
                if (goes && PawDays.Wagon)
                {
                    (answered, goes) = (false, false);
                    PawBoard.Ask(PawWords.Other, PawWords.WagonLeaves, null, PawWords.GetIn, PawWords.NotToday, true, () => goes = true, PawArt.Get("pf_oar"), () => answered = true);
                    while (!answered) yield return null;
                }
                if (goes) goes = log.Board(Day, SeaNow.Hour, SeaSaveBridge.Now.seed, gold => PearlMarket.Purse && PearlMarket.Purse.TryRecordExpense(PawWords.Harbor, gold));
                if (!goes)
                {
                    dark = false;
                    SeaTalk.Caption("", PawWords.LampAgain, 2.6f);
                    busy = false;
                    yield break;
                }
                PawDays.LetWagonGo();
                yield return PawTale.Talk(log.chapter == 0 ? "c0_board" : "board_again");
            }
            bool heard = false;
            PawBells.Play(() => heard = true);
            while (!heard) yield return null;
            log.Arrive();
            int followed = PawDew.Follows(log, SeaSaveBridge.Now.seed);
            if (followed > 0) yield return PawTale.Talk("oar_perfect");
            if (log.chapter == 0) log.EndChapter();
            PearlClock.Forward(PawRules.TravelMinutes);
            ZoneSceneTeleport.LoadSceneWithSpawn(PawHarbor.Scene, PawMap.Arrival - WorldBodies.HeroFeet);
        }

        private IEnumerator Return()
        {
            while (SceneCurtain.Covers) yield return null;
            // Oar casts off again; for a moment his boat is still there.
            (dark, shows) = (true, 1f);
            yield return PawTale.Wait(2f);
            dark = over = false;
        }
    }

    /// <summary>
    /// The shelter by the lake. In the rains a dry box stands under it, and now and then something has kept dry inside; and after the stamp is broken it is
    /// where Sal and Pepper have moved to.
    /// </summary>
    public sealed class PawShelter : MonoBehaviour
    {
        /// <summary>Between the two paths over the sand, on neither of them.</summary>
        public static readonly Vector2 At = new(-4.5f, -4f);
        private static readonly Vector2 Box = At + new Vector2(.9f, -.35f);

        private SpriteRenderer box, sal, pepper;
        private PawSand sand;
        private bool open;

        private static PawLog Log => SeaSaveBridge.Now.Paw;

        /// <summary>The box is there in the rains, for whoever has been across once and has met the little one.</summary>
        public static bool BoxOut(PawLog log, bool rains) => rains && log.crossingsDone > 0 && log.Met(PawCat.Kitten);

        public static bool TwinsHere(PawLog log, float hour) => log.ending == PawEnding.Break && log.endingDay < SeaSaveBridge.Day && hour >= 10f && hour < 18f;

        /// <summary>One throw for each morning. True when something lies in the box today; the most of a season is four.</summary>
        public static bool Throw(PawLog log, int today, int season, int seed)
        {
            if (log.boxSeason != season) (log.boxSeason, log.boxDewThisSeason) = (season, 0);
            if (log.boxDay == today) return false;
            log.boxDay = today;
            if (log.boxDewThisSeason >= PawRules.BoxEachSeason || PawRules.BoxRoll(seed, today) >= PawRules.BoxChance) return false;
            log.boxDewThisSeason++;
            return true;
        }

        private void Start()
        {
            var house = PawArt.Stand(transform, "pp_shelter", At);
            var foot = new GameObject("Foot");
            foot.transform.SetParent(transform, false);
            foot.transform.localPosition = At + new Vector2(0f, 1f);
            WorldArt.Block(foot, new Vector2(4.4f, .5f), Vector2.up * PawGround.Lift);
            box = PawArt.Put(transform, "Box", PawArt.Get("pp_cardbox-0"), Box, WorldArt.Standing);
            sal = PawArt.Stand(transform, "pc_sal", At + new Vector2(-1f, -.2f), WorldArt.Standing, 1.2f);
            pepper = PawArt.Stand(transform, "pc_pepper", At + new Vector2(.2f, -.3f), WorldArt.Standing, 1.1f);
            sand = PawSand.Put(transform, At);
            SeaSpot.Put(transform, "Box", Box, PawWords.LookBox, 1.6f, 30, () => box.enabled, Look);
            SeaSpot.Put(transform, "Twins", At + new Vector2(-.4f, -.5f), string.Format(PawWords.TalkTo, PawPeople.Name(PawPeople.Twins)), 1.8f, 31, () => sal.enabled, Twins);
            house.name = "Shelter";
        }

        private void Update()
        {
            var log = Log;
            bool rains = SeaNow.Season == Environment.SeasonType.Rainy;
            box.enabled = BoxOut(log, rains);
            sal.enabled = pepper.enabled = TwinsHere(log, SeaNow.Hour);
            if (!sal.enabled) sand.Clear();
            var now = PawArt.Get(open ? "pp_cardbox-1" : "pp_cardbox-0");
            if (now) box.sprite = now;
        }

        private void Twins()
        {
            sand.Draw();
            PawWords.Say(null, SeaRules.Foggy(SeaNow.Sky) ? "shelter_fog" : "shelter_clear", "day_sal_e");
        }

        private void Look()
        {
            var log = Log;
            open = true;
            SoundHost.Noise("paw_box", .7f);
            bool first = log.boxDay == 0, had = log.boxDay == SeaSaveBridge.Day;
            bool full = Throw(log, SeaSaveBridge.Day, 1 + (SeaSaveBridge.Day - 1) / 120, SeaSaveBridge.Now.seed);
            string what = null;
            if (full && log.letters < 4)
            {
                log.letters++;
                what = PawWords.BoxLetter;
                SoundHost.Piece("found");
            }
            else if (full && Word(log)) what = PawWords.BoxWord;
            void Rest() => SeaTalk.Caption("", what ?? (had ? PawWords.BoxShut : PawWords.BoxEmpty), 3.6f);
            if (first) PawWords.Say(Rest, "box_first");
            else Rest();
        }

        // After the last letter it is a word that has kept dry.
        private static bool Word(PawLog log)
        {
            for (int id = PawDew.StoryDrops + 1; id <= PawDew.Drops; id++) if (PawDew.Take(log, id)) return true;
            return false;
        }
    }
}
