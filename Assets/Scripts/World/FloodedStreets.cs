using FantasyMerchant.Ambient;
using UnityEngine;

namespace FantasyMerchant.World
{
    // Shallow moving water on the three market streets. Never enters the collision layer.
    internal sealed class FloodedStreets : MonoBehaviour
    {
        private const int Width = 384, Height = 32, Count = 16;
        private readonly Sprite[] frames = new Sprite[Count];
        private SpriteRenderer[] streets;
        private Texture2D sheet;

        private void Awake()
        {
            var paths = CityIndoorSidewalkPathLayoutRules.GetMarketRowWaypointPaths();
            streets = new SpriteRenderer[paths.Count];
            sheet = new Texture2D(Width, Height * Count, TextureFormat.RGBA32, false)
                { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[Width * Height * Count];
            for (int f = 0; f < Count; f++)
            {
                float phase = 2f * Mathf.PI * f / Count;
                for (int x = 0; x < Width; x++)
                {
                    float surge = Mathf.Sin(.11f * x - phase) + .5f * Mathf.Sin(.41f * x - 2 * phase);
                    int edge = Mathf.RoundToInt(12 + 1.6f * surge + Mathf.Cos(.07f * x));
                    for (int y = -edge; y <= edge; y++)
                    {
                        int rim = edge - Mathf.Abs(y);
                        float shimmer = Mathf.Sin(.24f * x + 7 * y - phase) + Mathf.Cos(.08f * x - 4 * y - phase);
                        pixels[(f * Height + y + 16) * Width + x] =
                            rim == 0 ? new Color32(175, 218, 233, 141) :
                            shimmer > 1.78f ? new Color32(204, 239, 245, 177) :
                            shimmer > .9f ? new Color32(96, 162, 194, 152) : new Color32(47, 101, 146, 149);
                    }
                }
            }
            sheet.SetPixels32(pixels);
            sheet.Apply(false, true);
            for (int f = 0; f < Count; f++)
                frames[f] = Sprite.Create(sheet, new Rect(0, f * Height, Width, Height), Vector2.one * .5f, 12, 0, SpriteMeshType.FullRect);
            for (int i = 0; i < paths.Count; i++)
            {
                var road = new GameObject("Runoff").AddComponent<SpriteRenderer>();
                road.transform.SetParent(transform, false);
                road.transform.position = (paths[i][0] + paths[i][1]) * .5f;
                road.transform.localScale = new Vector3(Vector3.Distance(paths[i][0], paths[i][1]) * 12 / Width, 1, 1);
                road.sortingOrder = WorldArt.Flat - 1;
                streets[i] = road;
            }
        }

        internal void Draw(float level)
        {
            gameObject.SetActive(level > .01f);
            for (int i = 0; i < streets.Length; i++)
            {
                streets[i].sprite = frames[((int)(Time.time * 8) + i * 5) % Count];
                streets[i].color = new Color(1, 1, 1, level);
            }
        }

        private void OnDestroy()
        {
            foreach (var sprite in frames) if (sprite) Destroy(sprite);
            if (sheet) Destroy(sheet);
        }
    }
}
