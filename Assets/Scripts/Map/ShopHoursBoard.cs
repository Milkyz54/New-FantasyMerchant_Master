using System.Collections;
using FantasyMerchant.Ambient;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>The folding board beside a shop door that reads OPEN or CLOSED, and the keeper's word when the door is locked.</summary>
    [DisallowMultipleComponent]
    public sealed class ShopHoursBoard : MonoBehaviour
    {
        public const string BoardName = "HoursBoard";
        private const float RecheckSeconds = .5f;
        private const float NoticeSeconds = 3.2f;
        private const float LetterSeconds = .045f;
        private static readonly Vector2 Beside = new(-1.62f, -.06f);

        private float nextCheck;
        private AudioSource voice;

        public bool Open { get; private set; } = true;

        public static void Hang(GameObject door)
        {
            if (door && !door.TryGetComponent<ShopHoursBoard>(out _)) door.AddComponent<ShopHoursBoard>();
        }

        /// <summary>True while the shop is open. Otherwise the hero is told when to come back.</summary>
        public static bool Admits(GameObject door)
        {
            if (ShopHoursRules.OpenNow || !PedestrianGameTimeAuthority.TryGetTime(out int hour, out _)) return true;
            Hang(door);
            door.GetComponent<ShopHoursBoard>().Refuse(ShopHoursRules.Notice(hour));
            return false;
        }

        private void Update()
        {
            if (Time.unscaledTime < nextCheck) return;
            nextCheck = Time.unscaledTime + RecheckSeconds;
            Open = ShopHoursRules.OpenNow;
            Bounds step = TryGetComponent<Collider2D>(out var area) ? area.bounds : new Bounds(transform.position, Vector3.one);
            WorldArt.Place(transform, BoardName, Open ? "hours_open" : "hours_closed", new Vector2(step.center.x, Foot(step)) + Beside);
        }

        // The building stands where its picture stands; a door without one uses its own lower edge.
        private float Foot(Bounds step)
        {
            WorldArtSkin shop = WorldArtSkin.Of(gameObject);
            return shop ? shop.transform.position.y : step.min.y;
        }

        private void Refuse(string words)
        {
            Transform hero = Player.PlayerStats.Instance ? Player.PlayerStats.Instance.transform : transform;
            HeroSpeechBubbleVisualRules.Spawn(hero, words, NoticeSeconds);
            StopAllCoroutines();
            StartCoroutine(Speak(words));
        }

        private IEnumerator Speak(string words)
        {
            if (!voice)
            {
                voice = gameObject.AddComponent<AudioSource>();
                voice.playOnAwake = false;
            }
            for (int i = 0; i < words.Length; i += 2)
            {
                RetroTextBlip.Speak(voice, words[i]);
                yield return new WaitForSecondsRealtime(LetterSeconds * 2f);
            }
        }
    }
}
