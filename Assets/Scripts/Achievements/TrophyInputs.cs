using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Where the hall asks for the settings of the game. It has none of its own. The next phase puts the real ones here (the setting for less motion and the
    /// loudness of the noises); until then nothing moves less and the sounds play at their own soft level.
    /// </summary>
    public static class TrophyInputs
    {
        public static Func<bool> LessMotion { get; set; } = () => false;
        public static Func<float> Loudness { get; set; } = () => 1f;

        internal static bool Calm => LessMotion != null && LessMotion();
        internal static float Loud => Loudness == null ? 1f : Mathf.Clamp01(Loudness());

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Forget()
        {
            LessMotion = () => false;
            Loudness = () => 1f;
        }
    }

    /// <summary>The sounds of the hall: Resources/Achievements/Sounds, made by Doc/Dev/Achievements/Sound. A missing one is silence.</summary>
    public static class TrophySounds
    {
        public const string Folder = "Achievements/Sounds/";
        public const string Earned = "earned", Special = "special", Last = "last", Open = "open", Group = "group", Choose = "choose", Look = "look";
        public static readonly string[] All = { Earned, Special, Last, Open, Group, Choose, Look };

        private static readonly Dictionary<string, AudioClip> clips = new();
        private static AudioSource voice;

        /// <summary>What was played last, for the tests.</summary>
        public static string Heard { get; private set; }

        public static AudioClip Clip(string name) => clips.TryGetValue(name, out AudioClip known) && known ? known : clips[name] = Resources.Load<AudioClip>(Folder + name);

        public static void Play(string name)
        {
            Heard = name;
            AudioClip clip = Clip(name);
            float loud = TrophyInputs.Loud;
            if (!clip || loud <= 0f || !Application.isPlaying) return;
            if (!voice)
            {
                var host = new GameObject("__TrophyVoice");
                UnityEngine.Object.DontDestroyOnLoad(host);
                voice = host.AddComponent<AudioSource>();
                voice.playOnAwake = false;
                voice.spatialBlend = 0f;
                voice.ignoreListenerPause = true;                                                   // the game stands still while the hall is open
            }

            voice.PlayOneShot(clip, loud);
        }
    }
}
