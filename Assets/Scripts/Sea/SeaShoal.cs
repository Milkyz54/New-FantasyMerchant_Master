using UnityEngine;

namespace FantasyMerchant.Sea
{
    /// <summary>Mermaid Shoal at dusk: when the song is heard there. (What comes of it is told in PearlShoal.)</summary>
    public static class SeaShoal
    {
        public const float SingsFrom = 16f, SingsUntil = 21f;

        /// <summary>They sing from the afternoon until late, but not over a storm, and not over dirty water.</summary>
        public static bool SongTonight => Sings(SeaNow.Hour, SeaNow.Sky, City.CityScoreManager.Instance ? City.CityScoreManager.Instance.GetLastNetCarbon() : 0);

        public static bool Sings(float hour, Environment.SkyKind sky, int carbon) => hour >= SingsFrom && hour < SingsUntil && sky != Environment.SkyKind.Storm && carbon <= 100;
    }
}
