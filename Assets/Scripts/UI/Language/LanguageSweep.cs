using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// Finds every text as it comes on the screen, just before it is drawn, and lets it speak the chosen language. Works only while that is not English.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LanguageSweep : MonoBehaviour
    {
        private static LanguageSweep live;

        private readonly HashSet<Graphic> done = new();
        private readonly Dictionary<TextMesh, (string english, string shown, Font usual)> signs = new();
        private readonly List<TextMesh> gone = new();
        private float tidy;

        /// <summary>The language has changed, or the game begins with one that is not English.</summary>
        internal static void Turn()
        {
            if (!Application.isPlaying) return;
            if (!live)
            {
                if (!GameLanguage.NeedsRedraw) return;
                var host = new GameObject("__LanguageSweep");
                DontDestroyOnLoad(host);
                live = host.AddComponent<LanguageSweep>();
            }
            LanguageFonts.Use(GameLanguage.Code);
            LanguageText.Forget();
            foreach (LanguageText text in FindObjectsByType<LanguageText>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!GameLanguage.NeedsRedraw) text.Undo();
                else text.Again();
            }
            live.done.Clear();
            live.enabled = GameLanguage.NeedsRedraw;
            live.PutBack();                                                                             // the signs are painted anew from their English words
        }

        private void OnEnable() => Canvas.preWillRenderCanvases += Look;
        private void OnDisable() => Canvas.preWillRenderCanvases -= Look;

        private void Look()
        {
            if (!GameLanguage.NeedsRedraw) return;
            if (Time.unscaledTime >= tidy)
            {
                tidy = Time.unscaledTime + 5f;
                done.RemoveWhere(g => !g);
                gone.Clear();
                foreach (TextMesh sign in signs.Keys) if (!sign) gone.Add(sign);
                foreach (TextMesh sign in gone) signs.Remove(sign);
            }
            foreach (Canvas canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (!canvas.isActiveAndEnabled) continue;
                IList<Graphic> list = GraphicRegistry.GetGraphicsForCanvas(canvas);
                for (int i = 0; i < list.Count; i++)
                    if (list[i] is Text or TMP_Text && done.Add(list[i]) && !Typed(list[i])) LanguageText.Put(list[i]);
            }
            foreach (TextMesh sign in FindObjectsByType<TextMesh>(FindObjectsSortMode.None)) Paint(sign);
        }

        /// <summary>What the player types is the player's own.</summary>
        private static bool Typed(Graphic text) =>
            text.GetComponentInParent<InputField>(true) is { } field && field && field.textComponent == text || text.GetComponentInParent<TMP_InputField>(true) is { } other && other && other.textComponent == text;

        // The few signs that stand in the world as letters only have their words exchanged; nobody reads them back.
        private void Paint(TextMesh sign)
        {
            bool known = signs.TryGetValue(sign, out var was);
            if (known && sign.text == was.shown) return;
            string shown = GameLanguage.Drawn(sign.text);
            signs[sign] = (sign.text, shown, known ? was.usual : sign.font);
            sign.text = shown;
            if (PixelUi.Font) Write(sign, PixelUi.Font);
        }

        private void PutBack()
        {
            foreach (var sign in signs)
            {
                if (!sign.Key) continue;
                if (sign.Key.text == sign.Value.shown) sign.Key.text = sign.Value.english;
                Write(sign.Key, sign.Value.usual);
            }
            signs.Clear();
        }

        private static void Write(TextMesh sign, Font font)
        {
            if (sign.font == font) return;
            sign.font = font;
            if (sign.TryGetComponent(out MeshRenderer face) && font) face.sharedMaterial = font.material;
        }
    }
}
