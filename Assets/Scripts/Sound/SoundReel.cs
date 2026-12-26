using UnityEngine;

namespace FantasyMerchant.Sounds
{
    /// <summary>
    /// Plays one tune or air without end. Two sources take turns, and the second begins on the very sample where the body of the first
    /// is over: a tune still rings out under its own beginning, and an air fades from its end into its beginning, so no seam is heard.
    /// </summary>
    public sealed class SoundReel
    {
        private const double Lead = .06, Late = .4;
        private readonly GameObject home;
        private readonly AudioSource[] heads = new AudioSource[2];
        private AudioLowPassFilter wall;
        private AudioClip clip;
        private double origin, next;
        private float from;
        private int turn;
        private bool begun, waiting;

        public SoundRow Row { get; private set; }
        /// <summary>How loud it is now, 0 to 1, before the table's own loudness.</summary>
        public float Level { get; private set; }
        /// <summary>How loud it is meant to be.</summary>
        public float Goal { get; private set; }
        public float Pace { get; private set; }
        /// <summary>How often its body has come round.</summary>
        public int Rounds { get; private set; }
        public bool Playing => begun && (heads[0].isPlaying || heads[1].isPlaying);
        /// <summary>Nothing of it can be heard, and nothing is meant to be.</summary>
        public bool Over => Goal <= 0f && Level <= 0f;
        /// <summary>How far into the body it is, in seconds.</summary>
        public float Position => begun ? Mathf.Repeat((float)(AudioSettings.dspTime - origin), Row.Seconds) : from;

        public SoundReel(Transform parent, string name)
        {
            home = new GameObject(name);
            home.transform.SetParent(parent, false);
            for (int i = 0; i < heads.Length; i++) heads[i] = SoundHost.Head(home, 0);
        }

        public void Begin(SoundRow row, AudioClip what, float at = 0f)
        {
            Stop();
            Row = row;
            clip = what;
            from = at < row.Seconds ? at : 0f;
            Level = 0f;
            Rounds = 0;
            foreach (AudioSource head in heads) head.clip = clip;
        }

        /// <summary>Goes to this loudness within so many seconds.</summary>
        public void Go(float to, float within)
        {
            Goal = to;
            Pace = within <= 0f ? 1000f : 1f / within;
        }

        public void Stop()
        {
            foreach (AudioSource head in heads) head.Stop();
            begun = false;
        }

        /// <summary>Behind a wall only the low part of a sound is left.</summary>
        public void Behind(bool walls)
        {
            if (!walls && !wall) return;
            if (!wall)
            {
                wall = home.AddComponent<AudioLowPassFilter>();
                wall.cutoffFrequency = 950f;
            }
            if (wall.enabled != walls) wall.enabled = walls;
        }

        public void Step(float delta, float gain)
        {
            Level = Mathf.MoveTowards(Level, Goal, delta * Pace);
            if (Row == null || !clip) return;
            if (Over)
            {
                if (begun) Stop();
                return;
            }
            float loud = Level * Row.Loud * gain * SoundHost.Room;
            foreach (AudioSource head in heads) head.volume = loud;
            if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
            if (clip.loadState != AudioDataLoadState.Loaded) return;

            double now = AudioSettings.dspTime;
            if (begun && waiting && now >= next)
            {
                turn = 1 - turn;
                next += Row.Seconds;
                waiting = false;
                Rounds++;
            }
            // The computer slept over the turn, or another speaker was plugged in and everything fell silent.
            if (!begun || now > next + Late || now < next - Row.Seconds - Late || !Playing && now > next - Row.Seconds + from + Late)
            {
                if (begun) from = Position;
                Start(now);
            }
            if (waiting || now < next - Row.Seconds + (clip.length - Row.Seconds) + .2) return; // the other one still rings
            AudioSource other = heads[1 - turn];
            other.Stop();
            other.time = 0f;
            other.PlayScheduled(next);
            waiting = true;
        }

        private void Start(double now)
        {
            foreach (AudioSource head in heads) head.Stop();
            turn = 0;
            heads[0].time = Mathf.Min(from, clip.length - .05f);
            heads[0].PlayScheduled(now + Lead);
            origin = now + Lead - from;
            next = origin + Row.Seconds;
            begun = true;
            waiting = false;
        }

        /// <summary>After the sound card has been changed everything has to be started anew, from where it was.</summary>
        public void Again()
        {
            if (begun) from = Position;
            begun = false;
        }
    }
}
