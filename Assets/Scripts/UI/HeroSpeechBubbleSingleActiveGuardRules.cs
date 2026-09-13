using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P5-B — only one hero speech bubble visible at a time (prevents stacked text).</summary>
    public static class HeroSpeechBubbleSingleActiveGuardRules
    {
        private static GameObject activeRoot;

        public static bool HasActiveBubble => activeRoot != null;

        public static void Register(GameObject root)
        {
            if (root == null)
            {
                return;
            }

            ClearActive();
            activeRoot = root;
        }

        public static void ClearActive()
        {
            if (activeRoot != null)
            {
                if (Application.isPlaying)
                {
                    Object.Destroy(activeRoot);
                }
                else
                {
                    Object.DestroyImmediate(activeRoot);
                }

                activeRoot = null;
            }
        }

        public static void Release(GameObject root)
        {
            if (activeRoot == root)
            {
                activeRoot = null;
            }
        }

        public static void ResetForTests()
        {
            activeRoot = null;
        }
    }
}
