using FantasyMerchant.Inventory;

namespace FantasyMerchant.UI
{
    // One attempt covers both stores. Notifications may call the workstation again during delivery.
    internal static class CraftAttempt
    {
        internal delegate bool Deliver<T>(T recipe, out string message);
        private static bool busy;

        internal static bool Run<T>(T recipe, System.Func<T, bool> consume, Deliver<T> deliver, out string message)
        {
            message = "Could not consume materials.";
            if (busy) return false;
            var merchant = NpcCraftUnifiedPanelInventoryBridge.ResolveMerchantInventory();
            var stock = merchant?.CaptureInventoryForSave();
            var hero = HeroInventorySystem.Instance;
            string who = HeroInventoryNpcShopGrantBridge.ResolveActiveHeroId();
            var bag = hero?.CaptureBagSnapshot(who);
            var wardrobe = WardrobeSystem.Instance;
            var clothes = wardrobe?.CaptureSnapshot();
            bool done = false;
            busy = true;
            try
            {
                done = consume(recipe) && deliver(recipe, out message);
                return done;
            }
            finally
            {
                try
                {
                    if (!done)
                    {
                        if (merchant) merchant.RestoreInventoryFromSave(stock);
                        if (hero) hero.ApplyBagSnapshot(who, bag);
                        if (wardrobe) wardrobe.ApplySnapshot(clothes);
                    }
                }
                finally { busy = false; }
            }
        }
    }
}
