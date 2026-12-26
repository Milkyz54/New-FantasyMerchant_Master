using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>The voice of the game: short soft tones while words appear, as on old handhelds. The tone itself is the noise "blip" of the sound table.</summary>
    public static class RetroTextBlip
    {
        private const float Usual = .8f;

        /// <summary>Speaks one letter. Spaces and stops are silent, and the pitch wanders a little with the letter.</summary>
        public static void Speak(AudioSource voice, char letter, float pitch = 1f)
        {
            if (!voice || !char.IsLetterOrDigit(letter)) return;
            Sounds.SoundHost.Noise("blip", 1f, Usual * pitch * (1f + (char.ToLowerInvariant(letter) % 7 - 3) * .035f));
        }
    }
}
