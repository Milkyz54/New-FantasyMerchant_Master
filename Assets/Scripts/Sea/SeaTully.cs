using System.Collections.Generic;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// Tully, the liar of Amberlake's beach. From the first day on which the Maybe Tuesday can come, they stand beside an upturned boat all day long, with a rod
    /// that catches nothing. What they tell is in <see cref="SeaNews"/> and in LongBlue.txt.
    /// </summary>
    [DefaultExecutionOrder(515)]
    public sealed class SeaTully : MonoBehaviour
    {
        /// <summary>On the sand beside the way to the pier. Everything of theirs is counted from there.</summary>
        public static readonly Vector2 Stands = new(-.4f, -3.3f);
        private static readonly Vector2 BoatAt = new(-2.6f, .55f), BucketAt = new(1.25f, -.1f), RodAt = new(1.6f, .75f);
        public const int From = 7, Until = 20;
        private const float Hails = 5f;

        public static SeaTully Live { get; private set; }

        /// <summary>They are there on whatever day it is. For tests, for pictures and for the menu that tries things out.</summary>
        public static bool Called { get; set; }

        private SpriteRenderer body, bucket;
        private Transform camp;
        private SeaSpot spot;
        private float blink = 2f, tells;
        private int hailed = -1;

        public SeaSpot Spot => spot;
        /// <summary>They are at the beach now.</summary>
        public bool Here => camp && camp.gameObject.activeSelf;

        public static bool ThereOn(int day, float hour) => day >= SeaRules.FirstDay && hour >= From && hour < Until;

        private void Awake() => Live = this;

        private void Update()
        {
            int day = SeaSaveBridge.Day;
            bool here = ThereOn(Called ? Mathf.Max(day, SeaRules.FirstDay) : day, SeaNow.Hour);
            if (here && !camp) Camp();
            if (!camp) return;
            if (camp.gameObject.activeSelf != here) camp.gameObject.SetActive(here);
            if (!here) return;
            float dt = Time.deltaTime;
            blink -= dt;
            tells -= dt;
            if (blink < -.14f) blink = 2.6f + 2f * Random.value;
            var frames = WorldArt.Frames(tells > 0f ? "tully_tell" : "tully");
            body.sprite = tells <= 0f && blink < 0f ? WorldArt.Get("tully_calm") : frames[(int)(Time.time * (tells > 0f ? 5f : 1.8f)) % frames.Length];
            bucket.sprite = WorldArt.Get("tully_bucket-" + (Mathf.Repeat(Time.time, 5f) < .5f ? (int)(Time.time * 8f) % 2 : 0));
            if (hailed == day || !SeaNow.Free || !PlayerStats.Instance || Vector2.Distance(PlayerStats.Instance.transform.position, camp.position) > Hails) return;
            hailed = day;
            var log = SeaSaveBridge.Now;
            bool news = SeaNews.Fish(log, day) != null && log.newsHeard != day;
            if (!news && log.storyDay == day) return;
            Tell(news ? SeaWords.TullyNews : SeaWords.TullyStory);
        }

        private void Tell(string words)
        {
            tells = 2.6f;
            HeroSpeechBubbleVisualRules.Spawn(body.transform, words, 3.4f, 3f, 1.2f);        // over the prompt that hangs beside them
        }

        private void Camp()
        {
            camp = new GameObject("Tully").transform;
            camp.SetParent(transform, false);
            camp.position = Stands;
            var boat = Put("OldBoat", "tully_boat", BoatAt);
            var hull = new GameObject("Hull").AddComponent<BoxCollider2D>();
            hull.transform.SetParent(boat.transform, false);
            hull.gameObject.tag = WorldMovementTagDefinitions.Solid;
            (hull.offset, hull.size) = (new Vector2(0f, .45f), new Vector2(3.3f, .8f));
            Put("Rod", "tully_rod", RodAt);
            bucket = Put("Bucket", "tully_bucket-0", BucketAt);
            body = Put("Body", "tully-0", Vector2.zero);
            WorldBody.On(body.gameObject, "npc_tully", body.sprite ? body.sprite.bounds.size.x : 1.2f);
            spot = SeaSpot.Put(camp, "TalkToTully", Vector2.down * .2f, SeaWords.TalkTully, 2f, 22, null, Talk, 1.1f);
        }

        private SpriteRenderer Put(string name, string picture, Vector2 at)
        {
            var one = SeaArt.Put(camp, name, WorldArt.Get(picture), at, WorldArt.Standing);
            WorldArt.Lit(one, picture);
            return one;
        }

        /// <summary>First who they are; then the news, if there is any; then the story of the day; and then it is enough.</summary>
        public void Talk()
        {
            var log = SeaSaveBridge.Now;
            int day = SeaSaveBridge.Day;
            HeroSpeechBubbleSingleActiveGuardRules.ClearActive();
            tells = 2f;
            if (!log.tullyMet)
            {
                log.tullyMet = true;
                SeaPeople.Say("tully_first", null);
            }
            else if (SeaNews.Fish(log, day) != null && log.newsHeard != day)
            {
                log.newsHeard = day;
                PearlTalk.Play(new List<PearlLine> { new() { Who = SeaPeople.Tully, Mood = "glad", Words = SeaNews.Words(log, day) }, new() { Words = SeaWords.NewsBelieved } }, null, null, true);
            }
            else if (log.storyDay != day)
            {
                log.storyDay = day;
                SeaPeople.Say("tully_" + SeaNews.Story(log.seed, day), null);
            }
            else SeaPeople.Say("tully_enough", null);
        }

        private void OnDestroy()
        {
            if (Live == this) Live = null;
        }
    }
}
