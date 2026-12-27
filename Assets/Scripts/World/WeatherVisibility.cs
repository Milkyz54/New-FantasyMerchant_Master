using UnityEngine;

namespace FantasyMerchant.World
{
    // Fades distant scenery behind a veil while leaving the centre and screen UI clear.
    internal sealed class WeatherVisibility : MonoBehaviour
    {
        private SpriteRenderer veil;
        private const int Size = 128;

        internal void Draw(Rect view, WorldWeather.Look sky)
        {
            float alpha = sky.rain > .001f ? sky.rain * .42f : sky.fog * .58f;
            if (alpha < .002f)
            {
                if (veil) veil.enabled = false;
                return;
            }
            if (!veil)
            {
                var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    float radius = new Vector2((x + .5f) / Size - .5f, (y + .5f) / Size - .5f).magnitude;
                    texture.SetPixel(x, y, new Color(1, 1, 1, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.16f, .55f, radius))));
                }
                texture.Apply(false, true);
                veil = gameObject.AddComponent<SpriteRenderer>();
                veil.sprite = Sprite.Create(texture, new Rect(0, 0, Size, Size), Vector2.one * .5f, Size, 0, SpriteMeshType.FullRect);
                veil.sortingOrder = WorldMood.Order - 3;
            }
            veil.enabled = true;
            veil.color = new Color(.72f, .81f, .88f, alpha);
            transform.position = view.center;
            transform.localScale = new Vector3(view.width, view.height, 1);
        }

        private void OnDestroy()
        {
            if (!veil || !veil.sprite) return;
            Destroy(veil.sprite.texture);
            Destroy(veil.sprite);
        }
    }
}
