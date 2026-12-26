using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Sounds
{
    /// <summary>
    /// What somebody says in a window comes letter by letter, with the small tones of an old handheld's buttons (owner 2026-12-26: no voices, only
    /// that). The label has all of its words from the beginning, only the rest of them is not drawn yet: no word jumps to the next line, and nobody
    /// who reads the label has to know. A click or a key shows all of them at once. Serves both kinds of text the game uses.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SpokenWords : BaseMeshEffect
    {
        public const float LettersPerSecond = 40f;
        /// <summary>The money lender speaks deep down, as in his letter.</summary>
        public const string Ape = "Ape";
        private const int All = 99999;
        private const float Deaf = .15f;

        private Text plain;
        private TMP_Text rich;
        private string words = string.Empty;
        private float since, voice = 1f;
        private int shown = All;

        /// <summary>True until the last letter is there.</summary>
        public bool Speaks => shown < words.Length;

        /// <summary>How many letters are drawn.</summary>
        public int Letters => Mathf.Min(shown, words.Length);

        /// <summary>Lets the words of this label be spoken from the first one on.</summary>
        /// <param name="who">Whose words they are. Everybody has a tone of their own, a little higher or lower.</param>
        public static void Say(Graphic label, string who = null)
        {
            if (!label || !Application.isPlaying) return;
            if (!label.TryGetComponent(out SpokenWords spoken)) spoken = label.gameObject.AddComponent<SpokenWords>();
            spoken.plain = label as Text;
            spoken.rich = label as TMP_Text;
            spoken.Begin(Tone(who));
        }

        /// <summary>Everybody's own tone, between .88 and 1.16 of the usual one.</summary>
        public static float Tone(string who)
        {
            if (string.IsNullOrWhiteSpace(who)) return 1f;
            if (who == Ape) return .5f;
            int sum = 0;
            foreach (char c in who.Trim()) sum = (sum * 31 + char.ToLowerInvariant(c)) % 9973;
            return .88f + .28f * (sum % 8) / 7f;
        }

        private void Begin(float tone)
        {
            words = FantasyMerchant.UI.GameLanguage.Drawn(plain ? plain.text : rich ? rich.text : null) ?? string.Empty;
            voice = tone;
            since = 0f;
            enabled = true;
            Show(0);
        }

        private void Update()
        {
            if (!Speaks) return;
            since += Mathf.Min(Time.unscaledDeltaTime, .1f);
            if (since > Deaf && Input.anyKeyDown)
            {
                Show(All);
                return;
            }
            int now = Mathf.Min(words.Length, (int)(since * LettersPerSecond));
            if (now == shown) return;
            // Every second letter sounds; spaces and stops are silent.
            for (int i = shown; i < now; i++)
                if (i % 2 == 0 && char.IsLetterOrDigit(words[i])) SoundHost.Noise("blip", 1f, voice * (1f + (char.ToLowerInvariant(words[i]) % 7 - 3) * .03f));
            Show(now >= words.Length ? All : now);
        }

        protected override void OnDisable()
        {
            Show(All);
            base.OnDisable();
        }

        private void Show(int letters)
        {
            shown = letters;
            if (rich) rich.maxVisibleCharacters = letters;
            if (plain) plain.SetVerticesDirty();
        }

        // The letters of the plain kind of text lie one after the other. When its edge has been drawn already, there are two rows of them.
        public override void ModifyMesh(VertexHelper vh)
        {
            if (!plain || !Speaks || words.Length == 0) return;
            int corners = vh.currentVertCount, letters = 0, before = 0;
            for (int i = 0; i < words.Length; i++)
            {
                if (char.IsWhiteSpace(words[i])) continue;
                letters++;
                if (i < shown) before++;
            }
            if (letters == 0) return;
            int rows = Mathf.Max(1, Mathf.RoundToInt(corners / (4f * letters))), row = corners / rows, seen = Mathf.CeilToInt(row / 4f * before / letters) * 4;
            UIVertex v = default;
            for (int i = 0; i < corners; i++)
            {
                if (i % row < seen) continue;
                vh.PopulateUIVertex(ref v, i);
                v.color.a = 0;
                vh.SetUIVertex(v, i);
            }
        }
    }
}
