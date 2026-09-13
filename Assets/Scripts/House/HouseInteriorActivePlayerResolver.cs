using FantasyMerchant.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.House
{
    /// <summary>
    /// Picks the visible Main-scene hero (same scene as the camera) instead of a stale <see cref="PlayerStats.Instance"/>.
    /// </summary>
    public static class HouseInteriorActivePlayerResolver
    {
        public static PlayerStats Resolve()
        {
            if (IsPlayableHero(PlayerStats.Instance))
            {
                return PlayerStats.Instance;
            }

            Scene preferredScene = ResolvePreferredScene();
            PlayerStats[] candidates = Object.FindObjectsByType<PlayerStats>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            PlayerStats fallback = null;
            for (int i = 0; i < candidates.Length; i++)
            {
                PlayerStats candidate = candidates[i];
                if (!IsPlayableHero(candidate))
                {
                    continue;
                }

                if (candidate.gameObject.scene == preferredScene)
                {
                    return candidate;
                }

                fallback ??= candidate;
            }

            return fallback;
        }

        private static Scene ResolvePreferredScene()
        {
            Camera main = Camera.main;
            if (main != null && main.gameObject.scene.IsValid())
            {
                return main.gameObject.scene;
            }

            return SceneManager.GetActiveScene();
        }

        private static bool IsPlayableHero(PlayerStats stats)
        {
            return stats != null
                && stats.isActiveAndEnabled
                && stats.GetComponent<PlayerController>() != null;
        }
    }
}
