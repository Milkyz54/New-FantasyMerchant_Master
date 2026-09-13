namespace FantasyMerchant.Map
{
    /// <summary>Interaction priorities on CityIndoor — shop interior doors beat loan facade.</summary>
    public static class CityIndoorShopInteractPriorityRules
    {
        public const int ShopInteriorDoorPriority = 60;
        /// <summary>Above shop doors so E at the orange Ape facade enters loan, not FishFarm.</summary>
        public const int LoanSharkFacadePriority = 65;
        public const int LoanSharkInteriorNpcPriority = 16;
        /// <summary>Below NPC so E at the broker takes a loan, not exit.</summary>
        public const int LoanSharkInteriorExitPriority = 4;
    }
}
