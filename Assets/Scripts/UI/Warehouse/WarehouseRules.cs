using FantasyMerchant.Farm;

namespace FantasyMerchant.UI
{
    /// <summary>What the warehouse window says. Names and plain words only: no numbers of the data sheets.</summary>
    public static class WarehouseRules
    {
        public const string Title = "Warehouse", Animals = "Animals", Storage = "Storage", Take = "Take", InStore = "In store", InBag = "In the hero's bag",
            Empty = "The shelves are empty.", Free = "Free", Add = "Add animal", Collect = "Collect", Remove = "Remove", Choose = "Choose an animal", FromBag = "from the hero's bag", Cancel = "Cancel",
            NoPen = "There is no pen for animals yet.", BuyPen = "Buy a Livestock Pen at the Building Shop\nand place it on your land.",
            NoAnimal = "There is no animal in the hero's bag.", NotReady = "There is nothing to collect yet.", BagFull = "The hero's bag is full.", CollectFirst = "Collect first, then it can leave.", PenFull = "This pen is full.";

        public static string Day(int day) => $"Day {day}. Feed them in their pen outside.";
        public static string Stock(int kinds) => kinds == 0 ? string.Empty : kinds == 1 ? "1 kind of goods" : $"{kinds} kinds of goods";
        public static string Moved(string animal) => $"{animal} has moved in.";
        public static string Left(string animal) => $"{animal} went back to the hero's bag.";
        public static string Collected(string product, int count) => $"{product} x{count} went to the hero's bag.";

        public static string State(AnimalFarmSlotPhase phase, int fed, int need) => phase switch
        {
            AnimalFarmSlotPhase.IdleNeedsFeed => "Needs feed",
            AnimalFarmSlotPhase.Producing => $"Fed {fed} of {need}",
            AnimalFarmSlotPhase.ReadyToCollect => "Ready!",
            _ => Free,
        };

        /// <summary>Red hearts out of three, as over the animal in its pen.</summary>
        public static int Hearts(int affection) => AnimalAffectionRules.ResolveLevel(affection) - 1;
        public static string Bond(int affection) => AnimalAffectionRules.ClampAffection(affection) + "%";
    }
}
