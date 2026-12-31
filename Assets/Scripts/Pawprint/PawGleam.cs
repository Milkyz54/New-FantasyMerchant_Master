using FantasyMerchant.Pearlmere;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.Pawprint
{
    /// <summary>The gold of a window of the harbor catches the light: here and there on its frame something twinkles. It only draws, and it goes on while the game waits.</summary>
    public sealed class PawGleam : MonoBehaviour
    {
        private const int Many = 9;
        private static readonly int[] Ways = { 0, 1, 2, 2, 1, 0 };

        private readonly Image[] stars = new Image[Many];
        private readonly float[] born = new float[Many];
        private Sprite[] looks;
        private float wide, high;

        public static void Over(Transform window, float wide, float high)
        {
            var gleam = window.gameObject.AddComponent<PawGleam>();
            (gleam.wide, gleam.high, gleam.looks) = (wide, high, PawArt.Frames("pw_twinkle"));
            if (gleam.looks.Length == 0) { Destroy(gleam); return; }
            for (int i = 0; i < Many; i++)
            {
                var star = gleam.stars[i] = PixelUi.Icon(window, "Gleam", gleam.looks[0]);
                star.raycastTarget = false;
                star.rectTransform.anchorMin = star.rectTransform.anchorMax = Vector2.up;
                star.rectTransform.pivot = Vector2.one * .5f;
                gleam.born[i] = Time.unscaledTime + i * .37f;
                gleam.Place(i);
            }
        }

        // Somewhere on the frame, on a column or on the shell over the title.
        private void Place(int i)
        {
            float along = Random.value;
            Vector2 at = (i % 5) switch
            {
                0 => new Vector2(-40f, along * high), 1 => new Vector2(wide + 34f, along * high), 2 => new Vector2(wide * .5f + (along - .5f) * 210f, -60f - 80f * Random.value), 3 => new Vector2(along * wide, 8f), _ => new Vector2(along * wide, high - 10f),
            };
            stars[i].rectTransform.anchoredPosition = new Vector2(Mathf.Round(at.x * .5f), -Mathf.Round(at.y * .5f)) * PearlSkin.Dot;
        }

        private void Update()
        {
            for (int i = 0; i < Many; i++)
            {
                float t = (Time.unscaledTime - born[i]) / .11f;
                bool seen = t >= 0f && t < Ways.Length;
                if (stars[i].enabled != seen) stars[i].enabled = seen;
                if (seen)
                {
                    var look = looks[Mathf.Min(Ways[(int)t], looks.Length - 1)];
                    stars[i].sprite = look;
                    stars[i].rectTransform.sizeDelta = look.rect.size * PearlSkin.Dot;
                }
                else if (t >= Ways.Length)
                {
                    born[i] = Time.unscaledTime + Random.Range(.5f, 2.6f);
                    Place(i);
                }
            }
        }
    }
}
