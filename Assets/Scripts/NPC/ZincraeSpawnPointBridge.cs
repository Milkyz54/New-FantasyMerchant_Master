using FantasyMerchant.Environment;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.NPC
{
    /// <summary>Resolves a spawn position for Zincrae / Note prop (§HS11).</summary>
    public static class ZincraeSpawnPointBridge
    {
        public static bool TryResolveSpawnPosition(Scene scene, out Vector3 worldPosition)
        {
            worldPosition = Vector3.zero;
            if (!scene.IsValid())
            {
                return false;
            }

            string tag = ZincraeSpawnRules.GetSpawnPointTag();
            GameObject[] tagged = TryFindObjectsWithTag(tag);
            if (tagged != null && tagged.Length > 0)
            {
                int index = Random.Range(0, tagged.Length);
                worldPosition = tagged[index].transform.position;
                return true;
            }

            NightMarketController market = Object.FindFirstObjectByType<NightMarketController>(FindObjectsInactive.Include);
            GameObject runtimeRoot = GameObject.Find("NightMarketRuntimeRoot");
            Transform anchor = runtimeRoot != null ? runtimeRoot.transform.Find("NightMarket") : null;
            if (anchor == null && market != null)
            {
                anchor = market.transform;
            }

            if (anchor != null)
            {
                worldPosition = anchor.position + new Vector3(2.5f, 0f, 0f);
                return true;
            }

            worldPosition = new Vector3(7f, -2f, 0f);
            return true;
        }

        private static GameObject[] TryFindObjectsWithTag(string tag)
        {
            if (string.IsNullOrWhiteSpace(tag))
            {
                return null;
            }

            try
            {
                return GameObject.FindGameObjectsWithTag(tag);
            }
            catch (UnityException)
            {
                return null;
            }
        }
    }
}
