using System;

namespace FantasyMerchant.Farm
{
    [Serializable]
    public sealed class FarmDecorationPlacedEntry
    {
        public string instanceGuid;
        public string itemId;
        public int cellX;
        public int cellY;
        public int rotation;
    }
}
