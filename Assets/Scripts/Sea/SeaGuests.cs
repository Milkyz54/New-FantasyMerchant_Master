using System.Collections.Generic;
using FantasyMerchant.Fishing;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// Whoever comes up beside the boat to have a look at it, once on a trip and only where the water is clean enough: Lune the first time, whom the captain takes
    /// for a seal, and after the hero has been in Pearlmere somebody from there who knows them.
    /// </summary>
    [DefaultExecutionOrder(517)]
    public sealed class SeaGuests : MonoBehaviour
    {
        private const float After = 48f, StaysFor = 11f, WaitsForGap = 30f;
        private const string Lune = "lune";
        private static readonly Vector2 Beside = new(8f, -1.9f);        // before the bow, where nothing of the screen lies over them
        private static readonly string[] Friends = { Lune, "pip", "cowrie", "bibb", "silk", "glim", "galen" };

        public static SeaGuests Live { get; private set; }

        /// <summary>Somebody comes up as soon as there is room. For tests, for pictures and for the menu that tries things out.</summary>
        public static bool Called { get; set; }

        private SeaVoyage voyage;
        private SpriteRenderer body, ring;
        private readonly List<Sprite> halves = new();
        private string who;
        private float waited, up, gap, shown;
        private bool seal, said, talking;

        public bool Present => who != null;
        public string Who => who;

        private void Awake() => Live = this;

        private void Start() => voyage = SeaVoyage.Live;

        /// <summary>Who would come up on this day: Lune for whoever has not met any of them, a friend for whoever has, and nobody on the first trip or in dirty water.</summary>
        public static string Comes(SeaLog log, int day, int carbon)
        {
            if (carbon > 100 || log.guestDay == day) return null;
            if (log.Pearl.trips > 0) return Friends[SeaRules.Dice(log.seed, day, 11) * Friends.Length / 100];
            return log.trips > 1 && !log.sealSaid ? Lune : null;
        }

        /// <summary>What they call up on this day. Of the one under the city they speak by name only to somebody who has seen her, and as of a guest once she is at large.</summary>
        public static string Greets(SeaLog log, int day)
        {
            int n = SeaRules.Dice(log.seed, day, 12) * SeaWords.Guests.Length / 100;
            if (SeaWords.Guests[n] != SeaWords.FathomTurned) return SeaWords.Guests[n];
            return log.Pearl.ending == 1 ? SeaWords.FathomCameBy : PearlStory.Past(log.Pearl, "r3_pool") ? SeaWords.FathomTurned : SeaWords.FloorSighed;
        }

        private static int Carbon => City.CityScoreManager.Instance ? City.CityScoreManager.Instance.GetLastNetCarbon() : 0;

        private Vector2 At => new(Beside.x * voyage.Ship.Way, Beside.y);

        private bool Alone => !(voyage.Fleet && voyage.Fleet.Present) && !(voyage.Ink && voyage.Ink.Present) && !voyage.CrestComes;

        private void Update()
        {
            if (!voyage || !voyage.Ship) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            if (who == null) Wait(dt);
            else Stay(dt);
        }

        private void Wait(float dt)
        {
            if (voyage.Telling) return;
            waited += dt;
            if (!Called && waited < After) return;
            var log = SeaSaveBridge.Now;
            int day = SeaSaveBridge.Day;
            string next = Comes(log, day, Carbon) ?? (Called ? Lune : null);
            if (next == null || !Alone || !SeaNow.Free || SeaRules.Waves(SeaNow.Sky) > 3 || SeaNow.Hour >= SeaRules.WarnHour || voyage.Way.sqrMagnitude > 9f || !SeaShores.Open(voyage.At + At, 1f, .4f, voyage.NoNameThere)) return;
            if (SeaShoal.SongTonight && Vector2.Distance(voyage.At, SeaPlaces.Middle(SeaMap.Shoal)) < 24f) return;      // one of them is enough
            Called = false;
            who = next;
            (up, gap, shown, said) = (0f, 0f, 0f, false);
            seal = log.Pearl.trips == 0 && !log.sealSaid;
            Splash();
        }

        private void Stay(float dt)
        {
            shown += dt;
            if (talking && !PearlTalk.IsOpen) (talking, shown) = (false, WaitsForGap);
            bool stays = Alone && !voyage.Telling && voyage.Way.sqrMagnitude < 9f && SeaShores.Open(voyage.At + At, 1f, .4f, voyage.NoNameThere) && shown < (seal ? WaitsForGap : StaysFor);
            up = Mathf.MoveTowards(up, stays || talking ? 1f : 0f, dt * 2.2f);
            Draw();
            if (up <= 0f && !stays)
            {
                Splash();
                if (said || !seal) SeaSaveBridge.Now.guestDay = SeaSaveBridge.Day;
                waited = After * .5f;
                body.enabled = ring.enabled = false;
                who = null;
                return;
            }
            if (said || shown < 1.6f) return;
            if (!seal)
            {
                said = true;
                HeroSpeechBubbleVisualRules.Spawn(body.transform, Greets(SeaSaveBridge.Now, SeaSaveBridge.Day), 4f, 1f, voyage.Aloud);
                return;
            }
            // The captain has to have seen it, so to say: the talk waits until the hero has a hand free.
            gap = SeaNow.Free && !FishingLakePlaySession.IsActive && !voyage.Steering ? gap + dt : 0f;
            if (gap < 1.2f) return;
            said = talking = true;
            SeaSaveBridge.Now.sealSaid = true;
            SeaPeople.Say("seal", null);
        }

        private void Draw()
        {
            if (!body)
            {
                ring = SeaArt.Put(voyage.transform, "GuestRing", null, At, WorldArt.Flat);
                body = SeaArt.Put(voyage.transform, "Guest", null, At, WorldArt.Standing);
            }
            var frames = PearlArt.Frames("mer_" + who);
            if (frames.Length == 0) return;
            body.enabled = ring.enabled = up > 0f;
            ring.sprite = SeaArt.Get("dolphin_ring-" + (int)(Time.time * 5f) % 4);
            ring.transform.localPosition = At + Vector2.up * .06f;
            body.sprite = Half(frames[(int)(Time.time * 4f) % frames.Length]);
            body.flipX = voyage.Ship.Way > 0;
            body.transform.localPosition = At + Vector2.up * (Mathf.Round((up - 1f) * 18f + Mathf.Sin(Time.time * 2.1f) * 1.4f) / WorldArt.PixelsPerUnit);
        }

        /// <summary>Whoever stands in the water is seen from the waist up.</summary>
        private Sprite Half(Sprite whole)
        {
            string name = whole.name + "_half";
            if (halves.Find(one => one && one.name == name) is { } known && known) return known;
            Rect all = whole.rect;
            float cut = Mathf.Round(all.height * .36f);
            var half = Sprite.Create(whole.texture, new Rect(all.x, all.y + cut, all.width, all.height - cut), new Vector2(whole.pivot.x / all.width, 0f), whole.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            half.name = name;
            halves.Add(half);
            return half;
        }

        private void Splash()
        {
            SoundHost.NoiseAt("splash", At, .6f, 1.2f);
            for (int i = -1; i <= 1; i++) voyage.Life.Crown(voyage.At + At + new Vector2(i * .7f, i == 0 ? -.1f : .1f));
        }

        private void OnDestroy()
        {
            foreach (var one in halves) if (one) Destroy(one);
            if (Live == this) Live = null;
        }
    }
}
