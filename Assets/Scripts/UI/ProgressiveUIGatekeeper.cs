using System.Collections.Generic;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using UnityEngine;

namespace FantasyMerchant.UI
{
    /// <summary>§P2-B — day/progress panel unlock registry (phase gates stay on <see cref="GamePhaseManager"/>).</summary>
    public static class ProgressiveUIGatekeeper
    {
        private static readonly Dictionary<string, UiGateCondition> s_gates =
            new Dictionary<string, UiGateCondition>();

        public static void Register(string panelKey, UiGateCondition condition)
        {
            if (string.IsNullOrWhiteSpace(panelKey))
            {
                return;
            }

            s_gates[panelKey.Trim()] = condition;
        }

        public static bool IsRegistered(string panelKey) =>
            !string.IsNullOrWhiteSpace(panelKey) && s_gates.ContainsKey(panelKey.Trim());

        public static void RegisterDefaults()
        {
            Register(ProgressiveUIGatekeeperRules.NpcShopPanelKey, ProgressiveUIGatekeeperRules.DayGate(2));
            Register(ProgressiveUIGatekeeperRules.EconomyDashboardKey, ProgressiveUIGatekeeperRules.DayGate(3));
            Register(
                ProgressiveUIGatekeeperRules.HeroActiveSwapPanelKey,
                ProgressiveUIGatekeeperRules.HeroSwapProgressGate(3, 2));
            Register(ProgressiveUIGatekeeperRules.RelationshipPanelKey, ProgressiveUIGatekeeperRules.DayGate(5));
            Register(ProgressiveUIGatekeeperRules.HouseWardrobePanelKey, ProgressiveUIGatekeeperRules.DayGate(7));
        }

        public static bool TryCanOpen(string panelKey, out string title, out string message)
        {
            title = string.Empty;
            message = string.Empty;
            if (string.IsNullOrWhiteSpace(panelKey))
            {
                return true;
            }

            string key = panelKey.Trim();
            if (ProgressiveUIGatekeeperPersistedUnlockBridge.IsPersistentlyUnlocked(key))
            {
                return true;
            }

            int currentDay = ProgressiveUIGatekeeperDayResolveBridge.GetCurrentDay();
            int coachStep = OnboardingSaveBridge.GetActiveCoachMarkStep();
            if (ProgressiveUIGatekeeperOnboardingBypassRules.TryBypassDayGate(key, currentDay, coachStep))
            {
                return true;
            }

            if (!s_gates.TryGetValue(key, out UiGateCondition condition))
            {
                return true;
            }

            int heroLevel = HeroBuildingUnlockBridge.ResolveActiveHeroLevel();
            if (!ProgressiveUIGatekeeperRules.TryEvaluate(
                    key,
                    condition,
                    currentDay,
                    heroLevel,
                    out bool allowed,
                    out title,
                    out message))
            {
                return true;
            }

            if (allowed)
            {
                OnboardingSaveBridge.UnlockPanel(key);
            }

            return allowed;
        }

        public static bool TryOpenOrShowLocked(string panelKey)
        {
            if (TryCanOpen(panelKey, out string title, out string message))
            {
                return true;
            }

            LockedPanelModal.Show(title, message);
            return false;
        }

        internal static void ClearForTests()
        {
            s_gates.Clear();
        }

    }
}
