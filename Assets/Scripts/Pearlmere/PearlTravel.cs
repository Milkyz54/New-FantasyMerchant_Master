using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Fishing;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.Sea;
using FantasyMerchant.Sounds;
using FantasyMerchant.Story;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>
    /// The ways between the world above and Pearlmere: down with Nerissa from Mermaid Shoal or, for whoever has been there, from the end of Amberlake's
    /// pier, and up again by the Stair of Air, to the boat, the pier or one's own well.
    /// </summary>
    public static class PearlTravel
    {
        /// <summary>In front of the house at home, where everybody who is brought home stands.</summary>
        private static readonly Vector3 HomeDoor = new(-1.5f, -1.8f, 0f);

        public static PearlLog Log => SeaSaveBridge.Now.Pearl;

        /// <summary>Why the stair does not take anybody now, or null when it does.</summary>
        public static string Closed(PearlLog log, int day, float hour, bool danger, int shells)
        {
            if (danger) return PearlWords.Raid;
            if (!PearlRules.Tide(log, day)) return string.Format(PearlWords.NoTide, PearlRules.NextTide(log, day));
            if (hour < PearlRules.OpensAt) return PearlWords.TooEarly;
            if (hour >= PearlRules.ClosesAt) return log.Told ? string.Format(PearlWords.NoTide, PearlRules.NextTide(log, day)) : PearlWords.TooLate;
            return log.trips > 0 && !log.king && shells < PearlRules.Fare ? PearlWords.NoShells : null;
        }

        /// <summary>Whether one comes up beside the boat again: only who came with it, and only while it is still out.</summary>
        public static bool ToBoat(SeaLog log, float hour) => log.Pearl.byBoat && log.aboard && hour < SeaRules.HomeHour - 1f;

        /// <summary>The card with the fare and the hours; whoever takes her hand is on the way.</summary>
        public static void Offer(bool byBoat)
        {
            var log = Log;
            int shells = PearlMarket.Count(PearlRules.Shell), day = SeaSaveBridge.Day;
            string shut = Closed(log, day, SeaNow.Hour, SeaNow.Danger || SeaSaveBridge.Now.raidDay == day, shells);
            var rows = new List<(string, string)>
            {
                (PearlWords.Fare, log.trips == 0 ? PearlWords.First : log.king ? PearlWords.FareKing : string.Format(PearlWords.FareLine, PearlRules.Fare, shells)),
                (PearlWords.Home, PearlWords.HomeLine),
            };
            if (log.Told) rows.Add((PearlWords.NextTide, string.Format(PearlWords.NextLine, PearlRules.NextTide(log, day))));
            PearlCard.Ask(PearlWords.Travel, shut ?? PearlWords.Shall, rows, PearlWords.TakeHand, PearlWords.NotToday, shut == null, () => Down(byBoat), PearlArt.Get("mer_nerissa_glad"));
        }

        public static void Down(bool byBoat)
        {
            var log = Log;
            bool first = log.trips == 0;
            if (!first && !log.king && !PearlMarket.TakeFare()) return;
            log.trips++;
            log.byBoat = byBoat;
            log.inside = true;
            if (PearlStory.Now(log)?.Id == PearlStory.Dive) PearlStory.Next(log);
            PearlStage.Show(first ? "dive" : "down", () =>
            {
                PearlClock.Forward(PearlRules.TravelMinutes);
                // Until the gate has been opened once, there is only the drowned street to come to.
                Go(PearlCity.Scene, PearlStory.GateOpen(log) ? PearlMap.Landing : PearlMap.OldStreet);
            });
        }

        /// <summary>Up by the Stair of Air: an hour later beside the boat, or at Amberlake's pier.</summary>
        public static void Up()
        {
            var log = SeaSaveBridge.Now;
            bool boat = ToBoat(log, SeaNow.Hour);
            log.Pearl.inside = false;
            PearlClock.Forward(PearlRules.TravelMinutes);
            if (boat) Go(SeaNow.Scene, SeaBoat.HelmAt + new Vector2(1.6f, -.3f));
            else
            {
                log.Land();
                Go(LakeNavContext.LakeSceneName, SeaDock.Ashore + Vector2.left * 1.4f);
            }
        }

        /// <summary>Eleven at night: she brings everybody home who has forgotten the hour, and nothing of what they carry is lost.</summary>
        public static void Home()
        {
            var log = SeaSaveBridge.Now;
            log.Pearl.inside = false;
            log.Land();
            CityNavContext.SetEntering(HomeDoor);
            PearlWell.Say();
            // At home other things move the hero in the first frames; every gate holds them in front of it this way.
            ZoneWarpReturnLateApplyBridge.Schedule(CityNavContext.MainSceneName, string.Empty, HomeDoor);
            Go(CityNavContext.MainSceneName, HomeDoor);
        }

        private static void Go(string scene, Vector2 at)
        {
            // The scene before ended in the dark; there is no picture of it to melt away.
            ZoneSceneTeleport.LoadSceneWithSpawn(scene, at);
        }
    }

    /// <summary>
    /// The mermaid on Amberlake's pier on wet evenings (The Forgotten Debt) and the one of Mermaid Shoal are one person. She is never in two places at
    /// once, and whoever has met her in one of them is no stranger to her in the other.
    /// </summary>
    public static class PearlFriend
    {
        /// <summary>Her hours on the pier (DebtOpening.GuestHours), and from how many points on she is called by her name there.</summary>
        public const int From = 19, Until = 23, NameAt = 3;

        private static ThirdPage Page => SeaSaveBridge.Owner ? DebtSaveBridge.Current(SeaSaveBridge.Owner).Third : null;

        /// <summary>She sits on the end of the pier now, with her tail in the water.</summary>
        public static bool OnThePier(int day, float hour) => hour >= From && hour < Until && Page is { } page && page.Mermaid(day);

        /// <summary>The talk she begins with at Mermaid Shoal: another one for whoever has brought her shells on the pier, and for whoever knows her name from there.</summary>
        public static string FirstTalk => Page is not { Points: > 0 } page ? "shoal" : page.Points < NameAt ? "shoal_pier" : "shoal_friend";

        /// <summary>Whoever has heard her name out at sea knows it on the pier too. Points she has already are never taken away.</summary>
        public static bool Introduce(PearlLog log)
        {
            if (!PearlStory.Past(log, PearlStory.Listen) || Page is not { Points: < NameAt } page) return false;
            JsonUtility.FromJsonOverwrite("{\"affinity\":" + NameAt + "}", page);
            return page.Points >= NameAt;
        }
    }

    /// <summary>One line at the well at home, after the last ride.</summary>
    public sealed class PearlWell : MonoBehaviour
    {
        public static void Say()
        {
            var one = new GameObject("PearlWell").AddComponent<PearlWell>();
            DontDestroyOnLoad(one.gameObject);
        }

        private IEnumerator Start()
        {
            float since = Time.unscaledTime;
            while ((SceneManager.GetActiveScene().name != CityNavContext.MainSceneName || SceneCurtain.Covers) && Time.unscaledTime - since < 12f) yield return null;
            SeaTalk.Caption("", PearlWords.Well, 3.6f);
            Destroy(gameObject);
        }
    }

    /// <summary>Nerissa on the rocks of Mermaid Shoal, on the evenings on which the song is heard.</summary>
    public sealed class PearlShoal : MonoBehaviour
    {
        private const float Hears = 26f, Reaches = 17f, Seat = 1.35f, Turns = 6f;       // the shoal turns only this little way before the song
        private SeaVoyage voyage;
        private GameObject song;
        private SpriteRenderer rock, singer, shine;
        private readonly List<SpriteRenderer> notes = new();
        private SeaSpot spot;
        private bool told, busy, heard;
        private float next;

        /// <summary>She is there now, whether the boat is or not.</summary>
        public bool Sings { get; private set; }
        public bool Busy => busy;
        public SeaSpot Spot => spot;

        /// <summary>Where she sits, from the middle of the sea.</summary>
        public static Vector2 Rock => SeaPlaces.Middle(SeaMap.Shoal) + new Vector2(1.2f, 1.5f);

        /// <summary>How far the boat is from her. The island is long and low, so a boat that lies off its end counts as near as one that lies above it.</summary>
        private static float Far(Vector2 boat) => new Vector2((boat.x - Rock.x) * .62f, boat.y - Rock.y).magnitude;

        private void Start() => voyage = SeaVoyage.Live;

        private void Update()
        {
            if (!voyage || !voyage.Ship) return;
            var log = SeaSaveBridge.Now.Pearl;
            float far = Far(voyage.At);
            // After the story she is at home below, and comes up only on the days of the tide.
            Sings = SeaShoal.SongTonight && PearlRules.Tide(log, SeaSaveBridge.Day) && log.restDay != SeaSaveBridge.Day;
            if (!rock) rock = SeaArt.Put(voyage.transform.Find("Sea"), "SongRock", null, Rock, WorldArt.Standing);
            var water = PearlArt.Frames("p_songrock");
            rock.sprite = water[(int)(Time.time * 2.4f) % water.Length];
            if (Sings && far < Hears + 14f && !singer) Raise();
            if (!singer) return;
            if (far > Hears) heard = false;
            bool there = Sings || busy;
            // While they talk, the box lies over the lower part of the picture: she has to be above it.
            voyage.Gaze = there && far < Reaches ? Rock + Vector2.up * (busy && voyage.At.y > Rock.y ? -5.4f : .8f) : null;
            var frames = PearlArt.Frames("mer_nerissa");
            singer.sprite = shine.sprite = frames[(int)(Time.time * 5f) % frames.Length];
            singer.flipX = shine.flipX = voyage.At.x < Rock.x;
            if (song.activeSelf != there) song.SetActive(there);
            for (int i = 0; i < notes.Count; i++)
            {
                float k = Mathf.Repeat(Time.time * .28f + i / (float)notes.Count, 1f);
                notes[i].transform.localPosition = Rock + new Vector2((singer.flipX ? -1f : 1f) * (.6f + k * 2.6f) + .2f * Mathf.Sin(k * 9f + i), Seat + 1.7f + k * 2.2f);
                notes[i].color = new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Min(k * 6f, (1f - k) * 3f)));
            }
            if (Sings && far > Hears && far < Hears + Turns && !voyage.Telling && !busy && SeaNow.Free && SeaTalk.Line == null && PearlSeat.Turns(log)) PearlStage.Show(PearlSeat.Shoal, null);
            if (!Sings || far > Hears || voyage.Telling || busy || !SeaNow.Free) return;
            if (Time.time > next)
            {
                next = Time.time + 26f;
                SoundHost.Noise("song_far", Mathf.Lerp(.25f, .9f, Mathf.InverseLerp(Hears, Reaches * .5f, far)));
            }
            if (told || SeaTalk.Line != null) return;
            told = true;
            SeaTalk.Caption("", PearlWords.Song, 4.2f);
        }

        private void Raise()
        {
            song = new GameObject("Song");
            song.transform.SetParent(voyage.transform.Find("Sea"), false);
            singer = SeaArt.Put(song.transform, "Nerissa", PearlArt.Get("mer_nerissa"), Rock + Vector2.up * Seat, WorldArt.Standing + 1);
            // The shell at her back shines while she sings, and half of her own colours come through the evening.
            shine = SeaArt.Put(song.transform, "Shine", singer.sprite, Rock + Vector2.up * Seat, WorldMood.Order + 4);
            shine.color = new Color(1f, 1f, 1f, .5f);
            WorldGlow.With(SeaArt.Put(song.transform, "Light", null, Rock, WorldArt.Standing), PearlArt.Lamps("p_songrock"));
            for (int i = 0; i < 4; i++) notes.Add(SeaArt.Put(song.transform, "Note", PearlArt.Get("i_note" + i % 3), Rock, WorldMood.Order + 5));
            // At first E is for her wherever one stands on deck. Whoever has spoken with her has the wheel and the captain back, and finds her everywhere else.
            spot = SeaSpot.Put(voyage.transform, "Listen", Vector2.zero, PearlWords.Listen, 30f, 60, () => !heard && Within, Listen);
            SeaSpot.Put(voyage.transform, "ListenAgain", Vector2.zero, PearlWords.Listen, 30f, 26, () => heard && Within, Listen);
        }

        private bool Within => Sings && !busy && !voyage.Steering && !voyage.Telling && !FishingLakePlaySession.IsActive && Far(voyage.At) < Reaches;

        /// <summary>What she says depends on how far one has come with her.</summary>
        public void Listen()
        {
            var log = SeaSaveBridge.Now.Pearl;
            heard = true;
            switch (PearlStory.Now(log)?.Id)
            {
                case PearlStory.Listen:
                    busy = true;
                    PearlTalk.Play(PearlFriend.FirstTalk, () => PearlSong.Play(PearlWords.TheSong, PearlWords.MissNote, () => PearlStage.Show("song", () => PearlTalk.Play("shoal_sung", () =>
                    {
                        log.Find(PearlClue.Receipt);
                        PearlStory.Next(log);
                        busy = false;
                        if (HasPearl) Pearl(log);
                    })), 3));
                    break;
                case PearlStory.Pearl:
                    if (HasPearl) Pearl(log);
                    else PearlTalk.Play("pearl_ask", null);
                    break;
                default:
                    PearlTravel.Offer(true);
                    break;
            }
        }

        private static bool HasPearl => PearlMarket.Count(PearlRules.Oyster) > 0 || PearlRules.BreathPearl.All(part => PearlMarket.Count(part.Id) >= part.Count);

        private static void Pearl(PearlLog log)
        {
            if (!PearlMarket.TakePearl()) return;
            PearlStory.Next(log);       // noted with the taking: the game may be closed while she speaks
            SoundHost.Piece("found");
            PearlTalk.Play("pearl_made", () => PearlTravel.Offer(true));
        }
    }

    /// <summary>
    /// Beside Amberlake's pier she waits for whoever has been down there before, from three to eight on the evenings of the tide. On a wet evening on which
    /// she sits on the end of the pier instead (<see cref="PearlFriend"/>), the bubbles of the stair show where one goes down.
    /// </summary>
    public sealed class PearlPier : MonoBehaviour
    {
        public static readonly Vector2 Waits = new(15.2f, -7.9f), Calls = new(15.4f, -5.2f);
        private const float Close = 4.5f;
        private SpriteRenderer she;
        private SeaSpot spot, stair;
        private GameObject shell;
        private Vector2 seat;
        private ThirdVisitor lifted;
        private Transform sign;
        private float nextLook;
        private bool greeted;
        private readonly List<SpriteRenderer> bubbles = new();

        /// <summary>One can go down from here now.</summary>
        public bool There { get; private set; }
        /// <summary>She sits on the end of the pier.</summary>
        public bool Sits { get; private set; }
        public SeaSpot Spot => Sits ? stair : spot;

        private void Start()
        {
            var bridge = GameObject.Find(LakeZoneContentLayoutRules.BridgeRootName);
            seat = bridge ? ThirdVisitor.LakePosition(bridge.transform) : new Vector2(20f, -5f);
        }

        private void Update()
        {
            var log = SeaSaveBridge.Now.Pearl;
            int day = SeaSaveBridge.Day;
            float hour = SeaNow.Hour;
            PearlFriend.Introduce(log);
            There = log.trips > 0 && PearlRules.Tide(log, day) && log.restDay != day && PearlRules.Open(hour);
            Sits = PearlFriend.OnThePier(day, hour);
            if (There && !she) Raise();
            if (she)
            {
                Show(she, spot, There && !Sits);
                Show(null, stair, There && Sits);
                foreach (var one in bubbles) one.enabled = There && Sits;
            }
            if (Sits && !shell)
            {
                var light = SeaArt.Put(transform, "ShellLight", null, seat, WorldArt.Standing);
                WorldGlow.With(light, WorldArt.Lamps("debtSinger0"));
                shell = light.gameObject;
            }
            if (shell && shell.activeSelf != Sits) shell.SetActive(Sits);
            if (Sits)
            {
                Greet(log);
                Lift();
            }
            if (!There) return;
            var frames = PearlArt.Frames("mer_nerissa");
            she.sprite = frames[(int)(Time.time * 5f) % frames.Length];
            var hero = PlayerStats.Instance;
            if (hero) she.flipX = hero.transform.position.x < Waits.x;
            for (int i = 0; i < bubbles.Count; i++)
            {
                float k = Mathf.Repeat(Time.time * .32f + i / (float)bubbles.Count, 1f);
                bubbles[i].transform.localPosition = Waits + new Vector2(.6f * Mathf.Sin(k * 5f + i * 2.1f), .1f + k * 2f);
                bubbles[i].color = new Color(1f, 1f, 1f, Mathf.Clamp01(Mathf.Min(k * 6f, (1f - k) * 3f)));
            }
        }

        private void Raise()
        {
            she = SeaArt.Put(transform, "Nerissa", PearlArt.Get("mer_nerissa"), Waits, WorldArt.Standing);
            spot = SeaSpot.Put(transform, "TakeHerHand", Calls, PearlWords.AskNerissa, 2.4f, 35, () => There && !Sits, () => PearlTravel.Offer(false), 1f);
            stair = SeaSpot.Put(transform, "Stair", Calls, PearlWords.Travel, 2.4f, 35, () => There && Sits, () => PearlTravel.Offer(false), 1f);
            for (int i = 0; i < 9; i++) bubbles.Add(SeaArt.Put(transform, "Bubble", PearlArt.Get("s_bubble" + (i * 3 + 1) % 4), Waits, WorldMood.Order + 4));
        }

        private static void Show(Renderer one, SeaSpot place, bool on)
        {
            if (one && one.enabled != on) one.enabled = on;
            if (place.gameObject.activeSelf != on) place.gameObject.SetActive(on);
        }

        // The prompt with her name hangs above her head and not before her face. Her figure on the pier is made anew every hour.
        private void Lift()
        {
            if (lifted || Time.unscaledTime < nextLook) return;
            nextLook = Time.unscaledTime + .1f;
            var guest = FindFirstObjectByType<ThirdVisitor>();
            if (!guest) return;
            if (!sign)
            {
                sign = new GameObject("Sign").transform;
                sign.SetParent(transform, false);
                sign.localPosition = seat + Vector2.up * .65f;
            }
            if (InteractionHintRegistry.Hang(guest, sign)) lifted = guest;
        }

        // Whoever knows her from the city is no stranger on the pier either.
        private void Greet(PearlLog log)
        {
            var hero = PlayerStats.Instance;
            if (greeted || !hero || !SeaNow.Free || SeaTalk.Line != null || !PearlStory.Past(log, PearlStory.Listen) || Vector2.Distance(hero.transform.position, seat) > Close) return;
            greeted = true;
            SeaTalk.Caption("", PearlWords.MovesOver, 4.2f);
        }

        private void OnDestroy()
        {
            if (!PearlCity.Live && !SeaVoyage.Live) PearlArt.Forget();
        }
    }
}
