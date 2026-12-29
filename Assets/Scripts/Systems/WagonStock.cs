using System;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;

namespace FantasyMerchant.Story
{
    // Harvest and fishing feed the active bag. Older stock can still live in the merchant store.
    internal sealed class WagonStock : IDisposable
    {
        private readonly HeroInventorySystem bags = HeroInventorySystem.Instance;
        private readonly string hero = FarmPlotHeroBagBridge.ResolveActiveHeroId();
        private readonly InventorySystem store = NpcCraftUnifiedPanelInventoryBridge.ResolveMerchantInventory();
        private readonly HeroItemSlot[] slots;
        private readonly Core.InventoryItemSnapshot[] stock;
        private bool keep, bagTouched, storeTouched;

        public WagonStock()
        {
            if (bags) slots = bags.CaptureBagSnapshot(hero);
            if (store) stock = store.CaptureInventoryForSave();
        }

        public static int Count(string id)
        {
            var inv = NpcCraftUnifiedPanelInventoryBridge.ResolveMerchantInventory();
            return (int)Math.Min(int.MaxValue, (long)FarmPlotHeroBagBridge.CountItem(id) + (inv ? inv.GetCount(id) : 0));
        }

        public bool Remove(string id, int amount)
        {
            if (amount <= 0 || Count(id)<amount || hero != FarmPlotHeroBagBridge.ResolveActiveHeroId()) return false;
            int carried = bags ? Math.Min(amount,bags.CountItem(hero,id)) : 0;
            if (carried>0)
            {
                bagTouched=true;
                if (!bags.TryRemoveItem(hero,id,carried)) return false;
            }
            if (amount==carried) return true;
            storeTouched=true;
            return store && store.RemoveItem(id, amount-carried);
        }

        public bool Give(string id)
        {
            bagTouched=true;
            return bags && bags.TryAddItem(hero,id,1);
        }

        internal bool Deliver(string id)
        {
            if(Give(id))return true;
            if(!store || store.GetCount(id)==int.MaxValue)return false;
            storeTouched=true;
            store.AddItem(id,1);
            return true;
        }

        public bool Commit(bool success) => keep=success;
        public void Dispose()
        {
            if (keep) return;
            if (bagTouched && bags) bags.ApplyBagSnapshot(hero,slots);
            if (storeTouched && store) store.RestoreInventoryFromSave(stock);
        }
    }
}
