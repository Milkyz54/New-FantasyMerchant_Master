using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>The voice of the game: short square tones while words appear, as on old handhelds. Nothing is recorded, the tone is made here.</summary>
    public static class RetroTextBlip
    {
        private const int Rate = 22050;
        private const float Seconds = .045f;
        private static AudioClip clip;

        public static AudioClip Clip
        {
            get
            {
                if (clip) return clip;
                var wave = new float[(int)(Rate * Seconds)];
                for (int i = 0; i < wave.Length; i++)
                {
                    float t = (float)i / Rate, fade = Mathf.Min(1f, i / 40f) * Mathf.Pow(1f - (float)i / wave.Length, 1.4f);
                    wave[i] = (Mathf.Repeat(t * 420f, 1f) < .25f ? 1f : -.33f) * fade * .30f;
                }
                clip = AudioClip.Create("RetroTextBlip", wave.Length, 1, Rate, false);
                clip.SetData(wave, 0);
                return clip;
            }
        }

        /// <summary>Speaks one letter. Spaces and stops are silent, and the pitch wanders a little with the letter.</summary>
        public static void Speak(AudioSource voice, char letter, float pitch = 1f)
        {
            if (!voice || !char.IsLetterOrDigit(letter)) return;
            voice.pitch = pitch * (1f + (char.ToLowerInvariant(letter) % 7 - 3) * .035f);
            voice.PlayOneShot(Clip, .5f);
        }
    }
}
