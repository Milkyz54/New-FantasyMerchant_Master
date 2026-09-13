namespace FantasyMerchant.UI
{
    /// <summary>§P2-A slice 2 — CoachMark step copy (EN).</summary>
    public static class OnboardingCoachMarkCopyRules
    {
        public static int StepCount => OnboardingCoachMarkStepRules.StepCount;

        public static string GetMessage(int step)
        {
            switch (step)
            {
                case 1:
                    return
                        "This is your farm zone — you can grow crops here.\n\n" +
                        "Before planting, visit the Trade Zone and buy farm tools + seeds.";
                case 2:
                    return
                        "In the Trade Zone, open:\n" +
                        "• Seed Shop — buy crop seeds\n" +
                        "• Materials Shop — buy a Hoe and Watering Can\n\n" +
                        "Then return to the farm.";
                case 3:
                    return
                        "Open your hero bag [I], then right-click (RMB) a farm tool to equip it.\n\n" +
                        "Equip the Hoe before tilling soil. Equip the Watering Can before watering.";
                case 4:
                    return
                        "With the Hoe equipped, press [E] on bare ground in the farm zone to till soil.";
                case 5:
                    return
                        "Right-click (RMB) a seed in your hero bag [I] to hold it for planting.";
                case 6:
                    return
                        "Press [E] on a farm plot (or tilled tile) to plant your held seed.";
                case 7:
                    return
                        "Your crop is growing — come back in a few days to harvest!";
                case 8:
                    return
                        "The dungeon is this way — press [E] at the gate to gather materials.";
                case 9:
                    return
                        "Sell loot to market NPCs in the Trade Zone to earn gold.";
                case 10:
                    return
                        "Remember: you owe Ape Loan — pay before the deadline!";
                default:
                    return string.Empty;
            }
        }

        public static string GetDismissLabel(int step)
        {
            return OnboardingCoachMarkStepRules.IsDismissOnlyStep(step) ? "Got it" : "Next";
        }
    }
}
