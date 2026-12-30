using System.Collections.Generic;
using FantasyMerchant.World;

namespace FantasyMerchant.Pearlmere
{
    /// <summary>
    /// What cannot be walked through in Pearlmere. The painter (Doc/Dev/PixelArt/pearl.py) measures it from the pictures themselves, from the foot to the
    /// top. Bubbles, foam, light, kelp and what lies flat on the sand have no edge.
    /// </summary>
    public static class PearlSolids
    {
        public const string File = "PixelArt/PearlSolids";
        private static Dictionary<string, SolidEdge> all;

        /// <summary>The edge of a picture, or null when one walks through it.</summary>
        public static SolidEdge Of(string art)
        {
            if (all == null)
            {
                all = new Dictionary<string, SolidEdge>();
                foreach (var (name, edge) in SolidEdge.List(File)) all[name] = edge;
            }
            return all.TryGetValue(art, out var one) ? one : null;
        }
    }
}
