namespace FantasyMerchant.UI
{
    /// <summary>§P3-C copy for stack-cap dialogue (Design §14.2 / §14.4).</summary>
    public static class BuffStackCapDialogueCopyRules
    {
        public static bool TryBuild(string buildingId, int cap, out string title, out string summary, out string heroLine)
        {
            title = string.Empty;
            summary = string.Empty;
            heroLine = string.Empty;
            if (string.IsNullOrWhiteSpace(buildingId) || cap <= 0)
            {
                return false;
            }

            switch (buildingId.Trim().ToUpperInvariant())
            {
                case "AM001":
                    title = $"Stack full — Carousel x{cap}";
                    summary =
                        "Happiness +20 (MAX CAP)\n" +
                        "• Crime rate reduced\n" +
                        "• More citizens visit the city\n" +
                        "More carousels will not stack.";
                    heroLine = PickCarouselHeroLine();
                    return true;
                case "AM003":
                    title = $"Stack full — Haunted House x{cap}";
                    summary =
                        "Crit +15% (MAX CAP)\n" +
                        "• All heroes in the city zone gain crit\n" +
                        "• Extra haunted houses will not stack.";
                    heroLine = PickHauntedHeroLine();
                    return true;
                default:
                    return false;
            }
        }

        private static string PickCarouselHeroLine()
        {
            string[] pool =
            {
                "Four carousels in one city — everyone must be so happy!",
                "I can hear carnival music across the whole town!",
                "People in this city smile more every day."
            };
            return pool[UnityEngine.Random.Range(0, pool.Length)];
        }

        private static string PickHauntedHeroLine()
        {
            string[] pool =
            {
                "Three haunted houses in one city... I can spot enemy weak points clearly now.",
                "The spooky aura makes my focus sharper.",
                "Crit chance maxed — enemies won't know what hit them."
            };
            return pool[UnityEngine.Random.Range(0, pool.Length)];
        }
    }
}
