namespace FantasyMerchant.NPC
{
    /// <summary>Dialog lines by friendship tier for Zincrae (§HS10).</summary>
    public static class ZincraeDialogStateRules
    {
        public static string ResolveGreeting(int hearts, bool friendshipFull, bool cutscenePlayed)
        {
            if (hearts >= ZincraeFriendshipRules.GetMaxHearts() && friendshipFull)
            {
                return cutscenePlayed
                    ? "Zincrae smiles warmly. \"Thank you for the mushrooms, merchant.\""
                    : "Zincrae's eyes shine. \"Ten hearts… I trust you now.\"";
            }

            string tier = ZincraeFriendshipRules.ResolveTierLabel(hearts);
            switch (tier)
            {
                case "Acquaintance":
                    return "Zincrae nods. \"Another mushroom merchant? Interesting.\"";
                case "Friend":
                    return "Zincrae grins. \"Good to see you again.\"";
                case "Close Friend":
                    return "Zincrae laughs softly. \"My favorite mushroom supplier.\"";
                case "Trusted":
                    return "Zincrae bows slightly. \"You've earned my trust.\"";
                default:
                    return "Zincrae studies you. \"…Who are you?\"";
            }
        }

        public static string ResolveGiftRejectedAlreadyGifted()
        {
            return "Zincrae whispers: \"One gift per night is enough.\"";
        }

        public static string ResolveGiftRejectedPoison()
        {
            return "Zincrae pushes the mushroom away. \"That one is poisonous!\"";
        }

        public static string ResolveGiftRejectedNotMushroom()
        {
            return "Zincrae only accepts mushrooms as gifts.";
        }
    }
}
