using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FantasyMerchant.Ambient;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.Farm;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>
    /// The corgi of the house. It wanders about, sniffs, plays, eats, grumbles and sleeps in its basket at night (<see cref="HouseCorgiRules"/>).
    /// E strokes its head: the hero kneels down to it, and its bond grows. Pictures: Doc/Dev/PixelArt/corgi.py.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HouseCorgi : MonoBehaviour
    {
        public const string ObjectName = "HouseCorgi", BedName = "CorgiBasket", BowlName = "CorgiBowl", BallName = "CorgiBall";
        private const int Priority = 14;                       // the bed, the wardrobe and the door come first
        private const float Walks = 1.15f, Runs = 3.1f, Reach = 1.05f, LoveSeconds = 2.4f, Body = .3f, LetterSeconds = .055f;
        private static readonly Vector2 InBasket = new(0f, .3f);

        private static int mealEaten = -1;

        private Rect floor;
        private SpriteRenderer picture, shade, ball, bowl, rim;
        private Transform basket, mouth;
        private AudioSource voice;
        private string pose = string.Empty, said;
        private float fps, poseFrom, nextClock, quietUntil;
        private int hour = 12;
        private bool heroNear, greeted;

        public CorgiDoing Doing { get; private set; } = CorgiDoing.Look;
        public string Pose => pose;
        public bool Loved { get; private set; }
        public Vector2 Basket => basket.position;
        public Vector2 Bowl => bowl.transform.position;

        /// <summary>Moves the corgi into a freshly built room, with its basket, bowl and ball.</summary>
        public static HouseCorgi Settle(Transform room, Rect floor)
        {
            if (!WorldArt.Has("corgi_walk") || room.Find(ObjectName)) return null;
            var corgi = new GameObject(ObjectName).AddComponent<HouseCorgi>();
            corgi.transform.SetParent(room, false);
            corgi.Unpack(room, floor);
            return corgi;
        }

        private void Unpack(Transform room, Rect ground)
        {
            floor = Rect.MinMaxRect(ground.xMin + .9f, ground.yMin + .35f, ground.xMax - .9f, ground.yMax - 1.3f);
            Tell();
            Vector2 corner = Corner(out float inward);
            basket = WorldArt.Place(room, BedName, "corgi_bed", corner, WorldArt.Flat).transform;
            rim = WorldArt.Place(room, BedName + "Rim", "corgi_bed_rim", corner + Vector2.down * .01f);
            bowl = WorldArt.Place(room, BowlName, "corgi_bowl", corner + new Vector2(inward * 1.75f, -.05f), WorldArt.Flat);
            ball = WorldArt.Place(room, BallName, "corgi_ball", Free());
            picture = gameObject.AddComponent<SpriteRenderer>();
            picture.sprite = WorldArt.Get("corgi_stand");
            picture.sortingOrder = WorldArt.Standing;
            picture.spriteSortPoint = SpriteSortPoint.Pivot;
            shade = WorldShade.Under(picture, "corgi_stand");
            if (picture.sprite) WorldBody.On(gameObject, "corgi_stand", picture.sprite.bounds.size.x);
            mouth = new GameObject("Mouth").transform;
            mouth.SetParent(transform, false);
            mouth.localPosition = Vector3.up * .3f;
            voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.volume = .7f;
            var near = gameObject.AddComponent<CircleCollider2D>();
            near.isTrigger = true;
            near.radius = Reach;
            bool night = HouseCorgiRules.Asleep(hour);
            transform.position = night ? (Vector2)basket.position + InBasket : Free();
            Doing = night ? CorgiDoing.Sleep : CorgiDoing.Look;
            Show(night ? "sleep" : "look", 2f);
            StartCoroutine(Live());
        }

        private void OnDisable()
        {
            InteractionManager.Instance?.UnregisterCandidate(this);
            if (Time.time < quietUntil - 1f) HeroSpeechBubbleSingleActiveGuardRules.ClearActive();       // its words go with it
        }

        private void Update()
        {
            if (Time.time >= nextClock) Tell();
            Sprite[] frames = WorldArt.Frames("corgi_" + pose);
            if (frames.Length == 0) return;
            picture.sprite = frames[(int)((Time.time - poseFrom) * fps) % frames.Length];
            bool inside = pose == "sleep" && ((Vector2)transform.position - (Vector2)basket.position).sqrMagnitude < .5f;
            rim.enabled = inside;
            if (!shade) return;
            shade.sprite = picture.sprite;
            shade.flipX = picture.flipX;
            shade.enabled = !inside;
        }

        private void Tell()
        {
            nextClock = Time.time + .5f;
            if (PedestrianGameTimeAuthority.TryGetTime(out int now, out _)) hour = now;
            if (bowl) bowl.sprite = WorldArt.Get(Hungry ? "corgi_bowl_full" : "corgi_bowl");
        }

        private static int Today => DailyCycleSystem.Instance ? DailyCycleSystem.Instance.TotalDaysElapsed : 0;
        private int ThisMeal => Today * 24 + hour;
        private bool Hungry => HouseCorgiRules.MealAt(hour) && mealEaten != ThisMeal;

        private static Transform Hero => PlayerStats.Instance ? PlayerStats.Instance.transform : null;
        private bool HeroIsHome => Hero is { } hero && new Rect(floor.xMin - 1.5f, floor.yMin - 1f, floor.width + 3f, floor.height + 3f).Contains(hero.position);

        // ---- the day -------------------------------------------------------------------------------------------------------------------

        private IEnumerator Live()
        {
            yield return null;
            while (true)
            {
                if (HouseCorgiRules.Asleep(hour))
                {
                    yield return Night();
                    continue;
                }
                if (!greeted && HeroIsHome)
                {
                    greeted = true;
                    yield return Greet();
                }
                if (Hungry) yield return Eat();
                Doing = HouseCorgiRules.Next(hour, Random.value, Doing);
                yield return Do(Doing);
            }
        }

        private IEnumerator Do(CorgiDoing what)
        {
            switch (what)
            {
                case CorgiDoing.Stroll:
                    yield return Go(Free(), Walks);
                    break;
                case CorgiDoing.Sniff:
                    yield return Go(Free(), Walks);
                    Show("sniff", 5f);
                    yield return Rest(1.6f);
                    if (Chance(.4f)) Say("sniff");
                    yield return Rest(1.4f);
                    break;
                case CorgiDoing.Look:
                    Show("look", 2f);
                    yield return Rest(Random.Range(1.5f, 3f));
                    break;
                case CorgiDoing.Sit:
                    Show(Chance(.5f) ? "sit" : "pant", 3f);
                    yield return Rest(Random.Range(3f, 6f));
                    break;
                case CorgiDoing.Lie:
                    Show("lie", 1.6f);
                    yield return Rest(Random.Range(5f, 9f));
                    break;
                case CorgiDoing.Flop:
                    Show("flop", 1.4f);
                    yield return Rest(Random.Range(5f, 9f));
                    break;
                case CorgiDoing.Roll:
                    Show("back", 3f);
                    yield return Rest(Random.Range(3f, 5f));
                    break;
                case CorgiDoing.Scratch:
                    Show("scratch", 9f);
                    yield return Rest(1.8f);
                    if (Chance(.4f)) Say("scratch");
                    Show("sit", 3f);
                    yield return Rest(1.2f);
                    break;
                case CorgiDoing.Play:
                    yield return Play();
                    break;
                case CorgiDoing.ChaseTail:
                    yield return ChaseTail();
                    break;
                case CorgiDoing.Bark:
                    yield return Bark(3);
                    break;
                case CorgiDoing.Talk:
                    yield return Talk(HouseCorgiRules.Topic(hour, Sky is SkyKind.Drizzle or SkyKind.Rain or SkyKind.HeavyRain or SkyKind.Storm, Sky is SkyKind.LightSnow or SkyKind.HeavySnow or SkyKind.Cold,
                        Sky == SkyKind.Hot, HouseCorgiRules.Bond, Random.value));
                    break;
            }
        }

        private static SkyKind Sky => DailyCycleSystem.Instance && DailyCycleEnvironmentResolver.ResolveWeatherSystem(DailyCycleSystem.Instance) is { } weather && weather
            ? WeatherSkyRules.Today(weather) : SkyKind.Sunny;

        private IEnumerator Night()
        {
            Doing = CorgiDoing.Sleep;
            if (((Vector2)transform.position - (Vector2)basket.position - InBasket).sqrMagnitude > .02f)
            {
                yield return Go((Vector2)basket.position + Vector2.up * .1f, Walks * .8f);
                if (Far(basket.position))
                {
                    yield return Rest(1f);
                    yield break;
                }
                transform.position = (Vector2)basket.position + InBasket;
                Show("stretch", 2f);
                yield return Rest(1.2f);
            }
            Show("sleep", 1.6f);
            float nextWord = Time.time + Random.Range(5f, 9f);
            while (HouseCorgiRules.Asleep(hour))
            {
                Vector2 nose = (Vector2)transform.position + new Vector2(picture.flipX ? -.35f : .35f, .75f);
                WorldBit.Fly("corgi_z", nose, nose + new Vector2(.4f, .75f), 1.5f, .1f);
                yield return new WaitForSeconds(1.7f);
                if (Time.time < nextWord) continue;
                Say("sleeptalk");
                nextWord = Time.time + Random.Range(14f, 24f);
            }
            Show("stretch", 2.4f);
            yield return Rest(2f);
            yield return Talk("morning");
        }

        private IEnumerator Greet()
        {
            if (Hero is not { } hero) yield break;
            float side = transform.position.x < hero.position.x ? -1f : 1f;
            yield return Go((Vector2)hero.position + new Vector2(side * 1.2f, 0f), Runs);
            yield return Talk("door");
        }

        private IEnumerator Eat()
        {
            int meal = ThisMeal;
            float side = transform.position.x < bowl.transform.position.x ? -1f : 1f;
            if (Inside((Vector2)bowl.transform.position + Vector2.right * (side * .8f)) != (Vector2)bowl.transform.position + Vector2.right * (side * .8f)) side = -side;
            yield return Go((Vector2)bowl.transform.position + new Vector2(side * .8f, .06f), Runs * .8f);
            if (Far(bowl.transform.position)) yield break; // somebody is in the way: it tries again soon
            picture.flipX = side > 0f;
            Say("meal");
            Show("eat", 5f);
            yield return Rest(4.5f);
            mealEaten = meal;
            Tell();
            Show("stand", 4f);
            yield return Rest(1.2f);
        }

        private IEnumerator Play()
        {
            for (int round = 0; round < 3; round++)
            {
                yield return Go((Vector2)ball.transform.position + Vector2.left * (transform.position.x < ball.transform.position.x ? .75f : -.75f), Runs);
                if (Far(ball.transform.position)) yield break;
                picture.flipX = ball.transform.position.x < transform.position.x;
                Show("play", 6f);
                if (round == 0) Say("play");
                yield return Rest(1.1f);
                Vector2 to = Free(), way = Vector2.ClampMagnitude(to - (Vector2)ball.transform.position, 4.5f);
                StartCoroutine(Roll(way));
                yield return Rest(.25f);
            }
            Show("lie", 2f);
            yield return Rest(2.5f);
        }

        private IEnumerator Roll(Vector2 way)
        {
            Sprite[] turns = WorldArt.Frames("corgi_ball");
            Vector2 from = ball.transform.position;
            float length = .5f + way.magnitude * .22f;
            for (float t = 0f; t < length; t += Time.deltaTime)
            {
                float k = 1f - (1f - t / length) * (1f - t / length);
                Vector2 next = Inside(from + way * k);
                if (Blocked(next)) break;
                ball.transform.position = next + Vector2.up * (Mathf.Abs(Mathf.Sin(k * 9f)) * .3f * (1f - k));
                ball.sprite = turns[(int)(k * way.magnitude * 5f) % turns.Length];
                yield return null;
            }
        }

        private IEnumerator ChaseTail()
        {
            Vector2 middle = transform.position;
            Show("walk", 14f);
            for (float t = 0f; t < 2.6f; t += Time.deltaTime)
            {
                float a = t * 9f;
                transform.position = Inside(middle + new Vector2(Mathf.Cos(a) - 1f, Mathf.Sin(a) * .5f) * .22f);
                picture.flipX = Mathf.Sin(a) > 0f;
                yield return null;
            }
            Show("sit", 3f);
            Say("spin");
            yield return Rest(2.5f);
        }

        private IEnumerator Bark(int times)
        {
            Show("bark", 4f);
            for (int i = 0; i < times; i++)
            {
                Sounds.SoundHost.NoiseAt("yip", transform.position);
                yield return new WaitForSeconds(.5f);
            }
            Show("look", 2f);
            yield return Rest(1.4f);
        }

        private IEnumerator Talk(string moment)
        {
            if (Hero is { } hero && HeroIsHome) picture.flipX = hero.position.x < transform.position.x;
            float lasts = Say(moment);
            if (lasts <= 0f)
            {
                Show("face", 1.4f);
                yield return Rest(2f);
                yield break;
            }
            Show("talk", 7f);
            yield return Rest(said.Length * LetterSeconds * .5f);
            Show("face", 1.4f);
            yield return Rest(Mathf.Max(.5f, lasts - said.Length * LetterSeconds * .5f));
        }

        // ---- a hand on the head --------------------------------------------------------------------------------------------------------

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            heroNear = true;
            InteractionManager.Instance?.RegisterCandidate(this, transform, () => heroNear && !Loved, Stroke, priority: Priority);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            heroNear = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
        }

        /// <summary>The hero kneels down and strokes its head. The only thing there is to do with it, and all it wants.</summary>
        public void Stroke()
        {
            if (Loved) return;
            StopAllCoroutines();
            StartCoroutine(BeLoved());
        }

        private IEnumerator BeLoved()
        {
            Loved = true;
            bool slept = HouseCorgiRules.Asleep(hour);
            if (Hero is { } hero) picture.flipX = hero.position.x < transform.position.x;         // the kind hand is drawn on its right
            Show("face", 1.4f);
            float wait = HeroWork.Pat(transform.position);
            yield return new WaitForSeconds(wait);
            Show("love", 7f);
            int bond = HouseCorgiRules.Stroked();
            AnimalPetHeartPopupRunner.EnsureHost().PlayHeart(transform);
            UIManager.Instance?.ShowPrompt($"{HouseCorgiRules.Name} loves that! {AnimalAffectionRules.FormatBondLabel(bond)}");
            quietUntil = 0f;
            if (slept || Chance(.7f)) Say(slept ? "late" : bond >= HouseCorgiRules.FriendFrom && Chance(.4f) ? "friend" : "stroke");
            yield return new WaitForSeconds(LoveSeconds);
            Loved = false;
            greeted = true;
            if (!slept)
            {
                Show("face", 1.4f);
                yield return Rest(1.2f);
            }
            yield return Live();
        }

        // ---- legs, voice and pictures --------------------------------------------------------------------------------------------------

        private void Show(string next, float speed)
        {
            if (pose != next) poseFrom = Time.time;
            pose = next;
            fps = speed;
        }

        // Rests, but not past its bedtime or a full bowl.
        private IEnumerator Rest(float seconds)
        {
            bool slept = HouseCorgiRules.Asleep(hour);
            for (float until = Time.time + seconds; Time.time < until && HouseCorgiRules.Asleep(hour) == slept;) yield return null;
        }

        private IEnumerator Go(Vector2 to, float pace)
        {
            to = Inside(to);
            float half = WorldBodies.HalfWidth("corgi_stand", picture.sprite.bounds.size.x);
            Show("walk", pace > 2f ? 14f : 8f);
            float stuck = 0f;
            while (((Vector2)transform.position - to).sqrMagnitude > .004f && stuck < .25f)
            {
                Vector2 from = transform.position, step = Vector2.MoveTowards(from, to, pace * Time.deltaTime), next = WorldBodies.RoundHero(half, from, step, to);
                // The hero stands on the very spot it was going to: beside them is near enough, or it would tread there for as long as they stay.
                bool taken = next != step && WorldBodies.WalksIntoHero(from, to, half);
                if (Mathf.Abs(to.x - from.x) > .05f) picture.flipX = to.x < from.x;
                if (Shut(next))
                {
                    // Along whatever stands in the way.
                    Vector2 along = Mathf.Abs(to.x - from.x) > .1f && !Shut(new Vector2(next.x, from.y)) ? new Vector2(next.x, from.y) : new Vector2(from.x, next.y);
                    next = Shut(along) ? from : along;
                }

                bool Shut(Vector2 spot) => Blocked(spot) && !Blocked(from) || WorldBodies.WalksIntoHero(from, spot, half);
                stuck = (taken || (next - from).sqrMagnitude < 1e-7f) && Time.deltaTime > 0f ? stuck + Time.deltaTime : 0f;
                transform.position = next;
                yield return null;
            }
            Show("stand", 4f);
        }

        // Too far off to be at it.
        private bool Far(Vector2 thing) => ((Vector2)transform.position - thing).sqrMagnitude > 1.21f;

        private Vector2 Inside(Vector2 spot) => new(Mathf.Clamp(spot.x, floor.xMin, floor.xMax), Mathf.Clamp(spot.y, floor.yMin, floor.yMax));

        // What stands in the room and is solid. It walks round the hero (WorldBodies), and its basket is no obstacle to it.
        private static bool Blocked(Vector2 spot) => Physics2D.OverlapCircleAll(spot + Vector2.up * .1f, Body).Any(c => !c.isTrigger && !c.CompareTag("Player") && !c.GetComponentInParent<PlayerStats>());

        private Vector2 Free()
        {
            Vector2 spot = floor.center;
            for (int i = 0; i < 24; i++)
            {
                spot = new Vector2(Random.Range(floor.xMin, floor.xMax), Random.Range(floor.yMin, floor.yMax));
                if (!Blocked(spot)) return spot;
            }
            return spot;
        }

        // The basket goes into a corner that nothing else uses.
        private Vector2 Corner(out float inward)
        {
            float left = floor.xMin + .4f, right = floor.xMax - .4f, low = floor.yMin + .15f, high = floor.yMax - .4f;
            var corners = new List<Vector2> { new(right, low), new(left, low), new(right, high), new(left, high) };
            for (float x = right - 1.5f; x > left; x -= 1.5f) corners.Add(new Vector2(x, low));
            float middle = floor.center.x;
            foreach (Vector2 spot in corners)
            {
                inward = spot.x > middle ? -1f : 1f;
                Vector2 from = spot + new Vector2(inward * .9f, .5f);
                if (!Physics2D.OverlapBoxAll(from, new Vector2(3.9f, 1.1f), 0f).Any(c => !c.CompareTag("Player") && !c.GetComponentInParent<PlayerStats>())) return spot;
            }
            inward = -1f;
            return corners[0];
        }

        private static bool Chance(float share) => Random.value < share;

        /// <summary>Says something fitting, one voice at a time. Tells how long the words stay; 0 when it keeps quiet.</summary>
        private float Say(string moment)
        {
            if (!HeroIsHome || Time.time < quietUntil || HeroSpeechBubbleSingleActiveGuardRules.HasActiveBubble) return 0f;
            string words = HouseCorgiRules.Pick(moment, Random.value, said);
            if (words == null) return 0f;
            said = words;
            float lasts = 2.2f + words.Length * .045f;
            quietUntil = Time.time + lasts + 1f;
            HeroSpeechBubbleVisualRules.Spawn(mouth, words, lasts);
            StartCoroutine(Voice(words));
            return lasts;
        }

        private IEnumerator Voice(string words)
        {
            for (int i = 0; i < words.Length; i += 2)
            {
                RetroTextBlip.Speak(voice, words[i], 1.45f);
                yield return new WaitForSecondsRealtime(LetterSeconds);
            }
        }
    }
}
