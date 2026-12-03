using System.Collections.Generic;

namespace FantasyMerchant.Tools
{
    /// <summary>
    /// V9 PERF-1 — turns a run of frame durations into the few numbers worth reading.
    /// Pure maths with no Unity calls so it can be tested; the sampling itself lives in
    /// <c>MonsterLoadFrameProbe</c>.
    ///
    /// Averages alone hide stutter: a run that averages 60 FPS can still hitch badly a few times,
    /// and a hitch is what a player actually feels. Hence the worst-1% figure and the hitch count.
    /// </summary>
    public static class FrameTimeSampleRules
    {
        /// <summary>A frame longer than this is below 30 FPS. A general reference point for
        /// "the player would notice", not a target this project has ever committed to.</summary>
        public const float HitchMs = 33.34f;

        public static float AverageMs(IReadOnlyList<float> samplesMs)
        {
            if (samplesMs == null || samplesMs.Count == 0)
            {
                return 0f;
            }

            float sum = 0f;
            for (int i = 0; i < samplesMs.Count; i++)
            {
                sum += samplesMs[i];
            }

            return sum / samplesMs.Count;
        }

        public static float MaxMs(IReadOnlyList<float> samplesMs)
        {
            if (samplesMs == null || samplesMs.Count == 0)
            {
                return 0f;
            }

            float worst = samplesMs[0];
            for (int i = 1; i < samplesMs.Count; i++)
            {
                if (samplesMs[i] > worst)
                {
                    worst = samplesMs[i];
                }
            }

            return worst;
        }

        /// <summary>
        /// Mean of the worst 1% of frames (at least one). The usual "1% low" figure: it says how
        /// bad the rough moments were, which an overall average washes out.
        /// </summary>
        public static float WorstOnePercentAverageMs(IReadOnlyList<float> samplesMs)
        {
            if (samplesMs == null || samplesMs.Count == 0)
            {
                return 0f;
            }

            var sorted = new List<float>(samplesMs);
            sorted.Sort();

            int take = sorted.Count / 100;
            if (take < 1)
            {
                take = 1;
            }

            float sum = 0f;
            for (int i = sorted.Count - take; i < sorted.Count; i++)
            {
                sum += sorted[i];
            }

            return sum / take;
        }

        public static int CountHitches(IReadOnlyList<float> samplesMs, float thresholdMs)
        {
            if (samplesMs == null)
            {
                return 0;
            }

            int count = 0;
            for (int i = 0; i < samplesMs.Count; i++)
            {
                if (samplesMs[i] > thresholdMs)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>Frames per second for a frame duration. 0 in, 0 out - never divides by zero.</summary>
        public static float ToFps(float frameMs)
        {
            return frameMs <= 0f ? 0f : 1000f / frameMs;
        }
    }
}
