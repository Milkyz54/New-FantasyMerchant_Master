namespace FantasyMerchant.Sounds
{
    /// <summary>How one tune gives way to the next, in seconds: how fast the old one goes, how long the new one waits, how fast it comes.</summary>
    public readonly struct SoundTurn
    {
        public readonly float Out, Wait, In;

        private SoundTurn(float gone, float wait, float come)
        {
            Out = gone;
            Wait = wait;
            In = come;
        }

        public static SoundTurn Between(string before, string after)
        {
            if (after == null) return new SoundTurn(.45f, 0f, 0f);
            if (after == "boss") return new SoundTurn(.2f, 0f, .05f);                       // straight out of the last chord of the opening
            if (after == "wedding") return new SoundTurn(.8f, 0f, .05f);                    // on the scene's own clock
            if (before == null) return new SoundTurn(0f, .1f, .9f);
            if (Hours(before) && Hours(after) && before[0] == after[0] && before[1] == after[1]) return new SoundTurn(5f, 3f, 5f); // dusk and dawn are slow
            return new SoundTurn(.8f, .45f, 1.1f);
        }

        /// <summary>True for the tunes of a place, which go on where they were when the hero comes back. The others begin anew every time.</summary>
        public static bool GoesOn(string tune) => tune is not ("boss" or "raid" or "wedding" or "title" or "story");

        private static bool Hours(string tune) => tune is "home_day" or "home_night" or "market_day" or "market_night" or "barn" or "pearl_day" or "pearl_night" or "plum_day" or "plum_night" or "sea_day" or "sea_night";
    }
}
