using System.Collections;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>Coroutine host for the hearts that rise from a petted animal, one with each stroke.</summary>
    public sealed class AnimalPetHeartPopupRunner : MonoBehaviour
    {
        public const string HeartName = "PetHeartPop";
        public const int Hearts = 4;
        private const string HostName = "__AnimalPetHeartPopupRunner";
        private const float Between = 0.34f;
        private const float RiseSeconds = 0.95f;
        private const float RiseUnits = 0.8f;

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

        public void PlayHeart(Transform animalTransform, float wait = 0f)
        {
            if (animalTransform == null)
            {
                return;
            }

            for (int i = 0; i < Hearts; i++)
            {
                StartCoroutine(HeartRoutine(animalTransform, wait + i * Between, i));
            }
        }

        private static IEnumerator HeartRoutine(Transform animalTransform, float wait, int number)
        {
            if (wait > 0f)
            {
                yield return new WaitForSeconds(wait);
            }

            Sprite picture = WorldArt.Get("w_heart-" + number % 2);
            if (animalTransform == null || picture == null)
            {
                yield break;
            }

            // Above the head of the animal as it is drawn; left and right in turn.
            WorldArtSkin skin = WorldArtSkin.Of(animalTransform.gameObject);
            float top = skin ? skin.Height - 0.2f : 0.75f;
            float aside = (number % 2 == 0 ? -1f : 1f) * (0.12f + number * 0.05f);
            Vector3 start = animalTransform.position + new Vector3(aside, top, 0f);

            GameObject pop = new GameObject(HeartName);
            pop.transform.position = start;
            SpriteRenderer sr = pop.AddComponent<SpriteRenderer>();
            sr.sprite = picture;
            sr.sortingOrder = 500;

            for (float elapsed = 0f; elapsed < RiseSeconds; elapsed += Time.deltaTime)
            {
                float t = elapsed / RiseSeconds;
                pop.transform.position = start + new Vector3(0.09f * Mathf.Sin(elapsed * 7f + number), RiseUnits * t * (2f - t), 0f);
                sr.color = new Color(1f, 1f, 1f, Mathf.Clamp01((1f - t) * 3f));
                yield return null;
                if (pop == null)
                {
                    yield break;
                }
            }

            Destroy(pop);
        }
    }
}
