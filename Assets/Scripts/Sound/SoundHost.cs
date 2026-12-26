using System.Collections;
using System.Collections.Generic;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Sounds
{
    /// <summary>
    /// The ear and the voice of the game (owner 2026-12-26): one tune for every place, the air of that place around it, the calls of what
    /// lives there, and every short noise. One object that stays through all scenes; it looks at the game and never changes it.
    /// How loud all of it is together is the player's choice on the settings page (<see cref="UI.GameSettings.Sound"/>).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SoundHost : MonoBehaviour
    {
        private const int Voices = 18;
        private const float Again = .045f, AirFade = 1.4f, Remember = 240f, Side = 11f;

        private static SoundHost live;

        /// <summary>A machine that tests the game by itself, without a window, plays everything and keeps quiet about it.</summary>
        internal static float Room { get; private set; } = 1f;

        private readonly List<SoundReel> leaving = new(), idle = new();
        private readonly Dictionary<string, SoundReel> airs = new();
        private readonly Dictionary<string, (float At, float Left)> kept = new();
        private readonly Dictionary<string, float> heard = new();
        private readonly AudioSource[] voices = new AudioSource[Voices];
        private readonly List<(float At, string Id, float Loud, float Pitch, float Pan)> later = new();
        private readonly SoundSenses senses = new();
        private readonly SoundCreatures creatures = new();
        private readonly SoundHands hands = new();
        private readonly SoundSteps steps = new();
        private SoundWatch watch;
        private readonly System.Random dice = new();
        private AudioSource piece;
        private SoundReel tune;
        private string wanted;
        private float tuneFrom, tuneFade, duck = 1f, duckTo = 1f, duckUntil, nextAir, nextScan, nextCreature, pieceOut;
        private bool logo;
        private IReadOnlyList<SoundCall> calls;
        private float[] due = System.Array.Empty<float>();
        private int voice;

        /// <summary>The tune that is meant to be heard now, or null.</summary>
        public static string Tune => live ? live.wanted : null;
        /// <summary>True while that tune really comes out of the speakers.</summary>
        public static bool TunePlays => live && live.tune is { Playing: true, Level: > 0f };
        /// <summary>The short piece that is heard now, or null.</summary>
        public static string PieceNow => live && live.piece.isPlaying && live.piece.clip ? live.piece.clip.name : null;
        /// <summary>The last noise that was asked for, and how many there have been.</summary>
        public static string LastNoise { get; private set; }
        public static int Noises { get; private set; }
        /// <summary>Told the name of every noise and every short piece in the moment it begins.</summary>
        public static event System.Action<string> Sounded;

        /// <summary>Where the hero stands and listens.</summary>
        public static Vector2 Ear => live ? live.senses.Ear : default;

        /// <summary>How many seconds ago this noise was heard last.</summary>
        public static float Since(string id) => live && live.heard.TryGetValue(id, out float at) ? Time.unscaledTime - at : float.MaxValue;

        /// <summary>How much of an air is heard now, 0 to 1.</summary>
        public static float Air(string id) => live && live.airs.TryGetValue(id, out SoundReel reel) ? reel.Level : 0f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Begin()
        {
            if (live) return;
            live = new GameObject("SoundHost").AddComponent<SoundHost>();
            DontDestroyOnLoad(live.gameObject);
        }

        /// <summary>A source as this game uses them: flat, silent until told, and never the camera's business.</summary>
        internal static AudioSource Head(GameObject home, int priority)
        {
            AudioSource head = home.AddComponent<AudioSource>();
            head.playOnAwake = false;
            head.spatialBlend = 0f;
            head.dopplerLevel = 0f;
            head.priority = priority;
            return head;
        }

        private void Awake()
        {
            Room = Application.isBatchMode ? 0f : 1f;
            gameObject.AddComponent<AudioListener>();
            piece = Head(gameObject, 8);
            for (int i = 0; i < voices.Length; i++) voices[i] = Head(gameObject, 96);
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.activeSceneChanged += OnActiveSceneChanged;
            AudioSettings.OnAudioConfigurationChanged += OnSpeakerChanged;
            OneEar();
            watch = new SoundWatch(hands);
            watch.Begin();
            Arrive(SceneManager.GetActiveScene().name);
        }

        private void OnDestroy()
        {
            watch.End();
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.activeSceneChanged -= OnActiveSceneChanged;
            AudioSettings.OnAudioConfigurationChanged -= OnSpeakerChanged;
        }

        // All that must be heard at once is fetched one by one, so that the first blow of a fight does not have to wait for its own sound.
        private IEnumerator Start()
        {
            foreach (SoundRow row in SoundTable.All.Values)
            {
                if (row.Kind is not (SoundKind.Noise or SoundKind.Piece)) continue;
                AudioClip clip = SoundTable.Clip(row);
                if (clip && clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
                yield return null;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => OneEar();

        private void OnActiveSceneChanged(Scene before, Scene now) => Arrive(now.name);

        private void OnSpeakerChanged(bool changed)
        {
            tune?.Again();
            foreach (SoundReel reel in leaving) reel.Again();
            foreach (SoundReel reel in airs.Values) reel.Again();
        }

        // Only the home scene's camera has an ear of its own. This one is in every scene, and two would argue.
        private void OneEar()
        {
            foreach (AudioListener ear in FindObjectsByType<AudioListener>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (ear.gameObject != gameObject) ear.enabled = false;
        }

        private void Arrive(string scene)
        {
            senses.Arrive(scene);
            calls = null;
            later.Clear();
            hands.Arrive();
            watch.Arrive(scene);
            nextAir = 0f;
            nextScan = Time.unscaledTime + 1.2f;
            nextCreature = Time.unscaledTime + 3f;
        }

        private void Update()
        {
            float now = Time.unscaledTime, delta = Mathf.Min(Time.unscaledDeltaTime, .1f);
            senses.Update();
            Studio();
            hands.Update();
            watch.Update(senses.Scene);
            steps.Update(senses.Scene, senses.Around);
            SoundDeeds.Update();
            Turn(SoundRules.Tune(senses.Scene), now);
            if (pieceOut > 0f)
            {
                piece.volume -= delta / pieceOut;
                if (piece.volume <= 0f) piece.Stop();
                if (!piece.isPlaying) pieceOut = 0f;
            }
            duck = Mathf.MoveTowards(duck, now < duckUntil ? duckTo : 1f, delta * (now < duckUntil ? 5f : .8f));
            if (tune != null && now >= tuneFrom && tune.Goal <= 0f) tune.Go(1f, tuneFade);
            tune?.Step(delta, duck);
            for (int i = leaving.Count - 1; i >= 0; i--)
            {
                leaving[i].Step(delta, duck);
                if (!leaving[i].Over) continue;
                idle.Add(leaving[i]);
                leaving.RemoveAt(i);
            }
            Breathe(now, delta);
            Call(now);
            for (int i = later.Count - 1; i >= 0; i--)
            {
                var (at, id, loud, pitch, pan) = later[i];
                if (now < at) continue;
                later.RemoveAt(i);
                Sound(id, loud, pitch, pan);
            }
        }

        // The studio's name is written to a piece of its own. Whoever presses a key goes on to the title at once, and the piece goes with the name.
        private void Studio()
        {
            bool written = StudioLogoScene.Clock > 0f;
            if (written && !logo) Piece("logo");
            if (logo && (!written || !StudioLogoScene.Covers && StudioLogoScene.Clock < StudioLogoRules.Leaves) && PieceNow == "logo") EndPiece(1.2f);
            logo = written;
        }

        // ---- the tune ------------------------------------------------------------------------------------------------------------------------
        private void Turn(string id, float now)
        {
            if (id == wanted) return;
            string before = wanted;
            wanted = id;
            SoundTurn turn = SoundTurn.Between(before, id);
            if (tune != null)
            {
                kept[tune.Row.Id] = (tune.Position, now);
                tune.Go(0f, turn.Out);
                leaving.Add(tune);
                tune = null;
            }
            SoundRow row = SoundTable.Find(id);
            if (row == null) return;
            tuneFrom = now + turn.Wait;
            tuneFade = turn.In;
            int back = leaving.FindIndex(one => one.Row.Id == id && one.Level > 0f);
            if (back >= 0) // it had not quite gone yet
            {
                tune = leaving[back];
                leaving.RemoveAt(back);
                tuneFrom = now;
                return;
            }
            if (idle.Count > 0)
            {
                tune = idle[idle.Count - 1];
                idle.RemoveAt(idle.Count - 1);
            }
            else tune = new SoundReel(transform, "Tune");
            // Whoever steps out of a shop hears the market go on where it was, not from its first bar every time.
            float at = SoundTurn.GoesOn(id) && kept.TryGetValue(id, out var was) && now - was.Left < Remember ? was.At : 0f;
            tune.Begin(row, SoundTable.Clip(row), at);
        }

        // ---- the air and what calls in it ----------------------------------------------------------------------------------------------------
        private void Breathe(float now, float delta)
        {
            bool look = now >= nextAir;
            if (look)
            {
                nextAir = now + .2f;
                senses.Around.Fire = creatures.Fire(senses.Ear);
            }
            foreach (string id in SoundRules.Airs)
            {
                airs.TryGetValue(id, out SoundReel reel);
                if (look)
                {
                    float level = SoundRules.Air(id, senses.Scene, senses.Around);
                    if (level > .01f && (reel == null || reel.Over))
                    {
                        SoundRow row = SoundTable.Find(id);
                        if (row == null) continue;
                        if (reel == null) airs[id] = reel = new SoundReel(transform, "Air " + id);
                        reel.Begin(row, SoundTable.Clip(row), row.Seconds * (float)dice.NextDouble());
                    }
                    if (reel != null)
                    {
                        reel.Go(level > .01f ? level : 0f, AirFade);
                        reel.Behind(!senses.Scene.Outdoors && !senses.Scene.Dungeon);
                    }
                }
                reel?.Step(delta, .5f + .5f * duck);
            }
            if (!look || !senses.Flashed()) return;
            bool near = dice.NextDouble() < .5;
            later.Add((now + Between(near ? .35f : 1.2f, near ? .9f : 2.6f), near ? "thunder" : "thunder_far", Between(.75f, 1f), Between(.92f, 1.05f), Between(-.4f, .4f)));
        }

        private void Call(float now)
        {
            IReadOnlyList<SoundCall> here = SoundRules.Calls(senses.Scene, senses.Around);
            if (!ReferenceEquals(here, calls))
            {
                calls = here;
                due = new float[here.Count];
                for (int i = 0; i < due.Length; i++) due[i] = now + Between(.15f, 1f) * SoundRules.Pause(here[i], senses.Around.Winter);
            }
            for (int i = 0; i < due.Length; i++)
            {
                if (now < due[i]) continue;
                SoundCall call = here[i];
                due[i] = now + Between(.45f, 1.55f) * SoundRules.Pause(call, senses.Around.Winter);
                string id = call.Ids[dice.Next(call.Ids.Length)];
                float loud = call.Loud * Between(.55f, 1f), pitch = Between(.96f, 1.05f), pan = Between(-.7f, .7f);
                Sound(id, loud, pitch, pan);
                // One bird is often heard twice from the same branch.
                if (id.StartsWith("bird", System.StringComparison.Ordinal) && dice.NextDouble() < .45) later.Add((now + Between(1f, 1.9f), id, loud * .9f, pitch, pan));
            }
            if (now >= nextScan && !senses.Scene.Told)
            {
                creatures.Scan();
                nextScan = now + 14f;
            }
            if (now < nextCreature) return;
            nextCreature = now + 1f;
            if (senses.Scene.Told || !creatures.TryPick(senses.Ear, (float)dice.NextDouble(), out string voiceId, out float high, out Vector2 at, out int crowd)) return;
            nextCreature = now + Between(4f, 9f) / Mathf.Sqrt(Mathf.Min(crowd, 6));
            Heard(voiceId, at, Between(.6f, 1f), high * Between(.94f, 1.07f), 2f, SoundCreatures.Earshot);
        }

        private float Between(float a, float b) => Mathf.Lerp(a, b, (float)dice.NextDouble());

        // ---- short noises -----------------------------------------------------------------------------------------------------------------------
        /// <summary>Lets a noise be heard once. The same one twice in the same moment is heard once only.</summary>
        public static void Noise(string id, float loud = 1f, float pitch = 1f, float pan = 0f)
        {
            if (live) live.Sound(id, loud, pitch, pan);
        }

        /// <summary>The same, but from a place in the world: softer the farther it is from the hero, and from its own side.</summary>
        public static void NoiseAt(string id, Vector2 where, float loud = 1f, float pitch = 1f)
        {
            if (live) live.Heard(id, where, loud, pitch, 3.5f, 15f);
        }

        /// <summary>A short piece of music. The place's own tune steps back until it is over.</summary>
        public static void Piece(string id)
        {
            SoundRow row = SoundTable.Find(id);
            if (!live || row == null || live.pieceOut <= 0f && SoundRules.GivesWay(id, PieceNow)) return;
            live.piece.Stop();
            live.piece.clip = SoundTable.Clip(row);
            live.piece.volume = row.Loud * Room;
            live.piece.Play();
            live.pieceOut = 0f;
            Sounded?.Invoke(id);
            Hush(.12f, row.Seconds);
        }

        /// <summary>Ends a short piece before its time, within so many seconds.</summary>
        public static void EndPiece(float within = .35f)
        {
            if (!live || live.pieceOut > 0f || !live.piece.isPlaying) return;
            live.pieceOut = Mathf.Max(.01f, within);
            live.duckUntil = 0f;
        }

        /// <summary>The tune steps back to this much of itself for so many seconds.</summary>
        public static void Hush(float to, float seconds)
        {
            if (!live) return;
            live.duckTo = to;
            live.duckUntil = Time.unscaledTime + seconds;
        }

        private void Heard(string id, Vector2 where, float loud, float pitch, float whole, float gone)
        {
            float near = SoundRules.Reach(Vector2.Distance(senses.Ear, where), whole, gone);
            if (near > .01f) Sound(id, loud * near, pitch, Mathf.Clamp((where.x - senses.Ear.x) / Side, -1f, 1f) * .75f);
        }

        private void Sound(string id, float loud, float pitch, float pan)
        {
            SoundRow row = SoundTable.Find(id);
            float now = Time.unscaledTime;
            if (row == null || heard.TryGetValue(id, out float last) && now - last < Again) return;
            heard[id] = now;
            LastNoise = id;
            Noises++;
            Sounded?.Invoke(id);
            AudioClip clip = SoundTable.Clip(row);
            if (!clip) return;
            for (int i = 0; i < voices.Length && voices[voice].isPlaying; i++) voice = (voice + 1) % voices.Length;
            AudioSource one = voices[voice];
            voice = (voice + 1) % voices.Length;
            one.Stop();
            one.clip = clip;
            one.volume = Mathf.Clamp01(row.Loud * loud) * Room;
            one.pitch = pitch;
            one.panStereo = pan;
            one.Play();
        }
    }
}
