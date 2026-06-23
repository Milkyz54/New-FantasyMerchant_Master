namespace FantasyMerchant.Farm

{

    /// <summary>Consume / return decoration items from Tab inventory (§D-2 panel).</summary>

    public static class FarmDecorationHeroBagBridge

    {

        public static int CountOwned(string itemId) =>

            FarmDecorationTabInventoryBridge.CountOwned(itemId);



        public static bool TryConsumeOne(string itemId) =>

            FarmDecorationTabInventoryBridge.TryConsumeOne(itemId);



        public static bool TryReturnOne(string itemId) =>

            FarmDecorationTabInventoryBridge.TryReturnOne(itemId);

    }

}


