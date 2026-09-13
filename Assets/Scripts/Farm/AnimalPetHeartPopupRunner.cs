using System.Collections;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Coroutine host for floating pet heart popups.</summary>
    public sealed class AnimalPetHeartPopupRunner : MonoBehaviour
    {
        private const string HostName = "__AnimalPetHeartPopupRunner";
        private static Texture2D heartTexture;

        public static AnimalPetHeartPopupRunner EnsureHost()
        {
            AnimalPetHeartPopupRunner existing = FindFirstObjectByType<AnimalPetHeartPopupRunner>();
            if (existing != null)
            {
                return existing;
            }

            GameObject go = new GameObject(HostName);
            DontDestroyOnLoad(go);
            return go.AddComponent<AnimalPetHeartPopupRunner>();
        }

        public void PlayHeart(Transform animalTransform)
        {
            if (animalTransform == null)
            {
                return;
            }

            StartCoroutine(HeartRoutine(animalTransform));
        }

        private static IEnumerator HeartRoutine(Transform animalTransform)
        {
            GameObject pop = new GameObject("PetHeartPop");
            pop.transform.SetParent(animalTransform, false);
            pop.transform.localPosition = new Vector3(0f, 0.75f, 0f);

            SpriteRenderer sr = pop.AddComponent<SpriteRenderer>();
            sr.sprite = GetHeartSprite();
            sr.color = new Color(1f, 0.35f, 0.55f, 1f);
            sr.sortingOrder = 500;

            Vector3 startLocal = pop.transform.localPosition;
            float duration = 0.85f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                if (pop == null || animalTransform == null)
                {
                    yield break;
                }

                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                pop.transform.localPosition = startLocal + new Vector3(0f, t * 0.55f, 0f);
                Color c = sr.color;
                c.a = 1f - t;
                sr.color = c;
                float scale = 1f + t * 0.35f;
                pop.transform.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }

            if (pop != null)
            {
                Destroy(pop);
            }
        }

        private static Sprite GetHeartSprite()
        {
            if (heartTexture == null)
            {
                heartTexture = new Texture2D(16, 14, TextureFormat.RGBA32, false);
                heartTexture.filterMode = FilterMode.Bilinear;
                Color32 clear = new Color32(0, 0, 0, 0);
                Color32 fill = new Color32(255, 255, 255, 255);
                for (int y = 0; y < 14; y++)
                {
                    for (int x = 0; x < 16; x++)
                    {
                        heartTexture.SetPixel(x, y, clear);
                    }
                }

                int[] rows =
                {
                    0x0000,
                    0x0000,
                    0x0660,
                    0x1FF8,
                    0x3FFC,
                    0x7FFE,
                    0xFFFF,
                    0xFFFF,
                    0x7FFE,
                    0x3FFC,
                    0x1FF8,
                    0x07E0,
                    0x0180,
                    0x0000
                };

                for (int y = 0; y < rows.Length; y++)
                {
                    int row = rows[y];
                    for (int x = 0; x < 16; x++)
                    {
                        if (((row >> (15 - x)) & 1) == 1)
                        {
                            heartTexture.SetPixel(x, 13 - y, fill);
                        }
                    }
                }

                heartTexture.Apply(false, false);
            }

            return Sprite.Create(heartTexture, new Rect(0f, 0f, 16f, 14f), new Vector2(0.5f, 0.5f), 16f);
        }
    }
}
