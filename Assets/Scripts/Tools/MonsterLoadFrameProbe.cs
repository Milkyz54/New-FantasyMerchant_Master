using System.Collections.Generic;
using FantasyMerchant.Combat.Dungeon;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Tools
{
    /// <summary>
    /// V9 PERF-1 — measures frame time while monsters are chasing, because nobody ever has.
    ///
    /// The checkpoint for "frame rate with 30 monsters" was ticked by decision, not by measurement:
    /// the owner had never reached floor 10, and an automated test cannot stand in for this. The
    /// floor-skip hotkey (Shift + /) now reaches floor 10, so the one missing piece is a readout.
    ///
    /// Press F7 in Play Mode to sample for ten seconds and print the result. Measures only; it
    /// changes nothing in the scene and spawns nothing of its own, so the number describes the real
    /// fight rather than a rig built for the test.
    /// </summary>
    public class MonsterLoadFrameProbe : MonoBehaviour
    {
        private const float SampleSeconds = 10f;

        [SerializeField] private KeyCode hotKey = KeyCode.F7;

        private readonly List<float> samplesMs = new List<float>(1024);
        private bool sampling;
        private float sampleEndsAt;
        private int monstersAtStart;
        private int monstersPeak;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (FindFirstObjectByType<MonsterLoadFrameProbe>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(MonsterLoadFrameProbe));
            DontDestroyOnLoad(go);
            go.AddComponent<MonsterLoadFrameProbe>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(hotKey))
            {
                if (sampling)
                {
                    Finish("stopped early");
                }
                else
                {
                    Begin();
                }

                return;
            }

            if (!sampling)
            {
                return;
            }

            // unscaledDeltaTime: a pause or slow-motion must not read as a performance problem.
            samplesMs.Add(Time.unscaledDeltaTime * 1000f);

            int alive = CountMonsters();
            if (alive > monstersPeak)
            {
                monstersPeak = alive;
            }

            if (Time.unscaledTime >= sampleEndsAt)
            {
                Finish("complete");
            }
        }

        private void Begin()
        {
            samplesMs.Clear();
            monstersAtStart = CountMonsters();
            monstersPeak = monstersAtStart;
            sampling = true;
            sampleEndsAt = Time.unscaledTime + SampleSeconds;

            // The host is DontDestroyOnLoad, so gameObject.scene is "DontDestroyOnLoad" and never
            // the floor being measured. The active scene is the one worth naming in the result.
            Debug.Log($"[PERF-1] Sampling {SampleSeconds:0}s in scene '{SceneManager.GetActiveScene().name}'. " +
                      $"Monsters alive right now: {monstersAtStart}. " +
                      "Keep playing - fight them, let them chase. Press F7 again to stop early.");
        }

        private void Finish(string reason)
        {
            sampling = false;

            if (samplesMs.Count == 0)
            {
                Debug.Log("[PERF-1] No frames sampled.");
                return;
            }

            float avg = FrameTimeSampleRules.AverageMs(samplesMs);
            float worstOnePercent = FrameTimeSampleRules.WorstOnePercentAverageMs(samplesMs);
            float worst = FrameTimeSampleRules.MaxMs(samplesMs);
            int hitches = FrameTimeSampleRules.CountHitches(samplesMs, FrameTimeSampleRules.HitchMs);

            Debug.Log(
                $"[PERF-1] {reason} | frames={samplesMs.Count} | monsters start={monstersAtStart} peak={monstersPeak}\n" +
                $"  average   {avg:0.00} ms  ({FrameTimeSampleRules.ToFps(avg):0.0} FPS)\n" +
                $"  worst 1%  {worstOnePercent:0.00} ms  ({FrameTimeSampleRules.ToFps(worstOnePercent):0.0} FPS)\n" +
                $"  worst     {worst:0.00} ms  ({FrameTimeSampleRules.ToFps(worst):0.0} FPS)\n" +
                $"  hitches over {FrameTimeSampleRules.HitchMs:0.0} ms (under 30 FPS): {hitches}\n" +
                "  Editor numbers run below a built player - read them as a floor, not the real figure.");
        }

        private static int CountMonsters()
        {
            SimpleEnemy[] all = FindObjectsByType<SimpleEnemy>(
                FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            return all != null ? all.Length : 0;
        }
    }
}
