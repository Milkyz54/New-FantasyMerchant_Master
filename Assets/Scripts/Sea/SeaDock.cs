using System.Collections;
using System.Collections.Generic;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Map;
using FantasyMerchant.Player;
using FantasyMerchant.Story;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Sea
{
    /// <summary>The Maybe Tuesday at the end of Amberlake's pier, on the days it comes.</summary>
    public sealed class SeaDock : MonoBehaviour
    {
        /// <summary>Where the boat lies, where one stands to climb aboard, and where one comes ashore again.</summary>
        public static readonly Vector2 Berth = new(26.6f, -5.3f), Step = new(19.9f, -5f), Ashore = new(18.8f, -5f);
        private const int ComesAt = 6;
        private const float LandsAfter = 2f, Room = 2.4f, Drift = .9f, LooksAfter = 1f;

        private SeaBoat boat;
        private SeaSpot spot;
        private bool leaving;
        private float ashore, nextLook, seen;
        private readonly List<SpriteRenderer> loose = new();

        private static SeaDock live;

        /// <summary>From the hop onto the deck until the open sea is there.</summary>
        public static bool CastingOff => live && live.leaving;

        public SeaBoat Boat => boat;
        public SeaSpot Spot => spot;
        /// <summary>The boat makes room for somebody at the end of the pier, and takes nobody aboard then.</summary>
        public bool Aside { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded -= Enter;
            SceneManager.sceneLoaded += Enter;
            var watch = new GameObject("SeaRaidWatch").AddComponent<SeaRaidWatch>();
            DontDestroyOnLoad(watch.gameObject);
            Enter(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        private static void Enter(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == LakeNavContext.LakeSceneName)
            {
                Put<SeaDock>(scene, "SeaDock");
                Put<Pearlmere.PearlPier>(scene, "PearlPier");
                Put<SeaTully>(scene, "TullysPlace");
            }
            else if (scene.name == SeaNow.Scene)
            {
                Put<SeaVoyage>(scene, "SeaVoyage");
                Put<Pearlmere.PearlShoal>(scene, "PearlShoal");
            }
            else if (scene.name == Pearlmere.PearlCity.Scene) Put<Pearlmere.PearlCity>(scene, "PearlCity");
            else if (scene.name == Plumhollow.PlumTown.Scene) Put<Plumhollow.PlumTown>(scene, "PlumTown");
            else if (scene.name == SeaDust.Scene) Put<SeaDust>(scene, "CleanSpot");
            else if (scene.name == SeaMorning.Scene) Put<SeaMorning>(scene, "SeaMorning");
        }

        private static void Put<T>(Scene scene, string name) where T : MonoBehaviour
        {
            foreach (var known in FindObjectsByType<T>(FindObjectsSortMode.None)) if (known.gameObject.scene == scene) return;
            var host = new GameObject(name);
            SceneManager.MoveGameObjectToScene(host, scene);
            host.AddComponent<T>();
        }

        private void Awake() => live = this;

        private void Update()
        {
            if (leaving) return;
            var log = SeaSaveBridge.Now;
            // Whoever is ashore is not at sea, however they got here. A save made at sea and loaded here is on its way out there, so not at once.
            ashore = log.aboard && !SeaCrossing.Busy && !SceneCurtain.Covers ? ashore + Mathf.Min(Time.unscaledDeltaTime, .05f) : 0f;
            if (ashore > LandsAfter) log.Land();
            bool here = log.Comes(SeaSaveBridge.Day) && SeaNow.Hour >= ComesAt;
            // On the wet evenings on which Nerissa sits on the end of the pier, the boat lies a little farther out and leaves her room for her tail.
            Aside = Pearlmere.PearlFriend.OnThePier(SeaSaveBridge.Day, SeaNow.Hour);
            float berth = Berth.x + (Aside ? Room : 0f);
            if (here && !boat)
            {
                boat = SeaBoat.Build(transform, new Vector2(berth, Berth.y), false);
                if (boat) spot = SeaSpot.Put(transform, "ClimbAboard", Step, SeaWords.Boat, 2.4f, 40, null, Ask);
            }
            if (!boat) return;
            if (boat.gameObject.activeSelf != here) boat.gameObject.SetActive(here);
            if (spot.gameObject.activeSelf != (here && !Aside)) spot.gameObject.SetActive(here && !Aside);
            Vector3 lies = boat.transform.localPosition;
            if (lies.x != berth) boat.transform.localPosition = new Vector3(Mathf.MoveTowards(lies.x, berth, Drift * Time.deltaTime), lies.y, lies.z);
            boat.Sea = 1f + .5f * (SeaRules.Waves(SeaNow.Sky) - 1);
            Arrival(log, here);
        }

        // That a boat lies there at all is told once, to whoever is on the shore by day for the first time while it does.
        private void Arrival(SeaLog log, bool here)
        {
            if (log.boatSeen || log.trips > 0 || log.aboard) return;
            seen = here && SeaRules.CanBoard((int)SeaNow.Hour) && SeaNow.Free && !Fishing.FishingLakePlaySession.IsActive ? seen + Mathf.Min(Time.unscaledDeltaTime, .05f) : 0f;
            if (seen < LooksAfter) return;
            log.boatSeen = true;
            Pearlmere.PearlStage.Show(SeaTales.Arrive, SeaArt.Forget);
        }

        // The fish that leap at the pier and the floes of the winter keep out from under the deck while the boat lies there.
        // The shore makes them all at once, so they are looked for only until they are found.
        private void LateUpdate()
        {
            if (!boat) return;
            if ((loose.Count == 0 || !loose[0]) && Time.unscaledTime >= nextLook)
            {
                nextLook = Time.unscaledTime + 2f;
                loose.Clear();
                foreach (var one in FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                    if (one.gameObject.scene == gameObject.scene && one.name is "Fish" or "Splash" or "Floe" or "FloeSeal") loose.Add(one);
            }
            Vector2 middle = boat.transform.position;
            var hull = new Rect(middle.x - 6.4f, middle.y - 2.2f, 12.8f, 3.8f);
            foreach (var one in loose) if (one) one.forceRenderingOff = boat.isActiveAndEnabled && hull.Contains(one.transform.position);
        }

        private void Ask()
        {
            var log = SeaSaveBridge.Now;
            if (log.aboard) return;
            int day = SeaSaveBridge.Day, hour = (int)SeaNow.Hour;
            if (SeaNow.Danger) log.raidDay = day;
            if (log.raidDay == day) Mumble(SeaWords.Raid);
            else if (!SeaRules.CanBoard(hour)) Mumble(SeaWords.Closed);
            else if (log.metWake) Card();
            else SeaTalk.Play(() => { log.metWake = true; Card(); }, SeaWords.FirstMeeting);
        }

        private void Card()
        {
            var ledger = Purse;
            bool enough = ledger && ledger.Gold >= SeaRules.Fare;
            SeaBoardingPanel.AskFare(SeaRules.Waves(SeaNow.Sky), NightpawComes, enough, Climb);
        }

        private static LedgerSystem Purse => LedgerSystem.Instance ? LedgerSystem.Instance : FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);

        // Being at sea while Nightpaw calls is the player's own choice, so the card says so before it is made.
        private static bool NightpawComes
        {
            get
            {
                var save = FindFirstObjectByType<SaveSystem>(FindObjectsInactive.Include);
                return save && SeaNow.Hour < 17f && DebtSaveBridge.Current(save).Wagon.Arrives(SeaSaveBridge.Day);
            }
        }

        private void Climb()
        {
            var ledger = Purse;
            if (!ledger || ledger.Gold < SeaRules.Fare)
            {
                Mumble(SeaWords.Poor);
                return;
            }
            if (!SeaSaveBridge.Now.Board(SeaSaveBridge.Day, (int)SeaNow.Hour, fare => ledger.TryRecordExpense("Boat fare", fare))) return;
            StartCoroutine(Embark());
        }

        private void Mumble(string line) => HeroSpeechBubbleVisualRules.Spawn(boat.Captain, line, 3.2f);

        // A hop onto the deck, a few steps to the wheel, the sails go up and the pier stays behind. Shorter for whoever knows it, and any key ends it.
        private IEnumerator Embark()
        {
            leaving = true;
            bool first = SeaSaveBridge.Now.trips <= 1, enough = false;
            spot.gameObject.SetActive(false);
            var hero = PlayerStats.Instance;
            var hands = SeaHands.On(hero ? hero.gameObject : null);
            if (hands)
            {
                hands.Boat = boat;
                Vector2 from = hero.transform.position, deck = boat.Stand(new Vector2(-4.7f, -.45f));
                for (float t = 0f; t < 1f; t += Time.deltaTime / .45f)
                {
                    hands.Hold(Vector2.Lerp(from, deck, t) + Vector2.up * (Mathf.Sin(t * Mathf.PI) * 1.1f));
                    yield return null;
                }
                for (float t = 0f; t < 1f && !enough; t += Time.deltaTime / (first ? 1.3f : .6f))
                {
                    hands.Hold(Vector2.Lerp(deck, boat.Stand(SeaBoat.HelmAt), t));
                    yield return null;
                    enough = Enough;
                }
                hands.AtWheel = true;
            }
            boat.SailsSet = true;
            Sounds.SoundHost.Noise("splash", .5f, .8f);
            float speed = 0f;
            for (float t = 0f; t < (first ? 1.5f : .8f) && !enough; t += Time.deltaTime)
            {
                speed = Mathf.MoveTowards(speed, SeaRules.Speed, SeaRules.Speed / SeaRules.RampSeconds * Time.deltaTime);
                boat.Running = speed > .8f;
                boat.Wheel += Time.deltaTime * .3f;
                boat.transform.position += Vector3.right * (speed * Time.deltaTime);
                if (hands) hands.Hold(boat.Stand(SeaBoat.HelmAt));
                yield return null;
                enough = Enough;
            }
            SeaCrossing.Departing = true;
            SeaCrossing.Go(SeaNow.Scene, SeaBoat.HelmAt);
        }

        private static bool Enough => SeaTalk.Pressed || Input.GetKeyDown(KeyCode.Escape);
    }

    /// <summary>Remembers that a boss came to the town today, wherever the player was then: the boat stays in for the rest of that day.</summary>
    public sealed class SeaRaidWatch : MonoBehaviour
    {
        private float next;

        private void Update()
        {
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + 1f;
            if (SeaNow.Danger) SeaSaveBridge.Now.raidDay = SeaSaveBridge.Day;
        }
    }
}
