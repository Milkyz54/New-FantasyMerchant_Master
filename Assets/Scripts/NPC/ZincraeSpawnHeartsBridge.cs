namespace FantasyMerchant.NPC
{
    /// <summary>Resolves Zincrae friendship hearts before runtime host is ready (§HS11 note spawn).</summary>
    public static class ZincraeSpawnHeartsBridge
    {
        public static bool HasFriendshipDataReady()
        {
            if (ZincraeFriendshipSystem.Instance != null)
            {
                return true;
            }

            return ZincraeFriendshipSaveBridge.TryGetSavedHearts(out _);
        }

        public static int ResolveCurrentHearts()
        {
            ZincraeFriendshipSystem friendship = ZincraeFriendshipSystem.Instance;
            if (friendship != null)
            {
                return friendship.CurrentHearts;
            }

            return ZincraeFriendshipSaveBridge.TryGetSavedHearts(out int hearts)
                ? hearts
                : 0;
        }
    }
}
