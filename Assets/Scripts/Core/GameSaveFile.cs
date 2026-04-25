using System;

namespace FantasyMerchant.Core
{
    [Serializable]
    public class GameSaveFile
    {
        public int gold;
        public string playerHeroId;
        public int savedAtUnixSeconds;
    }
}
