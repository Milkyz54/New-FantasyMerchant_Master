using System;
using System.Globalization;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>Plays the story of Pearlmere (<see cref="PearlStory"/>) in the city: who stands where, what has to be done next, and what happens then.</summary>
    public sealed class PearlTale : MonoBehaviour
    {
        private PearlCity city;
        private int chosen;
        private string known;
        private float idle;

        /// <summary>Something of the story is being played: nothing else can be begun.</summary>
        public bool Busy { get; private set; }
        public PearlLog Log => SeaSaveBridge.Now.Pearl;
        public PearlStep Now => PearlStory.Now(Log);

        public static PearlTale Build(PearlCity city)
        {
            var tale = city.gameObject.AddComponent<PearlTale>();
            tale.city = city;
            return tale;
        }

        /// <summary>One evening's round begins when the hero comes down on a later day.</summary>
        public void Begin()
        {
            var log = Log;
            // Whoever stands in the city has been brought there, whatever a scene opened by itself says.
            if (!log.Told && PearlStory.Index(Now.Id) < PearlStory.Index("r1_gate")) log.at = "r1_gate";
            PearlStory.Wake(log, SeaSaveBridge.Day);
            Cast();
        }

        private void Update()
        {
            if (Busy || !SeaNow.Free) return;
            if (known != Mark) Cast();      // another save was loaded over this one
            if (Log.Told && !Log.given) Owed();
            var step = Now;
            Tell(step);
            if (step == null || step.Rest) return;
            if (step.Who.Length > 0)
            {
                // Whoever has met enough of them on the way here has done it already. There may be nobody left who could finish it.
                if (step.Need > 1 && Count(step) >= step.Need) Done(step);
                return;
            }
            var hero = PlayerStats.Instance;
            if (!hero || Vector2.Distance(hero.transform.position, step.At) > step.Reach) { idle = 0f; return; }
            if ((idle += Time.deltaTime) < .15f) return;
            idle = 0f;
            Play(step.Do, () => Done(step));
        }

        private string Mark => Log.Told ? "told" + Log.ending : Now.Id;

        /// <summary>Everybody to their places for this step.</summary>
        public void Cast()
        {
            known = Mark;
            city.Cast(Now);
            Tell(Now);
        }

        // ---- what is to be done -----------------------------------------------------------------------------------------------------

        /// <summary>Whether this one of several has had their part in the step.</summary>
        public bool Did(PearlStep step, string who)
        {
            int i = Array.IndexOf(step.Who, who);
            return i >= 0 && (step.Each != null ? (Log.back & 1 << i) != 0 : step.Need > 1 && Log.Met(who));
        }

        private int Count(PearlStep step)
        {
            int n = 0;
            foreach (string who in step.Who) if (Did(step, who)) n++;
            return n;
        }

        private void Tell(PearlStep step)
        {
            foreach (var one in city.Everybody)
                if (one.Spot) one.Spot.Wanted = step != null && Array.IndexOf(step.Who, one.Id) >= 0 && !Did(step, one.Id);
            if (!city.Hud) return;
            city.Hud.Tell(step?.Goal, step == null || step.Need < 2 ? 0 : Count(step), step?.Need ?? 0);
            city.Hud.Point(Target(step));
        }

        /// <summary>Where the light over the goal stands. From the wrong side of the palace door it stands over the door.</summary>
        public Vector2? Target(PearlStep step)
        {
            var hero = PlayerStats.Instance;
            if (step == null || !hero) return null;
            bool inside = PearlMap.InHall(hero.transform.position);
            if (step.Rest) return inside ? PearlMap.ThroneDoor + Vector2.up * 2.6f : city.WayUp(hero.transform.position) + Vector2.up * 4f;
            Vector2? best = null;
            float near = float.MaxValue;
            if (step.Who.Length == 0) best = step.At + Vector2.up * 2.4f;
            else
                foreach (string who in step.Who)
                {
                    if (Did(step, who) || city.Who(who) is not { } one) continue;
                    float far = Vector2.Distance(one.At, hero.transform.position);
                    if (far >= near) continue;
                    (near, best) = (far, one.At + Vector2.up * 2.9f);
                }
            if (best is not { } spot) return null;
            if (PearlMap.InHall(spot) == inside) return spot;
            return inside ? PearlMap.ThroneDoor + Vector2.up * 2.6f : PearlMap.PalaceDoor + Vector2.up * 3.4f;
        }

        // ---- who is talked to ---------------------------------------------------------------------------------------------------------

        /// <summary>E on somebody. The story first, then who they are, then whatever they say every day.</summary>
        public void Talk(TownFolk one)
        {
            if (Busy) return;
            string who = one.Id;
            var step = Now;
            int i = step == null ? -1 : Array.IndexOf(step.Who, who);
            if (i >= 0 && !Did(step, who))
            {
                if (step.Need < 2) Play(step.Do, () => Done(step));
                else if (step.Each != null) Play(step.Each[i], () => Part(step));
                else Busy = PearlTalk.Play("hello_" + who, () => { Busy = false; Log.Meet(who); Part(step); });
                return;
            }
            if (!Log.Met(who) && PearlWords.Talk("hello_" + who) != null)
            {
                PearlTalk.Play("hello_" + who, () => Log.Meet(who));
                return;
            }
            if (who == "maelis" && PearlMap.InHall(one.At) && Kingly(Log))          // on the evenings she comes out to the square there are no steps to sit on
            {
                PearlCard.Ask(PearlWords.KingName, PearlWords.KingQuote, new[] { (PearlWords.Fare, PearlWords.FareKing) }, PearlWords.GiveKing, PearlWords.NotNow, true, () =>
                {
                    if (!PearlMarket.TryGiveKing(Log)) return;
                    SoundHost.Piece("found");
                    PearlTalk.Play("king", city.Enthrone);
                }, PearlArt.Get("s_king"));
                return;
            }
            if (PearlWords.Index(who) < 0)
            {
                var folk = PearlWords.Talk("idle_folk");
                int n = (TownFolk.StableHash(who) + SeaSaveBridge.Day + city.Chats++) % folk.Count;
                PearlTalk.Play(folk.GetRange(n, 1), null, one.Art);
                return;
            }
            PearlTalk.Play(Idle(who, Log), null);
        }

        /// <summary>The Queen has been met in her hall, there is no king in it yet, and the hero carries one.</summary>
        public static bool Kingly(PearlLog log) => !log.king && PearlStory.Past(log, "r3_queen") && PearlMarket.Count(PearlRules.Oyster) > 0;

        /// <summary>The talk for every day: another one when the story is told, and none at all while the laughter is gone.</summary>
        public static string Idle(string who, PearlLog log)
        {
            if (who == "pip" && log.Missing(PearlDebt.Laughter)) return "idle_pip_sad";
            string told = "idle_" + who + "_told";
            return log.Told && PearlWords.Talk(told) != null ? told : "idle_" + who;
        }

        // One of several: when they are enough, the step is done.
        private void Part(PearlStep step)
        {
            if (Count(step) >= step.Need) Done(step);
            else Tell(step);
        }

        private void Done(PearlStep step)
        {
            Busy = false;
            if (Now == step) PearlStory.Next(Log);
            Cast();
        }

        // ---- what happens -------------------------------------------------------------------------------------------------------------

        private string Present => Log.ending == 1 ? PearlMarket.Bell : PearlMarket.Shell;

        /// <summary>Told, and nothing says that the present arrived: a save from before this was written down, or a house that could not take it then.</summary>
        private void Owed()
        {
            if (PearlMarket.Owns(Present)) Log.given = true;
            else if (Hand()) Thank();
        }

        private bool Hand() => Log.given = Log.given || PearlMarket.Give(Present);

        private void Thank() => UIManager.Instance?.ShowGlobalStatus(string.Format(PearlWords.Gift, Log.ending == 1 ? PearlWords.GiftGate : PearlWords.GiftLullaby));

        private void Play(string[] acts, Action then)
        {
            Busy = true;
            Run(acts, 0, then);
        }

        private void Run(string[] acts, int i, Action then)
        {
            if (!this) return;      // the scene was left meanwhile
            if (i < acts.Length) Act(acts[i], () => Run(acts, i + 1, then));
            else
            {
                Busy = false;
                then();
            }
        }

        private void Act(string act, Action next)
        {
            var part = act.Split(' ');
            string value = part.Length > 1 ? part[1] : "";
            var log = Log;
            switch (part[0])
            {
                case "talk":
                    if (value == PearlSeat.Promise) SoundHost.Hush(.35f, 16f);
                    PearlTalk.Play(value == "after" ? chosen == 1 ? "after_gate" : "after_lull" : value, next);
                    break;
                case "stage":
                    PearlStage.Show(value == "ending" ? chosen == 1 ? "home" : "lullaby" : value == PearlSeat.Morning ? PearlSeat.After(chosen) : value, next);
                    break;
                case "song":
                    PearlSong.Play(PearlWords.TheSong, PearlWords.MissNote, next, int.Parse(value));
                    break;
                case "catch":
                    PearlSong.Play(PearlWords.CatchHer, PearlWords.Slipped, next, 1);
                    break;
                case "hand":
                    PearlSong.Play(PearlWords.Hand, PearlWords.MissNote, next, int.Parse(value));
                    break;
                case "hush":
                    city.Hush((PearlDebt)int.Parse(value), next);
                    break;
                case "clue":
                    var clue = (PearlClue)Enum.Parse(typeof(PearlClue), value);
                    log.Find(clue);
                    city.Hud.Found(clue);
                    next();
                    break;
                case "paid":
                    log.Take((PearlDebt)Enum.Parse(typeof(PearlDebt), value));
                    next();
                    break;
                case "back":
                    var debt = (PearlDebt)Enum.Parse(typeof(PearlDebt), value);
                    log.BuyBack(debt);
                    city.Return(debt, next);
                    break;
                case "ask":
                    PearlAsk.Ask(Array.Find(PearlStory.Questions, one => one.Number == int.Parse(value)), log, next);
                    break;
                case "choose":
                    PearlChoose.Ask(which =>
                    {
                        chosen = which;
                        PearlTalk.Play(which == 1 ? "gate_song" : "lull_song", () => PearlSong.Play(which == 1 ? PearlWords.BellRings : PearlWords.TheSong, PearlWords.MissNote, next, 3, 4, 5));
                    });
                    break;
                case "gate":
                    city.OpenGate(true);
                    next();
                    break;
                case "to":
                    city.Bring(new Vector2(float.Parse(value, CultureInfo.InvariantCulture), float.Parse(part[2], CultureInfo.InvariantCulture)));
                    next();
                    break;
                case "hall":
                    city.GoHall(true, next);
                    break;
                case "quake":
                    city.Quake(next);
                    break;
                case "end":
                    log.ending = chosen;
                    log.toldDay = SeaSaveBridge.Day;
                    SeaSaveBridge.Now.Fish.lastLetter = true;
                    // From here on a save knows the story as told, so the present has to be in the house by now. It is spoken of a little later.
                    Hand();
                    next();
                    break;
                case "gift":
                    SoundHost.Piece("found");
                    PearlTalk.Play(chosen == 1 ? "gift_gate" : "gift_lull", () =>
                    {
                        if (Hand()) Thank();
                        next();
                    });
                    break;
                case "rest":
                    log.restDay = SeaSaveBridge.Day;
                    next();
                    break;
                default:
                    Debug.LogError("Pearlmere does not know what this is: " + act);
                    next();
                    break;
            }
        }
    }
}
