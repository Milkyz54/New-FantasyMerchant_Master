using FantasyMerchant.Hero;
using FantasyMerchant.UI;

namespace FantasyMerchant.NPC
{
    /// <summary>Consume BossHeart, roll 30% hero unlock, 3 tries per Zincrae visit (§HS11).</summary>
    public static class ZincraeBossHeartGachaFlowBridge
    {
        public static bool TryRollBossHeartGacha(
            out string message,
            out bool bossHeartConsumed,
            float? successRoll01 = null)
        {
            message = string.Empty;
            bossHeartConsumed = false;
            ZincraeFriendshipSystem friendship = ZincraeFriendshipSystem.Instance;
            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            if (friendship == null || unlock == null)
            {
                message = "Systems not ready.";
                return false;
            }

            if (!friendship.CanOfferBossHeart)
            {
                message = "Zincrae friendship must reach 10 hearts first.";
                return false;
            }

            if (!ZincraeBossHeartVisitRollBridge.CanAttemptRoll)
            {
                int max = ZincraeBossHeartGachaRules.GetMaxRollsPerVisit();
                message = zincraeVisitInactiveMessage(max);
                if (ZincraeBossHeartVisitRollBridge.IsZincraeVisitActive)
                {
                    ZincraeBossHeartGachaResultPanel.ShowRollsExhausted(message);
                }

                return false;
            }

            if (ZincraeBossHeartInventoryBridge.GetAvailableCount(ZincraeBossHeartUseBridge.BossHeartItemId) <= 0)
            {
                message = "You need a Boss Heart in your hero bag (I) or merchant inventory.";
                return false;
            }

            string lockedHero = unlock.RollBossHeartGacha();
            if (string.IsNullOrWhiteSpace(lockedHero))
            {
                message = "All heroes are already unlocked.";
                return false;
            }

            if (!ZincraeBossHeartInventoryBridge.TryConsumeOne(ZincraeBossHeartUseBridge.BossHeartItemId))
            {
                message = "Could not consume Boss Heart.";
                return false;
            }

            bossHeartConsumed = true;
            ZincraeBossHeartVisitRollBridge.RecordRollAttempt();
            ZincraeNightMarketVisitSaveBridge.CaptureRollsUsed(
                ZincraeBossHeartVisitRollBridge.RollsUsedThisVisit);
            int remaining = ZincraeBossHeartVisitRollBridge.RollsRemainingThisVisit;

            if (!ZincraeBossHeartGachaRules.RollHeroUnlockSuccess(successRoll01))
            {
                message = "The hero summon failed. Zincrae sighs softly.\n"
                    + "Boss Heart consumed. Rolls left this visit: " + remaining + ".";
                if (!SummonScene.ShowFailure(remaining)) ZincraeBossHeartGachaResultPanel.ShowFailure(message);
                return false;
            }

            if (!unlock.UnlockHero(lockedHero))
            {
                message = "Hero unlock failed after a successful roll.";
                ZincraeBossHeartGachaResultPanel.ShowFailure(message);
                return false;
            }

            HeroProgressionSaveBridge.CaptureAndSave();
            string grade = HeroGachaRules.GradeForHeroId(
                lockedHero,
                HeroProgressionDataCatalog.HeroRoster?.heroes);
            message = "Unlocked " + HeroSwapSystem.NameOf(lockedHero)
                + (string.IsNullOrWhiteSpace(grade) ? "." : " (" + grade + ").")
                + "\nRolls left this visit: " + remaining + ".";
            if (!SummonScene.ShowUnlock(lockedHero, remaining)) ZincraeBossHeartGachaResultPanel.ShowUnlock(lockedHero, grade, message);
            return true;
        }

        private static string zincraeVisitInactiveMessage(int max)
        {
            if (!ZincraeBossHeartVisitRollBridge.IsZincraeVisitActive)
            {
                return "Find Zincrae at the Night Market to use Boss Heart.";
            }

            return "You used all " + max + " Boss Heart rolls for this Zincrae visit.";
        }
    }
}
