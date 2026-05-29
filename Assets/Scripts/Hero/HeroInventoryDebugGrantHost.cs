using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    /// <summary>Debug food + sample gear in hero bag only (wardrobe stays empty until player deposits).</summary>
    public sealed class HeroInventoryDebugGrantHost : MonoBehaviour
    {
        private static bool grantedThisSession;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureRuntime()
        {
            if (!Application.isPlaying ||
                FindFirstObjectByType<HeroInventoryDebugGrantHost>(FindObjectsInactive.Include) != null)
            {
                return;
            }

            GameObject host = new GameObject(nameof(HeroInventoryDebugGrantHost));
            DontDestroyOnLoad(host);
            host.AddComponent<HeroInventoryDebugGrantHost>();
        }

        private void Update()
        {
            if (grantedThisSession)
            {
                return;
            }

            HeroInventorySystem inv = HeroInventorySystem.Instance;
            if (inv == null)
            {
                return;
            }

            string heroId = HeroUnlockStateSystem.Instance?.ActiveHeroId ?? HeroProgressionRules.MerchantHeroId;
            inv.TryAddItem(heroId, "FriedEgg", 2);
            inv.TryAddItem(heroId, "GrilledFish", 2);
            inv.TryAddItem(heroId, "ChickenSalad", 1);
            inv.TryAddItem(heroId, "Cucumber", 3);

            SkillProgressionSystem skills = SkillProgressionSystem.Instance;
            if (skills != null)
            {
                skills.SetFarmingTotalExp(heroId, 180);
                skills.SetFishingTotalExp(heroId, 7);
            }

            grantedThisSession = true;
            UIManager.Instance?.ShowPrompt("Debug: sample food in hero bag (I) — wardrobe starts empty");
        }

        public static void ResetForTests()
        {
            grantedThisSession = false;
        }
    }
}
