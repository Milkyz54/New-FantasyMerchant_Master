using System.Collections;
using FantasyMerchant.Map;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyMerchant.Sea
{
    /// <summary>
    /// From the lake to the open sea and back without a black cut: the last picture of the one stays until the other is there and then
    /// melts into it. It lies over the game's dark curtain and under every window and bar.
    /// </summary>
    public sealed class SeaCrossing : MonoBehaviour
    {
        private const int Order = -450;
        private const float FadeSeconds = .8f, Longest = 12f;
        private static SeaCrossing live;
        private RenderTexture still;
        private RawImage picture;

        public static bool Busy => live;

        /// <summary>True from the pier until the sea scene has shown the boat sailing out.</summary>
        public static bool Departing { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            live = null;
            Departing = false;
        }

        public static void Go(string scene, Vector2 at)
        {
            if (live) Destroy(live.gameObject);     // the one before is still melting: it has done its part
            live = new GameObject("SeaCrossing").AddComponent<SeaCrossing>();
            DontDestroyOnLoad(live.gameObject);
            live.Take(Camera.main);
            live.StartCoroutine(live.Melt(scene));
            ZoneSceneTeleport.LoadSceneWithSpawn(scene, at);
        }

        private void Take(Camera view)
        {
            if (!view) return;
            still = new RenderTexture(Mathf.Max(16, view.pixelWidth), Mathf.Max(16, view.pixelHeight), 24) { filterMode = FilterMode.Point, name = "SeaCrossing" };
            var before = view.targetTexture;
            view.targetTexture = still;
            view.Render();
            view.targetTexture = before;
            var canvas = PixelUi.Overlay(transform, "Still", Order);
            picture = PixelUi.Node(canvas.transform, "Picture").gameObject.AddComponent<RawImage>();
            picture.texture = still;
            picture.raycastTarget = false;
            PixelUi.Stretch(picture.rectTransform);
        }

        private IEnumerator Melt(string scene)
        {
            float since = Time.unscaledTime;
            while (SceneManager.GetActiveScene().name != scene || SceneCurtain.Covers || SceneCurtain.Shut > 0f)
            {
                if (Time.unscaledTime - since > Longest) break;     // whatever went wrong, the still must not stay for ever
                yield return null;
            }
            for (float t = 0f; t < 1f; t += Mathf.Min(Time.unscaledDeltaTime, .05f) / FadeSeconds)
            {
                if (picture) picture.color = new Color(1f, 1f, 1f, 1f - Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (live == this) live = null;
            if (!still) return;
            still.Release();
            Destroy(still);
        }
    }
}
