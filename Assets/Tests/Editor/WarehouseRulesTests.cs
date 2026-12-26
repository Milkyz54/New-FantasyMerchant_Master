using System.Linq;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>What the warehouse window says and shows.</summary>
    public sealed class WarehouseRulesTests
    {
        [Test]
        public void EveryPictureOfThePage_IsPainted()
        {
            string[] wanted = { "store", "barn", "shelf-0", "shelf-1", "label", "pick", "tag", "under", "tab-store-on", "tab-store-off", "tab-barn-on", "tab-barn-off", "pen", "heart-on", "heart-off", "pip-on", "pip-off", "lantern-0", "lantern-1", "lantern-2", "notice", "choose", "kind", "kind-on", "wish", "gift" };
            Assert.That(wanted.Where(name => !WarehousePictures.Get(name)), Is.Empty);
            Assert.That(WarehousePictures.Get("store").rect.size, Is.EqualTo(WarehousePictures.Get("barn").rect.size), "both halves have the same frame");
        }

        [Test]
        public void EveryAnimal_HasItsPicture_ItsFeedAndItsGoods()
        {
            foreach (AnimalFarmDefJson kind in ItemDatabase.GetAnimalDefinitions())
            {
                Assert.That(WorldArt.Frames(WorldArtCatalog.Animal(kind.id)), Has.Length.GreaterThanOrEqualTo(2), kind.id);
                Assert.That(WorldArtCatalog.Icon(kind.feedItemId), Is.Not.Null, kind.id + " feed");
                Assert.That(WorldArtCatalog.Icon(kind.productItemId), Is.Not.Null, kind.id + " goods");
            }
        }

        [Test]
        public void AStall_SaysHowItsAnimalIs()
        {
            Assert.That(WarehouseRules.State(AnimalFarmSlotPhase.IdleNeedsFeed, 0, 2), Is.EqualTo("Needs feed"));
            Assert.That(WarehouseRules.State(AnimalFarmSlotPhase.Producing, 1, 2), Is.EqualTo("Fed 1 of 2"));
            Assert.That(WarehouseRules.State(AnimalFarmSlotPhase.ReadyToCollect, 2, 2), Is.EqualTo("Ready!"));
            Assert.That(WarehouseRules.State(AnimalFarmSlotPhase.Empty, 0, 1), Is.EqualTo(WarehouseRules.Free));
            Assert.That(new[] { 0, 100 }.Select(WarehouseRules.Hearts), Is.EqualTo(new[] { 0, 3 }));
            Assert.That(WarehouseRules.Bond(135), Is.EqualTo("100%"));
        }

        [Test]
        public void TheStore_CountsItsKinds()
        {
            Assert.That(WarehouseRules.Stock(0), Is.Empty);
            Assert.That(WarehouseRules.Stock(1), Is.EqualTo("1 kind of goods"));
            Assert.That(WarehouseRules.Stock(12), Is.EqualTo("12 kinds of goods"));
        }
    }
}
