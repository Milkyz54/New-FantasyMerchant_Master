using FantasyMerchant.NPC;

namespace FantasyMerchant.UI
{
    /// <summary>Read-only Zincrae friendship snapshot for <see cref="RelationshipPanel"/> (§HS10).</summary>
    public static class RelationshipPanelZincraeBridge
    {
        public const string DisplayName = "Zincrae";
        public const string NpcSubtitle = "Night Market";

        public static bool TryGetCardSnapshot(out int hearts, out int maxHearts, out string tierLabel, out string stageTag)
        {
            hearts = 0;
            maxHearts = ZincraeFriendshipRules.GetMaxHearts();
            tierLabel = ZincraeFriendshipRules.ResolveTierLabel(0);
            stageTag = "[Stranger]";

            ZincraeFriendshipSystem sys = ZincraeFriendshipSystem.Instance;
            if (sys == null)
            {
                return false;
            }

            hearts = sys.CurrentHearts;
            tierLabel = ZincraeFriendshipRules.ResolveTierLabel(hearts);
            stageTag = sys.ZincraeFriendshipFull
                ? "[Trusted · Night Market]"
                : "[" + tierLabel + " · Night Market]";
            return true;
        }
    }
}
