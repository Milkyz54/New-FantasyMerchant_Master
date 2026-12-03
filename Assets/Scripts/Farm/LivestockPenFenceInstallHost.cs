using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>
    /// V9 C06-PEN-1 — gives every placed pen its fence, however the pen got there.
    ///
    /// §20.4 asks for this on pens that were just placed *and* on pens restored from a save, so the
    /// installer polls rather than hooking placement: it needs no edit to BuildingSystem and it
    /// cannot miss a route that creates a pen some other way.
    /// </summary>
    public class LivestockPenFenceInstallHost : MonoBehaviour
    {
        private const float ScanIntervalSeconds = 0.5f;

        private float nextScanTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            if (FindFirstObjectByType<LivestockPenFenceInstallHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            var go = new GameObject(nameof(LivestockPenFenceInstallHost));
            DontDestroyOnLoad(go);
            go.AddComponent<LivestockPenFenceInstallHost>();
        }

        private void Update()
        {
            if (Time.unscaledTime < nextScanTime)
            {
                return;
            }

            nextScanTime = Time.unscaledTime + ScanIntervalSeconds;

            LivestockPenWorldSlotsController[] pens = FindObjectsByType<LivestockPenWorldSlotsController>(
                FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            if (pens == null)
            {
                return;
            }

            for (int i = 0; i < pens.Length; i++)
            {
                LivestockPenWorldSlotsController pen = pens[i];
                if (pen == null || LivestockPenFenceColliderBridge.HasFence(pen.transform))
                {
                    continue;
                }

                LivestockPenFenceColliderBridge.EnsureFence(pen.transform);
            }
        }
    }
}
